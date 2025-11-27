using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtividadeInimigos : MonoBehaviour
{

    public Collider area;

    public Transform prefabInimigo;
    public List<Transform> inimigos = new List<Transform>();

    float tempo_spawn = 0.25f;
    float tempo_despawn = 0.3f;

    Coroutine spawnAutomatico;
    Coroutine despawnAutomatico;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            CriaInimigo();
        if (Input.GetKeyDown(KeyCode.W))
            EliminaInimigo();
        if (Input.GetKeyDown(KeyCode.E))
            IniciaSpawnAutomatico();
        //if (Input.GetKeyDown(KeyCode.R))
        //    PausaSpawnAutomatico();
    }

    void CriaInimigo()
    {
        Transform instanciado = Instantiate(prefabInimigo);
        // Transform instanciado = Instantiate(prefabInimigo).position = ...
        // Transform instanciado = Instantiate(prefabInimigo, position, Quaternion.identity);
        // Transform instanciado = Instantiate(prefabInimigo, position, Quaternion.identity, pai);
        // Transform instanciado = Instantiate(prefabInimigo, pai);
        // transform.parent = pai;
        instanciado.position = obtemPontoAleatorio();
        inimigos.Add(instanciado); // Tem que por na lista pra existir a referencia dele
    }

    void EliminaInimigo()
    {
        if (inimigos.Count <= 0)
            return;

        Transform inimigo_selecionado = inimigos[Random.Range(0, inimigos.Count)];
        
        inimigos.Remove(inimigo_selecionado); // Tem que mover antes de destruir
        Destroy(inimigo_selecionado.gameObject);

    }

    Vector3 obtemPontoAleatorio()
    {
        float x = Random.Range(-area.bounds.size.x / 2, area.bounds.size.x / 2);
        float z = Random.Range(-area.bounds.size.z / 2, area.bounds.size.z / 2);
        Vector3 ponto = new Vector3(x, 0.5f, z);

        return ponto;
    }

    void IniciaSpawnAutomatico()
    {
        if(spawnAutomatico == null)
        {
            spawnAutomatico = StartCoroutine(CriarInimigoAutomatico());
            despawnAutomatico = StartCoroutine(EliminaInimigoAutomatico());
        }
        else
        {
            StopCoroutine(spawnAutomatico);
            StopCoroutine(despawnAutomatico);
        }
    }

    //void PausaSpawnAutomatico()
    //{
    //    StopCoroutine(spawnAutomatico);
    //}

    IEnumerator CriarInimigoAutomatico()
    {
        while (true)
        {
            yield return new WaitForSeconds(tempo_spawn);
            CriaInimigo();
        }
    }
    IEnumerator EliminaInimigoAutomatico()
    {
        while (true)
        {
            yield return new WaitForSeconds(tempo_despawn);
            EliminaInimigo();
        }
    }

}
