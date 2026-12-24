namespace VGame.UniScript.Impl
{
	public class CT_CheckBattleEndHandler : AConditionTaskHandler<CT_CheckBattleEnd>
	{
		protected override bool OnCheck(CT_CheckBattleEnd task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 0;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit != null) ? 5 : 3);
					continue;
				case 5:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null) ? 2 : 4);
					continue;
				case 2:
					return ((BattleScriptComponent)(battleScriptComponent)).BBattleEnd;
				}
				break;
			}
			TraceRt.E0((333953998));
			goto IL_002b;
		}
	}
}
