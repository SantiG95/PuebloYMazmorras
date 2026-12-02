using UnityEngine;

[CreateAssetMenu(fileName = "NuevoItem", menuName = "Inventario/Item")]
public class ItemData : ScriptableObject
{
    [Header("Información Básica")]
    public string nombreItem;
    [TextArea] public string descripcion;
    public Sprite icono; // Lo dejaremos listo para cuando hagamos la UI

    [Header("Configuración de Apilamiento")]
    public bool esApilable = true;
    [Min(1)] public int maximoPorStack = 99;
}