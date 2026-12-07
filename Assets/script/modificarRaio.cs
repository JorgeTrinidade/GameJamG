using UnityEngine;

public class ModificarRaio : MonoBehaviour
{
    public Direcoes direcao = Direcoes.Right;
    public float distancia = 5f;
    public ElementoRaio elemento = ElementoRaio.Agua;
    public bool modificarElemento = false;
    public bool resistor = false;

    [SerializeField] private MaterialDoElemento[] materiais;

    private void Awake()
    {
        if (materiais == null) return;

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend == null) return;

        foreach (var item in materiais)
        {
            if (item.elemento == elemento && item.material != null)
            {
                rend.sharedMaterial = item.material;
                return;
            }
        }
    }
}