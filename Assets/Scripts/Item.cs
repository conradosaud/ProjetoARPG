using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Item : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    public ItemSO itemSO;

    Outline outline;

    private void Awake()
    {
        outline = GetComponent<Outline>();
    }

    //private void Start()
    //{
    //    outline = GetComponent<Outline>();
    //}

    public void OnPointerEnter(PointerEventData eventData)
    {
        outline.enabled = true;
        InspecionarItem();
        HUDManager.instancia.BuildItemCard(itemSO);
        //HUDManager.instancia.ShowItemCard();

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        outline.enabled = false;
        //HUDManager.instancia.HideItemCard();
        HUDManager.instancia.ToggleItemCard();
    }

    void InspecionarItem()
    {
        //HUDManager.instancia.SwitchItemCard();
        Debug.Log($"Nome [{itemSO.nome}] - $ {itemSO.valorVenda}\n Desc: {itemSO.descricao}");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        
        bool foiAdicionado = Inventario.instancia.AddItem(itemSO);
        if(foiAdicionado == false)
        {
            return;
        }

        Debug.Log("Adicionado ao inventário");
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        HUDManager.instancia.HideItemCard();
    }

}
