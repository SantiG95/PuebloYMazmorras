using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [Header("Conexiones")]
    public InventarioManager inventarioJugador;
    public SlotHotbarUI[] slotsVisuales;

    private int indiceSeleccionado = 0;

    private void OnEnable()
    {
        if (inventarioJugador != null)
        {
            inventarioJugador.OnInventarioCambiado += RefrescarHotbar;
        }
    }

    private void OnDisable()
    {
        if (inventarioJugador != null)
        {
            inventarioJugador.OnInventarioCambiado -= RefrescarHotbar;
        }
    }

    private void Start()
    {
        SeleccionarSlot(0);
        RefrescarHotbar();
    }

    private void Update()
    {
        // 1. Selección mediante teclas numéricas (1, 2, 3...)
        for (int i = 0; i < slotsVisuales.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SeleccionarSlot(i);
            }
        }

        // 2. Selección mediante rueda del ratón
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            int nuevoIndice = (indiceSeleccionado - 1 + slotsVisuales.Length) % slotsVisuales.Length;
            SeleccionarSlot(nuevoIndice);
        }
        else if (scroll < 0f)
        {
            int nuevoIndice = (indiceSeleccionado + 1) % slotsVisuales.Length;
            SeleccionarSlot(nuevoIndice);
        }
    }

    public void SeleccionarSlot(int nuevoIndice)
    {
        if (slotsVisuales.Length == 0) return;

        indiceSeleccionado = Mathf.Clamp(nuevoIndice, 0, slotsVisuales.Length - 1);

        for (int i = 0; i < slotsVisuales.Length; i++)
        {
            slotsVisuales[i].EstablecerSeleccion(i == indiceSeleccionado);
        }

        ItemData itemEnMano = ObtenerItemEnMano();
        string nombreEnMano = itemEnMano != null ? itemEnMano.nombreItem : "Mano vacía";
        Debug.Log($"[Hotbar] Slot {indiceSeleccionado + 1} seleccionado -> En mano: {nombreEnMano}");
    }

    public void RefrescarHotbar()
    {
        if (inventarioJugador == null) return;

        for (int i = 0; i < slotsVisuales.Length; i++)
        {
            if (i < inventarioJugador.slots.Count)
            {
                slotsVisuales[i].ActualizarSlot(inventarioJugador.slots[i]);
            }
            else
            {
                slotsVisuales[i].LimpiarSlot();
            }
        }
    }

    // Método listo para que ArbolInteractivo o Construcción consulten qué tienes equipado
    public ItemData ObtenerItemEnMano()
    {
        if (inventarioJugador != null && indiceSeleccionado < inventarioJugador.slots.Count)
        {
            return inventarioJugador.slots[indiceSeleccionado].item;
        }
        return null;
    }
}