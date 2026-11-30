using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public enum GameState
    {
        AIMING, SHOOTING, BREAKING
    }
    public GameState currentGameState;

    public List<Rigidbody2D> pegRbs;

    [Header("Destroy Balls")]
    [SerializeField] private List<Peg> pegsToBreak;
    [SerializeField] private float timeBetweenPegBreaks;

    [Space]
    [SerializeField] private AudioSource pegBreakSound;

    [Header("References")]
    [SerializeField] private ShootBall shootScript;
    public static GameHandler instance;

    private void Start()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
    }
    
    public void AddPegToList(Peg _pegToAdd)
    {
        if(!pegsToBreak.Contains(_pegToAdd)) pegsToBreak.Add(_pegToAdd);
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
                TurnManager.instance.SwitchTurns(!TurnManager.instance.player1Turn);
                pegsToBreak.Clear();
                currentGameState = GameState.AIMING;
                shootScript.canShoot = true;
            break;

                //shooting
            case 1:
                currentGameState = GameState.SHOOTING;
                shootScript.canShoot = false;
            break;

                //breaking
            case 2:
                currentGameState = GameState.BREAKING;
                StartCoroutine(BreakMarkedPegs());
            break;

            default:
                currentGameState = GameState.SHOOTING;
                shootScript.canShoot = true;
            break;
        }
    }
}
