using FiniteStateMachine.Events;
using UnityEngine;

namespace FiniteStateMachine
{
    public class Character<T> : MonoBehaviour, ICharacter where T : struct, IContext
    {
        public EventBus EventBus { get; } = new();
        protected Blackboard Blackboard { get; } = new();
        protected FiniteStateMachine<T> FSM { get; } = new();
    }
}

