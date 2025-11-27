using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
    public string nome;
    public Sprite icone;
    [TextArea(3, 5)] public string descricao;

    [Space]

    public int valorVenda;

}
