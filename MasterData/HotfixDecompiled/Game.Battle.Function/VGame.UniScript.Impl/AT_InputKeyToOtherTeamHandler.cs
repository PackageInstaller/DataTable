namespace VGame.UniScript.Impl
{
	public class AT_InputKeyToOtherTeamHandler : ASimpleTaskHandler<AT_InputKeyToOtherTeam>
	{
		protected override void OnExecute(AT_InputKeyToOtherTeam task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).OtherTeamKeyInput((EInputKey)((int)task.vKey), (TeamEntity)(teamEntity));
					return;
				case 0:
				{
					Unit unit = ((Task)(task)).Agent<Unit>();
					battleScriptComponent = ((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>();
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(unit));
					if (teamEntity != null)
					{
						goto IL_0060;
					}
					return;
				}
				}
				break;
				IL_0060:
				num = 2;
			}
			TraceRt.E0((470148403));
			goto IL_001c;
		}
	}
}
