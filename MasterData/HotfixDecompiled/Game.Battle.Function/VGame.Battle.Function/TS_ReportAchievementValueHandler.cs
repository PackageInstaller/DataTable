namespace VGame.Battle.Function
{
	public class TS_ReportAchievementValueHandler : AFlowNodeHandler<TS_ReportAchievementValue>
	{
		public override void RegisterPorts(TS_ReportAchievementValue flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00bb;
			IL_00bb:
			num = 1;
			goto IL_000b;
			IL_000b:
			TS_ReportAchievementValue tS_ReportAchievementValue2 = default;
			FlowInput flowInput = default;
			TS_ReportAchievementValue tS_ReportAchievementValue4 = default;
			ValueInput<int> valueInput2 = default;
			TS_ReportAchievementValue tS_ReportAchievementValue = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_ReportAchievementValue tS_ReportAchievementValue5;
				FlowInput flowInput2;
				TS_ReportAchievementValue tS_ReportAchievementValue3;
				ValueInput<int> valueInput;
				TS_ReportAchievementValue tS_ReportAchievementValue6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tS_ReportAchievementValue5 = tS_ReportAchievementValue2;
					flowInput2 = flowInput;
					TraceRt.WO((flowInput2), (ExprUtility.Multiply((-56186725), (360663971))));
					goto IL_0161;
				case 6:
					tS_ReportAchievementValue3 = tS_ReportAchievementValue4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (312682783));
					goto IL_017c;
				case 5:
					tS_ReportAchievementValue6 = tS_ReportAchievementValue;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (141409846));
					goto IL_0199;
				case 4:
					tS_ReportAchievementValue4.Value = valueInput2;
					tS_ReportAchievementValue6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_ReportAchievementValue = tS_ReportAchievementValue6;
						num = 5;
						continue;
					}
					goto IL_0199;
				case 1:
					tS_ReportAchievementValue5 = flowNode;
					flowInput2 = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput2;
						tS_ReportAchievementValue2 = tS_ReportAchievementValue5;
						num = 2;
						continue;
					}
					goto IL_0161;
				case 7:
					tS_ReportAchievementValue2.input = flowInput;
					tS_ReportAchievementValue3 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("值"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_ReportAchievementValue4 = tS_ReportAchievementValue3;
						num = 6;
						continue;
					}
					goto IL_017c;
				case 3:
					{
						tS_ReportAchievementValue.output = flowOutput;
						return;
					}
					IL_017c:
					valueInput2 = valueInput;
					tS_ReportAchievementValue4 = tS_ReportAchievementValue3;
					num = 4;
					continue;
					IL_0161:
					flowInput = flowInput2;
					tS_ReportAchievementValue2 = tS_ReportAchievementValue5;
					num = 7;
					continue;
					IL_0199:
					flowOutput = flowOutput2;
					tS_ReportAchievementValue = tS_ReportAchievementValue6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((2051911672), (-1983704345))));
			goto IL_00bb;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0070;
			IL_0070:
			num = 5;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			TS_ReportAchievementValue tS_ReportAchievementValue = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((ATargetScriptBase)(tS_ReportAchievementValue)).Owner<Unit>();
					if (unit == null)
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 5:
					tS_ReportAchievementValue = ((Flow*)((nint)(&flow)))->node as TS_ReportAchievementValue;
					buffGraph = ((Node)(tS_ReportAchievementValue)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				case 2:
					unit = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetOwner() as Unit;
					goto IL_0059;
				case 0:
					((EventDispatcherComponent)(((Entity)(((Entity)(unit)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ReportAchievementValue
					{
						key = (int)tS_ReportAchievementValue.AchievementKey,
						value = ((ValueInput<int>)(tS_ReportAchievementValue.Value)).value,
						unit = unit
					}));
					goto IL_0079;
				case 3:
					{
						((FlowOutput)(tS_ReportAchievementValue.output)).Call((flow));
						return;
					}
					IL_0059:
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
					IL_0079:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((378422722));
			goto IL_0070;
		}
	}
}
