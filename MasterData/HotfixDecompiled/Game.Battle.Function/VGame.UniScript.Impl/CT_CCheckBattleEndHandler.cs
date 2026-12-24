namespace VGame.UniScript.Impl
{
	public class CT_CCheckBattleEndHandler : AConditionTaskHandler<cfg.script.CT_CheckBattleEnd>
	{
		protected override bool OnCheck(cfg.script.CT_CheckBattleEnd task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00c8;
			IL_00c8:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null) ? 5 : 1);
					continue;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 2 : 4);
					continue;
				case 5:
					return ((BattleScriptComponent)(battleScriptComponent)).BBattleEnd;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1715328428), (1697107775))));
			goto IL_00c8;
		}
	}
}
