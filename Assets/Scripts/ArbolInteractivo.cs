using UnityEngine;

public class ArbolInteractivo : MonoBehaviour, IInteractuable
{
    public int maderaRestante = 3;
    public ItemData itemEntregado;
    public int cantidadPorGolpe = 1;

    public void Interactuar(GameObject interactor)
    {
        // Obtenemos el inventario directamente desde el objeto que interactuó (el jugador)
        if (interactor.TryGetComponent(out InventarioManager inventarioJugador) && itemEntregado != null)
        {
            inventarioJugador.AgregarItem(itemEntregado, cantidadPorGolpe);
        }
        else
        {
            Debug.LogWarning("El interactor no tiene InventarioManager o falta asignar 'Item Entregado'.");
        }

        maderaRestante--;

        if (maderaRestante > 0)
        {
            Debug.Log($"¡Has golpeado el árbol! Queda {maderaRestante} de madera.");
        }
        else
        {
            Debug.Log("El árbol ha sido talado por completo.");
            Destroy(gameObject);
        }
    }
}