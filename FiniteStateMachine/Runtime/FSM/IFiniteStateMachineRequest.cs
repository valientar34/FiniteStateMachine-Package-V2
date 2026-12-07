namespace FiniteStateMachine
{
    public interface IFiniteStateMachineRequest<T> where T : struct, IContext
    {
        public void TransitionTo(IState<T> newState);
        public void WaybackState();
    }
}
