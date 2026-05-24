using UnityEngine; // Adicionado para o script reconhecer o AudioSource
using Food;

public class Grass : FoodBase
{
    private void Start()
    {
        FoodKind = FoodKind.Grass;
    }

    public override bool Interact()
    {
        if (!IsRipe)
        {
            return false;
        }

        // --- LÓGICA DE ÁUDIO ---
        // Toca o som de cortar grama herdado do FoodBase
        if (somDeInteracao != null)
        {
            AudioSource.PlayClipAtPoint(somDeInteracao, transform.position);
        }
        // -----------------------

        Destroy(gameObject);
        return true;
    }
}