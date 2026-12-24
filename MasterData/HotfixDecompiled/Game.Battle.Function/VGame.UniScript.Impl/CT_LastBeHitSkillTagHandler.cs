namespace VGame.UniScript.Impl
{
	public class CT_LastBeHitSkillTagHandler : AConditionTaskHandler<CT_LastBeHitSkillTag>
	{
		protected override bool OnCheck(CT_LastBeHitSkillTag task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_005f;
			IL_005f:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 5;
						continue;
					}
					goto IL_00ab;
				case 7:
					if (new List<EComboTag>(((CAttackCombo)(battleTurnInfo.comboInfo)).Tag).Contains(task.SkillTag))
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					if (battleTurnInfo.comboInfo != null)
					{
						num = 7;
						continue;
					}
					goto IL_00ab;
				case 5:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					int num2 = ((BattleScriptComponent)(battleScriptComponent)).GetNextUnusedTurn();
					num2 = ExprUtility.Subtract((num2), (1));
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((num2));
					num = ((battleTurnInfo == null) ? 4 : 6);
					continue;
				}
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00ab:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((283720450));
			goto IL_005f;
		}
	}
}
