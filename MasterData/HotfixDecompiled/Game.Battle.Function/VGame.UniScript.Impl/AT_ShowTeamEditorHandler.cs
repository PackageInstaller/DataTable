namespace VGame.UniScript.Impl
{
	public class AT_ShowTeamEditorHandler : ASimpleTaskHandler<AT_ShowTeamEditor>
	{
		protected override void OnExecute(AT_ShowTeamEditor task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
				((BattleScriptComponent)(battleScriptComponent)).EnterDecisionPhase((task.duration), ((task.bForceOpen ? ((byte)1) : ((byte)0))) != 0);
				((EventDispatcherComponent)(((Entity)(battleScriptComponent)).RootDispatcher())).FireViewEvent((new Evt_EnterDecisionPhase
				{
					duration = task.duration,
					forceOpen = task.bForceOpen
				}));
				return;
			}
			}
			TraceRt.E0((527392343));
			goto IL_0040;
		}
	}
}
