namespace VGame.UniScript.Impl
{
	public class AT_PauseUnitHandler : ASimpleTaskHandler<AT_PauseUnit>
	{
		protected override void OnExecute(AT_PauseUnit task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a4;
			IL_00a4:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (task.pauseOpponent)
					{
						num = 5;
						continue;
					}
					goto IL_002f;
				case 1:
					unit = (Unit)obj2;
					goto IL_002f;
				case 5:
				{
					TeamEntity teamEntity2 = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 4;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 2;
					}
					continue;
				}
				case 2:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00d9;
				case 4:
					obj = null;
					goto IL_00d9;
				case 6:
					{
						((Unit)(unit)).SetBattlePause(((task.pause ? ((byte)1) : ((byte)0))) != 0, (EPauseFlag)(ExprUtility.Multiply((-1691519837), (0))));
						return;
					}
					IL_00d9:
					obj2 = obj;
					num = 1;
					continue;
					IL_002f:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((387475615));
			goto IL_00a4;
		}
	}
}
