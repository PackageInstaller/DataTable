namespace ET
{
	public sealed class IndexedList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		private interface IInnerIndex
		{
			void Add(T item);

			void Remove(T item);

			void Replace(T oldItem, T newItem);

			void Clear();
		}

		private sealed class UniqueIndex<TKey> : IUniqueIndex<T, TKey>, IInnerIndex
		{
			private readonly IndexTag<T, TKey> _tag;

			private readonly Dictionary<TKey, T> _map;

			public int Count => _map.Count;

			public IEqualityComparer<TKey> Comparer => _map.Comparer;

			public T this[TKey key]
			{
				get
				{
					if (key == null)
					{
						throw new ArgumentNullException("key");
					}
					if (!_map.TryGetValue(key, out var value))
					{
						throw new KeyNotFoundException();
					}
					return value;
				}
			}

			public UniqueIndex(IndexTag<T, TKey> tag, IEqualityComparer<TKey> comparer)
			{
				_tag = tag;
				_map = new Dictionary<TKey, T>(comparer);
			}

			public bool Contains(TKey key)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return _map.ContainsKey(key);
			}

			public bool TryGet(TKey key, out T value)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return _map.TryGetValue(key, out value);
			}

			public void Add(T item)
			{
				TKey key = _tag.GetKey(item);
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				_map.Add(key, item);
			}

			public void Remove(T item)
			{
				TKey key = _tag.GetKey(item);
				if (key != null)
				{
					_map.Remove(key);
				}
			}

			public void Replace(T oldItem, T newItem)
			{
				TKey key = _tag.GetKey(newItem);
				if (key == null)
				{
					throw new ArgumentNullException("newKey");
				}
				TKey key2 = _tag.GetKey(oldItem);
				if (_map.Comparer.Equals(key2, key))
				{
					_map[key] = newItem;
					return;
				}
				if (_map.ContainsKey(key))
				{
					throw new ArgumentException("Duplicate key");
				}
				if (key2 != null)
				{
					_map.Remove(key2);
				}
				_map.Add(key, newItem);
			}

			public void Clear()
			{
				_map.Clear();
			}
		}

		private sealed class GroupIndex<TKey> : IGroupIndex<T, TKey>, IInnerIndex
		{
			private readonly IndexTag<T, TKey> _tag;

			private readonly Dictionary<TKey, List<T>> _map;

			private int _valueCount;

			public int Count => _map.Count;

			public int ValueCount => _valueCount;

			public IEqualityComparer<TKey> Comparer => _map.Comparer;

			public IReadOnlyList<T> this[TKey key]
			{
				get
				{
					if (key == null)
					{
						throw new ArgumentNullException("key");
					}
					if (!_map.TryGetValue(key, out var value))
					{
						throw new KeyNotFoundException();
					}
					return value;
				}
			}

			public GroupIndex(IndexTag<T, TKey> tag, IEqualityComparer<TKey> comparer)
			{
				_tag = tag;
				_map = new Dictionary<TKey, List<T>>(comparer);
			}

			public bool Contains(TKey key)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return _map.ContainsKey(key);
			}

			public bool TryGet(TKey key, out IReadOnlyList<T> values)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				if (_map.TryGetValue(key, out var value))
				{
					values = value;
					return true;
				}
				values = Array.Empty<T>();
				return false;
			}

			public void Add(T item)
			{
				TKey key = _tag.GetKey(item);
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				if (!_map.TryGetValue(key, out var value))
				{
					value = new List<T>();
					_map.Add(key, value);
				}
				value.Add(item);
				_valueCount++;
			}

			public void Remove(T item)
			{
				TKey key = _tag.GetKey(item);
				if (key != null && _map.TryGetValue(key, out var value) && value.Remove(item))
				{
					_valueCount--;
					if (value.Count == 0)
					{
						_map.Remove(key);
					}
				}
			}

			public void Replace(T oldItem, T newItem)
			{
				Remove(oldItem);
				Add(newItem);
			}

			public void Clear()
			{
				_map.Clear();
				_valueCount = 0;
			}
		}

		private readonly List<T> _items;

		private readonly Dictionary<Type, IInnerIndex> _indexes;

		public int Count => _items.Count;

		public int IndexCount => _indexes.Count;

		public T this[int index]
		{
			get
			{
				return _items[index];
			}
			set
			{
				if (index < 0 || index >= _items.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				T oldItem = _items[index];
				ReplaceInIndexes(oldItem, value);
				_items[index] = value;
			}
		}

		bool ICollection<T>.IsReadOnly => false;

		public IndexedList()
		{
			_items = new List<T>();
			_indexes = new Dictionary<Type, IInnerIndex>();
		}

		public IndexedList(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			_items = new List<T>(capacity);
			_indexes = new Dictionary<Type, IInnerIndex>();
		}

		public IndexedList(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			_items = new List<T>(collection);
			_indexes = new Dictionary<Type, IInnerIndex>();
		}

		public bool ContainsIndex<TTag, TKey>() where TTag : IndexTag<T, TKey>, new()
		{
			return _indexes.ContainsKey(typeof(TTag));
		}

		public IUniqueIndex<T, TKey> GetUniqueIndex<TTag, TKey>() where TTag : IndexTag<T, TKey>, new()
		{
			Type typeFromHandle = typeof(TTag);
			if (!_indexes.TryGetValue(typeFromHandle, out var value))
			{
				throw new KeyNotFoundException();
			}
			return (value as UniqueIndex<TKey>) ?? throw new ArgumentException("Type not match");
		}

		public IGroupIndex<T, TKey> GetGroupIndex<TTag, TKey>() where TTag : IndexTag<T, TKey>, new()
		{
			Type typeFromHandle = typeof(TTag);
			if (!_indexes.TryGetValue(typeFromHandle, out var value))
			{
				throw new KeyNotFoundException();
			}
			return (value as GroupIndex<TKey>) ?? throw new ArgumentException("Type not match");
		}

		public IUniqueIndex<T, TKey> AddUniqueIndex<TTag, TKey>(IEqualityComparer<TKey> comparer = null) where TTag : IndexTag<T, TKey>, new()
		{
			Type typeFromHandle = typeof(TTag);
			if (_indexes.ContainsKey(typeFromHandle))
			{
				throw new ArgumentException("Duplicate key");
			}
			UniqueIndex<TKey> uniqueIndex = new UniqueIndex<TKey>(new TTag(), comparer ?? EqualityComparer<TKey>.Default);
			foreach (T item in _items)
			{
				uniqueIndex.Add(item);
			}
			_indexes.Add(typeFromHandle, uniqueIndex);
			return uniqueIndex;
		}

		public IGroupIndex<T, TKey> AddGroupIndex<TTag, TKey>(IEqualityComparer<TKey> comparer = null) where TTag : IndexTag<T, TKey>, new()
		{
			Type typeFromHandle = typeof(TTag);
			if (_indexes.ContainsKey(typeFromHandle))
			{
				throw new ArgumentException("Duplicate key");
			}
			GroupIndex<TKey> groupIndex = new GroupIndex<TKey>(new TTag(), comparer ?? EqualityComparer<TKey>.Default);
			foreach (T item in _items)
			{
				groupIndex.Add(item);
			}
			_indexes.Add(typeFromHandle, groupIndex);
			return groupIndex;
		}

		public bool RemoveIndex<TTag, TKey>() where TTag : IndexTag<T, TKey>, new()
		{
			return _indexes.Remove(typeof(TTag));
		}

		public bool Contains(T item)
		{
			return _items.Contains(item);
		}

		public void Add(T item)
		{
			AddToIndexes(item);
			_items.Add(item);
		}

		public bool Remove(T item)
		{
			int num = _items.IndexOf(item);
			if (num < 0)
			{
				return false;
			}
			RemoveAt(num);
			return true;
		}

		public int IndexOf(T item)
		{
			return _items.IndexOf(item);
		}

		public void Insert(int index, T item)
		{
			if (index < 0 || index > _items.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			AddToIndexes(item);
			_items.Insert(index, item);
		}

		public void RemoveAt(int index)
		{
			T item = _items[index];
			RemoveFromIndexes(item);
			_items.RemoveAt(index);
		}

		public void Clear()
		{
			foreach (IInnerIndex value in _indexes.Values)
			{
				value.Clear();
			}
			_items.Clear();
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_items.CopyTo(array, arrayIndex);
		}

		private void AddToIndexes(T item)
		{
			int num = 0;
			try
			{
				foreach (IInnerIndex value in _indexes.Values)
				{
					value.Add(item);
					num++;
				}
			}
			catch
			{
				int num2 = 0;
				foreach (IInnerIndex value2 in _indexes.Values)
				{
					if (num2 < num)
					{
						value2.Remove(item);
						num2++;
						continue;
					}
					break;
				}
				throw;
			}
		}

		private void RemoveFromIndexes(T item)
		{
			foreach (IInnerIndex value in _indexes.Values)
			{
				value.Remove(item);
			}
		}

		private void ReplaceInIndexes(T oldItem, T newItem)
		{
			int num = 0;
			try
			{
				foreach (IInnerIndex value in _indexes.Values)
				{
					value.Replace(oldItem, newItem);
					num++;
				}
			}
			catch
			{
				int num2 = 0;
				foreach (IInnerIndex value2 in _indexes.Values)
				{
					if (num2 < num)
					{
						value2.Replace(newItem, oldItem);
						num2++;
						continue;
					}
					break;
				}
				throw;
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
