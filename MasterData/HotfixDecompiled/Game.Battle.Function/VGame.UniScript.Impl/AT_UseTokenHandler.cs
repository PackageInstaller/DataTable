namespace VGame.UniScript.Impl
{
	public class AT_UseTokenHandler : ASimpleTaskHandler<AT_UseToken>
	{
		protected override void OnExecute(AT_UseToken task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 2;
			goto IL_0008;
			IL_0008:
			BuffViewComponent buffViewComponent3 = default;
			int num5 = default;
			int num7 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			BuffViewComponent buffViewComponent = default;
			int num2 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				BuffViewComponent buffViewComponent2;
				int num4;
				int num6;
				object obj2;
				switch (num)
				{
				case 0:
					buffViewComponent2 = buffViewComponent3;
					num4 = num5;
					num6 = num7;
					obj2 = null;
					goto IL_00c0;
				case 2:
				{
					BuffViewComponent buffViewComponent4 = ((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<BuffViewComponent>();
					ETokenType type = task.type;
					int num8 = task.num;
					VGame.Battle.Model.BuffGraph buffGraph2 = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph2 == null)
					{
						buffGraph = buffGraph2;
						num7 = num8;
						num5 = (int)type;
						buffViewComponent3 = buffViewComponent4;
						num = 0;
					}
					else
					{
						buffGraph = buffGraph2;
						num7 = num8;
						num5 = (int)type;
						buffViewComponent3 = buffViewComponent4;
						num = 1;
					}
					continue;
				}
				case 1:
					buffViewComponent2 = buffViewComponent3;
					num4 = num5;
					num6 = num7;
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00c0;
				case 3:
					{
						((BuffViewComponent)(buffViewComponent)).UseToken((ETokenType)(num2), (num3), (PassiveSkillInstance)(obj));
						return;
					}
					IL_00c0:
					obj = obj2;
					num3 = num6;
					num2 = num4;
					buffViewComponent = buffViewComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((291811353));
			goto IL_0073;
		}
	}
}
