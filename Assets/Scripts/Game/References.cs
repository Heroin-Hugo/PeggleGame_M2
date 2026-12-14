using UnityEngine;

public class References : MonoBehaviour
{
    public ShootBall shootScript;

    #region singleton
    public static References instance;

    private void Start()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;
    }
    #endregion
}
