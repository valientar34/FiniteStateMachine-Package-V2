using System;

namespace FiniteStateMachine
{
    public sealed class FiniteStateMachine<T> : IFiniteStateMachineRequest<T>, IDisposable where T : struct, IContext
    {
        private T _context = default;
        private bool _isInitialized = false;

        public IState<T> CurrentState { get; private set; }
        public IState<T> PreviousState { get; private set; }


        public void Init(T context, IState<T> state)
        {
            if (_isInitialized)
                throw new NullReferenceException("Finite State Machine is Initialized");
            
            _context = context;

            if (state == null)
                throw new NullReferenceException("State can't be a Null Reference");

            EnterToState(state);
            _isInitialized = true;
        }

        public void Exit() => CurrentState?.OnExit();
        public void Tick(float dt) => CurrentState?.OnTick(dt);
        public void FixedTick() => CurrentState?.OnFixedTick();

        public void TransitionTo(IState<T> newState)
        {
            if (_isInitialized == false)
                return;

            if (newState == null)
                throw new NullReferenceException("State can't be a Null Reference");

            if (CurrentState == newState)
                throw new Exception("New State shouldn't be equated with Current.");


            PreviousState = CurrentState; 

            CurrentState?.OnExit();
            EnterToState(newState);
        }

        public void WaybackState()
        {
            if (_isInitialized == false)
                return;

            CurrentState?.OnExit();
            EnterToState(PreviousState);
        }

        private void EnterToState(IState<T> state)
        {
            state.Init(_context, this);
            CurrentState = state;
            CurrentState?.OnEnter();
        }

        public void Dispose()
        {
            Exit();
            _context = default;
            _isInitialized = false;
            CurrentState = null;
            PreviousState = null;
        }
    }
}
