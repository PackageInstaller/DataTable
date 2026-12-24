namespace VGame.Battle.Model
{
	public sealed class BattleClock
	{
		public BattleMainClock Main { get; }

		public BattleLogicClock Logic { get; }

		public long MainFixedPulseIndex => ((BattleMainClock)(((BattleClock)(this)).Main)).FixedPulseIndex;

		public long LogicTickIndex => ((BattleLogicClock)(((BattleClock)(this)).Logic)).TickIndex;

		public long PreBattleTickCount => ((BattleLogicClock)(((BattleClock)(this)).Logic)).PreBattleTickCount;

		public long SourceMainFixedFrame => ((BattleMainClock)(((BattleClock)(this)).Main)).SourceFixedFrame;

		public long MainElapsedRaw => ((BattleMainClock)(((BattleClock)(this)).Main)).ElapsedRaw;

		public long LogicElapsedRaw => ((BattleLogicClock)(((BattleClock)(this)).Logic)).ElapsedRaw;

		public long SourceMainFixedTimeRaw => ((BattleMainClock)(((BattleClock)(this)).Main)).SourceFixedTimeRaw;

		public long OriginalFixedDeltaRaw => ((BattleLogicClock)(((BattleClock)(this)).Logic)).OriginalFixedDeltaRaw;

		public long CurrentFixedDeltaRaw => ((BattleLogicClock)(((BattleClock)(this)).Logic)).CurrentFixedDeltaRaw;

		public long TimeScaleRaw => ((BattleLogicClock)(((BattleClock)(this)).Logic)).TimeScaleRaw;

		public long FrameMismatchCount => ((BattleLogicClock)(((BattleClock)(this)).Logic)).FrameMismatchCount;

		public BattleClock(long originalFixedDeltaRaw)
		{
			Main = new BattleMainClock();
			Logic = new BattleLogicClock(originalFixedDeltaRaw);
		}

		public void RecordMainFixedPulse(long sourceFrame, long sourceTimeRaw, long fixedDeltaRaw)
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
				((BattleMainClock)(((BattleClock)(this)).Main)).RecordFixedPulse((sourceFrame), (sourceTimeRaw), (fixedDeltaRaw));
				return;
			}
			TraceRt.E3((90003037), ((int)(sourceFrame ^ (sourceFrame >> 32))), ((int)(sourceTimeRaw ^ ExprUtility.ShiftRight((sourceTimeRaw), (32)))), ((int)ExprUtility.Xor((fixedDeltaRaw), (fixedDeltaRaw >> 32))));
			goto IL_0021;
		}

		public void BeginLogicTick(int expectedFrameIndex, long externalTimeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleLogicClock)(((BattleClock)(this)).Logic)).BeginTick((expectedFrameIndex), (externalTimeScaleRaw));
				return;
			}
			TraceRt.E2((16011271), (expectedFrameIndex), ((int)ExprUtility.Xor((externalTimeScaleRaw), (externalTimeScaleRaw >> 32))));
			goto IL_0043;
		}

		public void SetLogicTimeScale(long timeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleLogicClock)(((BattleClock)(this)).Logic)).SetNextLogicTimeScale((timeScaleRaw));
				return;
			}
			TraceRt.E1((36894095), ((int)(timeScaleRaw ^ (timeScaleRaw >> 32))));
			goto IL_0020;
		}

		public void RecordPreBattleTick(long externalTimeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleLogicClock)(((BattleClock)(this)).Logic)).RecordPreBattleTick((externalTimeScaleRaw));
				return;
			}
			TraceRt.E1((478596853), ((int)(externalTimeScaleRaw ^ ExprUtility.ShiftRight((externalTimeScaleRaw), (32)))));
			goto IL_004a;
		}

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BattleMainClock)(((BattleClock)(this)).Main)).Reset();
				((BattleLogicClock)(((BattleClock)(this)).Logic)).Reset();
				return;
			}
			TraceRt.E0((503058335));
			goto IL_0029;
		}
	}
}
