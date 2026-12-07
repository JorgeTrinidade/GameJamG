using UnityEngine;

public class ModificarRaio : MonoBehaviour
{
    public Direcoes direcao = Direcoes.Right;
    public float distancia = 5f;
    public ElementoRaio elemento = ElementoRaio.Agua;
    public bool modificarElemento = false;
    public bool resistor = false;

    [SerializeField] private MaterialDoElemento[] materiais;

    public Material ObterMaterialPorElemento(ElementoRaio alvoElemento)
    {
        if (materiais == null) return null;

        foreach (var item in materiais)
        {
            if (item.elemento == alvoElemento && item.material != null)
            {
                return item.material;
            }
        }

        return null;
    }
}