namespace ET
{
	public class MaxBinaryHeap<T> : IBinaryHeap<T>, IEnumerable<T>, IEnumerable
	{
		private readonly List<T> _items;

		private readonly IComparer<T> _comparer;

		public int Count => _items.Count;

		public bool IsEmpty => _items.Count == 0;

		public IComparer<T> Comparer => _comparer;

		public MaxBinaryHeap()
			: this((IEnumerable<T>)new List<T>(), (IComparer<T>)null)
		{
		}

		public MaxBinaryHeap(IComparer<T> comparer)
			: this((IEnumerable<T>)new List<T>(), comparer)
		{
		}

		public MaxBinaryHeap(IEnumerable<T> collection, IComparer<T> comparer = null)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			_items = collection.ToList();
			_comparer = comparer ?? Comparer<T>.Default;
			Heapify();
		}

		public T Peek()
		{
			if (_items.Count == 0)
			{
				throw new InvalidOperationException("Can not peek element from empty heap");
			}
			return _items[0];
		}

		public bool TryPeek(out T item)
		{
			item = default;
			if (_items.Count == 0)
			{
				return false;
			}
			item = _items[0];
			return true;
		}

		public T Pop()
		{
			if (_items.Count == 0)
			{
				throw new InvalidOperationException("Can not pop element from empty heap");
			}
			return RemoveRootNode();
		}

		public bool TryPop(out T item)
		{
			item = default;
			if (_items.Count == 0)
			{
				return false;
			}
			item = RemoveRootNode();
			return true;
		}

		public void Push(T item)
		{
			_items.Add(item);
			SiftUp(_items.Count - 1);
		}

		public void PushRange(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			_items.AddRange(collection);
			Heapify();
		}

		public T PushPop(T item)
		{
			T val = _items[0];
			if (_comparer.Compare(item, val) >= 0)
			{
				return item;
			}
			_items[0] = item;
			SiftDown(0);
			return val;
		}

		public T PopPush(T item)
		{
			if (_items.Count == 0)
			{
				throw new InvalidOperationException("Can not pop element from empty heap");
			}
			T val = _items[0];
			if (_comparer.Compare(item, val) >= 0)
			{
				_items[0] = item;
				return val;
			}
			_items[0] = item;
			SiftDown(0);
			return val;
		}

		public void Clear()
		{
			_items.Clear();
		}

		public void Rebuild()
		{
			Heapify();
		}

		public bool Contains(T item)
		{
			return _items.Contains(item);
		}

		public bool Contains(Func<T, bool> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			return _items.Exists((T x) => predicate(x));
		}

		public bool TryGet(Func<T, bool> predicate, out T element)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			element = default;
			if (_items.Count == 0)
			{
				return false;
			}
			foreach (T item in _items)
			{
				if (predicate(item))
				{
					element = item;
					return true;
				}
			}
			return false;
		}

		public bool TryGetAll(Func<T, bool> predicate, out IList<T> elements)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			elements = new List<T>();
			if (_items.Count == 0)
			{
				return false;
			}
			foreach (T item in _items)
			{
				if (predicate(item))
				{
					elements.Add(item);
				}
			}
			return elements.Count > 0;
		}

		public bool Remove(T item)
		{
			bool flag = _items.Remove(item);
			if (flag)
			{
				Heapify();
			}
			return flag;
		}

		public int RemoveAll(Func<T, bool> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			int num = _items.RemoveAll((T x) => predicate(x));
			if (num > 0)
			{
				Heapify();
			}
			return num;
		}

		public T[] ToArray()
		{
			return _items.ToArray();
		}

		public IEnumerator<T> GetEnumerator()
		{
			MaxBinaryHeap<T> clone = new MaxBinaryHeap<T>(_items, _comparer);
			while (clone._items.Count > 0)
			{
				yield return clone.RemoveRootNode();
			}
		}

		private void Heapify()
		{
			if (_items.Count > 1)
			{
				for (int num = (_items.Count - 1) / 2; num >= 0; num--)
				{
					SiftDown(num);
				}
			}
		}

		private void SiftUp(int start)
		{
			int num = start;
			int num2 = (num - 1) / 2;
			while (num > 0 && _comparer.Compare(_items[num], _items[num2]) > 0)
			{
				Swap(_items, num2, num);
				num = num2;
				num2 = (num - 1) / 2;
			}
		}

		private void SiftDown(int start)
		{
			int num = start;
			int num2 = num * 2 + 1;
			int num3 = num * 2 + 2;
			while (num2 < _items.Count)
			{
				int num4 = num;
				if (num2 < _items.Count && _comparer.Compare(_items[num2], _items[num4]) > 0)
				{
					num4 = num2;
				}
				if (num3 < _items.Count && _comparer.Compare(_items[num3], _items[num4]) > 0)
				{
					num4 = num3;
				}
				if (num4 != num)
				{
					Swap(_items, num, num4);
					num = num4;
					num2 = num * 2 + 1;
					num3 = num * 2 + 2;
					continue;
				}
				break;
			}
		}

		private T RemoveRootNode()
		{
			int num = 0;
			int num2 = _items.Count - 1;
			Swap(_items, num, num2);
			T result = _items[num2];
			_items.RemoveAt(num2);
			SiftDown(num);
			return result;
		}

		private static void Swap(IList<T> collection, int lhs, int rhs)
		{
			if (collection != null)
			{
				int count = collection.Count;
				if (lhs >= 0 && lhs < count && rhs >= 0 && rhs < count && lhs != rhs)
				{
					T val = collection[rhs];
					T val2 = collection[lhs];
					T val3 = (collection[lhs] = val);
					val3 = (collection[rhs] = val2);
				}
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
