namespace Sirenix.Serialization.Utilities
{
	[Serializable]
	internal sealed class ImmutableList : IImmutableList<object>, IImmutableList, IList, ICollection, IEnumerable, IList<object>, ICollection<object>, IEnumerable<object>
	{
		[SerializeField]
		private IList innerList;

		public int Count => innerList.Count;

		public bool IsFixedSize => true;

		public bool IsReadOnly => true;

		public bool IsSynchronized => innerList.IsSynchronized;

		public object SyncRoot => innerList.SyncRoot;

		object IList.this[int index]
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

		object IList<object>.this[int index]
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

		public object this[int index] => innerList[index];

		public ImmutableList(IList innerList)
		{
			if (innerList == null)
			{
				throw new ArgumentNullException("innerList");
			}
			this.innerList = innerList;
		}

		public bool Contains(object value)
		{
			return innerList.Contains(value);
		}

		public void CopyTo(object[] array, int arrayIndex)
		{
			innerList.CopyTo(array, arrayIndex);
		}

		public void CopyTo(Array array, int index)
		{
			innerList.CopyTo(array, index);
		}

		public IEnumerator GetEnumerator()
		{
			return innerList.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			foreach (object inner in innerList)
			{
				yield return inner;
			}
		}

		int IList.Add(object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Clear()
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.Remove(object value)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		public int IndexOf(object value)
		{
			return innerList.IndexOf(value);
		}

		void IList<object>.RemoveAt(int index)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void IList<object>.Insert(int index, object item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void ICollection<object>.Add(object item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		void ICollection<object>.Clear()
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}

		bool ICollection<object>.Remove(object item)
		{
			throw new NotSupportedException("Immutable Lists cannot be edited.");
		}
	}
}
