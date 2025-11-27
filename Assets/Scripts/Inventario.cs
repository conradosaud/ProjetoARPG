using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Inventario : MonoBehaviour
{

    public Transform slotPrefab;

    public const int maxSlots = 5;
    List<ItemSO> itensSO;
    List<SlotInventario> slots;
    //public ItemSO[] itensSO = new ItemSO[maxSlots];
    //public Transform[] slots = new Transform[maxSlots];

    bool estaReordenando = false;

    public static Inventario instancia;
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
    }

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Q))
        //    ReordenarInventario();
    }

    private void Start()
    {
        // itensSO = new() { null, null, null, null, null }; // Inicia a lista vazia

        itensSO = new();
        slots = new();
        for (int i = 0; i < maxSlots; i++)
        {
            itensSO.Add(null);

            SlotInventario slot = Instantiate(slotPrefab, transform).GetComponent<SlotInventario>();
            slot.index = i;
            slots.Add(slot);
        }
    }

    public bool AddItem(ItemSO itemSO)
    {

        int index = GetAvailableSlot();

        if(index == -1)
        {
            Debug.Log("O inventário está cheio.");
            return false;
        }

        itensSO[index] = itemSO;
        slots[index].AddItem(itemSO);
        return true;
    }

    public int GetAvailableSlot()
    {
        for (int i = 0; i < itensSO.Count; i++)
        {
            if (itensSO[i] == null)
            {
                return i;
            }
        }

        return -1;
    }

    public void RemoveItem(int slotIndex)
    {

        // Verifica já está vazio antes de tentar remover
        if(itensSO[slotIndex] == null)
        {
            Debug.Log("Esse slot está vazio...");
            return;
        }


        itensSO[slotIndex] = null; // limpa o slot
        slots[slotIndex].RemoveItem();

        // Checa se já está reordenando para não entrar em um loop
        if(estaReordenando == false)
        {
            ReordenarInventario();
        }
        
    }

    public void ReordenarInventario()
    {

        estaReordenando = true;

        // Deep clone
        List<ItemSO> backupItens = new();
        for (int i = 0; i < itensSO.Count; i++)
        {
            backupItens.Add(itensSO[i]);
        }

        // Remove tudo
        for (int i = 0; i < maxSlots; i++)
        {
            RemoveItem(i);
        }

        // Adiciona tudo de novo
        for (int i = 0; i < maxSlots; i++)
        {
            if (backupItens[i] == null)
            {
                continue;
            }

            AddItem(backupItens[i]);

        }

        estaReordenando = false;

    }


}
