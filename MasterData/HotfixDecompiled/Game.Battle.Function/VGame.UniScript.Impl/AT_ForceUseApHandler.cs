namespace VGame.UniScript.Impl
{
	public class AT_ForceUseApHandler : ASimpleTaskHandler<AT_ForceUseAp>
	{
		protected override void OnExecute(AT_ForceUseAp task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				TeamComponent teamComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>();
				BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<BattleScriptComponent>();
				TeamEntity teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(entity as Unit));
				((BattleScriptComponent)(battleScriptComponent)).ForceUseAp((TeamEntity)(teamEntity), (task.Ap));
				((NumericComponent)(((Entity)(teamEntity)).GetComponent<NumericComponent>())).SetPart((ENumericId)(80), (ENumericPart)(1), ((0)));
				return;
			}
			}
			TraceRt.E0((447751661));
			goto IL_0021;
		}
	}
}
