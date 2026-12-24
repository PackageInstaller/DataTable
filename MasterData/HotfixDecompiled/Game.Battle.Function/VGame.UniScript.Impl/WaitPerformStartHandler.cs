namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class WaitPerformStartHandler : ABTActionTaskHandler<WaitPerformStart>
	{
		protected override void OnExecute(WaitPerformStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_01bf;
			IL_01bf:
			num = 10;
			goto IL_000b;
			IL_000b:
			WaitPerformStart waitPerformStart4 = default;
			TeamEntity teamEntity2 = default;
			BattleScriptComponent battleScriptComponent = default;
			WaitPerformStart waitPerformStart = default;
			while (true)
			{
				WaitPerformStart waitPerformStart2;
				BattleScriptComponent battleScriptComponent2;
				WaitPerformStart waitPerformStart3;
				TeamEntity teamEntity;
				switch (num)
				{
				case 4:
					waitPerformStart4.team = teamEntity2;
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(1));
					if (!((BattleScriptComponent)(task.battleSpt)).GetTurnInfo().bEnd)
					{
						num = 9;
						continue;
					}
					goto IL_010a;
				case 9:
					if (((WaitPerformStartHandler)(this)).CheckReady((WaitPerformStart)(task)))
					{
						goto IL_010a;
					}
					return;
				case 10:
					if (((Task)(task)).agent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					waitPerformStart2 = task;
					battleScriptComponent2 = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent = battleScriptComponent2;
						waitPerformStart = waitPerformStart2;
						num = 1;
						continue;
					}
					goto IL_0218;
				case 3:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 5:
					waitPerformStart3 = waitPerformStart4;
					teamEntity = teamEntity2;
					TraceRt.WO((teamEntity), (404155986));
					goto IL_0233;
				case 7:
					waitPerformStart3 = task;
					teamEntity = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					if (TraceRt.On)
					{
						teamEntity2 = teamEntity;
						waitPerformStart4 = waitPerformStart3;
						num = 5;
						continue;
					}
					goto IL_0233;
				case 8:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 6:
					if (((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						num = 7;
						continue;
					}
					goto IL_01f5;
				case 1:
					waitPerformStart2 = waitPerformStart;
					battleScriptComponent2 = battleScriptComponent;
					TraceRt.WO((battleScriptComponent2), (107544737));
					goto IL_0218;
				case 2:
					{
						waitPerformStart.battleSpt = battleScriptComponent;
						if (task.battleSpt != null)
						{
							num = 6;
							continue;
						}
						goto IL_01f5;
					}
					IL_01f5:
					num = 8;
					continue;
					IL_010a:
					num = 3;
					continue;
					IL_0233:
					teamEntity2 = teamEntity;
					waitPerformStart4 = waitPerformStart3;
					num = 4;
					continue;
					IL_0218:
					battleScriptComponent = battleScriptComponent2;
					waitPerformStart = waitPerformStart2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((948194960), (601107239))));
			goto IL_01bf;
		}

		protected bool CheckReady(WaitPerformStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_002e;
			IL_002e:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					num = ((!battleTurnInfo.bPerformReady) ? 4 : 1);
					continue;
				case 4:
					((BattleScriptComponent)(task.battleSpt)).FreshPerformReady();
					num = (battleTurnInfo.bPerformReady ? 5 : 2);
					continue;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((446769542));
			goto IL_002e;
		}

		protected override void OnUpdate(WaitPerformStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((WaitPerformStartHandler)(this)).CheckReady((WaitPerformStart)(task)))
					{
						goto IL_005d;
					}
					return;
				case 0:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				}
				break;
				IL_005d:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Add((1932638006), (-1588585801))));
			goto IL_0055;
		}

		protected override void OnStop(WaitPerformStart task, bool interrupted)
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
				((TeamEntity)(task.team)).SetAIState((EAIStateType)(0));
				return;
			}
			TraceRt.E1((329143605), (interrupted ? 1 : 0));
			goto IL_0018;
		}
	}
}
