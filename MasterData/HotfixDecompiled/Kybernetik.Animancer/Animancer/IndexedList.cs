namespace Animancer
{
	public class IndexedList<TItem, TIndexer> : IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable, IReadOnlyIndexedList<TItem>, IReadOnlyList<TItem>, IReadOnlyCollection<TItem>, ICollection where TItem : class where TIndexer : IIndexer<TItem>
	{
		private const string SingleUse = "Each item can only be used in one IndexedList at a time.";

		private const string NotFound = "The specified item does not exist in this IndexedList.";

		public const int NotInList = -1;

		public static int DefaultCapacity = 16;

		public TIndexer Indexer;

		private TItem[] _Items;

		public int Count { get; private set; }

		public int Capacity
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Items.Length;
			}
			set
			{
				if (value < Count)
				{
					throw new ArgumentOutOfRangeException("Count", "Capacity can't be less than Count. Excess items must be removed before the Capacity can be reduced.");
				}
				Array.Resize(ref _Items, value);
			}
		}

		public TItem this[int index]
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Items[index];
			}
			set
			{
				if (Indexer.GetIndex(value) != -1)
				{
					throw new ArgumentException("Each item can only be used in one IndexedList at a time.");
				}
				ref TIndexer indexer = ref Indexer;
				TItem item = _Items[index];
				indexer.ClearIndex(item);
				Indexer.SetIndex(value, index);
				_Items[index] = value;
			}
		}

		bool ICollection<TItem>.IsReadOnly
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return false;
			}
		}

		bool ICollection.IsSynchronized
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Items.IsSynchronized;
			}
		}

		object ICollection.SyncRoot
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Items.SyncRoot;
			}
		}

		public int CurrentIndex { get; private set; } = -1;

		public TItem Current
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Items[CurrentIndex];
			}
		}

		public bool IsEnumerating
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return CurrentIndex != -1;
			}
		}

		public IndexedList(TIndexer indexer = default(TIndexer))
		{
			Indexer = indexer;
			_Items = Array.Empty<TItem>();
		}

		public IndexedList(int capacity, TIndexer indexer = default(TIndexer))
		{
			Indexer = indexer;
			_Items = new TItem[capacity];
		}

		public bool Contains(TItem item)
		{
			if (item != null)
			{
				return Contains(item, Indexer.GetIndex(item));
			}
			return false;
		}

		public bool Contains(TItem item, int index)
		{
			if ((uint)index < (uint)Count)
			{
				return _Items[index] == item;
			}
			return false;
		}

		public int IndexOf(TItem item)
		{
			if (item == null)
			{
				return -1;
			}
			int index = Indexer.GetIndex(item);
			if (Contains(item, index))
			{
				return index;
			}
			return -1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void CopyTo(TItem[] array, int index)
		{
			_Items.CopyTo(array, index);
		}

		[MethodImpl((MethodImplOptions)256)]
		void ICollection.CopyTo(Array array, int index)
		{
			_Items.CopyTo(array, index);
		}

		[MethodImpl((MethodImplOptions)256)]
		void ICollection<TItem>.Add(TItem item)
		{
			Add(item);
		}

		public bool Add(TItem item)
		{
			int index = Indexer.GetIndex(item);
			if (index != -1)
			{
				if (_Items[index] == item)
				{
					return false;
				}
				throw new ArgumentException("Each item can only be used in one IndexedList at a time.");
			}
			ref TIndexer indexer = ref Indexer;
			int count = Count;
			indexer.SetIndex(item, count);
			InternalAdd(item);
			return true;
		}

		public void Insert(int index, TItem item)
		{
			if (index >= Count)
			{
				Add(item);
				return;
			}
			TItem item2 = _Items[index];
			Indexer.SetIndex(item, index);
			ref TIndexer indexer = ref Indexer;
			int count = Count;
			indexer.SetIndex(item2, count);
			_Items[index] = item;
			InternalAdd(item2);
		}

		private void InternalAdd(TItem item)
		{
			int count = Count;
			int capacity = Capacity;
			if (count == capacity)
			{
				if (capacity == 0)
				{
					_Items = new TItem[DefaultCapacity];
				}
				else
				{
					capacity *= 2;
					if (capacity < DefaultCapacity)
					{
						capacity = DefaultCapacity;
					}
					TItem[] array = new TItem[capacity];
					Array.Copy(_Items, 0, array, 0, count);
					_Items = array;
				}
			}
			_Items[count] = item;
			Count = count + 1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void RemoveAt(int index)
		{
			RemoveAt(index, _Items[index]);
		}

		private void RemoveAt(int index, TItem item)
		{
			int num = Count - 1;
			if (CurrentIndex > index)
			{
				CurrentIndex--;
				if (CurrentIndex > index)
				{
					TItem val = _Items[num];
					TItem val2 = _Items[CurrentIndex];
					_Items[CurrentIndex] = val;
					_Items[index] = val2;
					_Items[num] = null;
					Count--;
					Indexer.ClearIndex(item);
					Indexer.SetIndex(val2, index);
					ref TIndexer indexer = ref Indexer;
					int currentIndex = CurrentIndex;
					indexer.SetIndex(val, currentIndex);
					return;
				}
			}
			if (num > index)
			{
				TItem val3 = _Items[num];
				_Items[index] = val3;
				_Items[num] = null;
				Count--;
				Indexer.ClearIndex(item);
				Indexer.SetIndex(val3, index);
			}
			else
			{
				_Items[num] = null;
				Count--;
				Indexer.ClearIndex(item);
			}
		}

		public bool Remove(TItem item)
		{
			int index = Indexer.GetIndex(item);
			if (!Contains(item, index))
			{
				return false;
			}
			RemoveAt(index, item);
			return true;
		}

		public void Clear()
		{
			for (int num = Count - 1; num >= 0; num--)
			{
				ref TIndexer indexer = ref Indexer;
				TItem item = _Items[num];
				indexer.ClearIndex(item);
			}
			Array.Clear(_Items, 0, Count);
			Count = 0;
			CurrentIndex = -1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void BeginEnumeraton()
		{
			if (IsEnumerating)
			{
				throw new InvalidOperationException(GetType().Name + "<" + typeof(TItem).Name + "> was already enumerating. Recursive enumeration is not supported.");
			}
			CurrentIndex = Count;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool TryEnumerateNext()
		{
			return --CurrentIndex >= 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void CancelEnumeration()
		{
			CurrentIndex = -1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public FastEnumerator<TItem> GetEnumerator()
		{
			return new FastEnumerator<TItem>(_Items, Count);
		}

		[MethodImpl((MethodImplOptions)256)]
		IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
		{
			return GetEnumerator();
		}

		[MethodImpl((MethodImplOptions)256)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		[Conditional("DEBUG_INDEXED_LISTS")]
		private void AssertContents(string name = null)
		{
			for (int i = 0; i < Count; i++)
			{
				int num = i;
				ref TIndexer indexer = ref Indexer;
				TItem item = _Items[i];
				if (num != indexer.GetIndex(item))
				{
					throw new ArgumentException($"Index mismatch at {i} in {name} {DeepToString()}");
				}
			}
		}

		public string DeepToString(string separator = "\n• ")
		{
			StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire();
			stringBuilder.Append(GetType().GetNameCS()).Append('[').Append(Count)
				.Append(']');
			for (int i = 0; i < Count; i++)
			{
				TItem val = _Items[i];
				stringBuilder.Append(separator).Append('[').Append(Indexer.GetIndex(val))
					.Append("] ")
					.Append(val);
			}
			return stringBuilder.ReleaseToString();
		}
	}
}
