using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameManager gm;

    [SerializeField] private Button ContinueButton;
    void Awake()
    {
        this.enabled = false;
        
    }

    void Update()
    {
        
    }

    
}
