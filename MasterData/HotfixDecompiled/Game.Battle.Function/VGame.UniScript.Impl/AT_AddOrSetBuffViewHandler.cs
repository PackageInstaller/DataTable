namespace VGame.UniScript.Impl
{
	public class AT_AddOrSetBuffViewHandler : ASimpleTaskHandler<AT_AddOrSetBuffView>
	{
		protected override void OnExecute(AT_AddOrSetBuffView task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).SetBuffView((string)(task.key), (task.id), (task.level), (task.value), (EBuffViewState)((int)task.state), (EBuffValueState)((int)task.valueState));
					return;
				case 2:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_0067;
					}
					return;
				}
				break;
				IL_0067:
				num = 1;
			}
			TraceRt.E0((373835189));
			goto IL_001c;
		}
	}
}
