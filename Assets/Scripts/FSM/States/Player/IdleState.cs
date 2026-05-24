using Farm.Player;

namespace Farm.FSM.States.Player
{
    public sealed class IdleState : IState
    {
        private readonly PlayerAnimator _playerAnimator;

        // Agora o estado recebe o Animator no momento em que é criado
        public IdleState(PlayerAnimator animator)
        {
            _playerAnimator = animator;
        }

        public void Enter()
        {
            // O segredo está aqui: assim que entrar no estado parado, 
            // mandamos o Animator parar a caminhada.
            _playerAnimator.PlayWalkAnimation(false);
        }

        public void Update() { }
        public void Exit() { }
    }
}