using UnityEngine;

public class CicloDiaNoite : MonoBehaviour
{
    [Header("Configurações do Tempo")]
    [Tooltip("Quantos minutos reais leva para passar um dia inteiro no jogo?")]
    public float duracaoDoDiaEmMinutos = 2f;

    void Update()
    {
        // Calcula a velocidade necessária para dar uma volta completa (360 graus) no tempo definido
        float velocidadeRotacao = 360f / (duracaoDoDiaEmMinutos * 60f);

        // Gira o objeto (o Sol) no eixo X contínuamente
        transform.Rotate(Vector3.right, velocidadeRotacao * Time.deltaTime);
    }
}