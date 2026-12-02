using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotHotbarUI : MonoBehaviour
{
    [Header("Referencias Visuales")]
    public Image iconoItem;
    public TextMeshProUGUI textoCantidad;
    public GameObject bordeSeleccion;

    public void ActualizarSlot(SlotInventario datosSlot)
    {
        if (datosSlot != null && datosSlot.item != null)
        {
            iconoItem.enabled = true;
            // Si aún no asignaste un sprite en el ItemData, mostrará un cuadrado blanco genérico
            iconoItem.sprite = datosSlot.item.icono;

            // Solo mostramos el número si hay más de 1 unidad
            textoCantidad.text = datosSlot.cantidad > 1 ? datosSlot.cantidad.ToString() : "";
        }
        else
        {
            LimpiarSlot();
        }
    }

    public void LimpiarSlot()
    {
        iconoItem.sprite = null;
        iconoItem.enabled = false;
        textoCantidad.text = "";
    }

    public void EstablecerSeleccion(bool estaSeleccionado)
    {
        if (bordeSeleccion != null)
        {
            bordeSeleccion.SetActive(estaSeleccionado);
        }
    }
}