using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;

public class GameHandler : MonoBehaviour
{
    public static event Action onGameWin;
    public enum GameState
    {
        AIMING, SHOOTING, BREAKING, WINSCREEN
    }
    public GameState currentGameState = GameState.AIMING;

    [Header("Winning")]
    [SerializeField] private int pegAmount;

    [Header("Destroy Balls")]
    [SerializeField] private List<Peg> pegsToBreak;
    [SerializeField] private float timeBetweenPegBreaks;

    [Space]
    [SerializeField] private AudioSource pegBreakSound;

    [Header("References")]
    [SerializeField] private ShootBall shootScript;
    public static GameHandler instance;

    private Coroutine breakRoutine;

    private void Start()
    {
        if (instance != null && instance != this)
        {
            instance = null; instance = this; //genuinely no clue what the fuck happened but i got a billion errors if i didn't do this
        }
        else instance = this;

    }
    private void OnEnable()
    {
        ShootBall.onBallShoot += StartShooting;
        Peg.onPegMark += AddPegToList;
        Peg.onPegBreak +=OnPegBreak ;
        Ball.onBallBreak += StartBreaking;
    }
    private void OnDisable()
    {
        ShootBall.onBallShoot -= StartShooting;
        Peg.onPegMark -= AddPegToList;
        Peg.onPegBreak -= OnPegBreak;
        Ball.onBallBreak -= StartBreaking;
    }

    public void AddPegToList(Peg _pegToAdd)
    {
        if (currentGameState != GameState.SHOOTING)
            return;

        if (!pegsToBreak.Contains(_pegToAdd)) pegsToBreak.Add(_pegToAdd);
    }

    private IEnumerator BreakMarkedPegs()
    {
        bool hasStartedAiming = false;

        foreach(Peg peg in pegsToBreak)
        {
            if(peg != null)
            {
                pegBreakSound.Play();
                peg.BreakPeg(10);
                yield return new WaitForSeconds(timeBetweenPegBreaks);
            }
        }

        if (!hasStartedAiming)
        {
            Invoke(nameof(StartAiming), 1f);
            hasStartedAiming =  true;
        }
        else Debug.Log("Already Started Aiming");

    }

    private void OnPegBreak()
    {
        pegAmount--;
        if (pegAmount <= 0) WinGame();
    }

    private void WinGame()
    {
        currentGameState = GameState.WINSCREEN;
        onGameWin?.Invoke();
    }

    private void StartBreaking()
    {
        currentGameState = GameState.BREAKING;

        breakRoutine = StartCoroutine(BreakMarkedPegs());

    }

    private void StartAiming()
    {
        if (currentGameState == GameState.WINSCREEN) return;

        currentGameState = GameState.AIMING;

        Debug.Log("Started Aiming");
        TurnManager.instance.SwitchTurns(!TurnManager.instance.player1Turn);


        ComboManager.instance.ResetComboValue();
        shootScript.canShoot = true;

        if(pegsToBreak.Count > 0) pegsToBreak.Clear();
    }

    private void StartShooting()
    {
        currentGameState = GameState.SHOOTING;
        shootScript.canShoot = false;
    }
}
