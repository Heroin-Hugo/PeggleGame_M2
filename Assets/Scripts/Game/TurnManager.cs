using TMPro;
using UnityEngine;

public class TurnManager : MonoBehaviour
{

    [Tooltip("true = player 1 turn, false = player 2 turn")]
    public bool player1Turn = false;
    public float player1Points;
    public float player2Points;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI player1PointText;
    [SerializeField] private TextMeshProUGUI player2PointText;
    [SerializeField] private TextMeshProUGUI turnTextSmall;
    [SerializeField] private TextMeshProUGUI turnTextBig;
    [SerializeField] private Animator turnTextAnim;

    [Header("Winning Game")]
    [SerializeField] private GameObject winScreen;

    #region singleton
    public static TurnManager instance;
    private void Awake()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
    }
    #endregion

    #region Action Events
    private void OnEnable()
    {
        GameHandler.onGameWin += CountAndWin;
    }

    private void OnDisable()
    {

        GameHandler.onGameWin -= CountAndWin;
    }
    #endregion

    public void SwitchTurns(bool _player1sTurn)
    {
        bool hasSwitched = false;

        if(!hasSwitched)
        {
            player1Turn = _player1sTurn;

            if(player1Turn)
            {
                turnTextAnim.Play("Player1");
                turnTextSmall.text = "PLAYER 1'S TURN!";
                turnTextBig.text = "PLAYER 1'S TURN!";
            }
            else
            {
                turnTextAnim.Play("Player2");
                turnTextSmall.text = "PLAYER 2'S TURN...";
                turnTextBig.text = "PLAYER 2'S TURN!";
            }

            hasSwitched = true;
        }
    }

    public void AddPoints(float _points, bool _addToPlayer1)
    {
        _points = _points * ComboManager.instance.comboAmount;

        if (_addToPlayer1)
        {
            player1Points += _points;
            player1PointText.text = $"P1: {player1Points}P";
        }
        else
        {
            player2Points += _points;
            player2PointText.text = $"P2: {player2Points}P";
        }
    }

    private void CountAndWin()
    {
        winScreen.SetActive(true);
        if (player1Points > player2Points) Debug.Log("Player 1 has won!");
        else if (player2Points > player1Points) Debug.Log("Player 2 has won!");
        else Debug.Log("A Tie!?!?!?");
    }
}
