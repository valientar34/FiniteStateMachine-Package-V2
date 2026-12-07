namespace FiniteStateMachine
{
    public interface IState<T> where T : struct, IContext
    {
        public void Init(T context, IFiniteStateMachineRequest<T> stateController);
        public void OnEnter();
        public void OnExit();
        public void OnTick(float dt);
        public void OnFixedTick();

    }
}
