using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public enum GameState
    {
        AIMING, SHOOTING, BREAKING
    }
    public GameState currentGameState = GameState.AIMING;

    public List<Rigidbody2D> pegRbs;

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
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
            
    }
    
    public void AddPegToList(Peg _pegToAdd)
    {
        if (currentGameState != GameState.SHOOTING)
            return;

        if (!pegsToBreak.Contains(_pegToAdd)) pegsToBreak.Add(_pegToAdd);
    }

    private IEnumerator BreakMarkedPegs()
    {
        foreach(Peg peg in pegsToBreak)
        {
            if(peg != null)
            {
                pegBreakSound.Play();
                peg.BreakPeg(10);
                yield return new WaitForSeconds(timeBetweenPegBreaks);
            }
        }

        SwitchGameState(0);
    }

    public void SwitchGameState(int _state)
    {
        switch (_state)
        {
                //aiming
            case 0:
                StartAiming();
            break;

                //shooting
            case 1:
                StartShooting();
            break;

            //breaking
            case 2:
                StartBreaking();
                break;

            default:
                StartShooting();
            break;
        }

    }

    private void StartBreaking()
    {
        currentGameState = GameState.BREAKING;
        breakRoutine = StartCoroutine(BreakMarkedPegs());

    }

    private void StartAiming()
    {
        currentGameState = GameState.AIMING;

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
