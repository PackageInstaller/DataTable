namespace FrameSync.Marshals
{
	public class MarshalArray<T> : MarshalArrayBase, IEnumerable<T>, IEnumerable where T : struct
	{
		private struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			private MarshalArray<T> list;

			private int index;

			private T current;

			public T Current => current;

			object IEnumerator.Current
			{
				get
				{
					if (index == 0 || index == list.Length + 1)
					{
						throw new InvalidOperationException("InvalidOperation_EnumOpCantHappen");
					}
					return Current;
				}
			}

			internal Enumerator(MarshalArray<T> list)
			{
				this.list = list;
				index = 0;
				current = default;
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				MarshalArray<T> marshalArray = list;
				if ((uint)index >= (uint)marshalArray.Length)
				{
					index = list.Length + 1;
					current = default;
					return false;
				}
				current = marshalArray[index];
				index++;
				return true;
			}

			void IEnumerator.Reset()
			{
				index = 0;
				current = default;
			}
		}

		public T this[int index]
		{
			get
			{
				return GetValue<T>(index);
			}
			set
			{
				SetValue(index, value);
			}
		}

		public MarshalArray(int length)
			: base(length, typeof(T))
		{
		}

		public IEnumerable<T> GetElements()
		{
			if (!m_disposed)
			{
				for (int i = 0; i < m_length; i++)
				{
					yield return GetValue<T>(i);
				}
			}
		}

		public IEnumerator<T> GetEnumerator()
		{
			return new Enumerator(this);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
