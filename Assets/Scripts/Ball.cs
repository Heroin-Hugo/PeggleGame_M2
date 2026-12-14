using System;
using UnityEngine;

public class Ball : MonoBehaviour
{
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

    private void Start()
    {
      
        ShootBall.onBallShoot += BallAwake;
        GameHandler.instance.pegRbs.Add(rb);
        BallAwake();
    }

    private void BallAwake()
    {
        //Debug.Log("Calling BallAwake");
        var shootScript = References.instance.shootScript;

        transform.SetPositionAndRotation(shootScript.firePoint.position, shootScript.firePoint.rotation);
        rb.AddForce(transform.up * shootScript.shootForce, ForceMode2D.Impulse);
    }

    public void AddBallForce(float amount)
    {
        rb.AddForce(transform.up * amount, ForceMode2D.Impulse);
    }

    private void Update()
    {
        CheckVelocity();
    }

    private void CheckVelocity()
    {
        if(!hasInvokedStop && rb.linearVelocityX < minVelocity || rb.linearVelocityY < minVelocity)
        {
            Invoke(nameof(CheckStopped), velocityCheckTime);
            hasInvokedStop = true;
        }
    }

    private void CheckStopped()
    {
        if (rb.linearVelocityX < minVelocity && rb.linearVelocityY < minVelocity) DisableBall();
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
        onBallBreak?.Invoke(); 
        gameObject.SetActive(false);
    }

    public void ResetStopBool() => hasInvokedStop = true;
}
