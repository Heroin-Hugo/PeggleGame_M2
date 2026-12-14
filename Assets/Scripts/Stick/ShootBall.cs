using UnityEngine;
using System;

public class ShootBall : MonoBehaviour
{
    public static event Action onBallShoot;
    [SerializeField] private GameObject bullet;
    private GameObject bulletObj;
    [Space]
    public float shootForce; //this and firePoint gets read by Ball.cs
    public Transform firePoint;
    [Space]
    public bool canShoot = true;

    [Header("Juice")]
    [SerializeField] private AudioSource shootSound;

    private void Update()
    {
        if (canShoot && Input.GetKeyDown(KeyCode.Mouse0)) Shoot();
    }

    private void Shoot()
    {
        if (bulletObj == null)
        {
            bulletObj = Instantiate(bullet, firePoint.position, Quaternion.identity);
            bulletObj.SetActive(true);
        }
        else
        {
            bulletObj.SetActive(true);
        }

         onBallShoot?.Invoke();

        shootSound.Play();
    }
}
