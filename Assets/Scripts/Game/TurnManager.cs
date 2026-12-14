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
    [SerializeField] private TextMeshProUGUI currentTurnText;

    #region singleton
    public static TurnManager instance;
    private void Awake()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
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
                currentTurnText.text = "Player 1's Turn";
            }
            else
            {
                currentTurnText.text = "Player 2's Turn";
            }

            hasSwitched = true;
        }
    }

    public void AddPoints(float _points, bool _addToPlayer1)
    {
        if (_addToPlayer1)
        {
            player1Points += _points * ComboManager.instance.comboAmount;
            player1PointText.text = $"P1: {player1Points}P";
        }
        else
        {
            player2Points += _points;
            player2PointText.text = $"P2: {player2Points}P";
        }
    }
}
