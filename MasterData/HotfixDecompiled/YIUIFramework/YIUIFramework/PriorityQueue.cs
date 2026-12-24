namespace YIUIFramework
{
	public sealed class PriorityQueue<T> : IEnumerable<T>, IEnumerable
	{
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private readonly T[] heap;

			private readonly int count;

			private int index;

			public T Current => heap[index];

			object IEnumerator.Current => Current;

			internal Enumerator(T[] heap, int count)
			{
				this.heap = heap;
				this.count = count;
				index = -1;
			}

			public void Dispose()
			{
			}

			public void Reset()
			{
				index = -1;
			}

			public bool MoveNext()
			{
				if (index <= count)
				{
					return ++index < count;
				}
				return false;
			}
		}

		private IComparer<T> comparer;

		private T[] heap;

		private HashSet<T> fastFinder = new HashSet<T>();

		public int Count { get; private set; }

		public T this[int index] => heap[index];

		public PriorityQueue()
			: this((IComparer<T>)null)
		{
		}

		public PriorityQueue(int capacity)
			: this(capacity, (IComparer<T>)null)
		{
		}

		public PriorityQueue(IComparer<T> comparer)
			: this(16, comparer)
		{
		}

		public PriorityQueue(int capacity, IComparer<T> comparer)
		{
			IComparer<T> comparer2;
			if (comparer != null)
			{
				comparer2 = comparer;
			}
			else
			{
				IComparer<T> comparer3 = Comparer<T>.Default;
				comparer2 = comparer3;
			}
			this.comparer = comparer2;
			heap = new T[capacity];
		}

		public bool Contains(T v)
		{
			return fastFinder.Contains(v);
		}

		public IEnumerator<T> GetEnumerator()
		{
			return new Enumerator(heap, Count);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Clear()
		{
			Count = 0;
			fastFinder.Clear();
		}

		public void Push(T v)
		{
			if (Count >= heap.Length)
			{
				Array.Resize(ref heap, Count * 2);
			}
			heap[Count] = v;
			SiftUp(Count++);
			fastFinder.Add(v);
		}

		public T Pop()
		{
			T val = Top();
			heap[0] = heap[--Count];
			if (Count > 0)
			{
				SiftDown(0);
			}
			fastFinder.Remove(val);
			return val;
		}

		public T Top()
		{
			if (Count > 0)
			{
				return heap[0];
			}
			throw new InvalidOperationException("The PriorityQueue is empty.");
		}

		private void SiftUp(int n)
		{
			T val = heap[n];
			int num = n / 2;
			while (n > 0 && comparer.Compare(val, heap[num]) > 0)
			{
				heap[n] = heap[num];
				n = num;
				num /= 2;
			}
			heap[n] = val;
		}

		private void SiftDown(int n)
		{
			T val = heap[n];
			for (int num = n * 2; num < Count; num *= 2)
			{
				if (num + 1 < Count && comparer.Compare(heap[num + 1], heap[num]) > 0)
				{
					num++;
				}
				if (comparer.Compare(val, heap[num]) >= 0)
				{
					break;
				}
				heap[n] = heap[num];
				n = num;
			}
			heap[n] = val;
		}
	}
}
