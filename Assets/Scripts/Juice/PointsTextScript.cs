using UnityEngine;
using TMPro;

public class PointsTextScript : MonoBehaviour
{
    [SerializeField] private TextMeshPro textObj;

    public void AddPoints(float _points)
    {
        if (TurnManager.instance.player1Turn) textObj.color = Color.orange;
        else textObj.color = Color.purple;

        textObj.text = _points.ToString();
    }
}
