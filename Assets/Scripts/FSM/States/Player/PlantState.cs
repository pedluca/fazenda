using Farm.Helpers;
using Farm.Player;
using UnityEngine;

namespace Farm.FSM.States.Player
{
    public sealed class PlantState : IState
    {
        private readonly PlayerController _playerController;
        private readonly PlayerAnimator _playerAnimator;
        private readonly PlayerView _playerView;

        private const string ANIMATION_STATE_NAME = "Watering";

        public PlantState(PlayerController playerController, PlayerAnimator playerAnimator, PlayerView playerView)
        {
            _playerController = playerController;
            _playerAnimator = playerAnimator;
            _playerView = playerView;
        }

        public void Enter()
        {
            _playerAnimator.TriggerAnimation(_playerController.Task.AnimationHash);
            _playerView.HandWateringCan.SetActive(true);
        }

        public void Update()
        {
            var stateInfo = _playerAnimator.Animator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName(ANIMATION_STATE_NAME) && stateInfo.normalizedTime >= 1.0f)
            {
                Plant();
            }
        }

        public void Exit()
        {
            _playerView.HandWateringCan.SetActive(false);
        }

        private void Plant()
        {
            // 1. Executa a lógica de plantio (cria a planta)
            _playerController.Task.Action?.Invoke();

            // 2. LIMPEZA DA TAREFA (O PULO DO GATO!)
            // Isso diz ao jogo: "Terminei o que estava fazendo, libere o teclado"
            _playerController.Task = null;

            // 3. Volta para o estado parado
            _playerController.ChangeState(_playerController.IdleState);
        }
    }
}