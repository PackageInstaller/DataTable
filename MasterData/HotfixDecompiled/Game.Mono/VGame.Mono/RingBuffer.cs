namespace VGame.Mono
{
	public class RingBuffer<T> : IEnumerable<T>, IEnumerable, ICollection<T>, ICollection
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__17 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private T <>2__current;

			public RingBuffer<T> <>4__this;

			private int <_index>5__2;

			private int <i>5__3;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetEnumerator>d__17(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				RingBuffer<T> ringBuffer = <>4__this;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					<>1__state = -1;
					int num2 = <i>5__3;
					<i>5__3 = num2 + (1);
					<_index>5__2 = ExprUtility.Rem((ExprUtility.Add((<_index>5__2), (1))), (ringBuffer.Capacity));
				}
				else
				{
					<>1__state = -1;
					<_index>5__2 = ringBuffer.head;
					<i>5__3 = 0;
				}
				if (<i>5__3 < ringBuffer.size)
				{
					<>2__current = ringBuffer.buffer[<_index>5__2];
					<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		protected int head;

		protected int tail;

		protected int size;

		protected T[] buffer;

		private bool allowOverflow;

		public bool AllowOverflow => allowOverflow;

		public int Capacity => buffer.Length;

		public int Size => size;

		public int Count => size;

		public bool IsReadOnly => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public object SyncRoot => this;

		public bool IsSynchronized => (byte)(0) != 0;

		public T Get()
		{
			if (size == 0)
			{
				throw new InvalidOperationException("Buffer is empty.");
			}
			T result = buffer[head];
			head = (head + ExprUtility.Xor((-2097817526), (-2097817525))) % Capacity;
			size -= ExprUtility.Xor((-2097817526), (-2097817525));
			return result;
		}

		public void Put(T item)
		{
			if (tail == head && size != 0)
			{
				if (!allowOverflow)
				{
					throw new InvalidOperationException("The RingBuffer is full");
				}
				addToBuffer(item, (byte)(1) != 0);
			}
			else
			{
				addToBuffer(item, (byte)(0) != 0);
			}
		}

		protected void addToBuffer(T toAdd, bool overflow)
		{
			if (overflow)
			{
				head = (head + ExprUtility.Xor((-2097817526), (-2097817525))) % Capacity;
			}
			else
			{
				size += ExprUtility.Xor((-2097817526), (-2097817525));
			}
			buffer[tail] = toAdd;
			tail = (tail + (1)) % Capacity;
		}

		public RingBuffer()
			: this(ExprUtility.Add((2018297415), (-2018297411)))
		{
		}

		public RingBuffer(int capacity)
			: this(capacity, (byte)(0) != 0)
		{
		}

		public RingBuffer(int capacity, bool overflow)
		{
			buffer = new T[capacity];
			allowOverflow = overflow;
		}

		[IteratorStateMachine(typeof(RingBuffer<>.<GetEnumerator>d__17))]
		public IEnumerator<T> GetEnumerator()
		{
			return new <GetEnumerator>d__17(0)
			{
				<>4__this = this
			};
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(T item)
		{
			Put(item);
		}

		public bool Contains(T item)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			int num = head;
			int num2 = 0;
			while (num2 < size)
			{
				if (equalityComparer.Equals(item, buffer[num]))
				{
					return (byte)(1) != 0;
				}
				num2 += 1;
				num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))) % Capacity;
			}
			return (byte)(0) != 0;
		}

		public void Clear()
		{
			for (int i = 0; i < Capacity; i += 1)
			{
				buffer[i] = default;
			}
			head = 0;
			tail = 0;
			size = 0;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			int num = head;
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			while (num2 < size)
			{
				array[arrayIndex] = buffer[num];
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				arrayIndex += 1;
				num = ExprUtility.Add((num), (1)) % Capacity;
			}
		}

		public bool Remove(T item)
		{
			int num = head;
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			int num3 = ExprUtility.Multiply((-1691519837), (0));
			while (num3 < size)
			{
				if (equalityComparer.Equals(item, buffer[num]))
				{
					num2 = num;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				}
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				num = (num + (1)) % Capacity;
			}
			if (flag)
			{
				T[] array = new T[ExprUtility.Subtract((size), (ExprUtility.Xor((-2097817526), (-2097817525))))];
				num = head;
				bool flag2 = (byte)(0) != 0;
				int num4 = 0;
				while (num4 < ExprUtility.Subtract((size), (1)))
				{
					if (num == num2)
					{
						flag2 = (byte)(1) != 0;
					}
					if (flag2)
					{
						array[num] = buffer[(num + (1)) % Capacity];
					}
					else
					{
						array[num] = buffer[num];
					}
					num4 += 1;
					num = ExprUtility.Rem((ExprUtility.Add((num), (1))), (Capacity));
				}
				size -= 1;
				buffer = array;
				return (byte)(1) != 0;
			}
			return (byte)(0) != 0;
		}

		void ICollection.CopyTo(Array array, int index)
		{
			CopyTo((T[])array, index);
		}
	}
}
