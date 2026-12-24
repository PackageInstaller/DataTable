namespace VGame.UniScript.Impl
{
	public class TS_GetCurrentSubSkillConfigHandler : AFlowNodeHandler<TS_GetCurrentSubSkillConfig>
	{
		public override void RegisterPorts(TS_GetCurrentSubSkillConfig flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("子技能索引"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0038;
					IL_0038:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return ((HurtComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<HurtComponent>())).AttackInfo.SubSkillIndex;
					}
					TraceRt.E0((156097337));
					goto IL_0038;
				})), (string)("subskillIndex"));
				((FlowNode)(flowNode)).AddValueOutput((string)("子技能配置"), (ValueHandler<CSubSkill>)((ValueHandler<CSubSkill>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0018;
					IL_0018:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return ((HurtComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<HurtComponent>())).AttackInfo.SubSkillConfigClone;
					}
					TraceRt.E0((505392374));
					goto IL_0018;
				})), (string)("subskill"));
				return;
			}
			TraceRt.E0((431487838));
			goto IL_003a;
		}
	}
}
