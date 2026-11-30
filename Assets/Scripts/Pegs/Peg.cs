using UnityEngine;

public class Peg : MonoBehaviour
{
    [SerializeField] private bool markedForDestruction = false;

    [Header("Juice")]
    [SerializeField] private GameObject destroyParticle;
    [SerializeField] private GameObject addPointsTextObj;
    [SerializeField] private GameObject markedForDestructionIndicator;

    public void MarkPeg()
    {
        markedForDestructionIndicator.SetActive(true);
        markedForDestruction = true;
        GameHandler.instance.AddPegToList(this);
    }

    public void BreakPeg(int _points)
    {
        TurnManager.instance.AddPoints(_points);

        GameObject obj = Instantiate(addPointsTextObj, transform.position, Quaternion.identity);
        obj.GetComponent<PointsTextScript>().AddPoints(_points);
        Destroy(obj, 1.5f);

        Instantiate(destroyParticle, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
