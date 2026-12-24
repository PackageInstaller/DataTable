namespace VGame.UniScript.Impl
{
	public class AT_SetBuffValueStateHandler : ASimpleTaskHandler<AT_SetBuffValueState>
	{
		protected override void OnExecute(AT_SetBuffValueState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).SetBuffValueState((string)(task.key), (EBuffValueState)((int)task.state));
					return;
				case 1:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_0043;
					}
					return;
				}
				break;
				IL_0043:
				num = 0;
			}
			TraceRt.E0((12424327));
			goto IL_001c;
		}
	}
}
