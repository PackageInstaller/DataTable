namespace VGame.UniScript.Impl
{
	public class AT_ForceAddApHandler : ASimpleTaskHandler<AT_ForceAddAp>
	{
		protected override void OnExecute(AT_ForceAddAp task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				TeamComponent teamComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>();
				BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
				TeamEntity teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(entity as Unit));
				((BattleScriptComponent)(battleScriptComponent)).ForceAddAp((TeamEntity)(teamEntity), (task.Ap));
				return;
			}
			}
			TraceRt.E0((327679597));
			goto IL_0020;
		}
	}
}
