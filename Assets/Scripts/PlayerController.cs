using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class PlayerController : MonoBehaviour
{
   private ActionMap actionMap;
   
   [Header("components")]
   [SerializeField] private Rigidbody rb;
   [SerializeField] private PauseUI pauseUI;
   
   [Header("camera variables")]
   [SerializeField] private Transform cameraTransform;
   [SerializeField] private CinemachineOrbitalFollow orbital;
   [SerializeField] private float cameraAngle;
   
   [Header("movement variables")]
   [SerializeField] private float moveSpeed;
   [SerializeField] private bool shouldFaceDirection;
   [SerializeField] private bool movingUp;
   [SerializeField] private bool movingDown;
   [SerializeField] private float sprintSpeed;
   [SerializeField] private float rotateSpeed;
   [SerializeField] private float originalSpeed;
   private Vector3 inputMove;
   private float ogMoveSpeed;

   private void Awake()
   {
      actionMap = new ActionMap();
      rb = GetComponent<Rigidbody>();
      orbital = GameObject.Find("ThirdPersonCamera").GetComponent<CinemachineOrbitalFollow>();
   }

   private void OnEnable()
   {
      actionMap.Enable();

      actionMap.PlayerController.Move.performed += Handle_MovePerformed;
      actionMap.PlayerController.Move.canceled += Handle_MoveCanceled;
      actionMap.PlayerController.MoveUp.performed += Handle_MoveUpPerformed;
      actionMap.PlayerController.MoveUp.canceled += Handle_MoveUpCanceled;
      actionMap.PlayerController.MoveDown.performed += Handle_MoveDownPerformed;
      actionMap.PlayerController.MoveDown.canceled += Handle_MoveDownCanceled;
      actionMap.PlayerController.Sprint.performed += Handle_SprintPerformed;
      actionMap.PlayerController.Sprint.canceled += Handle_SprintCanceled;

      actionMap.PlayerController.Pause.performed += Handle_PausePerformed;
      actionMap.PlayerController.Pause.canceled += Handle_PauseCanceled;
   }


   private void OnDisable()
   {
      actionMap.Disable();

      actionMap.PlayerController.Move.performed -= Handle_MovePerformed;
      actionMap.PlayerController.Move.canceled -= Handle_MoveCanceled; 
      actionMap.PlayerController.MoveUp.performed -= Handle_MoveUpPerformed;
      actionMap.PlayerController.MoveUp.canceled -= Handle_MoveUpCanceled;
      actionMap.PlayerController.MoveDown.performed -= Handle_MoveDownPerformed;
      actionMap.PlayerController.MoveDown.canceled -= Handle_MoveDownCanceled;
      actionMap.PlayerController.Sprint.performed -= Handle_SprintPerformed;
      actionMap.PlayerController.Sprint.canceled -= Handle_SprintCanceled;
   }

   private void Handle_SprintPerformed(InputAction.CallbackContext obj)
   {
      ogMoveSpeed = moveSpeed;
      moveSpeed = sprintSpeed;
      
   }

   private void Handle_SprintCanceled(InputAction.CallbackContext obj)
   {
      moveSpeed =  ogMoveSpeed;
   }

   private void Handle_MovePerformed(InputAction.CallbackContext obj)
   {
      inputMove = obj.ReadValue<Vector2>();
   }

   private void Handle_MoveCanceled(InputAction.CallbackContext obj)
   {
      inputMove = Vector2.zero;
   }
   
   private void Handle_MoveUpPerformed(InputAction.CallbackContext obj)
   {
      movingUp = true;
   }

   private void Handle_MoveUpCanceled(InputAction.CallbackContext obj)
   {
      movingUp = false;
   }

   private void Handle_MoveDownPerformed(InputAction.CallbackContext obj)
   {
      movingDown = true;
      
   }

   private void Handle_MoveDownCanceled(InputAction.CallbackContext obj)
   {
      movingDown = false;
   } 

   private void Handle_PausePerformed(InputAction.CallbackContext obj)
   {
      pauseUI.setPaused();
   }

   private void Handle_PauseCanceled(InputAction.CallbackContext obj) {}
   
   private void Start()
   {
      Cursor.lockState = CursorLockMode.Locked;
   }
   
   private void Update()
   {
      //getting where camera is facing
      Vector3 forward = cameraTransform.forward;
      Vector3 right = cameraTransform.right;
      forward.y = 0;
      right.y = 0;
		
      //normalize camera variables
      forward.Normalize();
      right.Normalize();
		
      //move player where camera is facing
      Vector3 moveDirection = forward * inputMove.y + right * inputMove.x;
      moveDirection = transform.TransformDirection(moveDirection);
	
		
      //facing vectors
      Vector3 forwardFace = new Vector3(0, 1, 0);
      Vector3 backFace = new Vector3(0, -1, 0);
      Vector3 rightFace = new Vector3(1, 0, 0);
      Vector3 leftFace = new Vector3(-1, 0, 0);
		
      //move player based on input direction
      if (inputMove == forwardFace) //if moving forward rotate with camera
      {
         rb.rotation = Quaternion.Euler(0, cameraTransform.rotation.eulerAngles.y, 0); //rotate player to where camera is facing
         rb.MovePosition(rb.position += transform.forward * (moveDirection.magnitude * moveSpeed * Time.deltaTime));
      }
      else if (inputMove == backFace)
      {
         rb.MovePosition(rb.position += -transform.forward * (moveDirection.magnitude * moveSpeed * Time.deltaTime));
      }
      else if (inputMove == rightFace)
      {
         rb.MovePosition(rb.position += transform.right * (moveDirection.magnitude * moveSpeed * Time.deltaTime));
      }
      else if (inputMove == leftFace)
      {
         rb.MovePosition(rb.position += -transform.right * (moveDirection.magnitude * moveSpeed * Time.deltaTime));
      }
      else
      {
         rb.MovePosition(rb.position += transform.forward * (moveDirection.magnitude * moveSpeed * Time.deltaTime));
      }

      if (movingUp)
      {
         rb.MovePosition(rb.position + Vector3.up * (moveSpeed * Time.deltaTime));
      }
      else if (movingDown)
      {
         rb.MovePosition(rb.position + Vector3.down * (moveSpeed * Time.deltaTime));
      }
      
   }
}
