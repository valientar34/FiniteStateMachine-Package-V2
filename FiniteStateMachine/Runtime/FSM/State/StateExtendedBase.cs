namespace FiniteStateMachine
{
    public abstract class StateExtendedBase<T> : StateBase<T> where T : struct, IContext
    {
        protected FiniteStateMachine<T> SubFSM { get; } = new();
    }
}
