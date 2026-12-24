namespace VGame.Battle.Function
{
	public static class BattleLockstepExecutor
	{
		public unsafe static bool ApplyThenStep(BattlePlayerComponent player, SyncFrame frame, BattleFrameMode mode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					BattleLockstepExecutor.Apply((BattlePlayerComponent)(player), (SyncFrame)(frame));
					num = (BattleLockstepExecutor.Advances((SyncFrame)(frame)) ? 1 : 0);
					continue;
				case 1:
					BattleLockstepExecutor.Step((BattlePlayerComponent)(player), (BattleFrameMode)((int)mode), (((FP*)((nint)Unsafe.AsPointer(ref EngineTime.editorTimeScale)))->RawValue));
					return (byte)(1) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((772662852), (874511919))));
			goto IL_0043;
		}

		public static bool Advances(SyncFrame frame)
		{
			return ((frame == null) ? 0 : 1) switch
			{
				0 => (byte)(1) != 0, 
				_ => frame.frameId > 0, 
			};
		}

		public static void Apply(BattlePlayerComponent player, SyncFrame frame)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattlePlayerComponent)(player)).ExecFrameCmd((SyncFrame)(frame));
					return;
				case 0:
					if (frame != null)
					{
						goto IL_005c;
					}
					return;
				}
				break;
				IL_005c:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Xor((-1440218748), (-1170235601))));
			goto IL_0064;
		}

		public static void Step(BattlePlayerComponent player, BattleFrameMode mode, long timeScaleRaw)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00c6;
			IL_00c6:
			num = 7;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			int num3 = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 0;
						continue;
					}
					goto IL_003c;
				case 4:
					num2 = 0;
					goto IL_011e;
				case 7:
					battleExecutionContext = ((BattlePlayerComponent)(player)).Context;
					num = ((battleExecutionContext == null) ? 4 : 5);
					continue;
				case 1:
					if (((BattleStateComponent)(((BattlePlayerComponent)(player)).BattleStateComp)).IsPvp())
					{
						mode = (BattleFrameMode)2;
					}
					goto IL_003c;
				case 0:
					if (mode == (BattleFrameMode)(1))
					{
						num = 1;
						continue;
					}
					goto IL_003c;
				case 5:
					num2 = (((BattleExecutionContext)(battleExecutionContext)).IsPaused ? 1 : 0);
					goto IL_011e;
				case 3:
					{
						((BattlePlayerComponent)(player)).ExecuteMeasuredTick((((byte)(1))) != 0, (timeScaleRaw), ((((BattleFrameMode)((int)mode)).TicksWorld(((flag ? ((byte)1) : ((byte)0))) != 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_011e:
					num3 = num2;
					num = 6;
					continue;
					IL_003c:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((152105627), ((int)(timeScaleRaw ^ ExprUtility.ShiftRight((timeScaleRaw), (32)))));
			goto IL_00c6;
		}
	}
}
