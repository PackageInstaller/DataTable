namespace VGame.UniScript.Impl
{
	public class CT_CheckPerformHandler : AConditionTaskHandler<CT_CheckPerform>
	{
		protected override bool OnCheck(CT_CheckPerform task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00c9;
			IL_00c9:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleTurnInfo battleTurnInfo = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!task.PerformIDs.Contains(((CPerform)(battleTurnInfo.PerformInfo)).Type))
					{
						goto IL_003a;
					}
					goto IL_0120;
				case 2:
					battleTurnInfo = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetTurnInfo();
					if (battleTurnInfo != null)
					{
						num = 1;
						continue;
					}
					goto IL_00fe;
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_003a;
				case 4:
					if (task.PerformIDs.Count != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0120;
				case 8:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					if (battleTurnInfo.PerformInfo == null)
					{
						goto IL_00fe;
					}
					num = 4;
					continue;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00fe:
					num = 8;
					continue;
					IL_0120:
					num = 7;
					continue;
					IL_003a:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((222936308));
			goto IL_00c9;
		}
	}
}
