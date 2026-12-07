using UnityEngine;

public class mudarMaterialCorpo : MonoBehaviour
{
    private void Awake()
    {
        ElementoRaio elemento = transform.parent.GetComponent<ModificarRaio>().elemento;
        GetComponentInChildren<Renderer>().sharedMaterial = transform.parent.GetComponent<ModificarRaio>().ObterMaterialPorElemento(elemento);
    }
}
