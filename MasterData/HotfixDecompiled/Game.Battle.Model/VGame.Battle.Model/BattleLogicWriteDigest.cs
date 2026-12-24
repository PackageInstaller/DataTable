namespace VGame.Battle.Model
{
	[LogTrackIgnore]
	public sealed class BattleLogicWriteDigest
	{
		public readonly struct Scope : IDisposable
		{
			private readonly BattleLogicWriteDigest previous;

			internal Scope(BattleLogicWriteDigest previous)
			{
				this.previous = previous;
			}

			[LogTrackIgnore]
			public void Dispose()
			{
				current = previous;
			}
		}

		[ThreadStatic]
		private static BattleLogicWriteDigest current;

		private ulong hash = (ulong)-2078137563;

		private readonly ulong[] frames = new ulong[256];

		private int firstFrame;

		private int lastFrame;

		private bool battleEnded;

		[LogTrackIgnore]
		public static BattleLogicWriteDigest Current
		{
			get
			{
				if (current != null)
				{
					switch (0)
					{
					}
					if (!current.battleEnded)
					{
						return current;
					}
				}
				return null;
			}
		}

		[LogTrackIgnore]
		public ulong Value
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return hash;
					case 2:
						return (ulong)(1);
					}
					num = ((hash == 0L) ? 2 : 1);
				}
			}
		}

		[LogTrackIgnore]
		public ulong CompletedValue => frames[ExprUtility.Rem((lastFrame), (frames.Length))];

		[LogTrackIgnore]
		public static Scope Enter(BattleLogicWriteDigest digest)
		{
			Scope result = new Scope(current);
			current = digest;
			return result;
		}

		[LogTrackIgnore]
		public void Mix(long word)
		{
			ulong num = (ulong)ExprUtility.Multiply(((long)hash ^ word), (885554345 * -551212383780463731L));
			hash = num ^ (num >> ExprUtility.Add((-883016648), (883016679)));
		}

		[LogTrackIgnore]
		public void CompleteFrame(int frame, bool battleEnded)
		{
						goto __obf_state_2438_default;
			__obf_state_2438_0:
				firstFrame = frame;
				goto IL_0062;
			__obf_state_2438_1:
				if (frame != lastFrame + (1))
				{
					goto IL_0033;
				}
				goto IL_0062;
			__obf_state_2438_4:
				if (frame != lastFrame)
				{
					goto __obf_state_2438_1;
				}
				goto IL_0062;
			__obf_state_2438_default:
				if (firstFrame != 0)
				{
					goto __obf_state_2438_4;
				}
				goto IL_0033;
			__obf_state_2438_2:
				{
					firstFrame = Math.Max(firstFrame, ExprUtility.Add((frame - frames.Length), (1)));
					frames[frame % frames.Length] = ((BattleLogicWriteDigest)(this)).Value;
					lastFrame = frame;
					this.battleEnded = battleEnded;
					return;
				}
			IL_0062:
				goto __obf_state_2438_2;
			IL_0033:
				goto __obf_state_2438_0;


		}

		[LogTrackIgnore]
		public string CaptureFrames(int reportedFrame, out int start)
		{
			int num = 0;
			byte[] array = default;
			int num3 = default;
			int num2 = default;
			int num6 = default;
			int num4 = default;
			ulong num5 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array = new byte[ExprUtility.Add((num3 - start), (1)) * 8];
					num2 = start;
					num6 = 0;
					goto IL_008b;
				case 5:
					num = ((num4 < 8) ? 2 : 7);
					break;
				case 2:
				{
					byte[] array2 = array;
					int num7 = num6;
					num6 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					array2[num7] = (byte)num5;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					num5 >>= 8;
					goto IL_0159;
				}
				default:
					start = Math.Max(firstFrame, Math.Max(1, ExprUtility.Subtract((reportedFrame), (199))));
					num3 = Math.Min(lastFrame, reportedFrame);
					if (num3 >= start)
					{
						num = 3;
						break;
					}
					return null;
				case 6:
					num5 = frames[ExprUtility.Rem((num2), (frames.Length))];
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0159;
				case 7:
					num2 += 1;
					goto IL_008b;
				case 4:
					num = ((num2 > num3) ? 1 : 6);
					break;
				case 1:
					{
						return Convert.ToBase64String(array);
					}
					IL_0159:
					num = 5;
					break;
					IL_008b:
					num = 4;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public void Input(int key, int role, int[] args)
		{
			int num = 2;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = args.Length;
					break;
				case 4:
					num2 = 0;
					break;
				case 3:
					((BattleLogicWriteDigest)(this)).Mix((args[num5]));
					num5 += 1;
					goto IL_0029;
				case 5:
					if (num5 < num3)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					num3 = num4;
					((BattleLogicWriteDigest)(this)).Mix((num3));
					num5 = 0;
					goto IL_0029;
				default:
					{
						((BattleLogicWriteDigest)(this)).Mix((8));
						((BattleLogicWriteDigest)(this)).Mix((key));
						((BattleLogicWriteDigest)(this)).Mix((role));
						num = ((args != null) ? 0 : 4);
						continue;
					}
					IL_0029:
					num = 5;
					continue;
				}
				num4 = num2;
				num = 1;
			}
		}

		[LogTrackIgnore]
		public void Numeric(Entity owner, int id, long oldValue, long newValue)
		{
			long num2 = default;
						goto __obf_state_2439_default;
			__obf_state_2439_0:
				if (oldValue != newValue)
				{
					goto __obf_state_2439_2;
				}
				return;
			__obf_state_2439_default:
				num2 = BattleTraceNumericOwner.Key((Entity)(owner));
				if (num2 != 0L)
				{
					goto __obf_state_2439_0;
				}
				return;
			__obf_state_2439_2:
				((BattleLogicWriteDigest)(this)).Mix((1));
				((BattleLogicWriteDigest)(this)).Mix((num2));
				((BattleLogicWriteDigest)(this)).Mix((id));
				((BattleLogicWriteDigest)(this)).Mix((oldValue));
				((BattleLogicWriteDigest)(this)).Mix((newValue));
				return;


		}

		[LogTrackIgnore]
		public unsafe void Position(int unit, in TSVector oldValue, in TSVector value)
		{
			if (unit == 0)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 0:
				{
					fP = oldValue.y;
					long num4 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.y;
					if (num4 == ((FP*)((nint)(&fP)))->RawValue)
					{
						num = 1;
						break;
					}
					goto IL_004d;
				}
				case 1:
				{
					fP = oldValue.z;
					long num3 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.z;
					if (num3 == ((FP*)((nint)(&fP)))->RawValue)
					{
						return;
					}
					goto IL_004d;
				}
				default:
				{
					fP = oldValue.x;
					long num2 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.x;
					if (num2 == ((FP*)((nint)(&fP)))->RawValue)
					{
						num = 0;
						break;
					}
					goto IL_004d;
				}
				case 3:
					{
						((BattleLogicWriteDigest)(this)).Mix((2));
						((BattleLogicWriteDigest)(this)).Mix((unit));
						fP = value.x;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						fP = value.y;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						fP = value.z;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						return;
					}
					IL_004d:
					num = 3;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public unsafe void Rotation(int unit, in TSQuaternion oldValue, in TSQuaternion value)
		{
			if (unit == 0)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 2:
				{
					fP = oldValue.w;
					long num4 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.w;
					if (num4 == ((FP*)((nint)(&fP)))->RawValue)
					{
						return;
					}
					goto IL_0054;
				}
				case 4:
				{
					fP = oldValue.y;
					long num5 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.y;
					if (num5 == ((FP*)((nint)(&fP)))->RawValue)
					{
						num = 0;
						break;
					}
					goto IL_0054;
				}
				case 0:
				{
					fP = oldValue.z;
					long num3 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.z;
					if (num3 == ((FP*)((nint)(&fP)))->RawValue)
					{
						num = 2;
						break;
					}
					goto IL_0054;
				}
				default:
				{
					fP = oldValue.x;
					long num2 = ((FP*)((nint)(&fP)))->RawValue;
					fP = value.x;
					if (num2 == ((FP*)((nint)(&fP)))->RawValue)
					{
						num = 4;
						break;
					}
					goto IL_0054;
				}
				case 3:
					{
						((BattleLogicWriteDigest)(this)).Mix((3));
						((BattleLogicWriteDigest)(this)).Mix((unit));
						fP = value.x;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						fP = value.y;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						fP = value.z;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						fP = value.w;
						((BattleLogicWriteDigest)(this)).Mix((((FP*)((nint)(&fP)))->RawValue));
						return;
					}
					IL_0054:
					num = 3;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public void Buff(Entity owner, int config, int level, bool added)
		{
			int num = 1;
			BattleLogicWriteDigest battleLogicWriteDigest3 = default;
			long num3 = default;
			BattleLogicWriteDigest battleLogicWriteDigest = default;
			int num2 = default;
			while (true)
			{
				BattleLogicWriteDigest battleLogicWriteDigest2;
				int num4;
				switch (num)
				{
				case 2:
					if (!added)
					{
						battleLogicWriteDigest3 = this;
						num = 3;
					}
					else
					{
						battleLogicWriteDigest3 = this;
						num = 4;
					}
					break;
				case 3:
					battleLogicWriteDigest2 = battleLogicWriteDigest3;
					num4 = 5;
					goto IL_007c;
				default:
					num3 = BattleTraceNumericOwner.Key((Entity)(owner));
					if (num3 == 0L)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					battleLogicWriteDigest2 = battleLogicWriteDigest3;
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_007c;
				case 0:
					{
						((BattleLogicWriteDigest)(battleLogicWriteDigest)).Mix((num2));
						((BattleLogicWriteDigest)(this)).Mix((num3));
						((BattleLogicWriteDigest)(this)).Mix((config));
						((BattleLogicWriteDigest)(this)).Mix((level));
						return;
					}
					IL_007c:
					num2 = num4;
					battleLogicWriteDigest = battleLogicWriteDigest2;
					num = 0;
					break;
				}
			}
		}
	}
}
