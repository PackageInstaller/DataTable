namespace FrameSync.Marshals
{
	public class MarshalList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IDisposable where T : struct
	{
		private struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			private MarshalList<T> list;

			private int index;

			private int version;

			private T current;

			public T Current => current;

			object IEnumerator.Current
			{
				get
				{
					if (index == 0 || index == list.m_size + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return Current;
				}
			}

			internal Enumerator(MarshalList<T> list)
			{
				this.list = list;
				index = 0;
				version = list.m_version;
				current = default;
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				MarshalList<T> marshalList = list;
				if (version != marshalList.m_version || (uint)index >= (uint)marshalList.m_size)
				{
					return MoveNextRare();
				}
				current = marshalList.m_items[index];
				index++;
				return true;
			}

			private bool MoveNextRare()
			{
				if (version != list.m_version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				index = list.m_size + 1;
				current = default;
				return false;
			}

			void IEnumerator.Reset()
			{
				if (version != list.m_version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				index = 0;
				current = default;
			}
		}

		private MarshalArray<T> m_items;

		private int m_size;

		private int m_version;

		private object m_syncRoot;

		public int Capacity
		{
			get
			{
				return m_items.Length;
			}
			set
			{
				if (value == m_items.Length)
				{
					return;
				}
				if (value < m_size)
				{
					throw new ArgumentException("新的Capacity不能小于已有数据长度！");
				}
				if (value > 0)
				{
					MarshalArray<T> marshalArray = new MarshalArray<T>(value);
					if (m_size > 0)
					{
						MarshalArrayBase.Copy(m_items, 0, marshalArray, 0, m_size);
					}
					m_items.Dispose();
					m_items = marshalArray;
				}
				else
				{
					m_items.Dispose();
					m_items = new MarshalArray<T>(4);
				}
			}
		}

		public int Count => m_size;

		bool IList.IsFixedSize => false;

		bool IList.IsReadOnly => false;

		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				VerifyValueType(value);
				this[index] = (T)value;
			}
		}

		bool ICollection<T>.IsReadOnly => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot
		{
			get
			{
				if (m_syncRoot == null)
				{
					Interlocked.CompareExchange(ref m_syncRoot, new object(), null);
				}
				return m_syncRoot;
			}
		}

		public T this[int index]
		{
			get
			{
				if ((uint)index >= (uint)m_size)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException();
				}
				return m_items[index];
			}
			set
			{
				if ((uint)index >= (uint)m_size)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException();
				}
				m_items[index] = value;
				m_version++;
			}
		}

		public MarshalList()
		{
			m_items = new MarshalArray<T>(4);
		}

		public MarshalList(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentException("CapacityStep不能小于0！");
			}
			m_items = new MarshalArray<T>(capacity);
		}

		public void Dispose()
		{
			m_items.Dispose();
		}

		private void EnsureCapacity(int min)
		{
			if (m_items.Length < min)
			{
				int num = ((m_items.Length == 0) ? 4 : (m_items.Length * 2));
				if (num < min)
				{
					num = min;
				}
				Capacity = num;
			}
		}

		public void TrimExcess()
		{
			if (m_size < (int)((double)m_items.Length * 0.9))
			{
				Capacity = m_size;
			}
		}

		int IList.Add(object item)
		{
			VerifyValueType(item);
			Add((T)item);
			return Count - 1;
		}

		bool IList.Contains(object item)
		{
			if (IsCompatibleObject(item))
			{
				return Contains((T)item);
			}
			return false;
		}

		int IList.IndexOf(object item)
		{
			if (IsCompatibleObject(item))
			{
				return IndexOf((T)item);
			}
			return -1;
		}

		void IList.Insert(int index, object item)
		{
			VerifyValueType(item);
			Insert(index, (T)item);
		}

		void IList.Remove(object item)
		{
			if (IsCompatibleObject(item))
			{
				Remove((T)item);
			}
		}

		public IEnumerator<T> GetEnumerator()
		{
			return new Enumerator(this);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return new Enumerator(this);
		}

		public MarshalList<T> GetRange(int index, int count)
		{
			if (index < 0 || count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException((index < 0) ? ExceptionArgument.index : ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (m_size - index < count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
			}
			MarshalList<T> marshalList = new MarshalList<T>(count);
			MarshalArrayBase.Copy(m_items, index, marshalList.m_items, 0, count);
			marshalList.m_size = count;
			return marshalList;
		}

		public T[] ToArray()
		{
			T[] array = new T[m_size];
			MarshalArrayBase.Copy(m_items, 0, array, 0, m_size);
			return array;
		}

		public bool Contains(T item)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < m_size; i++)
			{
				if (equalityComparer.Equals(m_items[i], item))
				{
					return true;
				}
			}
			return false;
		}

		public void Add(T item)
		{
			if (m_size == m_items.Length)
			{
				EnsureCapacity(m_size + 1);
			}
			m_items[m_size++] = item;
			m_version++;
		}

		public void AddRange(IEnumerable<T> collection)
		{
			InsertRange(m_size, collection);
		}

		public void Insert(int index, T item)
		{
			if ((uint)index > (uint)m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_ListInsert);
			}
			if (m_size == m_items.Length)
			{
				EnsureCapacity(m_size + 1);
			}
			if (index < m_size)
			{
				MarshalArrayBase.Copy(m_items, index, m_items, index + 1, m_size - index);
			}
			m_items[index] = item;
			m_size++;
			m_version++;
		}

		public void InsertRange(int index, IEnumerable<T> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			if ((uint)index > (uint)m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			if (collection is ICollection<T> { Count: var count } collection2)
			{
				if (count > 0)
				{
					EnsureCapacity(m_size + count);
					if (index < m_size)
					{
						MarshalArrayBase.Copy(m_items, index, m_items, index + count, m_size - index);
					}
					if (this == collection2)
					{
						MarshalArrayBase.Copy(m_items, 0, m_items, index, index);
						MarshalArrayBase.Copy(m_items, index + count, m_items, index * 2, m_size - index);
					}
					else
					{
						T[] array = new T[count];
						collection2.CopyTo(array, 0);
						MarshalArrayBase.Copy(array, 0, m_items, index, count);
					}
					m_size += count;
				}
			}
			else
			{
				foreach (T item in collection)
				{
					Insert(index++, item);
				}
			}
			m_version++;
		}

		public bool Remove(T item)
		{
			int num = IndexOf(item);
			if (num < 0)
			{
				return false;
			}
			RemoveAt(num);
			return true;
		}

		public void RemoveAt(int index)
		{
			if ((uint)index >= (uint)m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			m_size--;
			if (index < m_size)
			{
				MarshalArrayBase.Copy(m_items, index + 1, m_items, index, m_size - index);
			}
			m_items[m_size] = default;
			m_version++;
		}

		public void RemoveRange(int index, int count)
		{
			if (index < 0 || count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException((index < 0) ? ExceptionArgument.index : ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (m_size - index < count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
			}
			if (count > 0)
			{
				m_size -= count;
				if (index < m_size)
				{
					MarshalArrayBase.Copy(m_items, index + count, m_items, index, m_size - index);
				}
				m_version++;
			}
		}

		public void Clear()
		{
			m_size = 0;
			m_version++;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			MarshalArrayBase.Copy(m_items, 0, array, arrayIndex, m_size);
		}

		public void CopyTo(Array array, int index)
		{
			MarshalArrayBase.Copy(m_items, 0, (T[])array, index, m_size);
		}

		public void CopyTo(MarshalArray<T> array)
		{
			CopyTo(array, 0);
		}

		public void CopyTo(int index, MarshalArray<T> array, int arrayIndex, int count)
		{
			if (m_size - index < count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidOffLen);
			}
			MarshalArrayBase.Copy(m_items, index, array, arrayIndex, count);
		}

		public void CopyTo(MarshalArray<T> array, int arrayIndex)
		{
			MarshalArrayBase.Copy(m_items, 0, array, arrayIndex, m_size);
		}

		public int IndexOf(T item)
		{
			return MarshalArrayBase.IndexOf(m_items, item, 0, m_size);
		}

		public int IndexOf(T item, int index)
		{
			if (index > m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			return MarshalArrayBase.IndexOf(m_items, item, index, m_size - index);
		}

		public int IndexOf(T item, int index, int count)
		{
			if (index > m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			if (count < 0 || index > m_size - count)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_Count);
			}
			return MarshalArrayBase.IndexOf(m_items, item, index, count);
		}

		public int LastIndexOf(T item)
		{
			return LastIndexOf(item, m_size - 1, m_size);
		}

		public int LastIndexOf(T item, int index)
		{
			if (index >= m_size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			return LastIndexOf(item, index, index + 1);
		}

		public int LastIndexOf(T item, int index, int count)
		{
			if (m_size == 0)
			{
				return -1;
			}
			if (index < 0 || count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException((index < 0) ? ExceptionArgument.index : ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (index >= m_size || count > index + 1)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException((index >= m_size) ? ExceptionArgument.index : ExceptionArgument.count, ExceptionResource.ArgumentOutOfRange_BiggerThanCollection);
			}
			return MarshalArrayBase.LastIndexOf(m_items, item, index, count);
		}

		private static bool IsCompatibleObject(object value)
		{
			return value is T || (value == null && !typeof(T).IsValueType);
		}

		private static void VerifyValueType(object value)
		{
			if (!IsCompatibleObject(value))
			{
				ThrowHelper.ThrowWrongValueTypeArgumentException(value, typeof(T));
			}
		}
	}
}
