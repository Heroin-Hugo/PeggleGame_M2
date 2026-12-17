using System;
using UnityEngine;

public class Peg : MonoBehaviour
{
    public static event Action<Peg> onPegMark;
    public static event Action onPegBreak;

    [Header("Juice")]
    [SerializeField] private GameObject destroyParticle;
    [SerializeField] private GameObject addPointsTextObj;
    [SerializeField] private GameObject markedForDestructionIndicator;

    private bool shotFromPlayer1;
    private bool hasAlreadyInvoked;

    public void MarkPeg(bool _shotFromPlayer1)
    {
        shotFromPlayer1 = _shotFromPlayer1;
        markedForDestructionIndicator.SetActive(true);
        onPegMark?.Invoke(this);
    }

    public void BreakPeg(float _points)
    {
        if (!hasAlreadyInvoked)
        {
            //Debug.Log("Called Peg Break Function in oeg.cs");
            onPegBreak?.Invoke();
            hasAlreadyInvoked = true;
        }

        ComboManager.instance.AddComboValue(0.1f);
        TurnManager.instance.AddPoints(_points * ComboManager.instance.comboAmount, shotFromPlayer1);

        GameObject obj = Instantiate(addPointsTextObj, transform.position, Quaternion.identity);
        obj.GetComponent<PointsTextScript>().AddPoints(_points * ComboManager.instance.comboAmount);
        Destroy(obj, 1.5f);

        Instantiate(destroyParticle, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
