using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpaceshipController : MonoBehaviour
{
    private PlayerControls controls;
    private Rigidbody rb;
    [SerializeField] private float thrustForce = 10f;
    [SerializeField] private float turnRate = 90f; //degrees per second at full yoke rotation
    [SerializeField] private float pitchRate = 90f; //degrees per second at full yoke tilt
    [SerializeField] private float maxBankAngle = 40f; //how far the ship model leans into a turn
    [SerializeField] private float maxPitchAngle = 60f; //stops the ship from flipping over the top, pitch slows down as it gets close
    [SerializeField] private float inputSmoothTime = 0.12f; //how long the ship takes to follow the yoke, higher is smoother but feels less direct
    [SerializeField] private float deadzone = 0.1f; //ignores small hand movements around the center
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private bool useMotion = false;
    [SerializeField] private float startDistance = 20f;

    //websocket
    private YokeReceiver receiver;
    [SerializeField] private GameManager gameManager;    
    [SerializeField] private GameObject arrow;    
    [SerializeField] private Transform model; //the visible ship, only this leans into turns so the camera stays level

    //game

    private Vector3 moveDirection = new(0,0,0);
    private float moveInput = 0f;

    private float pitchInput = 0f;
    private float yawInput = 0f;
    private float rollInput = 0f;

    private float yawAngle = 0f;
    private float pitchAngle = 0f;

    private float smoothSteer = 0f;
    private float smoothPitch = 0f;
    private float steerVelocity = 0f;
    private float pitchVelocity = 0f;

    private float bankAngle = 0f;
    private float bankVelocity = 0f;
    private Quaternion modelRotation;


    void Awake()
    {
        receiver = YokeReceiver.Instance;
        controls = new PlayerControls();
        rb = this.GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        modelRotation = model.localRotation;
    }

    void OnEnable()
    {
        controls.Player.Enable();
        
    }
    void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    void Start()
    {
        maxSpeed = GameManager.easyMode ? 8 : 10;
        Transform firstCheckpoint = gameManager.checkpointGenerator.Checkpoints[0].transform.root;
        Quaternion startRot = firstCheckpoint.rotation;
        Vector3 startPos = firstCheckpoint.position - firstCheckpoint.forward * startDistance;

        transform.SetPositionAndRotation(startPos, startRot);
        rb.position = startPos;
        rb.rotation = startRot;

        yawAngle = startRot.eulerAngles.y;
        pitchAngle = Mathf.DeltaAngle(0f, startRot.eulerAngles.x); //eulerAngles go from 0 to 360, this turns it into -180 to 180
    }

    void Update()
    {
        if(gameManager.CurrentState == GameManager.GameState.Active)
        {
            if (useMotion)
            {
                moveInput = 25f;
                rollInput = applyDeadzone(receiver.RollValue);
                pitchInput = applyDeadzone(receiver.PitchValue);

            }
            else
            {
                moveInput = controls.Player.Move.ReadValue<float>();
            
                pitchInput = controls.Player.Pitch.ReadValue<float>();
                rollInput = controls.Player.Roll.ReadValue<float>();

            }
            // yawInput = controls.Player.Yaw.ReadValue<float>();


            moveDirection = transform.forward * moveInput;      

            //lean the ship model into the turn every frame, the ship itself stays level so the camera doesnt roll with it
            float steerTarget = Mathf.Clamp(rollInput + yawInput, -1f, 1f);
            bankAngle = Mathf.SmoothDamp(bankAngle, -steerTarget * maxBankAngle, ref bankVelocity, inputSmoothTime);
            model.localRotation = Quaternion.AngleAxis(bankAngle, Vector3.forward) * modelRotation;
        }else if (gameManager.CurrentState == GameManager.GameState.Finished){
            arrow.SetActive(false);
        }
        else
        {
            moveInput = 0f;
            pitchInput = 0f;
            yawInput = 0f;
            rollInput = 0f;

            moveDirection = Vector3.zero;
        }
        pointArrow();
        
    }

    void FixedUpdate()
    {   
        if (gameManager.CurrentState == GameManager.GameState.Active)
        {
             rb.AddForce(moveDirection * thrustForce, ForceMode.Force);
            Vector3 clampedValue = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
            rb.linearVelocity = clampedValue;

            //smooth the yoke input so hand tracking jitter doesnt shake the ship
            float steerInput = Mathf.Clamp(rollInput + yawInput, -1f, 1f);
            smoothSteer = Mathf.SmoothDamp(smoothSteer, steerInput, ref steerVelocity, inputSmoothTime);
            smoothPitch = Mathf.SmoothDamp(smoothPitch, pitchInput, ref pitchVelocity, inputSmoothTime);

            //the yoke steers like a car: rotating it turns the ship, tilting it moves the nose up or down
            yawAngle += smoothSteer * turnRate * Time.fixedDeltaTime;

            float pitchChange = smoothPitch * pitchRate * Time.fixedDeltaTime;
            float pitchLimit = pitchAngle / maxPitchAngle;
            if (Mathf.Sign(pitchChange) == Mathf.Sign(pitchAngle)) pitchChange *= Mathf.Clamp01(1f - pitchLimit * pitchLimit); //eases into the pitch limit instead of stopping dead
            pitchAngle = Mathf.Clamp(pitchAngle + pitchChange, -maxPitchAngle, maxPitchAngle);

            rb.angularVelocity = Vector3.zero; //rotation is fully controlled by the yoke, so collisions cant spin the ship
            rb.MoveRotation(Quaternion.Euler(pitchAngle, yawAngle, 0f)); //no roll here so up and down always match the screen, the model does the leaning
        }
    }

    private float applyDeadzone(float value)
    {
        if (Mathf.Abs(value) < deadzone) return 0f;
        return Mathf.Sign(value) * (Mathf.Abs(value) - deadzone) / (1f - deadzone); //rescale so full input still reaches 1
    }

    private void pointArrow()
    {
        CheckpointGenerator gen = gameManager.checkpointGenerator;

        arrow.transform.position = rb.transform.position + new Vector3(0, 2, 0);

        Vector3 direction = gen.Checkpoints[gen.nextCheckpointIndex].transform.position 
                        - arrow.transform.position;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        arrow.transform.rotation = Quaternion.Slerp(
            arrow.transform.rotation,
            targetRotation,
            5f * Time.deltaTime
        );  
    }
}
