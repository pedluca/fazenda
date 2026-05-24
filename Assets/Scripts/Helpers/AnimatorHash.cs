using UnityEngine;

namespace Farm.Helpers
{
    public static class AnimatorHash
    {
        public static readonly int Walking = Animator.StringToHash("Walking");

        // MUDAMOS A STRING AQUI PARA "Watering" (tem que ser igualzinho ao Animator)
        public static readonly int Plant = Animator.StringToHash("Watering");

        public static readonly int Pickup = Animator.StringToHash("Pickup");
    }
}