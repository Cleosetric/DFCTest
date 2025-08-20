using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilman
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;

        private PlayerInput playerInput;
        private InputAction moveAction;
        private Animator anim;
        private Rigidbody rb;

        void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            InputActionMap map = playerInput.actions.FindActionMap("Player");
            moveAction = map.FindAction("Move");
            anim = GetComponent<Animator>();
            rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            moveAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
        }

        // void Update()
        // {
        //     // Read input
        //     Vector2 moveInput = moveAction.ReadValue<Vector2>();

        //     //Set Animator
        //     Vector2 moveNormalized = moveInput.normalized;
        //     anim.SetFloat("MoveX", moveNormalized.x);

        //     // Current position
        //     Vector3 pos = transform.position;

        //     // Update only X based on input
        //     pos.x += moveInput.x * moveSpeed * Time.deltaTime;

        //     // Clamp X
        //     pos.x = Mathf.Clamp(
        //         pos.x,
        //         GameManager.Instance.minBoundX,
        //         GameManager.Instance.maxBoundX
        //     );

        //     // Apply position
        //     transform.position = pos;
        // }

        private void FixedUpdate()
        {
            if (GameManager.Instance.isGameOver)
                return;

            // Get horizontal input (Vector2)
            Vector2 input = moveAction.ReadValue<Vector2>();

            //Set Animator
            anim.SetFloat("MoveX", input.x);

            // Move only on X (ignore Z)
            rb.velocity = new Vector3(input.x * moveSpeed, rb.velocity.y, 0f);

            // Clamp X position
            float clampedX = Mathf.Clamp(
                rb.position.x,
                GameManager.Instance.minBoundX,
                GameManager.Instance.maxBoundX
            );
            rb.position = new Vector3(clampedX, rb.position.y, rb.position.z);
        }
    }
}
