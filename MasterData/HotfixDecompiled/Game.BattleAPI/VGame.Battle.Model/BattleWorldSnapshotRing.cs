namespace VGame.Battle.Model
{
	internal sealed class BattleWorldSnapshotRing
	{
		private const int Free = 0;

		private const int Writing = 1;

		private const int Published = 2;

		private const int Reading = 3;

		private const int WaitSliceMilliseconds = 100;

		private const int WaitWarnMilliseconds = 2000;

		internal const int MaxSlots = 256;

		private readonly object gate;

		private BattleWorldSnapshot[] snapshots;

		private int[] states;

		private long[] sequences;

		private long[] ticks;

		private long readSequence;

		private bool aborted;

		public BattleWorldSnapshot this[int slot] => snapshots[slot];

		public int SlotCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					object obj = gate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						default:
							Monitor.Enter(obj, ref lockTaken);
							return states.Length;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
			}
		}

		public void Abort()
		{
			switch (0)
			{
			}
			object obj = gate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				aborted = (byte)(1) != 0;
				Monitor.PulseAll(gate);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public BattleWorldSnapshotRing(int capacity)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					gate = new object();
					base..ctor();
					snapshots = new BattleWorldSnapshot[capacity];
					num2 = 0;
					goto IL_0051;
				case 2:
					num = ((num2 < capacity) ? 0 : 3);
					break;
				case 0:
					snapshots[num2] = new BattleWorldSnapshot();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0051;
				case 3:
					{
						states = new int[capacity];
						sequences = new long[capacity];
						ticks = new long[capacity];
						return;
					}
					IL_0051:
					num = 2;
					break;
				}
			}
		}

		public bool HasSlotForScheduledTick()
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 2:
							return ((((BattleWorldSnapshotRing)(this)).FindWritableSlot((-1), (-1)) < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						}
						Monitor.Enter(obj, ref lockTaken);
						num = ((!aborted) ? 2 : 1);
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public void EnsureSlots(int capacity)
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (capacity < ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 1:
				{
					object obj = gate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 2;
												goto __obf_state_94_0;
						__obf_state_94_0:
							if (capacity <= states.Length)
							{
								return;
							}
							goto IL_007a;
						__obf_state_94_default:
							Monitor.Enter(obj, ref lockTaken);
							if (states != null)
							{
								goto __obf_state_94_0;
							}
							goto IL_007a;
						__obf_state_94_1:
							{
								((BattleWorldSnapshotRing)(this)).GrowSlotsLocked((capacity));
								return;
							}
						IL_007a:
							goto __obf_state_94_1;


					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
				num = 1;
			}
		}

		private void GrowSlotsLocked(int capacity)
		{
			int num = 1;
			BattleWorldSnapshot[] array = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int[] array2 = default;
			long[] array3 = default;
			long[] array4 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 3:
					num6 = 0;
					goto IL_0188;
				case 5:
					num6 = states.Length;
					goto IL_0188;
				case 4:
					array[num5] = new BattleWorldSnapshot();
					num5 += 1;
					goto IL_0044;
				case 8:
					num = ((num4 >= num2) ? 6 : 2);
					break;
				case 6:
					num5 = num2;
					goto IL_0044;
				default:
					array = new BattleWorldSnapshot[capacity];
					array2 = new int[capacity];
					array3 = new long[capacity];
					array4 = new long[capacity];
					num = ((states == null) ? 3 : 5);
					break;
				case 9:
					num = ((num5 >= capacity) ? 0 : 4);
					break;
				case 2:
					array[num4] = snapshots[num4];
					array2[num4] = states[num4];
					array3[num4] = sequences[num4];
					array4[num4] = ticks[num4];
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f5;
				case 7:
					num2 = num3;
					num4 = 0;
					goto IL_00f5;
				case 0:
					{
						snapshots = array;
						states = array2;
						sequences = array3;
						ticks = array4;
						return;
					}
					IL_00f5:
					num = 8;
					break;
					IL_0188:
					num3 = num6;
					num = 7;
					break;
					IL_0044:
					num = 9;
					break;
				}
			}
		}

		public void ReadMemory(out int slots, out long bytes)
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num2 = default;
										goto __obf_state_95_default;
					__obf_state_95_1:
						bytes = ExprUtility.Add((bytes), (((BattleWorldSnapshot)(snapshots[num2])).EstimatePayloadBytes()));
						num2 += 1;
						goto IL_0120;
					__obf_state_95_default:
						Monitor.Enter(obj, ref lockTaken);
						slots = states.Length;
						bytes = (long)Unsafe.SizeOf<int>() * (long)states.Length;
						bytes += (long)Unsafe.SizeOf<long>() * (long)sequences.Length;
						bytes += (long)Unsafe.SizeOf<long>() * (long)ticks.Length;
						bytes += (long)Unsafe.SizeOf<BattleWorldSnapshot>() * (long)snapshots.Length;
						num2 = 0;
						goto IL_0120;
					__obf_state_95_0:
						{
							if (num2 >= snapshots.Length)
							{
								return;
							}
							goto __obf_state_95_1;
						}
					IL_0120:
						goto __obf_state_95_0;


				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public int BeginWrite()
		{
			return ((BattleWorldSnapshotRing)(this)).BeginWrite((((byte)(1))) != 0, (-1), (-1));
		}

		public int BeginWrite(bool allowWait, long reusableTick, long minReusableSequence)
		{
			switch (0)
			{
			default:
				Monitor.Enter(gate);
				try
				{
					int num = 2;
					bool flag = default;
					int num5 = default;
					long num2 = default;
					long num4 = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							((BattleWorldSnapshotRing)(this)).WaitSlice();
							if (!flag)
							{
								num = 3;
								break;
							}
							goto IL_012f;
						case 6:
							num5 = ((BattleWorldSnapshotRing)(this)).FindWritableSlot((reusableTick), (minReusableSequence));
							if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 7;
								break;
							}
							if (allowWait)
							{
								num = 0;
								break;
							}
							goto IL_0116;
						case 3:
							num2 = ExprUtility.Multiply((Stopwatch.GetTimestamp() - num4), (ExprUtility.Multiply((654786763), (-1431824712)))) / Stopwatch.Frequency;
							if (num2 >= ExprUtility.Add((1943620627), (-1943618627)))
							{
								num = 5;
								break;
							}
							goto IL_012f;
						case 8:
							num = ((!aborted) ? 6 : 4);
							break;
						case 0:
							if (states.Length < 256)
							{
								goto IL_0116;
							}
							if (num4 == 0L)
							{
								num = 1;
								break;
							}
							goto IL_01c9;
						case 7:
							states[num5] = 1;
							return num5;
						default:
							num4 = 0;
							flag = (byte)(0) != 0;
							goto IL_012f;
						case 1:
							num4 = Stopwatch.GetTimestamp();
							goto IL_01c9;
						case 10:
						{
							int num3 = states.Length;
							((BattleWorldSnapshotRing)(this)).GrowSlotsLocked((num3 + (1)));
							states[num3] = 1;
							return num3;
						}
						case 4:
							return -1;
						case 5:
							{
								flag = (byte)(1) != 0;
								Log.Warning((string)(ZString.Concat((string)("Battle snapshot ring still waiting after  "), (num2), (string)("ms; a shutdown path may have skipped AbortSnapshotWait."))));
								goto IL_012f;
							}
							IL_012f:
							num = 8;
							break;
							IL_01c9:
							num = 9;
							break;
							IL_0116:
							num = 10;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						Monitor.Exit(gate);
						break;
					}
				}
			}
		}

		private int FindWritableSlot(long reusableTick, long minReusableSequence)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0042;
				case 2:
					num2 = 0;
					goto IL_0042;
				case 0:
					num = ((num2 >= states.Length) ? 3 : 6);
					break;
				default:
					if (reusableTick >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0078;
				case 4:
				{
					int num3 = ((BattleWorldSnapshotRing)(this)).FindReusablePublished((reusableTick), (minReusableSequence));
					if (num3 >= 0)
					{
						return num3;
					}
					goto IL_0078;
				}
				case 6:
					if (states[num2] != 0)
					{
						num = 5;
						break;
					}
					return num2;
				case 3:
					{
						return ((BattleWorldSnapshotRing)(this)).FindPublishedAtOrBefore((readSequence));
					}
					IL_0042:
					num = 0;
					break;
					IL_0078:
					num = 2;
					break;
				}
			}
		}

		private void WaitSlice()
		{
			switch (0)
			{
			}
			Monitor.Exit(gate);
			try
			{
				switch (0)
				{
				}
				Thread.Sleep(ExprUtility.Xor((-2097817526), (-2097817525)));
			}
			finally
			{
				switch (0)
				{
				default:
					Monitor.Enter(gate);
					break;
				}
			}
		}

		private int FindReusablePublished(long targetTick, long minSequence)
		{
			long num4 = default;
			long num2 = default;
			int num3 = default;
			int result = default;
						goto __obf_state_96_default;
			__obf_state_96_6:
				if (num4 > num2)
				{
					goto __obf_state_96_0;
				}
				goto IL_004e;
			__obf_state_96_1:
				if (ticks[num3] == targetTick)
				{
					goto __obf_state_96_4;
				}
				goto IL_004e;
			__obf_state_96_2:
				num3 += 1;
				goto IL_0057;
			__obf_state_96_3:
				if (num3 < states.Length)
				{
					goto __obf_state_96_7;
				}
				return result;
			__obf_state_96_7:
				if (states[num3] == 2)
				{
					goto __obf_state_96_1;
				}
				goto IL_004e;
			__obf_state_96_4:
				num4 = sequences[num3];
				if (num4 >= minSequence)
				{
					goto __obf_state_96_6;
				}
				goto IL_004e;
			__obf_state_96_0:
				result = num3;
				num2 = num4;
				goto IL_004e;
			__obf_state_96_default:
				{
					result = -1;
					num2 = 0;
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_96_3;
			IL_004e:
				goto __obf_state_96_2;


		}

		private int FindPublishedAtOrBefore(long water)
		{
			int result = default;
			long num3 = default;
			int num2 = default;
			long num4 = default;
						goto __obf_state_97_default;
			__obf_state_97_default:
				result = -1;
				num3 = -1;
				num2 = 0;
				goto IL_0087;
			__obf_state_97_2:
				if (states[num2] == 2)
				{
					goto __obf_state_97_5;
				}
				goto IL_009f;
			__obf_state_97_0:
				if (num4 < num3)
				{
					goto __obf_state_97_3;
				}
				goto IL_009f;
			__obf_state_97_5:
				num4 = sequences[num2];
				if (num4 <= water)
				{
					goto __obf_state_97_0;
				}
				goto IL_009f;
			__obf_state_97_1:
				num2 += 1;
				goto IL_0087;
			__obf_state_97_4:
				if (num2 < states.Length)
				{
					goto __obf_state_97_2;
				}
				return result;
			__obf_state_97_3:
				{
					result = num2;
					num3 = num4;
					goto IL_009f;
				}
			IL_0087:
				goto __obf_state_97_4;
			IL_009f:
				goto __obf_state_97_1;


		}

		public int AcquireOldest()
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num2 = default;
										goto __obf_state_98_default;
					__obf_state_98_1:
						states[num2] = 3;
						goto IL_004c;
					__obf_state_98_default:
						Monitor.Enter(obj, ref lockTaken);
						num2 = ((BattleWorldSnapshotRing)(this)).FindPublishedAtOrBefore((-1));
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto __obf_state_98_1;
						}
						goto IL_004c;
					__obf_state_98_2:
						{
							return num2;
						}
					IL_004c:
						goto __obf_state_98_2;


				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public void EndWrite(int slot)
		{
			switch (0)
			{
			}
			object obj = gate;
			bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			try
			{
				switch (0)
				{
				}
				Monitor.Enter(obj, ref lockTaken);
				BattleWorldSnapshot battleWorldSnapshot = snapshots[slot];
				ticks[slot] = ((BattleWorldSnapshot)(battleWorldSnapshot)).Tick;
				sequences[slot] = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
				states[slot] = 2;
				Monitor.PulseAll(gate);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public int Acquire(int current, long maxSequence, long maxTick)
		{
			switch (0)
			{
			default:
			{
				object obj = gate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					int num = 4;
					long num6 = default;
					long num3 = default;
					int num4 = default;
					long num5 = default;
					int num2 = default;
					long num9 = default;
					while (true)
					{
						long num8;
						switch (num)
						{
						case 15:
							if (num6 > readSequence)
							{
								num = 3;
								break;
							}
							goto IL_02b6;
						case 2:
							num3 = sequences[num4];
							if (num3 > num5)
							{
								num = 16;
								break;
							}
							goto IL_00a6;
						case 6:
						{
							states[current] = 2;
							long num7 = sequences[current];
							if (num7 > num6)
							{
								num6 = num7;
							}
							goto IL_01fe;
						}
						case 7:
							num = ((num2 >= 0) ? 13 : 1);
							break;
						case 0:
							if (ticks[num4] <= maxTick)
							{
								num = 11;
								break;
							}
							goto IL_00a6;
						case 12:
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_013d;
						case 17:
						{
							long num10 = num9;
							num2 = -1;
							num5 = num10;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_013d;
						}
						case 1:
							return current;
						case 11:
							num2 = num4;
							num5 = num3;
							goto IL_00a6;
						case 9:
							num8 = sequences[current];
							goto IL_02ce;
						case 14:
							num8 = 0;
							goto IL_02ce;
						case 13:
							states[num2] = 3;
							num6 = num5 - (1);
							if (current >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 6;
								break;
							}
							goto IL_01fe;
						case 10:
							if (states[num4] == 2)
							{
								num = 2;
								break;
							}
							goto IL_00a6;
						case 5:
							num = ((num4 >= states.Length) ? 7 : 10);
							break;
						case 3:
							readSequence = num6;
							goto IL_02b6;
						default:
							Monitor.Enter(obj, ref lockTaken);
							num = ((current < 0) ? 14 : 9);
							break;
						case 16:
							if (num3 <= maxSequence)
							{
								num = 0;
								break;
							}
							goto IL_00a6;
						case 8:
							{
								Monitor.PulseAll(gate);
								return num2;
							}
							IL_02b6:
							num = 8;
							break;
							IL_00a6:
							num = 12;
							break;
							IL_01fe:
							num = 15;
							break;
							IL_02ce:
							num9 = num8;
							num = 17;
							break;
							IL_013d:
							num = 5;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public void Release(int slot)
		{
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (slot < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 1:
				{
					object obj = gate;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						num = 1;
												goto __obf_state_99_0;
						__obf_state_99_default:
							Monitor.Enter(obj, ref lockTaken);
							num2 = sequences[slot];
							states[slot] = 2;
							if (num2 > readSequence)
							{
								goto __obf_state_99_0;
							}
							goto IL_00b8;
						__obf_state_99_0:
							readSequence = num2;
							goto IL_00b8;
						__obf_state_99_2:
							{
								Monitor.PulseAll(gate);
								return;
							}
						IL_00b8:
							goto __obf_state_99_2;


					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				}
				num = 1;
			}
		}
	}
}
