namespace VGame.UniScript.Impl
{
	public class AT_ShowSelfHandler : ASimpleTaskHandler<AT_ShowSelf>
	{
		protected override void OnExecute(AT_ShowSelf task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit)))).ChangeSkill_ShowSelf((Unit)(entity as Unit));
				return;
			}
			}
			TraceRt.E0((0x62F0D940 ^ 2018886215));
			goto IL_0037;
		}
	}
}
