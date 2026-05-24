using UnityEngine; // Adicionado para o script reconhecer o AudioSource
using Food;

public class Tree : FoodBase
{
    private void Start()
    {
        FoodKind = FoodKind.Tree;
    }

    public override bool Interact()
    {
        if (!IsRipe)
        {
            return false;
        }

        // --- LÓGICA DE ÁUDIO ---
        // Toca o som de interagir com a árvore herdado do FoodBase
        if (somDeInteracao != null)
        {
            AudioSource.PlayClipAtPoint(somDeInteracao, transform.position);
        }
        // -----------------------

        // Do nothing (a árvore original não é destruída)

        return true;
    }
}