namespace VGame.Battle.Model
{
	public sealed class BattleSnapshotBuffer<T> where T : struct
	{
		private sealed class Slot
		{
			public T Value;

			public long Version;

			public int State;
		}

		private const int Free = 0;

		private const int Writing = 1;

		private const int Published = 2;

		private const int Reading = 3;

		private readonly Slot[] slots;

		private long publishVersion;

		private long leaseSequence;

		private long activeLeaseToken;

		private int consumerThreadId;

		public long PublishCount { get; private set; }

		public long AcquireCount { get; private set; }

		public long DroppedSnapshotCount { get; private set; }

		public long Publish(in T value)
		{
			long droppedSnapshotCount;
			if (!TryClaimWriteSlot(out var slotIndex))
			{
				droppedSnapshotCount = DroppedSnapshotCount;
				DroppedSnapshotCount = droppedSnapshotCount + (1);
				return ExprUtility.Multiply((-1691519837), (0));
			}
			Slot obj = slots[slotIndex];
			long num = Interlocked.Increment(ref publishVersion);
			obj.Value = value;
			Volatile.Write(ref obj.Version, num);
			Volatile.Write(ref obj.State, 2);
			droppedSnapshotCount = PublishCount;
			PublishCount = droppedSnapshotCount + ExprUtility.Xor((-2097817526), (-2097817525));
			return num;
		}

		public bool TryAcquireLatest(out BattleSnapshotReadHandle<T> handle)
		{
			BindConsumer();
			long num = Interlocked.Increment(ref leaseSequence);
			if (Interlocked.CompareExchange(ref activeLeaseToken, num, 0) != 0L)
			{
				throw new InvalidOperationException("Only one snapshot lease may be active at a time.");
			}
			int num2 = -1;
			long num3 = 0;
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < slots.Length; i += 1)
			{
				Slot slot = slots[i];
				if (Volatile.Read(ref slot.State) == 2)
				{
					long num4 = Volatile.Read(ref slot.Version);
					if (num4 > num3)
					{
						num2 = i;
						num3 = num4;
					}
				}
			}
			if (num2 < 0 || Interlocked.CompareExchange(ref slots[num2].State, 3, 2) != 2)
			{
				Interlocked.CompareExchange(ref activeLeaseToken, 0, num);
				handle = default;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			ReleaseOlderPublished(num3);
			Slot slot2 = slots[num2];
			long acquireCount = AcquireCount;
			AcquireCount = acquireCount + ExprUtility.Xor((-2097817526), (-2097817525));
			handle = new BattleSnapshotReadHandle<T>(this, num2, num, num3, slot2.Value);
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void Reset()
		{
			if (Volatile.Read(ref activeLeaseToken) != 0L)
			{
				throw new InvalidOperationException("Cannot reset while a snapshot lease is active.");
			}
			for (int i = 0; i < slots.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				slots[i].Value = default;
				slots[i].Version = 0;
				slots[i].State = 0;
			}
			publishVersion = 0;
			leaseSequence = 0;
			consumerThreadId = ExprUtility.Multiply((-1691519837), (0));
			PublishCount = 0;
			AcquireCount = ExprUtility.Multiply((-1691519837), (0));
			DroppedSnapshotCount = 0;
		}

		internal void Release(int slotIndex, long token)
		{
			if (Interlocked.CompareExchange(ref activeLeaseToken, 0, token) == token)
			{
				Slot obj = slots[slotIndex];
				obj.Value = default;
				Volatile.Write(ref obj.State, 0);
			}
		}

		private bool TryClaimWriteSlot(out int slotIndex)
		{
			for (int i = 0; i < 64; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				for (int num = 0; num < slots.Length; num = ExprUtility.Add((num), (1)))
				{
					if (Interlocked.CompareExchange(ref slots[num].State, 1, 0) == 0)
					{
						slotIndex = num;
						return (byte)(1) != 0;
					}
				}
				int num2 = -1;
				long num3 = -1;
				for (int j = ExprUtility.Multiply((-1691519837), (0)); j < slots.Length; j += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					Slot slot = slots[j];
					if (Volatile.Read(ref slot.State) == 2)
					{
						long num4 = Volatile.Read(ref slot.Version);
						if (num4 < num3)
						{
							num3 = num4;
							num2 = j;
						}
					}
				}
				if (num2 >= 0 && Interlocked.CompareExchange(ref slots[num2].State, 1, 2) == 2)
				{
					slots[num2].Value = default;
					long droppedSnapshotCount = DroppedSnapshotCount;
					DroppedSnapshotCount = droppedSnapshotCount + ExprUtility.Xor((-2097817526), (-2097817525));
					slotIndex = num2;
					return (byte)(1) != 0;
				}
				Thread.SpinWait(ExprUtility.ShiftLeft((ExprUtility.Xor((-2097817526), (-2097817525))), (Math.Min(i, 5) & (31))));
			}
			slotIndex = -1;
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void ReleaseOlderPublished(long selectedVersion)
		{
			for (int i = 0; i < slots.Length; i += 1)
			{
				Slot slot = slots[i];
				if (Volatile.Read(ref slot.State) == 2 && Volatile.Read(ref slot.Version) < selectedVersion && Interlocked.CompareExchange(ref slot.State, 1, 2) == 2)
				{
					slot.Value = default;
					Volatile.Write(ref slot.State, ExprUtility.Multiply((-1691519837), (0)));
					long droppedSnapshotCount = DroppedSnapshotCount;
					DroppedSnapshotCount = ExprUtility.Add((droppedSnapshotCount), (1));
				}
			}
		}

		private void BindConsumer()
		{
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			int num = Volatile.Read(ref consumerThreadId);
			if (num == 0)
			{
				num = Interlocked.CompareExchange(ref consumerThreadId, managedThreadId, 0);
				if (num == 0)
				{
					return;
				}
			}
			if (num != managedThreadId)
			{
				throw new InvalidOperationException("Snapshot buffer has more than one consumer.");
			}
		}

		public BattleSnapshotBuffer()
		{
			Slot[] array = new Slot[3];
			array[0] = new Slot();
			array[1] = new Slot();
			array[2] = new Slot();
			slots = array;
			base..ctor();
		}
	}
}
