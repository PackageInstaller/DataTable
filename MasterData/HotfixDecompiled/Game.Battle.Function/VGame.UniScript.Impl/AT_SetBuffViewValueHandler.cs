namespace VGame.UniScript.Impl
{
	public class AT_SetBuffViewValueHandler : ASimpleTaskHandler<AT_SetBuffViewValue>
	{
		protected override void OnExecute(AT_SetBuffViewValue task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 1;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).SetBuffValue((string)(task.key), (task.value));
					return;
				case 1:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_0081;
					}
					return;
				}
				break;
				IL_0081:
				num = 2;
			}
			TraceRt.E0((132865143));
			goto IL_002d;
		}
	}
}
