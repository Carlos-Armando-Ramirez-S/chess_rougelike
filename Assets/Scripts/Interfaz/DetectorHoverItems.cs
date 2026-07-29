using UnityEngine;

public class DetectorHoverItems : MonoBehaviour
{
    // Esta variable se llenará automáticamente desde AtributosPieza
    public AtributosPieza miPieza;
    void Start()
    {
        // TRUCO: Forzamos que muestre la lista 1 segundo al empezar
        // Si esto funciona, el error es el Collider/Ratón.
        // Si esto NO funciona, el error es el GestorHerramientas/UI.
        Invoke("PruebaForzada", 2f);
    }

    void PruebaForzada()
    {
        if (miPieza != null && miPieza.itemsEquipados.Count > 0)
        {
            GestorHerramientas.instance.MostrarTooltipItems(miPieza.itemsEquipados);
        }
    }

    // Esta función se ejecuta cuando el ratón entra en el collider
    private void OnMouseEnter()
    {
        Debug.Log($"[Detector] ¡Ratón ENTRO en el collider de {gameObject.name}!");

        // Verificamos que la referencia a la pieza exista
        if (miPieza == null)
        {
            Debug.LogError("[Detector] Error: 'miPieza' es NULL. No se asignó desde AtributosPieza.");
            return;
        }

        // Si la pieza tiene items, mostramos el pop-up
        if (miPieza.itemsEquipados.Count > 0)
        {
            Debug.Log($"[Detector] Llamando al Gestor con {miPieza.itemsEquipados.Count} items.");
            GestorHerramientas.instance.MostrarTooltipItems(miPieza.itemsEquipados);
        }
        else
        {
            Debug.Log("[Detector] La pieza no tiene items equipados (La lista está vacía).");
        }
    }

    // Esta función se ejecuta cuando el ratón sale del collider
    private void OnMouseExit()
    {
        Debug.Log($"[Detector] Ratón SALIÓ del collider de {gameObject.name}");
        GestorHerramientas.instance.OcultarTooltip();
    }
}