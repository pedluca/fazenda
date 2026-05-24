using Farm.Player;
using UnityEngine;
using UnityEngine.AI;

namespace Farm.FSM.States.Player
{
    public sealed class WalkState : IState
    {
        private readonly PlayerController _playerController;
        private readonly PlayerAnimator _playerAnimator;
        private readonly NavMeshAgent _agent;

        public WalkState(PlayerController playerController, PlayerAnimator playerAnimator, NavMeshAgent agent)
        {
            _playerController = playerController;
            _playerAnimator = playerAnimator;
            _agent = agent;
        }

        public void Enter()
        {
            MoveTo();
        }

        public void Update()
        {
            UpdateAnimator();
            MoveTo();

            if (_agent.pathPending || _agent.remainingDistance > Mathf.Epsilon)
            {
                return;
            }

            _playerController.ChangeState(_playerController.Task.NextState);
        }

        public void Exit()
        {
        }

        private void MoveTo()
        {
            // Verifica se existe uma tarefa antes de tentar se mover
            if (_playerController.Task != null)
            {
                _agent.SetDestination(_playerController.Task.Position);
            }
        }

        private void UpdateAnimator()
        {
            // O código liga a animação se estiver usando o teclado (IsMovendoLivre) OU o mouse (velocity)
            var isMoving = _playerController.IsMovendoLivre || _agent.velocity.magnitude > Mathf.Epsilon;
            _playerAnimator.PlayWalkAnimation(isMoving);
        }
    }
}