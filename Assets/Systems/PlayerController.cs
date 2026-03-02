using System;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector2 moveInput;
    public Vector2 OldInput;

    private Rigidbody2D playerRb;

    [SerializeField] private Animator playerAnimController;

    private int MoveInputXHash = Animator.StringToHash("MoveInputX");
    private int MoveInputYHash = Animator.StringToHash("MoveInputY");
    private int IsMoving = Animator.StringToHash("IsMoving");
    private int OldXHash = Animator.StringToHash("OldX");
    private int OldYHash = Animator.StringToHash("OldY");






    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
        if (playerRb == null) Debug.LogError("Rigidbody2D component not found on the player object.");
        playerAnimController = GetComponentInChildren<Animator>();
    }


    private void Update()
    {
        HandlePlayerAnimatons();

    }

    private void HandlePlayerAnimatons()
    {
        //when the player is moving pass through the inputs.
        if (moveInput != Vector2.zero)
        {
            playerAnimController.SetFloat(MoveInputXHash, moveInput.x);
            playerAnimController.SetFloat(MoveInputYHash, moveInput.y);
            playerAnimController.SetBool(IsMoving, true);
            OldInput = moveInput;

        }
        else if (moveInput == Vector2.zero)
        {
            playerAnimController.SetBool(IsMoving, false);
            playerAnimController.SetFloat(OldXHash, OldInput.x);
            playerAnimController.SetFloat(OldYHash, OldInput.y);
        }
        
        
    }

    private void FixedUpdate()
    {
        HandlePlayerMovement();
    }

    private void LateUpdate()
    {

    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void HandlePlayerMovement()
    {
        playerRb.MovePosition(playerRb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }





}
















