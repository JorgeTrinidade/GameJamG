using UnityEngine;

public class mudarMaterialCorpo : MonoBehaviour
{
    private void Awake()
    {
        Atualizar();
    }

    public void Atualizar()
    {
        ModificarRaio mod = transform.parent.GetComponent<ModificarRaio>();
        Renderer rend = GetComponentInChildren<Renderer>();

        // Se faltar alguma peça, sai sem dar erro
        if (mod == null || rend == null) return;

        Material mat = mod.ObterMaterialPorElemento(mod.elemento);
        if (mat != null) rend.sharedMaterial = mat;
    }
}