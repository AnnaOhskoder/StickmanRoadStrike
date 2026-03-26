using UnityEngine;
using UnityEngine.InputSystem;
using VContainer; // Додай цей namespace

public class TurretController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretPivot;

    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 10f;

    private Camera mainCamera;

    private GameManager gameManager;

    [Inject]
    public void Construct(Camera mainCamera, GameManager gameManager)
    {
        this.mainCamera = mainCamera;
        this.gameManager = gameManager; 
    }

    private void Update()
    {
        if (this.gameManager.CurrentState != GameState.Playing) return;

        this.AimAtPointer();
    }

    private void AimAtPointer()
    {
        if (this.mainCamera == null) return;

        Vector2 pointerPosition = Vector2.zero;
        bool isInputActive = false;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            pointerPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            isInputActive = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            pointerPosition = Mouse.current.position.ReadValue();
            isInputActive = true;
        }

        if (!isInputActive) return;

        Ray ray = this.mainCamera.ScreenPointToRay(pointerPosition);
        Plane groundPlane = new Plane(Vector3.up, this.turretPivot.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            RotateTowards(ray.GetPoint(distance));
        }
    }

    private void RotateTowards(Vector3 targetPoint)
    {
        Vector3 direction = targetPoint - turretPivot.position;
        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);

        if (flatDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            this.turretPivot.rotation = Quaternion.Lerp(this.turretPivot.rotation, targetRotation, Time.deltaTime * this.rotationSpeed);
        }
    }
}