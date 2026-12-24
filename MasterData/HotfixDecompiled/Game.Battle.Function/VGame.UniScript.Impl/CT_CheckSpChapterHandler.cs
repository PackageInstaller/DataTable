namespace VGame.UniScript.Impl
{
	public class CT_CheckSpChapterHandler : AConditionTaskHandler<CT_CheckSpChapter>
	{
		protected override bool OnCheck(CT_CheckSpChapter task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00d2;
			IL_00d2:
			num = 4;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_00b3;
				case 2:
					return ((BattleScriptComponent)(battleScriptComponent)).GetCurSpChapterID() == task.SpChapterID;
				case 4:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b3;
				case 0:
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00b3:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((2011545005), (1881347927))));
			goto IL_00d2;
		}
	}
}
