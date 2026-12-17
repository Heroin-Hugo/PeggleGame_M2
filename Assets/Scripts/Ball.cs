using System;
using UnityEngine;

public class Ball : MonoBehaviour
{
    #region variables
    public static event Action onBallBreak;

    [Header("Has Stopped")]
    [SerializeField] private float minVelocity;
    [SerializeField] private float velocityCheckTime;
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [Space]
    [SerializeField] private GameObject bounceLight;
    [SerializeField] private AudioSource hitStuffSound;

    private bool shotFromPlayer1;
    private bool hasInvokedStop;
    [HideInInspector] public bool canBreak; //required in BallBreakBarrier.cs
    private const float breakDelay = 0.1f;
    #endregion

    private void OnEnable()
    {
        hasInvokedStop = false;
        canBreak = false;

        var shootScript = References.instance.shootScript;

        transform.SetPositionAndRotation(shootScript.firePoint.position, shootScript.firePoint.rotation);
        rb.AddForce(transform.up * shootScript.shootForce, ForceMode2D.Impulse);

        Invoke(nameof(EnableBreak), breakDelay); //to prevent the ball from instantly breaking when shot in one of the holes    
    }


    private void CheckVelocity()
    {
        //Debug.Log($"Ball Velocity: {rb.linearVelocity.magnitude}");

        if(!hasInvokedStop && rb.linearVelocity.magnitude < minVelocity)
        {
            Invoke(nameof(CheckStopped), velocityCheckTime);
            hasInvokedStop = true;
        }
    }

    private void CheckStopped()
    {
        if (rb.linearVelocity.magnitude < minVelocity) DisableBall();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        var peg = collision.gameObject.GetComponent<Peg>();
        if (peg != null)
        {
            peg.MarkPeg(TurnManager.instance.player1Turn);
            hitStuffSound.Play();
        }
    }

    public void DisableBall()
    {
        CancelInvoke();
        onBallBreak?.Invoke(); 
        gameObject.SetActive(false);
    }

    public void ResetStopBool() => hasInvokedStop = true;
    private void EnableBreak() => canBreak = true;
    private void Update() => CheckVelocity();
    public void AddBallForce(float amount) => rb.AddForce(transform.up * amount, ForceMode2D.Impulse);

}
