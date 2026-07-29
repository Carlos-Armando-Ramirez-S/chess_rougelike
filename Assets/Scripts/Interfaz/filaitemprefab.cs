using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FilaItemUI : MonoBehaviour
{
    public Image icono;
    public TMP_Text nombre;

    public void Configurar(ItemData item)
    {
        if (item == null) return;

        if (icono != null) icono.sprite = item.icono;
        if (nombre != null) nombre.text = item.nombreItem;
    }
}