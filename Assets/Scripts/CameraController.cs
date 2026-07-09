using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("camera variables")] 
    [SerializeField] private float zoomSpeed;
    [SerializeField] private float zoomLerpSpeed;
    [SerializeField] private float minDistance;
    [SerializeField] private float maxDistance;
    
    private ActionMap actionMap;
    
    [Header("cam components")]
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private CinemachineOrbitalFollow orbital;
    private Vector2 scrollDelta;
    
    private float currentZoom;
    private float targetZoom;
  
    void Start()
    {
        //get inputs
        actionMap = new ActionMap();
        
        //lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        
        //enable inputs
        actionMap.Enable();
        actionMap.CameraControls.Zoom.performed += Handle_ZoomPerformed;
        actionMap.CameraControls.Zoom.canceled += Handle_ZoomCancelled;
        
        //get cam components
        cam = GetComponent<CinemachineCamera>();
        orbital = cam.GetComponent<CinemachineOrbitalFollow>();

        //set zoom
        targetZoom = currentZoom = orbital.Radius;
    }

    private void Handle_ZoomPerformed(InputAction.CallbackContext obj)
    {
        scrollDelta = obj.ReadValue<Vector2>();
    }
    private void Handle_ZoomCancelled(InputAction.CallbackContext obj)
    {
        
    }


    void Update()
    {
        if (scrollDelta.y != 0)
        {
            if (orbital != null)
            {
                //setting zoom
                targetZoom = Mathf.Clamp(orbital.Radius - scrollDelta.y * zoomSpeed, minDistance, maxDistance);
                scrollDelta = Vector2.zero;
            }
        }
        
        //lerp from current zoom to target zoom
        currentZoom = Mathf.Lerp(currentZoom, targetZoom, zoomLerpSpeed * Time.deltaTime);
        if (orbital != null) orbital.Radius = currentZoom;
    }
}
