using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo;
    public float velocidadeSuavizacao = 5f;
    public Vector3 offset = new Vector3(0, 10, 10);

    [Header("Configurações de Zoom")]
    public float sensibilidadeZoom = 2f;
    public float distanciaMinima = 2f;
    public float distanciaMaxima = 20f;

    void LateUpdate()
    {
        if (alvo == null) return;

        // Lógica de Zoom: Lê o movimento do scroll do mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            // Ajusta o offset baseado no scroll
            // Reduzimos o offset Z e Y proporcionalmente para simular o zoom
            offset.y -= scroll * sensibilidadeZoom;
            offset.z -= scroll * sensibilidadeZoom;

            // Limita o zoom para não ficar nem muito perto nem muito longe
            offset.y = Mathf.Clamp(offset.y, distanciaMinima, distanciaMaxima);
            offset.z = Mathf.Clamp(offset.z, distanciaMinima, distanciaMaxima);
        }

        // Posicionamento da câmera
        Vector3 posicaoDesejada = alvo.position + offset;
        Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, velocidadeSuavizacao * Time.deltaTime);
        transform.position = posicaoSuavizada;

        // Garante que a câmera sempre olhe para o jogador
        transform.LookAt(alvo);
    }
}