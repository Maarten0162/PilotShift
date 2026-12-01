using TMPro;
using UnityEngine;

public class PopupUI : MonoBehaviour
{
    [SerializeField] private TMP_Text rollText;
    [SerializeField] private TMP_Text PitchText;
    private YokeReceiver receiver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        receiver = YokeReceiver.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        rollText.text = $"Roll value: {receiver.RollValue:F2}";
        PitchText.text = $"Pitch value: {receiver.PitchValue:F2}";
    }
}
