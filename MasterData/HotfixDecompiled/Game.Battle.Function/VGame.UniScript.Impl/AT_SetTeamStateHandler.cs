namespace VGame.UniScript.Impl
{
	public class AT_SetTeamStateHandler : ASimpleTaskHandler<AT_SetTeamState>
	{
		protected override void OnExecute(AT_SetTeamState task)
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
				((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit)))).SwitchTeamState((ETeamState)((int)task.state));
				return;
			}
			}
			TraceRt.E0((217030273));
			goto IL_0020;
		}
	}
}
