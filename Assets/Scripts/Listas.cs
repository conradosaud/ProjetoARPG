using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Listas : MonoBehaviour
{

    public List<string> lista = new();

    List<string> nomes_possiveis = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lista.Add("Conrado");
        lista.Add("Gustavo");

        nomes_possiveis.Add("Rafael");
        nomes_possiveis.Add("Ricardo");
        nomes_possiveis.Add("Alexandre");
        nomes_possiveis.Add("Mago");
        nomes_possiveis.Add("Adndré");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            AdicionarNumeroAleatorio();
        if (Input.GetKeyDown(KeyCode.W))
            RemoverPrimeiro();
        if (Input.GetKeyDown(KeyCode.E))
            RemoverAleatorio();
        if (Input.GetKeyDown(KeyCode.R))
            AdicionarNomeAleatorio();
    }

    void AdicionarNumeroAleatorio()
    {
        lista.Add(Random.Range(0f, 100f).ToString());
    }

    void RemoverPrimeiro()
    {
        lista.RemoveAt(0);
        // lista.Remove("Gustavo")
    }

    void RemoverAleatorio()
    {
        lista.RemoveAt( Random.Range(0, lista.Count) );
    }

    void AdicionarNomeAleatorio()
    {
        // lista.Add( nomes_possiveis[0] )
        /*
        string nome_escolhido = nomes_possiveis[0]
        lista.Add(nome_escolhido);
         */


        //lista.Add(nomes_possiveis[Random.Range(0, nomes_possiveis.Count)]);

        if (nomes_possiveis.Count <= 0) // mostrar isso por último
            return;

        string nome_escolhido = nomes_possiveis[Random.Range(0, nomes_possiveis.Count)];
        lista.Add(nome_escolhido);

        nomes_possiveis.Remove(nome_escolhido);
        /*
        int index = Random.Range(0, nomes_possiveis.Count);
        nomes_possiveis.RemoveAt(index);
        */

    }

}
