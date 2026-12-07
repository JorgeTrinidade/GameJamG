using UnityEngine;

[System.Serializable]
public enum ElementoRaio { Terra, Fogo, Ar, Agua }

[System.Serializable]
public enum Direcoes { Forward, Back, Left, Right }

public static class direcoesExtensao
{
    public static Vector3 vector3(this Direcoes Direcoes) => Direcoes switch
    {
        Direcoes.Forward => Vector3.forward,
        Direcoes.Back    => Vector3.back,
        Direcoes.Left    => Vector3.left,
        Direcoes.Right   => Vector3.right,
        _                => Vector3.right
    };
}

[System.Serializable]
public struct MaterialDoElemento
{
    public ElementoRaio elemento;
    public Material material;
}