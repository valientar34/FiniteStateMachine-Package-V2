using FiniteStateMachine.Events;

namespace FiniteStateMachine
{
    public interface IContext
    {
        public Blackboard Blackboard { get; }
        public EventBus EventBus { get; }
    }
}
