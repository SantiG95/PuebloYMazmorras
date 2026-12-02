using System;

[Serializable]
public class SlotInventario
{
    public ItemData item;
    public int cantidad;

    public SlotInventario(ItemData item, int cantidad)
    {
        this.item = item;
        this.cantidad = cantidad;
    }

    public void AgregarCantidad(int valor)
    {
        cantidad += valor;
    }

    public void RestarCantidad(int valor)
    {
        cantidad -= valor;
    }
}