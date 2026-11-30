using UnityEngine;
using UnityEngine.InputSystem;

public class Block : MonoBehaviour
{
    /*public Vector2 positonFT;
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
    }*/
    private Vector3 offset;
    private Rigidbody2D rb;
    private Collider2D col2D;
    private bool isDragging = false;
    private Vector3 ultimaPosicaoValida;

    [Header("Configuração de Encaixe por Overlap")]
    [SerializeField] private string destinationTag = "FT";
    [SerializeField] private LayerMask mascaraAlvo; // Arraste a Layer dos slots FT aqui

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) Debug.LogError("Falta o Rigidbody2D neste bloco!", this);

        col2D = GetComponent<Collider2D>();
        if (col2D == null) Debug.LogError("Falta o Collider2D neste bloco!", this);
    }

    private void Update()
    {
        if (Pointer.current == null) return;

        // 1. Clicou para pegar
        if (Pointer.current.press.wasPressedThisFrame)
        {
            if (col2D != null)
            {
                Vector3 mousePos = MouseWorldPosition();
                if (col2D.OverlapPoint(mousePos))
                {
                    StartDrag(mousePos);
                }
            }
        }

        // 2. Arrastando o bloco
        if (isDragging && Pointer.current.press.isPressed)
        {
            transform.position = MouseWorldPosition() + offset;
            ultimaPosicaoValida = transform.position; // Salva continuamente a posição
        }

        // 3. Soltou para fixar
        if (isDragging && Pointer.current.press.wasReleasedThisFrame)
        {
            EndDrag();
        }
    }

    private void StartDrag(Vector3 mousePos)
    {
        isDragging = true;
        ultimaPosicaoValida = transform.position;

        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0;
        }

        offset = transform.position - mousePos;
    }

    private void EndDrag()
    {
        isDragging = false;

        if (rb != null)
        {
            rb.gravityScale = 1;
        }

        // Opcional: desativa temporariamente o colisor do bloco para o Overlap não pegar nele mesmo
        if (col2D != null)
        {
            col2D.enabled = false;
        }

        Vector2 dropPosition = transform.position;

        // Usa o OverlapPoint filtrando pela LayerMask dos alvos
        Collider2D hitCollider = Physics2D.OverlapPoint(dropPosition, mascaraAlvo);

        bool encaixou = false;

        if (hitCollider != null)
        {
            Debug.Log($"Acertou em: {hitCollider.gameObject.name}");

            if (hitCollider.CompareTag(destinationTag))
            {
                // Encaixa na posição exata do slot FT
                transform.position = hitCollider.transform.position + new Vector3(0, 0, -0.01f);
                encaixou = true;
            }
        }

        // Se não encaixou em nenhum FT válido, volta para a última posição onde passou
        if (!encaixou)
        {
            transform.position = ultimaPosicaoValida;
        }

        if (col2D != null)
        {
            col2D.enabled = true;
        }

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private Vector3 MouseWorldPosition()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector3 mouseScreenPos = new Vector3(
            screenPos.x,
            screenPos.y,
            -Camera.main.transform.position.z + transform.position.z
        );

        return Camera.main.ScreenToWorldPoint(mouseScreenPos);
    }
}
