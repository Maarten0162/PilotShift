using TMPro;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    private YokeReceiver receiver;
    [SerializeField] private TMP_Text ConnectionText;

    void Awake()
    {
        receiver = YokeReceiver.Instance;
    }
    
    void SetConnected()
    {
        ConnectionText.text = "Yoke Status: Connected";
    }

    void SetDisconnected()
    {
        ConnectionText.text = "Yoke Status: No Connection";
    }

}
