namespace VGame.UniScript.Impl
{
	public class TS_GetSkillIDByVKeyHandler : AFlowNodeHandler<TS_GetSkillIDByVKey>
	{
		public override void RegisterPorts(TS_GetSkillIDByVKey flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("技能ID"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_015f;
					IL_015f:
					num2 = 6;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					CVKeySkill cVKeySkill = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.Error((string)(ZString.Format((string)("取技能ID失败，未找到配置，inputKey = {0}"), (EInputKey)((int)flowNode.inputKey))));
							return 0;
						case 4:
							Log.Error((string)(ZString.Format((string)("取技能ID失败，unit为空，inputKey = {0}"), (EInputKey)((int)flowNode.inputKey))));
							return ExprUtility.Multiply((-1691519837), (0));
						case 6:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							num2 = ((unit == null) ? 4 : 2);
							continue;
						case 0:
						{
							if (!((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue(flowNode.inputKey, out var value))
							{
								num2 = 3;
								continue;
							}
							return value;
						}
						case 2:
							cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
							num2 = ((cVKeySkill != null) ? 0 : 5);
							continue;
						case 3:
							Log.Error((string)(ZString.Format((string)("取技能ID失败，未找到技能，inputKey = {0}"), (EInputKey)((int)flowNode.inputKey))));
							return 0;
						}
						break;
					}
					TraceRt.E0((2128510107 ^ 0x72C37483));
					goto IL_015f;
				})), (string)(""));
				return;
			}
			TraceRt.E0((196020358));
			goto IL_0029;
		}
	}
}
