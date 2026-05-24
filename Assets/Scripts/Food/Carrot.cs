using UnityEngine; // Adicionado para o script reconhecer o AudioSource
using Food;
using GameData;

public class Carrot : FoodBase
{
    private void Start()
    {
        FoodKind = FoodKind.Carrot;
    }

    public override bool Interact()
    {
        if (!IsRipe)
        {
            return false;
        }

        // --- LÓGICA DE ÁUDIO ---
        // Toca o som de colheita herdado do FoodBase na posição da cenoura
        // Toca o som de colheita na posição da câmera (ouvido) para não perder o volume
        if (somDeInteracao != null)
        {
            AudioSource.PlayClipAtPoint(somDeInteracao, Camera.main.transform.position);
        }
        // -----------------------

        GameDataManager.AddCarrot();
        Destroy(gameObject);
        return true;
    }
}