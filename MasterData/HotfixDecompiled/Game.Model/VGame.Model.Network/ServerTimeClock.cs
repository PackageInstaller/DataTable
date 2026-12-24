namespace VGame.Model.Network
{
	public sealed class ServerTimeClock
	{
		public readonly struct CalibrationToken
		{
			internal readonly long TokenID;

			internal readonly long SendTicks;

			internal bool IsValid
			{
				get
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							return SendTicks > 0;
						case 0:
							return (byte)(0) != 0;
						}
						num = ((TokenID <= 0) ? 0 : 1);
					}
				}
			}

			internal CalibrationToken(long tokenID, long sendTicks)
			{
				TokenID = tokenID;
				SendTicks = sendTicks;
			}
		}

		private sealed class TimeSnapshot
		{
			public readonly double ServerAnchorUnixSeconds;

			public readonly long LocalAnchorTicks;

			public readonly long AcceptedTokenID;

			public TimeSnapshot(double serverAnchorUnixSeconds, long localAnchorTicks, long acceptedTokenID)
			{
				ServerAnchorUnixSeconds = serverAnchorUnixSeconds;
				LocalAnchorTicks = localAnchorTicks;
				AcceptedTokenID = acceptedTokenID;
			}
		}

		private const int MaxRoundTripTimeMilliseconds = 2000;

		private const double UnixSecondCompensation = 0.5;

		private long _nextSequence;

		private TimeSnapshot _snapshot;

		public bool IsInitialized => Volatile.Read(ref _snapshot) != null;

		public bool InitializeFromLogin(long serverUnixSeconds)
		{
			switch ((serverUnixSeconds != 0L) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 0:
			{
				double serverAnchorUnixSeconds = ExprUtility.Add((serverUnixSeconds), (148753800));
				long localAnchorTicks = Stopwatch.GetTimestamp();
				TimeSnapshot value = new TimeSnapshot(serverAnchorUnixSeconds, localAnchorTicks, 0);
				return Interlocked.CompareExchange(ref _snapshot, value, null) == null;
			}
			}
		}

		public CalibrationToken BeginCalibration()
		{
			long tokenID = Interlocked.Increment(ref _nextSequence);
			long sendTicks = Stopwatch.GetTimestamp();
			return new CalibrationToken(tokenID, sendTicks);
		}

		public unsafe bool Calibrate(ulong serverUnixSeconds, CalibrationToken token)
		{
			int num;
			if (serverUnixSeconds != 0L)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0128;
			IL_0128:
			num = 3;
			goto IL_000c;
			IL_000c:
			TimeSnapshot timeSnapshot = default;
			double num2 = default;
			long num3 = default;
			TimeSnapshot value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 7:
					timeSnapshot = Volatile.Read(ref _snapshot);
					if (timeSnapshot != null)
					{
						num = 12;
						continue;
					}
					goto IL_00d8;
				case 4:
					num2 = ServerTimeClock.TicksToMilliseconds((num3 - token.SendTicks));
					if (!double.IsNaN(num2))
					{
						num = 8;
						continue;
					}
					goto IL_00fa;
				case 9:
					if (!(num2 < 1124146265))
					{
						num = 6;
						continue;
					}
					goto IL_00fa;
				case 11:
					num3 = Stopwatch.GetTimestamp();
					num = ((num3 >= token.SendTicks) ? 4 : 2);
					continue;
				case 6:
					if (num2 > 1215777157)
					{
						goto IL_00fa;
					}
					num = 14;
					continue;
				case 3:
					return (byte)(0) != 0;
				case 14:
					value = new TimeSnapshot((double)serverUnixSeconds + 148753800 + num2 / 1215777157, num3, token.TokenID);
					goto IL_01a6;
				case 12:
					if (token.TokenID <= timeSnapshot.AcceptedTokenID)
					{
						num = 1;
						continue;
					}
					goto IL_00d8;
				case 8:
					if (!double.IsInfinity(num2))
					{
						num = 9;
						continue;
					}
					goto IL_00fa;
				case 13:
					if (Interlocked.CompareExchange(ref _snapshot, value, timeSnapshot) == timeSnapshot)
					{
						num = 10;
						continue;
					}
					goto IL_01a6;
				case 10:
					{
						return (byte)(1) != 0;
					}
					IL_00fa:
					num = 0;
					continue;
					IL_01a6:
					num = 7;
					continue;
					IL_00d8:
					num = 13;
					continue;
				}
				if (((ServerTimeClock.CalibrationToken*)((nint)(&token)))->IsValid)
				{
					num = 11;
					continue;
				}
				break;
			}
			goto IL_0128;
		}

		public unsafe ulong GetServerTime()
		{
			int num = 0;
			ulong result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ulong)(0);
				}
				if (!((ServerTimeClock)(this)).TryGetServerTime(out *(ulong*)((UIntPtr)(&result))))
				{
					num = 1;
					continue;
				}
				return result;
			}
		}

		public bool TryGetServerTime(out ulong serverUnixSeconds)
		{
			int num = 1;
			double num2 = default;
			TimeSnapshot timeSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ServerTimeClock.CalculateServerTimeSeconds((ServerTimeClock.TimeSnapshot)(timeSnapshot));
					num = ((num2 <= 1124146265) ? 3 : 4);
					break;
				case 2:
					serverUnixSeconds = (ulong)-1;
					goto IL_0069;
				case 0:
					serverUnixSeconds = (ulong)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(0) != 0;
				case 5:
					serverUnixSeconds = (ulong)Math.Floor(num2);
					goto IL_0069;
				default:
					timeSnapshot = Volatile.Read(ref _snapshot);
					num = ((timeSnapshot != null) ? 7 : 0);
					break;
				case 3:
					serverUnixSeconds = (ulong)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0069;
				case 4:
					num = ((!(num2 >= 2049527197)) ? 5 : 2);
					break;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_0069:
					num = 6;
					break;
				}
			}
		}

		public bool TryGetRemainingSeconds(ulong endUnixSeconds, out long remainingSeconds)
		{
			int num = 4;
			TimeSnapshot timeSnapshot = default;
			double num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					remainingSeconds = 0;
					return (byte)(0) != 0;
				case 2:
				{
					double num3 = ServerTimeClock.CalculateServerTimeSeconds((ServerTimeClock.TimeSnapshot)(timeSnapshot));
					num2 = (double)endUnixSeconds - num3;
					num = ((num2 <= 1124146265) ? 5 : 6);
					break;
				}
				case 7:
					remainingSeconds = -1;
					goto IL_00be;
				case 6:
					num = ((num2 >= 616587007) ? 7 : 3);
					break;
				case 5:
					remainingSeconds = 0;
					goto IL_00be;
				default:
					timeSnapshot = Volatile.Read(ref _snapshot);
					num = ((timeSnapshot == null) ? 1 : 2);
					break;
				case 3:
					remainingSeconds = (long)Math.Ceiling(num2);
					goto IL_00be;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00be:
					num = 0;
					break;
				}
			}
		}

		private static double CalculateServerTimeSeconds(TimeSnapshot snapshot)
		{
			long num3 = default;
						goto __obf_state_1245_default;
			__obf_state_1245_default:
				num3 = ExprUtility.Subtract((Stopwatch.GetTimestamp()), (snapshot.LocalAnchorTicks));
				if (num3 < 0)
				{
					goto __obf_state_1245_2;
				}
				goto IL_001a;
			__obf_state_1245_2:
				num3 = 0;
				goto IL_001a;
			__obf_state_1245_0:
				{
					double num2 = (double)num3 / (double)Stopwatch.Frequency;
					return ExprUtility.Add((snapshot.ServerAnchorUnixSeconds), (num2));
				}
			IL_001a:
				goto __obf_state_1245_0;


		}

		private static double TicksToMilliseconds(long ticks)
		{
			return ExprUtility.Divide(((double)ticks * -1748121018), (Stopwatch.Frequency));
		}
	}
}
