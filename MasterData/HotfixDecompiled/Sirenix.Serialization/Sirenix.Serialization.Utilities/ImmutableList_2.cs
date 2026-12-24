namespace Sirenix.Serialization.Utilities
{
	[Serializable]
	public sealed class ImmutableList<T> : IImmutableList<T>, IImmutableList, IList, ICollection, IEnumerable, IList<T>, ICollection<T>, IEnumerable<T>
	{
		[SerializeField]
		private IList<T> innerList;

		public int Count => innerList.Count;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		bool IList.IsFixedSize => true;

		bool IList.IsReadOnly => true;

		public bool IsReadOnly => true;

		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException("Immutable Lists cannot be edited.");
			}
		}

		T IList<T>.this[int index]
		{
			get
			{
				return innerList[index];
			}
			set
			{
				throw new NotSupportedException("Immutable Lists cannot be edited.");
			}
		}

		public T this[int index] => innerList[index];

		public ImmutableList(IList<T> innerList)
		{
			if (innerList == null)
			{
				throw new ArgumentNullException("innerList");
			}
			this.innerList = innerList;
		}

		public bool Contains(T item)
		{
			return innerList.Contains(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			innerList.CopyTo(array, arrayIndex);
		}

		public IEnumerator<T> GetEnumerator()
		{
			return innerList.GetEnumerator();
		}

		void ICollection.CopyTo(Array array, int index)
		{
			innerList.CopyTo((T[])array, index);
		}

		void ICollection<T>.Add(T item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void ICollection<T>.Clear()
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		bool ICollection<T>.Remove(T item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		int IList.Add(object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Clear()
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		bool IList.Contains(object value)
		{
			return innerList.Contains((T)value);
		}

		int IList.IndexOf(object value)
		{
			return innerList.IndexOf((T)value);
		}

		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Remove(object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList<T>.Insert(int index, T item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		public int IndexOf(T item)
		{
			return innerList.IndexOf(item);
		}

		void IList<T>.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}
	}
}
