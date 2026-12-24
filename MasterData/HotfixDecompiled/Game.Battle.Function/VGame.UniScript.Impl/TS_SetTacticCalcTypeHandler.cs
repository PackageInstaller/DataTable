namespace VGame.UniScript.Impl
{
	public class TS_SetTacticCalcTypeHandler : AFlowNodeHandler<TS_SetTacticCalcType>
	{
		public override void RegisterPorts(TS_SetTacticCalcType flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 5;
			goto IL_000b;
			IL_000b:
			TS_SetTacticCalcType tS_SetTacticCalcType = default;
			FlowOutput flowOutput = default;
			ValueInput<eTeamTacticType> valueInput = default;
			TS_SetTacticCalcType tS_SetTacticCalcType2 = default;
			while (true)
			{
				TS_SetTacticCalcType tS_SetTacticCalcType3;
				FlowOutput flowOutput2;
				TS_SetTacticCalcType tS_SetTacticCalcType4;
				ValueInput<eTeamTacticType> valueInput2;
				switch (num)
				{
				case 4:
					tS_SetTacticCalcType3 = tS_SetTacticCalcType;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (410454042));
					goto IL_00f8;
				case 5:
					tS_SetTacticCalcType4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<eTeamTacticType>((string)("type"), (string)("type"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_SetTacticCalcType2 = tS_SetTacticCalcType4;
						num = 0;
						continue;
					}
					goto IL_00dd;
				case 0:
					tS_SetTacticCalcType4 = tS_SetTacticCalcType2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (329311669));
					goto IL_00dd;
				case 3:
					tS_SetTacticCalcType2.type = valueInput;
					tS_SetTacticCalcType3 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetTacticCalcType = tS_SetTacticCalcType3;
						num = 4;
						continue;
					}
					goto IL_00f8;
				case 2:
					{
						tS_SetTacticCalcType.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00f8:
					flowOutput = flowOutput2;
					tS_SetTacticCalcType = tS_SetTacticCalcType3;
					num = 2;
					continue;
					IL_00dd:
					valueInput = valueInput2;
					tS_SetTacticCalcType2 = tS_SetTacticCalcType4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((216279198));
			goto IL_0043;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0040;
			IL_0040:
			num = 3;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			TS_SetTacticCalcType tS_SetTacticCalcType = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TeamEntity)(teamEntity)).SetTacticType((eTeamTacticType)((int)((ValueInput<eTeamTacticType>)(tS_SetTacticCalcType.type)).value));
					goto IL_00b8;
				case 3:
					tS_SetTacticCalcType = ((Flow*)((nint)(&flow)))->node as TS_SetTacticCalcType;
					teamEntity = ((Entity)(((ATargetScriptBase)(tS_SetTacticCalcType)).Owner<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					if (teamEntity != null)
					{
						num = 0;
						continue;
					}
					goto IL_00b8;
				case 1:
					{
						((FlowOutput)(tS_SetTacticCalcType.output)).Call((flow));
						return;
					}
					IL_00b8:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((518251360));
			goto IL_0040;
		}
	}
}
