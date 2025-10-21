using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RelativeMovement : MonoBehaviour
{
    [SerializeField] Transform target;  // camera
    public GameObject Controller;       // ⬅ assign this in Inspector

    public float moveSpeed = 6.0f;
    public float jumpSpeed = 8.0f;
    public float gravity = -4f;
    public float terminalVelocity = -16.0f;

    private bool doubleJump = false;
    private float vertSpeed;
    private CharacterController charController;

    void Start()
    {
        charController = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 movement = Vector3.zero;

        float horInput = Input.GetAxis("Horizontal");
        float vertInput = Input.GetAxis("Vertical");

        if (Input.GetButtonDown("Jump") && charController.isGrounded)
        {
            doubleJump = false;
            vertSpeed = jumpSpeed;
        }
        else if (Input.GetButtonDown("Jump") && !charController.isGrounded && doubleJump == false)
        {
            vertSpeed = jumpSpeed;
            doubleJump = true;
        }
        else if (!charController.isGrounded)
        {
            vertSpeed += gravity * 5 * Time.deltaTime;
            if (vertSpeed < terminalVelocity)
            {
                vertSpeed = terminalVelocity;
            }
        }

        if (horInput != 0 || vertInput != 0)
        {
            Vector3 right = target.right;
            Vector3 forward = Vector3.Cross(right, Vector3.up);

            movement = (right * horInput) + (forward * vertInput);
            movement *= moveSpeed;
            movement = Vector3.ClampMagnitude(movement, moveSpeed);
        }

        movement.y = vertSpeed;
        movement *= Time.deltaTime;
        charController.Move(movement);
    }
}
