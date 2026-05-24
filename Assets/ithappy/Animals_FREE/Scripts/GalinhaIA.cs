using UnityEngine;
using ithappy.Animals_FREE; // Importa o namespace que você mostrou

public class GalinhaIA : MonoBehaviour
{
    private CreatureMover mover;
    private Vector3 targetPosition;

    void Start()
    {
        mover = GetComponent<CreatureMover>();
        DefinirNovoDestino();
    }

    void Update()
    {
        // Faz a galinha andar em direção ao destino
        Vector3 direcao = (targetPosition - transform.position).normalized;
        Vector2 input = new Vector2(direcao.x, direcao.z);

        // Envia o comando para o CreatureMover que você mostrou
        mover.SetInput(input, targetPosition, false, false);

        // Se chegou perto do destino, escolhe outro
        if (Vector3.Distance(transform.position, targetPosition) < 1f)
        {
            DefinirNovoDestino();
        }
    }

    void DefinirNovoDestino()
    {
        // Escolhe um ponto aleatório num raio de 10 metros
        targetPosition = transform.position + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10));
    }
}