namespace FiniteStateMachine
{
    public sealed class DataHolder<T> where T : struct
    {
        private T _data;


        public DataHolder() => _data = new();
        public DataHolder(ref T data) => _data = data;


        public ref T RefRW => ref _data;
        public ref readonly T RefRO => ref _data;
    }
}
