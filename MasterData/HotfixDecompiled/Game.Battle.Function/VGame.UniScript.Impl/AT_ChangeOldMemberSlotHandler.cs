namespace VGame.UniScript.Impl
{
	public class AT_ChangeOldMemberSlotHandler : ASimpleTaskHandler<AT_ChangeOldMemberSlot>
	{
		protected override void OnExecute(AT_ChangeOldMemberSlot task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_009f;
			IL_009f:
			num = 1;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (task.Value != 0)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					teamEntity = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					goto IL_009a;
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 6:
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					goto IL_009a;
				case 5:
					teamEntity = null;
					num = ((!task.BEnemy) ? 6 : 0);
					continue;
				case 2:
					{
						((TeamEntity)(teamEntity)).ChangeOldMemberInsertSlot((task.Value));
						return;
					}
					IL_009a:
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((362310449));
			goto IL_009f;
		}
	}
}
