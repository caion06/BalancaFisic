using UnityEngine;
using UnityEngine.InputSystem;

public class Block : MonoBehaviour
{
    public Vector2 positonFT;
    bool n = true;
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private InputActionReference pointerPositionAction;

    private bool isDragging;

    private void Update()
    {
        if (!isDragging) return;

        Vector2 screenPos = pointerPositionAction.action.ReadValue<Vector2>();
        Vector3 screenPoint = new Vector3(screenPos.x, screenPos.y, -Camera.main.transform.position.z);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPoint);
        worldPos.z = 0f;
        
        transform.position = worldPos;
    
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 5f);
        Debug.DrawRay(transform.position, Vector2.down,Color.green, 5f);

        if(hit.collider != null)
        {
            if (hit.collider.CompareTag("FT"))
            {
                n = false;
                positonFT = hit.collider.transform.position;
            }
        }
    }

    private void OnEnable()
    {
        clickAction.action.Enable();
        pointerPositionAction.action.Enable();

        clickAction.action.started += OnClickStarted;
        clickAction.action.canceled += OnClickCanceled;
    }

    private void OnDisable()
    {
        clickAction.action.started -= OnClickStarted;
        clickAction.action.canceled -= OnClickCanceled;

        clickAction.action.Disable();
        pointerPositionAction.action.Disable();
    }

    private void OnClickStarted(InputAction.CallbackContext context)
    {
        isDragging = true;
    }

    private void OnClickCanceled(InputAction.CallbackContext context)
    {
        isDragging = false;
    }
}
