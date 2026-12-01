using System;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Waiting,
        Active,
        Paused,
        Finished,
        Countingdown
    }
    public double raceStartTime {get; private set;}
    private double raceFinishTime;
    private double raceTime;
    private TimeSpan TotalTime;
    public CheckpointGenerator checkpointGenerator;
    public GameState CurrentState {get; private set;} = GameState.Waiting;
    [SerializeField] private RaceUI RaceUI;
    [SerializeField] private PauseUI PauseUI;
    [SerializeField] private int LevelIndex = -1;
    [SerializeField] private LevelManager levelMan;

    public static bool easyMode = false;


    void Awake()
    {
        PauseUI.gameObject.SetActive(false);
    }

    void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(StartRace());
    }

    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            switch (CurrentState)
            {
                case GameState.Active:
                    PauseRace();
                    break;
                
                case GameState.Paused:
                    ResumeRace();
                    break;
                
                case GameState.Waiting:
                    StartCoroutine(StartRace());
                    break;
            }
        }

        if(CurrentState == GameState.Active) raceTime = Time.timeAsDouble - raceStartTime;
    }
    
    private IEnumerator StartRace()
    {
        CurrentState = GameState.Countingdown;
        yield return StartCoroutine(RaceUI.StartCountdown());
        CurrentState = GameState.Active;
        raceStartTime = Time.timeAsDouble;
        yield return new WaitForSeconds(1f);
        RaceUI.CountdownHud.enabled = false;
    }

    

    public void restartRace()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseRace()
    {
        if (CurrentState == GameState.Active)
        { 
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
            PauseUI.gameObject.SetActive(true);
        }
    }
    public void ExitRace()
    {
        levelMan.LoadMainMenu();
    }

    public void ResumeRace()
    {
        if (CurrentState == GameState.Paused)
        {
            CurrentState = GameState.Active;
            Time.timeScale = 1f;
            PauseUI.gameObject.SetActive(false);
        }
    }

    public void FinishRace()
    {
        if (CurrentState == GameState.Active)
        {
            raceFinishTime = Time.timeAsDouble;
            CurrentState = GameState.Finished;
            StartCoroutine(RaceUI.FinishHUDTrigger());
        
            TotalTime = TimeSpan.FromSeconds(raceFinishTime - raceStartTime);
            Debug.Log("Finished race in: " + TotalTime);
            levelMan.LoadLevel("Level " + (LevelIndex+1));
        } else Debug.LogError("Cannot finish while no race is started");


    }

    public void StartNextRace()
    {
        if(LevelIndex > -1)
        {
            if(LevelIndex == 4) levelMan.LoadFinishScreen();
            else
            {
                levelMan.LoadLevel("Level " + LevelIndex+1);
            }
        }

        
    }
}
