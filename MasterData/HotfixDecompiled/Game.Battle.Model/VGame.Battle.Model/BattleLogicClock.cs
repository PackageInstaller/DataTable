namespace VGame.Battle.Model
{
	public sealed class BattleLogicClock
	{
		private long currentTickAppliedDeltaRaw;

		public long TickIndex
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleLogicClock battleLogicClock = default;
				long num2 = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					case 2:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (ExprUtility.Multiply((-970527085), (1721155440))));
						goto IL_0059;
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 1:
						{
							battleLogicClock.<TickIndex>k__BackingField = num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 1;
						break;
					}
				}
			}
		}

		public long PreBattleTickCount { get; private set; }

		public long ElapsedRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				long num2 = default;
				BattleLogicClock battleLogicClock = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (420244708));
						goto IL_0050;
					case 0:
						{
							battleLogicClock.<ElapsedRaw>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 0;
						break;
					}
				}
			}
		}

		public long OriginalFixedDeltaRaw { get; }

		public long CurrentFixedDeltaRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleLogicClock battleLogicClock = default;
				long num2 = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					case 2:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (482558524));
						goto IL_004a;
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							battleLogicClock.<CurrentFixedDeltaRaw>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 1;
						break;
					}
				}
			}
		}

		public long TimeScaleRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				long num2 = default;
				BattleLogicClock battleLogicClock = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 1:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (348467179));
						goto IL_0050;
					case 0:
						{
							battleLogicClock.<TimeScaleRaw>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 0;
						break;
					}
				}
			}
		}

		public long LogicTimeScaleRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				long num2 = default;
				BattleLogicClock battleLogicClock = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (275390538));
						goto IL_004a;
					case 2:
						{
							battleLogicClock.<LogicTimeScaleRaw>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 2;
						break;
					}
				}
			}
		}

		public long NextLogicTimeScaleRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				long num2 = default;
				BattleLogicClock battleLogicClock = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (315454395));
						goto IL_0050;
					case 1:
						{
							battleLogicClock.<NextLogicTimeScaleRaw>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 1;
						break;
					}
				}
			}
		}

		public long ExternalTimeScaleRaw
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				long num2 = default;
				BattleLogicClock battleLogicClock = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					long num3;
					switch (num)
					{
					default:
						battleLogicClock2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WL((num2), (300870958));
						goto IL_004a;
					case 1:
						{
							battleLogicClock.<ExternalTimeScaleRaw>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 1;
						break;
					}
				}
			}
		}

		public long FrameMismatchCount { get; private set; }

		public bool bSetNextTimeScale
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BattleLogicClock battleLogicClock = default;
				int num2 = default;
				while (true)
				{
					BattleLogicClock battleLogicClock2;
					int num3;
					switch (num)
					{
					case 0:
						battleLogicClock2 = battleLogicClock;
						num3 = TraceRt.WI((num2), (91167452));
						goto IL_0050;
					default:
						battleLogicClock2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleLogicClock = battleLogicClock2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							battleLogicClock.<bSetNextTimeScale>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 2;
						break;
					}
				}
			}
		}

		public BattleLogicClock(long originalFixedDeltaRaw)
		{
			OriginalFixedDeltaRaw = originalFixedDeltaRaw;
			((BattleLogicClock)(this)).ResetTimeScale();
		}

		public void BeginTick(int expectedFrameIndex, long externalTimeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00ab;
			IL_00ab:
			num = 5;
			goto IL_0008;
			IL_0008:
			BattleLogicClock battleLogicClock2 = default;
			long num3 = default;
			while (true)
			{
				BattleLogicClock battleLogicClock;
				long num2;
				switch (num)
				{
				case 5:
				{
					long num4 = ((BattleLogicClock)(this)).TickIndex;
					((BattleLogicClock)(this)).TickIndex = (num4 + (1));
					if (((BattleLogicClock)(this)).bSetNextTimeScale)
					{
						num = 6;
						continue;
					}
					goto IL_0040;
				}
				case 3:
					battleLogicClock2.currentTickAppliedDeltaRaw = num3;
					if (((BattleLogicClock)(this)).TickIndex != expectedFrameIndex)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					long num4 = ((BattleLogicClock)(this)).FrameMismatchCount;
					((BattleLogicClock)(this)).FrameMismatchCount = (num4 + (1));
					return;
				}
				case 6:
					((BattleLogicClock)(this)).LogicTimeScaleRaw = (((BattleLogicClock)(this)).NextLogicTimeScaleRaw);
					goto IL_0040;
				case 0:
					((BattleLogicClock)(this)).bSetNextTimeScale = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((BattleLogicClock)(this)).ExternalTimeScaleRaw = (externalTimeScaleRaw);
					((BattleLogicClock)(this)).UpdateStep();
					((BattleLogicClock)(this)).ElapsedRaw = (((BattleLogicClock)(this)).ElapsedRaw + ((BattleLogicClock)(this)).CurrentFixedDeltaRaw);
					battleLogicClock = this;
					num2 = ((BattleLogicClock)(this)).CurrentFixedDeltaRaw;
					if (TraceRt.On)
					{
						num3 = num2;
						battleLogicClock2 = battleLogicClock;
						num = 1;
						continue;
					}
					goto IL_01ad;
				case 1:
					{
						battleLogicClock = battleLogicClock2;
						num2 = TraceRt.WL((num3), (60310016));
						goto IL_01ad;
					}
					IL_01ad:
					num3 = num2;
					battleLogicClock2 = battleLogicClock;
					num = 3;
					continue;
					IL_0040:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E2((379780461), (expectedFrameIndex), ((int)(externalTimeScaleRaw ^ (externalTimeScaleRaw >> 32))));
			goto IL_00ab;
		}

		public void SetNextLogicTimeScale(long timeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleLogicClock)(this)).bSetNextTimeScale = (((byte)(1))) != 0;
				((BattleLogicClock)(this)).NextLogicTimeScaleRaw = (timeScaleRaw);
				return;
			}
			TraceRt.E1((163555302), ((int)ExprUtility.Xor((timeScaleRaw), (timeScaleRaw >> 32))));
			goto IL_0045;
		}

		public void SetLogicTimeScale(long timeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0046;
			IL_0046:
			num = 4;
			goto IL_000b;
			IL_000b:
			BattleLogicClock battleLogicClock = default;
			long num2 = default;
			while (true)
			{
				BattleLogicClock battleLogicClock2;
				long num3;
				switch (num)
				{
				case 3:
					battleLogicClock.currentTickAppliedDeltaRaw = num2;
					return;
				case 0:
					((BattleLogicClock)(this)).ElapsedRaw = (ExprUtility.Add((((BattleLogicClock)(this)).ElapsedRaw), (ExprUtility.Subtract((((BattleLogicClock)(this)).CurrentFixedDeltaRaw), (currentTickAppliedDeltaRaw)))));
					battleLogicClock2 = this;
					num3 = ((BattleLogicClock)(this)).CurrentFixedDeltaRaw;
					if (TraceRt.On)
					{
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 2;
						continue;
					}
					goto IL_013c;
				case 2:
					battleLogicClock2 = battleLogicClock;
					num3 = TraceRt.WL((num2), (214862565));
					goto IL_013c;
				case 4:
					{
						((BattleLogicClock)(this)).LogicTimeScaleRaw = (timeScaleRaw);
						((BattleLogicClock)(this)).UpdateStep();
						if (((BattleLogicClock)(this)).TickIndex > 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_013c:
					num2 = num3;
					battleLogicClock = battleLogicClock2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-2047767835), (880992047))), ((int)(timeScaleRaw ^ (timeScaleRaw >> 32))));
			goto IL_0046;
		}

		public void RecordPreBattleTick(long externalTimeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00a3;
			IL_00a3:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleLogicClock)(this)).SetLogicTimeScale((((BattleLogicClock)(this)).NextLogicTimeScaleRaw));
					goto IL_0034;
				case 1:
				{
					long num2 = ((BattleLogicClock)(this)).PreBattleTickCount;
					((BattleLogicClock)(this)).PreBattleTickCount = (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					if (((BattleLogicClock)(this)).bSetNextTimeScale)
					{
						num = 2;
						continue;
					}
					goto IL_0034;
				}
				case 3:
					{
						((BattleLogicClock)(this)).bSetNextTimeScale = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((BattleLogicClock)(this)).ExternalTimeScaleRaw = (externalTimeScaleRaw);
						((BattleLogicClock)(this)).UpdateStep();
						return;
					}
					IL_0034:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((485293737), ((int)(externalTimeScaleRaw ^ ExprUtility.ShiftRight((externalTimeScaleRaw), (32)))));
			goto IL_00a3;
		}

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0026;
			IL_0026:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleLogicClock battleLogicClock = default;
			long num2 = default;
			while (true)
			{
				BattleLogicClock battleLogicClock2;
				long num3;
				switch (num)
				{
				case 0:
					battleLogicClock2 = battleLogicClock;
					num3 = TraceRt.WL((num2), (87825087));
					goto IL_0112;
				case 3:
					((BattleLogicClock)(this)).TickIndex = (0);
					((BattleLogicClock)(this)).PreBattleTickCount = (ExprUtility.Multiply((-1691519837), (0)));
					((BattleLogicClock)(this)).ElapsedRaw = (0);
					((BattleLogicClock)(this)).ResetTimeScale();
					((BattleLogicClock)(this)).FrameMismatchCount = (0);
					battleLogicClock2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						battleLogicClock = battleLogicClock2;
						num = 0;
						continue;
					}
					goto IL_0112;
				case 1:
					{
						battleLogicClock.currentTickAppliedDeltaRaw = num2;
						return;
					}
					IL_0112:
					num2 = num3;
					battleLogicClock = battleLogicClock2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1935484771), (1824592255))));
			goto IL_0026;
		}

		public unsafe void ResetBattleTimeScale()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP one = FP.One;
				((BattleLogicClock)(this)).LogicTimeScaleRaw = (((FP*)((nint)(&one)))->RawValue);
				one = FP.One;
				((BattleLogicClock)(this)).NextLogicTimeScaleRaw = (((FP*)((nint)(&one)))->RawValue);
				((BattleLogicClock)(this)).bSetNextTimeScale = (((byte)(0))) != 0;
				((BattleLogicClock)(this)).UpdateStep();
				return;
			}
			}
			TraceRt.E0((531597048));
			goto IL_003a;
		}

		private unsafe void ResetTimeScale()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP one = FP.One;
				((BattleLogicClock)(this)).LogicTimeScaleRaw = (((FP*)((nint)(&one)))->RawValue);
				one = FP.One;
				((BattleLogicClock)(this)).ExternalTimeScaleRaw = (((FP*)((nint)(&one)))->RawValue);
				((BattleLogicClock)(this)).UpdateStep();
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((2049957653), (1422594170))));
			goto IL_0038;
		}

		private unsafe void UpdateStep()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FP fP = (FP.FromRaw((((BattleLogicClock)(this)).LogicTimeScaleRaw))) * (FP.FromRaw((((BattleLogicClock)(this)).ExternalTimeScaleRaw)));
				((BattleLogicClock)(this)).TimeScaleRaw = (((FP*)((nint)(&fP)))->RawValue);
				fP = (FP.FromRaw((((BattleLogicClock)(this)).OriginalFixedDeltaRaw))) * (FP.FromRaw((((BattleLogicClock)(this)).TimeScaleRaw)));
				((BattleLogicClock)(this)).CurrentFixedDeltaRaw = (((FP*)((nint)(&fP)))->RawValue);
				return;
			}
			}
			TraceRt.E0((74639833));
			goto IL_0018;
		}
	}
}
