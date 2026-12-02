using UnityEngine;

public interface IInteractuable
{
    // Cualquier script que use esta interfaz estará obligado a tener esta función
    void Interactuar(GameObject interactor);
}