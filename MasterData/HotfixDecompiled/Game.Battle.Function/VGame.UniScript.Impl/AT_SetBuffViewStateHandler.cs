namespace VGame.UniScript.Impl
{
	public class AT_SetBuffViewStateHandler : ASimpleTaskHandler<AT_SetBuffViewState>
	{
		protected override void OnExecute(AT_SetBuffViewState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_007b;
			IL_007b:
			num = 2;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).SetBuffViewState((string)(task.key), (EBuffViewState)((int)task.state));
					return;
				case 2:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_0058;
					}
					return;
				}
				break;
				IL_0058:
				num = 1;
			}
			TraceRt.E0((376530983));
			goto IL_007b;
		}
	}
}
