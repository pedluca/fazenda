using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Configuração de Som")]
    public AudioSource audioSourcePassos;
    public float intervaloEntrePassos = 0.4f;

    private float contadorDeTempo;
    private Vector3 posicaoAnterior; // Guarda de onde o player veio

    void Start()
    {
        // Ao iniciar o jogo, o script grava a posição inicial do boneco
        posicaoAnterior = transform.position;
    }

    void Update()
    {
        // Calcula a distância que o player andou desde a última fração de segundo
        float distanciaMovida = Vector3.Distance(transform.position, posicaoAnterior);

        // Se a distância for maior que zero (ou seja, ele saiu do lugar), significa que está andando
        if (distanciaMovida > 0.005f)
        {
            contadorDeTempo += Time.deltaTime;

            if (contadorDeTempo >= intervaloEntrePassos)
            {
                audioSourcePassos.Play();
                contadorDeTempo = 0f; // Zera o relógio para o próximo passo
            }
        }
        else
        {
            // Se ele parou de andar, deixa o relógio pronto para o próximo passo ser imediato
            contadorDeTempo = intervaloEntrePassos;
        }

        // Atualiza a posição anterior para o próximo cálculo
        posicaoAnterior = transform.position;
    }
}