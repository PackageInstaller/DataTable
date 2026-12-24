namespace VGame.UniScript.Impl
{
	public class CT_CheckRoundHandler : AConditionTaskHandler<CT_CheckRound>
	{
		protected override bool OnCheck(CT_CheckRound task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009e;
			IL_009e:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return BattleUtil.ValueCheck((num2), (task.RoundNum), (ENumericCmpType)((int)task.CmpType));
				case 4:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 5:
					num2 = ((BattleScriptComponent)(battleScriptComponent)).CurRound;
					goto IL_00b7;
				case 0:
					num2 = 0;
					num = ((task.CheckType == ERoundCheckType.FromStart) ? 5 : 8);
					continue;
				case 8:
					num2 = ((BattleScriptComponent)(battleScriptComponent)).GetRestRoundNum();
					goto IL_00b7;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c2;
				case 2:
					if (((BattleScriptComponent)(battleScriptComponent)).InBattle())
					{
						num = 0;
						continue;
					}
					goto IL_00c2;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_00b7:
					num = 6;
					continue;
					IL_00c2:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((258337170));
			goto IL_009e;
		}
	}
}
