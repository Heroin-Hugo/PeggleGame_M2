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

    private void Start() => GameHandler.instance.pegRbs.Add(rb);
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
        if (rb.linearVelocityX < minVelocity && rb.linearVelocityY < minVelocity) DestroyBall();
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

    public void DestroyBall()
    {
        GameHandler.instance.SwitchGameState(2);
        Destroy(gameObject);
    }

    public void ResetStopBool() => hasInvokedStop = true;
}
