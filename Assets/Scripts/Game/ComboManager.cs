using UnityEngine;

public class ComboManager : MonoBehaviour
{
    public float comboAmount = 1;

    public static ComboManager instance;
    private void Start()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
    }

    public void AddComboValue(float amountToAdd) => comboAmount += amountToAdd;

    public void ResetComboValue() => comboAmount = 1;

}
