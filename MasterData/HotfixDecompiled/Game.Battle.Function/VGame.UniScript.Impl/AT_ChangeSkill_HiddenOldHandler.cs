namespace VGame.UniScript.Impl
{
	public class AT_ChangeSkill_HiddenOldHandler : ASimpleTaskHandler<AT_ChangeSkill_HiddenOld>
	{
		protected override void OnExecute(AT_ChangeSkill_HiddenOld task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit)))).ChangeSkill_HiddenOld();
				return;
			}
			}
			TraceRt.E0((345850759));
			goto IL_0031;
		}
	}
}
