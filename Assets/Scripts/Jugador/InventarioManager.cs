using System;
using System.Collections.Generic;
using UnityEngine;

public class InventarioManager : MonoBehaviour
{
    [Header("Configuración")]
    public int capacidadMaxima = 20;

    [Header("Contenido Actual (Visible en Inspector)")]
    public List<SlotInventario> slots = new List<SlotInventario>();

    // Evento listo para conectar la UI gráfica más adelante
    public event Action OnInventarioCambiado;

    public bool AgregarItem(ItemData itemAAgregar, int cantidad = 1)
    {
        if (itemAAgregar == null || cantidad <= 0) return false;

        // 1. Si el ítem es apilable, buscamos si ya tenemos un stack con espacio disponible
        if (itemAAgregar.esApilable)
        {
            foreach (SlotInventario slot in slots)
            {
                if (slot.item == itemAAgregar && slot.cantidad < itemAAgregar.maximoPorStack)
                {
                    int espacioDisponible = itemAAgregar.maximoPorStack - slot.cantidad;
                    int cantidadAAsignar = Mathf.Min(cantidad, espacioDisponible);

                    slot.AgregarCantidad(cantidadAAsignar);
                    cantidad -= cantidadAAsignar;

                    if (cantidad <= 0)
                    {
                        NotificarCambio($"Agregado: {itemAAgregar.nombreItem} (Total en stack: {slot.cantidad})");
                        return true;
                    }
                }
            }
        }

        // 2. Si sobró cantidad o el ítem no es apilable, creamos nuevos slots mientras haya espacio
        while (cantidad > 0)
        {
            if (slots.Count >= capacidadMaxima)
            {
                Debug.LogWarning($"¡Inventario lleno! No se pudo recoger todo de: {itemAAgregar.nombreItem}");
                NotificarCambio("Inventario actualizado (con sobrante)");
                return false;
            }

            int cantidadNuevoSlot = itemAAgregar.esApilable
                ? Mathf.Min(cantidad, itemAAgregar.maximoPorStack)
                : 1;

            slots.Add(new SlotInventario(itemAAgregar, cantidadNuevoSlot));
            cantidad -= cantidadNuevoSlot;
        }

        NotificarCambio($"Agregado nuevo slot: {itemAAgregar.nombreItem}");
        return true;
    }

    public bool QuitarItem(ItemData itemAQuitar, int cantidad = 1)
    {
        for (int i = slots.Count - 1; i >= 0; i--)
        {
            if (slots[i].item == itemAQuitar)
            {
                if (slots[i].cantidad >= cantidad)
                {
                    slots[i].RestarCantidad(cantidad);
                    if (slots[i].cantidad <= 0)
                    {
                        slots.RemoveAt(i);
                    }
                    NotificarCambio($"Quitado: {cantidad}x {itemAQuitar.nombreItem}");
                    return true;
                }
                else
                {
                    cantidad -= slots[i].cantidad;
                    slots.RemoveAt(i);
                }
            }
        }

        NotificarCambio($"Intento de quitar {itemAQuitar.nombreItem}");
        return false;
    }

    public int ObtenerCantidadTotal(ItemData itemBuscado)
    {
        int total = 0;
        foreach (SlotInventario slot in slots)
        {
            if (slot.item == itemBuscado)
            {
                total += slot.cantidad;
            }
        }
        return total;
    }

    private void NotificarCambio(string mensajeConsola)
    {
        Debug.Log($"[Inventario] {mensajeConsola}");
        OnInventarioCambiado?.Invoke();
    }
}