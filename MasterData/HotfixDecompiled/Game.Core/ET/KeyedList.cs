namespace ET
{
	public sealed class KeyedList<T, TKey> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T> where TKey : notnull
	{
		private readonly Func<T, TKey> _keySelector;

		private readonly List<T> _items;

		private readonly Dictionary<TKey, int> _indexMap;

		public int Count => _items.Count;

		public IEqualityComparer<TKey> Comparer => _indexMap.Comparer;

		public T this[int index]
		{
			get
			{
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index >= _items.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return _items[index];
			}
			set
			{
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index >= _items.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				TKey val = ExtractKey(_items[index]);
				TKey val2 = ExtractKey(value);
				if (!Comparer.Equals(val, val2))
				{
					if (_indexMap.ContainsKey(val2))
					{
						throw new ArgumentException("Key already exist", "newKey");
					}
					_indexMap.Remove(val);
					_indexMap[val2] = index;
				}
				_items[index] = value;
			}
		}

		bool ICollection<T>.IsReadOnly => false;

		public KeyedList(Func<T, TKey> keySelector, int capacity)
			: this(keySelector, capacity, (IEqualityComparer<TKey>)null)
		{
		}

		public KeyedList(Func<T, TKey> keySelector, IEqualityComparer<TKey> comparer)
			: this(keySelector, 0, comparer)
		{
		}

		public KeyedList(Func<T, TKey> keySelector, int capacity = 0, IEqualityComparer<TKey> comparer = null)
		{
			if (keySelector == null)
			{
				throw new ArgumentNullException("keySelector");
			}
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			_keySelector = keySelector;
			_items = new List<T>(capacity);
			_indexMap = new Dictionary<TKey, int>(capacity, comparer);
		}

		public KeyedList(Func<T, TKey> keySelector, IEnumerable<T> collection, IEqualityComparer<TKey> comparer = null)
			: this(keySelector, (collection as ICollection<T>)?.Count ?? 0, comparer)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		public bool ContainsKey(TKey key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return _indexMap.ContainsKey(key);
		}

		public int IndexOfKey(TKey key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return _indexMap.GetValueOrDefault(key, -1);
		}

		public bool TryGetValue(TKey key, out T value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (_indexMap.TryGetValue(key, out var value2))
			{
				value = _items[value2];
				return true;
			}
			value = default;
			return false;
		}

		public bool Contains(T item)
		{
			return IndexOf(item) >= 0;
		}

		public void Add(T item)
		{
			TKey key = ExtractKey(item);
			if (_indexMap.ContainsKey(key))
			{
				throw new ArgumentException("Key already exist", "key");
			}
			_indexMap[key] = _items.Count;
			_items.Add(item);
		}

		public void AddRange(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		public bool Remove(T item)
		{
			int num = IndexOf(item);
			if (num < 0)
			{
				return false;
			}
			InnerRemoveAt(num);
			return true;
		}

		public int RemoveAll(Predicate<T> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			int num = _items.RemoveAll(predicate);
			if (num > 0)
			{
				ReindexAll();
			}
			return num;
		}

		public int IndexOf(T item)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < _items.Count; i++)
			{
				if (equalityComparer.Equals(_items[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		public void Insert(int index, T item)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index > _items.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			TKey key = ExtractKey(item);
			if (_indexMap.ContainsKey(key))
			{
				throw new ArgumentException("Key already exist", "key");
			}
			_items.Insert(index, item);
			_indexMap[key] = index;
			for (int i = index + 1; i < _items.Count; i++)
			{
				_indexMap[ExtractKey(_items[i])] = i;
			}
		}

		public void RemoveAt(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index >= _items.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InnerRemoveAt(index);
		}

		public void Clear()
		{
			_items.Clear();
			_indexMap.Clear();
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_items.CopyTo(array, arrayIndex);
		}

		public void Reverse()
		{
			Reverse(0, _items.Count);
		}

		public void Reverse(int index, int count)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (_items.Count - index < count)
			{
				throw new ArgumentException("List count is not enough", "_items");
			}
			_items.Reverse(index, count);
			ReindexRange(index, count);
		}

		public void Sort()
		{
			Sort(0, _items.Count, null);
		}

		public void Sort(IComparer<T> comparer)
		{
			Sort(0, _items.Count, comparer);
		}

		public void Sort(int index, int count, IComparer<T> comparer)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (_items.Count - index < count)
			{
				throw new ArgumentException("List count is not enough", "_items");
			}
			_items.Sort(index, count, comparer);
			ReindexRange(index, count);
		}

		public T[] ToArray()
		{
			return _items.ToArray();
		}

		private TKey ExtractKey(T item)
		{
			return _keySelector(item) ?? throw new ArgumentNullException("key");
		}

		private void InnerRemoveAt(int index)
		{
			TKey key = ExtractKey(_items[index]);
			_items.RemoveAt(index);
			_indexMap.Remove(key);
			for (int i = index; i < _items.Count; i++)
			{
				_indexMap[ExtractKey(_items[i])] = i;
			}
		}

		private void ReindexRange(int index, int count)
		{
			for (int i = index; i < index + count; i++)
			{
				_indexMap[ExtractKey(_items[i])] = i;
			}
		}

		private void ReindexAll()
		{
			_indexMap.Clear();
			for (int i = 0; i < _items.Count; i++)
			{
				_indexMap[ExtractKey(_items[i])] = i;
			}
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return _items.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _items.GetEnumerator();
		}
	}
}
