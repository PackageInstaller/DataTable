namespace VGame.UniScript.Impl
{
	public class AT_ChangeSkill_ChangeMainHandler : ASimpleTaskHandler<AT_ChangeSkill_ChangeMain>
	{
		protected override void OnExecute(AT_ChangeSkill_ChangeMain task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					entity = ((Task)(task)).Agent<Entity>();
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(entity as Unit));
					num = ((!task.bForceMain) ? 3 : 0);
					continue;
				case 0:
					((TeamEntity)(teamEntity)).ChangeMainMember((Unit)(entity as Unit), (((byte)(1))) != 0);
					return;
				case 3:
					((TeamEntity)(teamEntity)).ChangeSkill_ChangeMain();
					return;
				}
				break;
			}
			TraceRt.E0((300169955));
			goto IL_0048;
		}
	}
}
