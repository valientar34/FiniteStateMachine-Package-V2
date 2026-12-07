using System;

namespace FiniteStateMachine
{
    public sealed partial class Blackboard
    {
        readonly struct Key
        {
            public readonly Type Type;
            public readonly string Name;


            public Key(Type type, string name)
            {
                Type = type;
                Name = name;
            }
        }
    }
}
