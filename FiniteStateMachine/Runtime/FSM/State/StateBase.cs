namespace FiniteStateMachine
{
    public abstract class StateBase<T> : IState<T> where T : struct, IContext
    {
        protected T Context { get; private set; }
        protected IFiniteStateMachineRequest<T> FSM { get; private set; }


        void IState<T>.Init(T context, IFiniteStateMachineRequest<T> fsm)
        {
            Context = context;
            FSM = fsm;
        }

        public abstract void OnEnter();
        public abstract void OnExit();
        public virtual void OnTick(float dt) { }
        public virtual void OnFixedTick() { }
    }
}
