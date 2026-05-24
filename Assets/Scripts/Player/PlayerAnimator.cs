using Farm.Helpers;
using UnityEngine;

namespace Farm.Player
{
    public sealed class PlayerAnimator : MonoBehaviour
    {
        public Animator Animator { get; private set; }

        private void Awake()
        {
            Animator = GetComponentInChildren<Animator>();
        }

        public void PlayWalkAnimation(bool isMoving)
        {
            // Vamos usar o nome "Walking" manualmente para garantir que é o que o Animator espera
            Animator.SetBool("Walking", isMoving);
        }

        public void TriggerAnimation(int hash)
        {
            Animator.SetTrigger(hash);
        }
    }
}