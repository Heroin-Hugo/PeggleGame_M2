using System;
using UnityEngine;

public class MoveStick : MonoBehaviour
{
    [SerializeField] private float movementSpeed;

    [SerializeField] private float range;

    private InputScript input;

    private void Start() => input = InputScript.instance;
    private void Update()
    {
        Movement();
    }

    private void Movement()
    {
        if (input.left.WasPressedThisFrame() && transform.position.x > -range + movementSpeed)
        {
            transform.position += new Vector3(-movementSpeed, 0, 0);
        }
        if (input.right.WasPressedThisFrame() && transform.position.x < range - movementSpeed)
        {
            transform.position += new Vector3(movementSpeed, 0, 0);
        }
    }
}
