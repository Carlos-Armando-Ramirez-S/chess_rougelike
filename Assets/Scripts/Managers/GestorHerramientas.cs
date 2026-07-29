using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class GestorHerramientas : MonoBehaviour
{
    public static GestorHerramientas instance;

    [Header("UI Base")]
    [SerializeField] private GameObject panelTooltip;
    private RectTransform rectTransform; // Para mover el panel fácilmente

    [Header("Modo Texto Simple (Tienda)")]
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoDescripcion;

    [Header("Modo Lista de Items (Piezas)")]
    [SerializeField] private Transform contenedorListaItems;
    [SerializeField] private GameObject prefabFilaItem;
    [SerializeField] private Vector2 offset = new Vector2(15, -15); // Ajuste visual

    // Variable interna para saber si debe seguir al ratón
    private bool siguiendoRaton = false;

    void Awake()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;

        rectTransform = panelTooltip.GetComponent<RectTransform>();
    }

    void Start()
    {
        OcultarTooltip();
    }

    void Update()
    {
        // SOLO seguimos al ratón si la bandera está activada
        if (panelTooltip.activeSelf && siguiendoRaton)
        {
            // Movemos el panel a la posición del ratón
            rectTransform.position = Input.mousePosition;
            // Ajustamos un poco para que no tape el cursor
            rectTransform.anchoredPosition += offset;
        }
    }

    // --- MODO TIENDA (Estático) ---
    public void MostrarTooltip(string titulo, string descripcion)
    {
        // Configuramos modo texto
        if (contenedorListaItems != null) contenedorListaItems.gameObject.SetActive(false);
        if (textoTitulo != null) textoTitulo.gameObject.SetActive(true);
        if (textoDescripcion != null) textoDescripcion.gameObject.SetActive(true);

        textoTitulo.text = titulo;
        textoDescripcion.text = descripcion;

        // IMPORTANTE: Decimos que NO siga al ratón
        siguiendoRaton = false;

        // Reseteamos posición si es necesario (para que vuelva al centro si estaba anclado ahí)
        // O simplemente lo activamos y dejamos que su Anchor maneje la posición
        panelTooltip.SetActive(true);
    }

    // --- MODO PIEZAS (Sigue al ratón) ---
    public void MostrarTooltipItems(List<ItemData> items)
    {
        // Configuramos modo lista
        if (textoTitulo != null) textoTitulo.gameObject.SetActive(false);
        if (textoDescripcion != null) textoDescripcion.gameObject.SetActive(false);

        if (contenedorListaItems != null)
        {
            contenedorListaItems.gameObject.SetActive(true);

            // Limpiar viejos
            foreach (Transform child in contenedorListaItems)
            {
                Destroy(child.gameObject);
            }

            // Crear nuevos
            foreach (ItemData item in items)
            {
                GameObject nuevaFila = Instantiate(prefabFilaItem, contenedorListaItems);

                // --- NUEVA LÓGICA: Usamos GetComponent en lugar de Find ---
                FilaItemUI filaScript = nuevaFila.GetComponent<FilaItemUI>();

                if (filaScript != null)
                {
                    filaScript.Configurar(item);
                }
                else
                {
                    Debug.LogError("El prefab FilaItem no tiene el script FilaItemUI adjunto.");
                }
            }
        }

        // IMPORTANTE: Decimos que SÍ siga al ratón
        siguiendoRaton = true;

        panelTooltip.SetActive(true);
    }

    public void OcultarTooltip()
    {
        panelTooltip.SetActive(false);
        siguiendoRaton = false;
    }
}