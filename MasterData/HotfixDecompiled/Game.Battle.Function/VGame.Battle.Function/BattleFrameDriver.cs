namespace VGame.Battle.Function
{
	public static class BattleFrameDriver
	{
		public static int Available(BattlePlayerComponent player)
		{
			return ((PVPFrameBuffer)(((BattlePlayerComponent)(player)).FrameBuffer)).GetFrameCountOnEnterframe((((BattlePlayerComponent)(player)).FrameIndex));
		}

		public static int CatchUpAvailable(BattlePlayerComponent player)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((PVPFrameBuffer)(((BattlePlayerComponent)(player)).FrameBuffer)).GetMaxClientFrameIndex() - ((BattlePlayerComponent)(player)).FrameIndex;
					num = ((num2 <= 0) ? 0 : 1);
					break;
				case 2:
					return 12;
				case 1:
					if (num2 >= (12))
					{
						num = 2;
						break;
					}
					return num2;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		public unsafe static int Run(BattlePlayerComponent player, IBattleFrameSource source, int budget, BattleFrameMode mode, IBattleFrameObserver observer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009a;
			IL_009a:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			int num2 = default;
			SyncFrame syncFrame = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a5;
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					if (observer != null)
					{
						num = 6;
						continue;
					}
					goto IL_0057;
				case 1:
					if (num2 >= budget)
					{
						goto IL_014b;
					}
					num = 7;
					continue;
				case 0:
					if (BattleLockstepExecutor.ApplyThenStep((BattlePlayerComponent)(player), (SyncFrame)(syncFrame), (BattleFrameMode)((int)mode)))
					{
						num = 4;
						continue;
					}
					goto IL_0057;
				case 6:
					((IBattleFrameObserver)(observer)).OnStepped((BattlePlayerComponent)(player));
					goto IL_0057;
				case 7:
					if (((IBattleFrameSource)(source)).TryTake((((BattlePlayerComponent)(player)).FrameIndex), out *(SyncFrame*)((UIntPtr)(&syncFrame))))
					{
						num = 0;
						continue;
					}
					goto IL_014b;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00a5;
					}
					IL_00a5:
					num = 1;
					continue;
					IL_0057:
					num = 5;
					continue;
					IL_014b:
					return num3;
				}
				break;
			}
			TraceRt.E1((12314063), (budget));
			goto IL_009a;
		}

		public unsafe static void StepBlank(BattlePlayerComponent player, BattleFrameMode mode, IBattleFrameObserver observer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					BattleLockstepExecutor.Step((BattlePlayerComponent)(player), (BattleFrameMode)((int)mode), (((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue));
					if (observer != null)
					{
						goto IL_0075;
					}
					return;
				case 0:
					((IBattleFrameObserver)(observer)).OnStepped((BattlePlayerComponent)(player));
					return;
				}
				break;
				IL_0075:
				num = 0;
			}
			TraceRt.E0((52672959));
			goto IL_0064;
		}

		public static int RunAfterStopRecv(BattlePlayerComponent player, bool roundEnd, BattleFrameMode mode, IBattleFrameObserver observer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					int num4 = num5;
					num3 = BattleFrameDriver.Run((BattlePlayerComponent)(player), (IBattleFrameSource)(((BattlePlayerComponent)(player)).FrameBuffer), (num4), (BattleFrameMode)((int)mode), (IBattleFrameObserver)(observer));
					if (num4 == 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				}
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e7;
				case 3:
					num = (roundEnd ? 1 : 2);
					continue;
				case 4:
					BattleFrameDriver.StepBlank((BattlePlayerComponent)(player), (BattleFrameMode)((int)mode), (IBattleFrameObserver)(observer));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f3;
				case 2:
					{
						num2 = BattleFrameDriver.Available((BattlePlayerComponent)(player));
						goto IL_00e7;
					}
					IL_00f3:
					return num3;
					IL_00e7:
					num5 = num2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((482825597), (roundEnd ? 1 : 0));
			goto IL_0079;
		}
	}
}
