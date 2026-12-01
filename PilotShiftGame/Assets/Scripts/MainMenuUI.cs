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

    void Start()
    {
        receiver = YokeReceiver.Instance;
        popup.SetActive(false);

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
    }

    public void SetDisconnected()
    {
        ConnectionText.text = "Yoke Status: No Connection";
        TestYokeButton.enabled = false;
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
}
