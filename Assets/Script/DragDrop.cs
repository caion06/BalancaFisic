using UnityEngine;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public GameObject pesoPrefab; // O prefab correspondente a este peso (ex: peso 1, peso 2, etc.)
    private GameObject pesoInstanciado;
    private Canvas mainCanvas;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        mainCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("OnBeginDrag");
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        if (pesoPrefab != null && mainCanvas != null)
        {
            pesoInstanciado = Instantiate(pesoPrefab, mainCanvas.transform);
            pesoInstanciado.transform.position = transform.position;

            // 2. IMPORTANTE: Desliga o bloqueio de raycast do clone para o rato "atravessá-lo"
            CanvasGroup cgClone = pesoInstanciado.GetComponent<CanvasGroup>();
            if (cgClone != null)
            {
                cgClone.blocksRaycasts = false;
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("OnDrag");
        // Move o clone junto com o mouse
        if (pesoInstanciado != null && mainCanvas != null)
        {
            RectTransform rtInstanciado = pesoInstanciado.GetComponent<RectTransform>();
            if (rtInstanciado != null)
            {
                rtInstanciado.anchoredPosition += eventData.delta / mainCanvas.scaleFactor;
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("OnEndDrag");
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Se soltou e NÃO caiu em cima da balança (ou seja, o OnDrop da balança não destruiu/absorveu o clone), destruímos o clone arrastado
        if (pesoInstanciado != null)
        {
            Destroy(pesoInstanciado);
        }
    }

    public void OnPointerDown(PointerEventData eventData) { Debug.Log("OnPointerDown");  }
}