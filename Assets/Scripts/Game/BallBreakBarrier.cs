using UnityEngine;

public class BallBreakBarrier : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.GetComponent<Ball>();
        if (ball != null && ball.canBreak)
        {
            ball.DisableBall();
        }

        Peg peg = other.GetComponent<Peg>();
        if(peg != null)
        {
            ComboManager.instance.AddComboValue(0.5f);
            peg.BreakPeg(25);
        }
    }
}
