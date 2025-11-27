using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{

    public RectTransform itemCardPrefab;
    public TextMeshProUGUI itemNome;
    public TextMeshProUGUI itemDescricao;
    public TextMeshProUGUI itemValor;
    bool cardFollowMouse = false;

    public static HUDManager instancia;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(instancia);
        }
        else
        {
            Destroy(gameObject);
        }

        itemCardPrefab.gameObject.SetActive(false);

    }

    private void LateUpdate()
    {
        if(cardFollowMouse == true)
        {
            Vector2 mousePos = Input.mousePosition;
            mousePos += new Vector2(20, -15); // offset
            itemCardPrefab.position = mousePos;
        }
    }

    public void BuildItemCard(ItemSO itemSO)
    {
        itemNome.text = itemSO.nome;
        itemDescricao.text = itemSO.descricao;
        itemValor.text = itemSO.valorVenda + " moedas";
        ShowItemCard();
    }

    public void ToggleItemCard()
    {
        //itemCardPrefab.gameObject.SetActive(!itemCardPrefab.gameObject.activeSelf);
        if(itemCardPrefab.gameObject.activeSelf == true)
        {
            HideItemCard();
        }
        else
        {
            ShowItemCard();
        }
    }
    public void ShowItemCard()
    {
        itemCardPrefab.gameObject.SetActive(true);
        cardFollowMouse = true;
    }
    public void HideItemCard()
    {
        itemCardPrefab.gameObject.SetActive(false);
        cardFollowMouse = false;
    }

}
