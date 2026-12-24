namespace VGame.UniScript.Impl
{
	public class CT_CheckSpChapterTurnNumHandler : AConditionTaskHandler<CT_CheckSpChapterTurnNum>
	{
		protected override bool OnCheck(CT_CheckSpChapterTurnNum task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 6;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleScriptComponent)(battleScriptComponent)).CurSpChapterID != -1)
					{
						num = 2;
						continue;
					}
					goto IL_0030;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).CurSpChapterTurn;
					_ = task.Num;
					goto IL_0030;
				case 4:
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 0;
						continue;
					}
					goto IL_010b;
				case 7:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_010b;
				case 6:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 7;
						continue;
					}
					goto IL_010b;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0030:
					num = 5;
					continue;
					IL_010b:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((186219354));
			goto IL_0079;
		}
	}
}
