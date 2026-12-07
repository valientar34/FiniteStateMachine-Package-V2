using System;
using System.Collections.Generic;

namespace FiniteStateMachine.Events
{
    public sealed partial class EventBus
    {
        private readonly Dictionary<string, List<CallbackWithPriority>> _callbacks = new();


        public void Subscribe<T>(Action<T> callback, string name = "", int priority = 0)
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;

            if (!_callbacks.TryGetValue(name, out var list))
            {
                list = new List<CallbackWithPriority>();
                _callbacks.Add(name, list);
            }

            list.Add(new CallbackWithPriority(priority, callback));
            list.Sort((a, b) => b.Priority.CompareTo(a.Priority));
        }

        public void UnSubscribe<T>(Action<T> callback, string name = "")
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;

            if (_callbacks.TryGetValue(name, out var list))
            {
                int index = list.FindIndex(x => x.Callback.Equals(callback));

                if (index != -1)
                {
                    list.RemoveAt(index);
                }
            }
            else
            {
                throw new NullReferenceException("Trying to unsubscribe for not existing key :: " + name);
            }
        }

        public void Invoke<T>(T signal, string name = "")
        {
            if (string.IsNullOrEmpty(name))
                name = typeof(T).Name;

            if (_callbacks.TryGetValue(name, out var list))
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    var callback = list[i].Callback as Action<T>;
                    callback?.Invoke(signal);
                }
            }
        }

    }
}
