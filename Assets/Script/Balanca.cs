using UnityEngine;
using UnityEngine.EventSystems;

public class Balanca : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("Drop entrou com sucesso na balança!");

        if (eventData.pointerDrag != null)
        {
            GameObject pesoSolto = eventData.pointerDrag;

            // 1. Torna o peso filho da balança
            pesoSolto.transform.SetParent(transform);

            // 2. Reseta a opacidade do UI
            CanvasGroup cg = pesoSolto.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.blocksRaycasts = true;
            }

            // 3. Posiciona perfeitamente na barra da balança
            RectTransform rectPeso = pesoSolto.GetComponent<RectTransform>();
            if (rectPeso != null)
            {
                rectPeso.anchoredPosition = new Vector2(rectPeso.anchoredPosition.x, 20f);
            }

            // 4. Consome o evento para evitar destruição indesejada
            eventData.pointerDrag = null;
        }
    }
}