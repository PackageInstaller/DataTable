namespace Animancer
{
	public struct FastEnumerator<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly IList<T> List;

		private int _Count;

		private int _Index;

		public int Count
		{
			[MethodImpl((MethodImplOptions)256)]
			readonly get
			{
				return _Count;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				_Count = value;
			}
		}

		public int Index
		{
			[MethodImpl((MethodImplOptions)256)]
			readonly get
			{
				return _Index;
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				_Index = value;
			}
		}

		public readonly T Current
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return List[_Index];
			}
		}

		readonly object IEnumerator.Current => Current;

		public readonly T this[int index]
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return List[index];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public FastEnumerator(IList<T> list)
			: this(list, list.Count)
		{
		}

		[MethodImpl((MethodImplOptions)256)]
		public FastEnumerator(IList<T> list, int count)
		{
			List = list;
			_Count = count;
			_Index = -1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool MoveNext()
		{
			_Index++;
			if ((uint)_Index < (uint)_Count)
			{
				return true;
			}
			_Index = int.MinValue;
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool MovePrevious()
		{
			if (_Index > 0)
			{
				_Index--;
				return true;
			}
			_Index = -1;
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Reset()
		{
			_Index = -1;
		}

		[MethodImpl((MethodImplOptions)256)]
		readonly void IDisposable.Dispose()
		{
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly FastEnumerator<T> GetEnumerator()
		{
			return this;
		}

		[MethodImpl((MethodImplOptions)256)]
		readonly IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return this;
		}

		[MethodImpl((MethodImplOptions)256)]
		readonly IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly int IndexOf(T item)
		{
			return List.IndexOf(item);
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly bool Contains(T item)
		{
			return List.Contains(item);
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly void CopyTo(T[] array, int arrayIndex)
		{
			for (int i = 0; i < _Count; i++)
			{
				array[arrayIndex + i] = List[i];
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[Conditional("UNITY_ASSERTIONS")]
		private readonly void AssertIndex(int index)
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		private readonly void AssertCount(int count)
		{
		}
	}
}
