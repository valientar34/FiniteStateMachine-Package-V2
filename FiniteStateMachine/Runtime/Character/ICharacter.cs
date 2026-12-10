using FiniteStateMachine.Events;

namespace FiniteStateMachine
{
    public interface ICharacter
    {
        public EventBus EventBus { get; }
    }
}

