namespace VGame.Battle.Function
{
	[VKeyProcess(2001)]
	public class BattleTestInputHandler : IVKeyHandler
	{
		public unsafe void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_04fd;
			IL_04fd:
			num = 10;
			goto IL_000c;
			IL_000c:
			int[] args = default;
			TeamInputComponent teamInputComponent = default;
			EInputKey eInputKey = default;
			bool accepted = default;
			IBattleSessionHost battleSessionHost2 = default;
			BattlePlayerComponent battlePlayerComp = default;
			int sequence = default;
			int num10 = default;
			object obj4 = default;
			long num5 = default;
			EBattleTestInputAction eBattleTestInputAction = default;
			IBattleSessionHost battleSessionHost3 = default;
			object obj3 = default;
			bool flag = default;
			bool flag2 = default;
			long num6 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				long num9;
				int num2;
				int num7;
				IBattleSessionHost battleSessionHost;
				object obj2;
				object obj;
				int num8;
				switch (num)
				{
				case 10:
					args = cmd.args;
					if (args != null)
					{
						num = 27;
						continue;
					}
					goto IL_03ec;
				case 1:
					((TeamInputComponent)(teamInputComponent)).SetInputValue((EInputKey)((int)eInputKey), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					accepted = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_04e2;
				case 23:
					num9 = (uint)args[2] | ((long)args[3] << 32);
					goto IL_0531;
				case 26:
					if (args.Length <= ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_041d;
					}
					num = 7;
					continue;
				case 11:
					num2 = 0;
					goto IL_0515;
				case 18:
					num7 = args[1];
					goto IL_0523;
				case 0:
					battleSessionHost = battleSessionHost2;
					obj2 = ((Entity)(battlePlayerComp)).DomainScene();
					goto IL_0577;
				case 21:
					((TeamInputComponent)(teamInputComponent)).SetInputValue((EInputKey)((int)eInputKey), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
					accepted = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_04e2;
				case 20:
					((TeamInputComponent)(teamInputComponent)).SetInputValue((EInputKey)((int)eInputKey), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					accepted = (byte)(1) != 0;
					goto IL_04e2;
				case 24:
					num7 = 0;
					goto IL_0523;
				case 8:
					if (args.Length > 3)
					{
						num = 23;
						continue;
					}
					goto IL_04b4;
				case 13:
					sequence = num10;
					accepted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					battlePlayerComp = ctx.battlePlayerComp;
					if (team == null)
					{
						obj = null;
						goto IL_054d;
					}
					num = 2;
					continue;
				case 28:
					battleSessionHost = battleSessionHost2;
					obj2 = null;
					goto IL_0577;
				case 16:
					num8 = 0;
					goto IL_053f;
				case 9:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0531;
				case 12:
					teamInputComponent = (TeamInputComponent)obj4;
					if (BattleTestRuntimeContext.IsActiveRun((num5)))
					{
						num = 14;
						continue;
					}
					goto IL_04e2;
				case 5:
					if (Enum.IsDefined(typeof(EBattleTestInputAction), eBattleTestInputAction))
					{
						switch (eBattleTestInputAction)
						{
						case EBattleTestInputAction.Hold:
							num = 1;
							continue;
						case EBattleTestInputAction.Tap:
							num = 21;
							continue;
						case EBattleTestInputAction.Release:
							num = 20;
							continue;
						}
					}
					goto IL_04e2;
				case 6:
					((EventDispatcherComponent)(((Entity)(battlePlayerComp)).RootDispatcher())).FireEvent((new Evt_BattleTestInputAck
					{
						runId = num5,
						sequence = sequence,
						teamId = cmd.playerId,
						action = eBattleTestInputAction,
						key = eInputKey,
						accepted = accepted
					}));
					return;
				case 15:
					if (((IBattleSessionHost)(battleSessionHost3)).TryGetSimulate((Scene)(obj3), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2))) && !flag && eInputKey != EInputKey.None && teamInputComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_04e2;
				case 7:
					num8 = args[4];
					goto IL_053f;
				case 14:
				{
					IBattleSessionHost battleSessionHost4 = BattleThreadHostGate.Session;
					if (battlePlayerComp == null)
					{
						battleSessionHost2 = battleSessionHost4;
						num = 28;
					}
					else
					{
						battleSessionHost2 = battleSessionHost4;
						num = 0;
					}
					continue;
				}
				case 25:
					if (args.Length > (1))
					{
						num = 18;
						continue;
					}
					goto IL_0429;
				case 17:
					num5 = num6;
					if (args != null)
					{
						num = 26;
						continue;
					}
					goto IL_041d;
				case 4:
					eInputKey = (EInputKey)num4;
					if (args != null)
					{
						num = 25;
						continue;
					}
					goto IL_0429;
				case 27:
					if (args.Length != 0)
					{
						num = 22;
						continue;
					}
					goto IL_03ec;
				case 19:
					eBattleTestInputAction = (EBattleTestInputAction)num3;
					if (args != null)
					{
						num = 8;
						continue;
					}
					goto IL_04b4;
				case 2:
					obj = ((Entity)(team)).GetComponent<TeamInputComponent>();
					goto IL_054d;
				case 22:
					{
						num2 = args[0];
						goto IL_0515;
					}
					IL_0577:
					obj3 = obj2;
					battleSessionHost3 = battleSessionHost;
					num = 15;
					continue;
					IL_0429:
					num = 24;
					continue;
					IL_0523:
					num3 = num7;
					num = 19;
					continue;
					IL_0515:
					num4 = num2;
					num = 4;
					continue;
					IL_041d:
					num = 16;
					continue;
					IL_0531:
					num6 = num9;
					num = 17;
					continue;
					IL_053f:
					num10 = num8;
					num = 13;
					continue;
					IL_054d:
					obj4 = obj;
					num = 12;
					continue;
					IL_04e2:
					if (battlePlayerComp != null)
					{
						num = 6;
						continue;
					}
					return;
					IL_04b4:
					num = 9;
					continue;
					IL_03ec:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((242549466));
			goto IL_04fd;
		}
	}
}
