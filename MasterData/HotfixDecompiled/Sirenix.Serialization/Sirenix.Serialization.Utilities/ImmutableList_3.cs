namespace Sirenix.Serialization.Utilities
{
	[Serializable]
	public sealed class ImmutableList<TList, TElement> : IImmutableList<TElement>, IImmutableList, IList, ICollection, IEnumerable, IList<TElement>, ICollection<TElement>, IEnumerable<TElement> where TList : IList<TElement>
	{
		private TList innerList;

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

		TElement IList<TElement>.this[int index]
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

		public TElement this[int index] => innerList[index];

		public ImmutableList(TList innerList)
		{
			if (innerList == null)
			{
				throw new ArgumentNullException("innerList");
			}
			this.innerList = innerList;
		}

		public bool Contains(TElement item)
		{
			return innerList.Contains(item);
		}

		public void CopyTo(TElement[] array, int arrayIndex)
		{
			innerList.CopyTo(array, arrayIndex);
		}

		public IEnumerator<TElement> GetEnumerator()
		{
			return innerList.GetEnumerator();
		}

		void ICollection.CopyTo(Array array, int index)
		{
			ref TList reference = ref innerList;
			TElement[] array2 = (TElement[])array;
			reference.CopyTo(array2, index);
		}

		void ICollection<TElement>.Add(TElement item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void ICollection<TElement>.Clear()
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		bool ICollection<TElement>.Remove(TElement item)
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
			ref TList reference = ref innerList;
			TElement item = (TElement)value;
			return reference.Contains(item);
		}

		int IList.IndexOf(object value)
		{
			ref TList reference = ref innerList;
			TElement item = (TElement)value;
			return reference.IndexOf(item);
		}

		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Remove(object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList<TElement>.Insert(int index, TElement item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		public int IndexOf(TElement item)
		{
			return innerList.IndexOf(item);
		}

		void IList<TElement>.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}
	}
}
