using System;
using System.Collections.Generic;

namespace FiniteStateMachine
{
    public sealed partial class Blackboard
    {
        public event Action<Type, string, object> OnChanged;
        private readonly Dictionary<Key, object> _data = new();


        public T Get<T>(string name = "")
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;

            var key = new Key(typeof(T), name);

            if (_data.TryGetValue(key, out var value) && value is T typedValue)
                return typedValue;
            
            return default;
        }

        public void Set<T> (T value, string name = "")
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;
            
            var key = new Key(typeof(T), name);

            _data[key] = value;
            OnChanged?.Invoke(typeof(T), name, value);
        }

        public void Remove<T>(string name = "")
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;

            var key = new Key(typeof(T), name);


            if (_data.Remove(key))
                OnChanged?.Invoke(typeof(T), name, null);
            else
                throw new NullReferenceException("Trying to remove for not existing key :: " + name);
        }
    }
}
