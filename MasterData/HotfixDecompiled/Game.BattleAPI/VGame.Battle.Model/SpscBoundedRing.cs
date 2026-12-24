namespace VGame.Battle.Model
{
	public sealed class SpscBoundedRing<T>
	{
		private readonly T[] slots;

		private long producerPosition;

		private long consumerPosition;

		private int producerThreadId;

		private int consumerThreadId;

		public int Capacity => slots.Length;

		public long EnqueueCount { get; private set; }

		public long DequeueCount { get; private set; }

		public long FullCount { get; private set; }

		public long EmptyCount { get; private set; }

		public int PeakCount { get; private set; }

		public int Count
		{
			get
			{
				long num = Volatile.Read(ref producerPosition);
				long num2 = Volatile.Read(ref consumerPosition);
				long num3 = ExprUtility.Subtract((num), (num2));
				if (num3 > 0)
				{
					if (num3 < slots.Length)
					{
						return (int)num3;
					}
					return slots.Length;
				}
				return ExprUtility.Multiply((-1691519837), (0));
			}
		}

		public SpscBoundedRing(int capacity)
		{
			if (capacity < 2)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			slots = new T[capacity];
		}

		public bool TryEnqueue(in T value)
		{
			AssertProducer();
			long num = producerPosition;
			long num2 = Volatile.Read(ref consumerPosition);
			long num3 = num - num2;
			long fullCount;
			if (num3 >= slots.Length)
			{
				fullCount = FullCount;
				FullCount = ExprUtility.Add((fullCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			int num4 = (int)(num % slots.Length);
			slots[num4] = value;
			Volatile.Write(ref producerPosition, ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))));
			fullCount = EnqueueCount;
			EnqueueCount = fullCount + ExprUtility.Xor((-2097817526), (-2097817525));
			int num5 = (int)num3 + (1);
			if (num5 > PeakCount)
			{
				PeakCount = num5;
			}
			return (byte)(1) != 0;
		}

		public bool TryDequeue(out T value)
		{
			AssertConsumer();
			long num = consumerPosition;
			long num2 = Volatile.Read(ref producerPosition);
			long emptyCount;
			if (num >= num2)
			{
				emptyCount = EmptyCount;
				EmptyCount = emptyCount + (1);
				value = default;
				return (byte)(0) != 0;
			}
			int num3 = (int)(num % slots.Length);
			value = slots[num3];
			slots[num3] = default;
			Volatile.Write(ref consumerPosition, num + (1));
			emptyCount = DequeueCount;
			DequeueCount = ExprUtility.Add((emptyCount), (1));
			return (byte)(1) != 0;
		}

		public void Reset()
		{
			Array.Clear(slots, 0, slots.Length);
			Volatile.Write(ref producerPosition, 0);
			Volatile.Write(ref consumerPosition, 0);
			Volatile.Write(ref producerThreadId, 0);
			Volatile.Write(ref consumerThreadId, 0);
			EnqueueCount = 0;
			DequeueCount = 0;
			FullCount = 0;
			EmptyCount = ExprUtility.Multiply((-1691519837), (0));
			PeakCount = 0;
		}

		private void AssertProducer()
		{
			BindOrAssert(ref producerThreadId, "SPSC ring has more than one producer.");
		}

		private void AssertConsumer()
		{
			BindOrAssert(ref consumerThreadId, "SPSC ring has more than one consumer.");
		}

		private static void BindOrAssert(ref int threadId, string message)
		{
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			int num = Volatile.Read(ref threadId);
			if (num == 0)
			{
				num = Interlocked.CompareExchange(ref threadId, managedThreadId, 0);
				if (num == 0)
				{
					return;
				}
			}
			if (num != managedThreadId)
			{
				throw new InvalidOperationException(message);
			}
		}
	}
}
