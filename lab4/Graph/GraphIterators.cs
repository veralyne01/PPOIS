using System.Collections;

namespace GeneralizedProgramming
{
    internal interface IGraphOwner
    {
        int Version { get; }
    }
    public abstract class GraphIteratorBase<TItem> : IEnumerator<TItem>
    {
        private readonly List<TItem> _items;
        private readonly int _version;
        private int _index = -1;

        internal IGraphOwner Owner { get; }

        internal GraphIteratorBase(IGraphOwner owner, List<TItem> items)
        {
            Owner = owner;
            _items = items;
            _version = owner.Version;
        }

        public bool IsValid => _version == Owner.Version;

        public bool HasCurrent => IsValid && _index >= 0 && _index < _items.Count;

        public TItem Current
        {
            get
            {
                EnsureValid();
                if (_index < 0 || _index >= _items.Count)
                    throw new InvalidIteratorException("Iterator failed.");
                return _items[_index];
            }
        }

        object? IEnumerator.Current => Current;

        public bool MoveNext()
        {
            EnsureValid();
            if (_index < _items.Count) _index++;
            return _index < _items.Count;
        }

        public bool MovePrev()
        {
            EnsureValid();
            if (_index >= 0) _index--;
            return _index >= 0;
        }

        public void Reset()
        {
            EnsureValid();
            _index = -1;
        }

        public void Dispose() { }

        private void EnsureValid()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");
        }
    }

    public sealed class GraphIterator<TItem> : GraphIteratorBase<TItem>
    {
        internal GraphIterator(IGraphOwner owner, List<TItem> items) : base(owner, items) { }
    }

    public sealed class ConstGraphIterator<TItem> : GraphIteratorBase<TItem>
    {
        internal ConstGraphIterator(IGraphOwner owner, List<TItem> items) : base(owner, items) { }
    }

    public static class GraphAlgorithms
    {
        public static void ForEach<TItem>(GraphIteratorBase<TItem> iterator, Action<TItem> action)
        {
            if (iterator == null) throw new ArgumentNullException(nameof(iterator));
            if (action == null) throw new ArgumentNullException(nameof(action));

            while (iterator.MoveNext())
                action(iterator.Current);
        }
    }

    public sealed class ReverseGraphIterator<TItem> : GraphIteratorBase<TItem>
    {
        private readonly List<TItem> _items;
        private int _reverseIndex;

        internal ReverseGraphIterator(IGraphOwner owner, List<TItem> items)
            : base(owner, items)
        {
            _items = items;
            _reverseIndex = items.Count;
        }

        public new TItem Current
        {
            get
            {
                if (!IsValid)
                    throw new InvalidIteratorException("Iterator is not valid anymore");

                if (_reverseIndex < 0 || _reverseIndex >= _items.Count)
                    throw new InvalidIteratorException("Iterator failed.");

                return _items[_reverseIndex];
            }
        }

        public new bool MoveNext()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            _reverseIndex--;

            return _reverseIndex >= 0;
        }

        public new bool MovePrev()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            if (_reverseIndex < _items.Count)
                _reverseIndex++;

            return _reverseIndex < _items.Count;
        }

        public new void Reset()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            _reverseIndex = _items.Count;
        }
    }

    public sealed class ConstReverseGraphIterator<TItem> : GraphIteratorBase<TItem>
    {
        private readonly List<TItem> _items;
        private int _reverseIndex;

        internal ConstReverseGraphIterator(IGraphOwner owner, List<TItem> items)
            : base(owner, items)
        {
            _items = items;
            _reverseIndex = items.Count;
        }

        public new TItem Current
        {
            get
            {
                if (!IsValid)
                    throw new InvalidIteratorException("Iterator is not valid anymore");

                if (_reverseIndex < 0 || _reverseIndex >= _items.Count)
                    throw new InvalidIteratorException("Iterator failed.");

                return _items[_reverseIndex];
            }
        }

        public new bool MoveNext()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            _reverseIndex--;

            return _reverseIndex >= 0;
        }

        public new bool MovePrev()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            if (_reverseIndex < _items.Count)
                _reverseIndex++;

            return _reverseIndex < _items.Count;
        }

        public new void Reset()
        {
            if (!IsValid)
                throw new InvalidIteratorException("Iterator is not valid anymore");

            _reverseIndex = _items.Count;
        }
    }
}