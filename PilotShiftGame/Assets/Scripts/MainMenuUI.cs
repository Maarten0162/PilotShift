using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    private YokeReceiver receiver;
    [SerializeField] private TMP_Text ConnectionText;
    [SerializeField] private UnityEngine.UI.Button TestYokeButton;
    [SerializeField] private GameObject popup;
    [SerializeField] private LevelManager levelMan;
    [SerializeField] private GameObject YokePopup;
    private bool isConnected = false;


    void Start()
    {
        receiver = YokeReceiver.Instance;
        popup.SetActive(false);
        YokePopup.SetActive(false);


    }

    void Update()
    {
        if (receiver.status == YokeReceiver.ConnectionStatus.Connected)
        {
            SetConnected();
        }else SetDisconnected();
    }


    public void SetConnected()
    {
        ConnectionText.text = "Yoke Status: Connected";
        TestYokeButton.enabled = true;
        isConnected = true;
    }

    public void SetDisconnected()
    {
        ConnectionText.text = "Yoke Status: Disconnected";
        TestYokeButton.enabled = false;
        isConnected = false;
    }


    public void showYokeValues()
    {
        popup.SetActive(true);
    }

    public void HideYokeValues()
    {
        popup.SetActive(false);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void onPressStart()
    {
        if (isConnected) levelMan.LoadLevel1();
        else
        {
            YokePopup.gameObject.SetActive(true);
        }
    }

    public void onClosePopup()
    {
        YokePopup.gameObject.SetActive(false);
    }
}
