namespace VGame.UniScript.Impl
{
	public class AT_RemoveBuffViewHandler : ASimpleTaskHandler<AT_RemoveBuffView>
	{
		protected override void OnExecute(AT_RemoveBuffView task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007b;
			IL_007b:
			num = 0;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).RemoveBuffView((string)(task.key));
					return;
				case 0:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_0073;
					}
					return;
				}
				break;
				IL_0073:
				num = 2;
			}
			TraceRt.E0((109224769));
			goto IL_007b;
		}
	}
}
