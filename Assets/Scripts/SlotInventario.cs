using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotInventario : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{

    public int index;
    public ItemSO itemSO;
    public Image icone;

    public void AddItem(ItemSO newItem)
    {
        itemSO = newItem;
        icone.sprite = itemSO.icone;
    }

    // Deve chamar o removeItem do pai
    public void OnPointerClick(PointerEventData eventData)
    {
        Inventario.instancia.RemoveItem(index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemSO != null)
        {
            HUDManager.instancia.BuildItemCard(itemSO);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (itemSO != null)
        {
            HUDManager.instancia.HideItemCard();
        }
    }

    public void RemoveItem()
    {
        itemSO = null;
        icone.sprite = null;
        HUDManager.instancia.HideItemCard();
    }

}
