namespace VGame.UniScript.Impl
{
	public class CT_CheckTurnCntHandler : AConditionTaskHandler<CT_CheckTurnCnt>
	{
		protected override bool OnCheck(CT_CheckTurnCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00cd;
			IL_00cd:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent == null) ? 3 : 2);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return BattleUtil.ValueCheck((((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(unit)))).GetTurnCount()), (task.Cnt), (ENumericCmpType)((int)task.CmpType));
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit != null) ? 4 : 0);
					continue;
				case 0:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((513446054));
			goto IL_00cd;
		}
	}
}
