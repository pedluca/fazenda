using UnityEngine;
using UnityEngine.AI; // Necessário para usar o NavMesh

public class GalinhaNavMesh : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator anim;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        InvokeRepeating("DefinirDestino", 0, 5f); // Define um novo destino a cada 5 segundos
    }

    void Update()
    {
        // Se o agente estiver se movendo, ativa a animação
        if (agent.remainingDistance > 0.5f)
        {
            anim.SetFloat("Vert", 1f); // Ajuste "Vert" conforme seu Animator
        }
        else
        {
            anim.SetFloat("Vert", 0f);
        }
    }

    void DefinirDestino()
    {
        // Pega um ponto aleatório dentro do NavMesh
        Vector3 randomDirection = Random.insideUnitSphere * 10;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, 10, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}