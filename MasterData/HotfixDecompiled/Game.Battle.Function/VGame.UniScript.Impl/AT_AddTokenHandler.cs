namespace VGame.UniScript.Impl
{
	public class AT_AddTokenHandler : ASimpleTaskHandler<AT_AddToken>
	{
		protected override void OnExecute(AT_AddToken task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00ff;
			IL_00ff:
			num = 0;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			PassiveSkill passiveSkill = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance ownerSkill = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					BuffViewComponent buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					Log.Info((string)(ZString.Format((string)("AddToken: {0} {1} {2}"), (ETokenType)((int)task.type), (task.num), (EPSkillType)((int)((PassiveSkill)(passiveSkill)).Type))));
					Log.Error((string)(ZString.Format((string)("AT_AddToken 已废弃，应使用 TS_AddToken  grahpID:{0}"), (((Graph)(buffGraph)).graphId))));
					((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)((int)task.type), (task.num), (PassiveSkillInstance)(ownerSkill));
					return;
				}
				case 2:
					ownerSkill = buffGraph.buff.ownerSkill;
					passiveSkill = ((PassiveSkillInstance)(ownerSkill)).GetConf();
					unit = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					num = ((buffGraph != null) ? 2 : 3);
					continue;
				case 1:
					if (((Unit)(unit)).Type == (EEntityType)(1))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					Log.Error((string)("buff graph is null"));
					return;
				}
				break;
			}
			TraceRt.E0((227102157));
			goto IL_00ff;
		}
	}
}
