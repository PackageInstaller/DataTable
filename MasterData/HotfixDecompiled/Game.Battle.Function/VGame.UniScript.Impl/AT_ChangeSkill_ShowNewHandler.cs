namespace VGame.UniScript.Impl
{
	public class AT_ChangeSkill_ShowNewHandler : ASimpleTaskHandler<AT_ChangeSkill_ShowNew>
	{
		protected override void OnExecute(AT_ChangeSkill_ShowNew task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Entity entity = ((Task)(task)).Agent<Entity>();
				((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit)))).ChangeSkill_ShowNew();
				return;
			}
			}
			TraceRt.E0((ExprUtility.Add((-864588904), (944513511))));
			goto IL_0038;
		}
	}
}
