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
    [SerializeField] private GameObject levelSelectPopup;
    [SerializeField] private UnityEngine.UI.Toggle EasyModeToggle;

    private bool isConnected = false;


    void Start()
    {
        receiver = YokeReceiver.Instance;
        popup.SetActive(false);
        YokePopup.SetActive(false);
        levelSelectPopup.SetActive(false);
        EasyModeToggle.isOn = GameManager.easyMode;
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
        isConnected = true;
    }

    public void SetDisconnected()
    {
        ConnectionText.text = "Yoke Status: Disconnected";
        isConnected = false;
    }


    public void showYokeValues()
    {
        if (isConnected)
        {
            popup.SetActive(true);
        }else YokePopup.SetActive(true);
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

    public void onSelectLevel()
    {
        if (isConnected) levelSelectPopup.SetActive(true);
        else
        {
            YokePopup.gameObject.SetActive(true);
        }
    }

    public void onCloseWarningPopup()
    {
        YokePopup.gameObject.SetActive(false);
    }

    public void onCloseLevelPopup()
    {
        levelSelectPopup.gameObject.SetActive(false);
    }

    public void onSelectLevel(int index)
    {
        levelMan.LoadLevel("Level " + index);
    }

    public void toggleEasyMode()
    {
        if (EasyModeToggle.isOn)
        {
            GameManager.easyMode = true;
        } else GameManager.easyMode = false;
    }
}
