namespace FiniteStateMachine.Events
{
    public sealed partial class EventBus
    {
        readonly struct CallbackWithPriority
        {
            public readonly int Priority;
            public readonly object Callback;


            public CallbackWithPriority(int priority, object callback)
            {
                Priority = priority;
                Callback = callback;
            }
        }
    }
}
