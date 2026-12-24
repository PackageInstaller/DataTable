namespace VGame.Battle.Model
{
	public sealed class BattleMainClock
	{
		private long sourceFixedTimeRaw;

		public long FixedPulseIndex
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleMainClock battleMainClock = default;
				long num2 = default;
				while (true)
				{
					BattleMainClock battleMainClock2;
					long num3;
					switch (num)
					{
					case 0:
						battleMainClock2 = battleMainClock;
						num3 = TraceRt.WL((num2), (69365448));
						goto IL_004a;
					default:
						battleMainClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleMainClock = battleMainClock2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 1:
						{
							battleMainClock.<FixedPulseIndex>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleMainClock = battleMainClock2;
						num = 1;
						break;
					}
				}
			}
		}

		public long SourceFixedFrame
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleMainClock battleMainClock = default;
				long num2 = default;
				while (true)
				{
					BattleMainClock battleMainClock2;
					long num3;
					switch (num)
					{
					case 1:
						battleMainClock2 = battleMainClock;
						num3 = TraceRt.WL((num2), (418880481));
						goto IL_0050;
					default:
						battleMainClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleMainClock = battleMainClock2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							battleMainClock.<SourceFixedFrame>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleMainClock = battleMainClock2;
						num = 0;
						break;
					}
				}
			}
		}

		public long ElapsedRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				long num2 = default;
				BattleMainClock battleMainClock = default;
				while (true)
				{
					BattleMainClock battleMainClock2;
					long num3;
					switch (num)
					{
					default:
						battleMainClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleMainClock = battleMainClock2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						battleMainClock2 = battleMainClock;
						num3 = TraceRt.WL((num2), (376999745));
						goto IL_0050;
					case 2:
						{
							battleMainClock.<ElapsedRaw>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleMainClock = battleMainClock2;
						num = 2;
						break;
					}
				}
			}
		}

		public long SourceFixedTimeRaw => Volatile.Read(ref sourceFixedTimeRaw);

		public void RecordFixedPulse(long sourceFrame, long sourceTimeRaw, long fixedDeltaRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				long num2 = ((BattleMainClock)(this)).FixedPulseIndex;
				((BattleMainClock)(this)).FixedPulseIndex = (num2 + (1));
				((BattleMainClock)(this)).SourceFixedFrame = (sourceFrame);
				Volatile.Write(ref sourceFixedTimeRaw, sourceTimeRaw);
				((BattleMainClock)(this)).ElapsedRaw = (ExprUtility.Add((((BattleMainClock)(this)).ElapsedRaw), (fixedDeltaRaw)));
				return;
			}
			}
			TraceRt.E3((423141455), ((int)ExprUtility.Xor((sourceFrame), (sourceFrame >> 32))), ((int)(sourceTimeRaw ^ (sourceTimeRaw >> 32))), ((int)(fixedDeltaRaw ^ ExprUtility.ShiftRight((fixedDeltaRaw), (32)))));
			goto IL_0021;
		}

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleMainClock)(this)).FixedPulseIndex = (ExprUtility.Multiply((-1691519837), (0)));
				((BattleMainClock)(this)).SourceFixedFrame = (ExprUtility.Multiply((-1691519837), (0)));
				((BattleMainClock)(this)).ElapsedRaw = (0);
				Volatile.Write(ref sourceFixedTimeRaw, 0);
				return;
			}
			TraceRt.E0((268620046));
			goto IL_0021;
		}
	}
}
