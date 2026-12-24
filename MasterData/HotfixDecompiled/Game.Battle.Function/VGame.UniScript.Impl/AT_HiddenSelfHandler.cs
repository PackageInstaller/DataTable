namespace VGame.UniScript.Impl
{
	public class AT_HiddenSelfHandler : ASimpleTaskHandler<AT_HiddenSelf>
	{
		protected override void OnExecute(AT_HiddenSelf task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit)))).ChangeSkill_HiddenSelf((Unit)(entity as Unit), ((task.bForce ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, ((task.bIgnoreEffect ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			}
			TraceRt.E0((385612713));
			goto IL_002f;
		}
	}
}
