using System;
using Farm.FSM;
using Farm.FSM.States.Player;
using UnityEngine;
using UnityEngine.AI;

namespace Farm.Player
{
    public sealed class Task
    {
        public Vector3 Position { get; }
        public IState NextState { get; }
        public int AnimationHash { get; }
        public Action Action { get; }

        public Task(Vector3 position, IState nextState, int animationHash, Action action)
        {
            Position = position;
            NextState = nextState;
            AnimationHash = animationHash;
            Action = action;
        }
    }

    public sealed class PlayerController : MonoBehaviour
    {
        private NavMeshAgent _agent;
        private PlayerAnimator _playerAnimator;
        public bool IsMovendoLivre => _movimentoLivreAtivo;
        private PlayerView _playerView;
        private StateMachine _stateMachine;
        private IState CurrentState => _stateMachine.CurrentState;

        private bool _movimentoLivreAtivo;

        public IState IdleState { get; private set; }
        public IState WalkState { get; private set; }
        public IState PlantState { get; private set; }
        public IState PickupState { get; private set; }

        // --- AQUI ESTÁ A MUDANÇA! Tiramos o "private" do set ---
        public Task Task { get; set; }

        public static PlayerController Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            _agent = GetComponent<NavMeshAgent>();
            _playerAnimator = GetComponent<PlayerAnimator>();
            _playerView = GetComponent<PlayerView>();

            IdleState = new IdleState(_playerAnimator);
            WalkState = new WalkState(this, _playerAnimator, _agent);
            PlantState = new PlantState(this, _playerAnimator, _playerView);
            PickupState = new PickupState(this, _playerAnimator);

            _stateMachine = new StateMachine(IdleState);
        }

        public void ChangeState(IState state)
        {
            _stateMachine.ChangeState(state);
        }

        public void Update()
        {
            ControleDeMovimentoLivre();
            _stateMachine.CurrentState.Update();
        }

        public void SetTask(Task task)
        {
            if (CurrentState == IdleState || CurrentState == WalkState)
            {
                _movimentoLivreAtivo = false;
                Task = task;
                ChangeState(WalkState);
            }
        }

        private void ControleDeMovimentoLivre()
        {
            if (CurrentState == PlantState || CurrentState == PickupState) return;

            float movX = Input.GetAxisRaw("Horizontal");
            float movZ = Input.GetAxisRaw("Vertical");

            // --- Lógica de Direção Relativa à Câmera ---
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 direcao = (camForward * movZ + camRight * movX).normalized;

            if (direcao.magnitude >= 0.1f)
            {
                _movimentoLivreAtivo = true;

                // Move o agente na direção calculada
                _agent.SetDestination(transform.position + direcao);

                // Rotaciona o personagem para a direção do movimento
                transform.forward = Vector3.Lerp(transform.forward, direcao, 10f * Time.deltaTime);

                if (CurrentState != WalkState)
                {
                    ChangeState(WalkState);
                }
            }
            else
            {
                if (_movimentoLivreAtivo)
                {
                    _movimentoLivreAtivo = false;
                    _agent.ResetPath();
                    ChangeState(IdleState);
                }
            }
        }
    }
}