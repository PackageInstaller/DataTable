namespace VGame.UniScript.Impl
{
	public class GS_GetBuffSlotHandler : AFlowNodeHandler<GS_GetBuffSlot>
	{
		public override void RegisterPorts(GS_GetBuffSlot flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("Slot"), (ValueHandler<PassiveSkillInstance>)((ValueHandler<PassiveSkillInstance>)(() =>
				{
					int num2 = 1;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					while (true)
					{
						switch (num2)
						{
						default:
							buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph == null)
							{
								return (PassiveSkillInstance)null;
							}
							break;
						case 0:
							return buffGraph.buff.ownerSkill;
						}
						num2 = 0;
					}
				})), (string)(""));
				return;
			}
			TraceRt.E0((0x18881569 ^ 372666943));
			goto IL_0040;
		}
	}
}
