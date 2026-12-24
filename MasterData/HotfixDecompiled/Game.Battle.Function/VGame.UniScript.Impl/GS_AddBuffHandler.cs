namespace VGame.UniScript.Impl
{
	public class GS_AddBuffHandler : AFlowNodeHandler<GS_AddBuff>
	{
		public override void RegisterPorts(GS_AddBuff flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00b5;
			IL_00b5:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_AddBuff gS_AddBuff6 = default;
			ValueInput<Unit> valueInput4 = default;
			ValueInput<int> valueInput = default;
			GS_AddBuff gS_AddBuff2 = default;
			GS_AddBuff gS_AddBuff = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_AddBuff gS_AddBuff5;
				ValueInput<Unit> valueInput3;
				GS_AddBuff gS_AddBuff4;
				ValueInput<int> valueInput2;
				GS_AddBuff gS_AddBuff3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					gS_AddBuff5 = gS_AddBuff6;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (97661163));
					goto IL_012e;
				case 3:
					gS_AddBuff6.target = valueInput4;
					gS_AddBuff4 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("Buff ID"), (string)("buffId"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_AddBuff2 = gS_AddBuff4;
						num = 6;
						continue;
					}
					goto IL_0149;
				case 4:
					gS_AddBuff5 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("目标"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_AddBuff6 = gS_AddBuff5;
						num = 1;
						continue;
					}
					goto IL_012e;
				case 6:
					gS_AddBuff4 = gS_AddBuff2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (162603447));
					goto IL_0149;
				case 2:
					gS_AddBuff3 = gS_AddBuff;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (349218300));
					goto IL_0166;
				case 0:
					gS_AddBuff2.buffId = valueInput;
					gS_AddBuff3 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddBuff = gS_AddBuff3;
						num = 2;
						continue;
					}
					goto IL_0166;
				case 7:
					{
						gS_AddBuff.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0149:
					valueInput = valueInput2;
					gS_AddBuff2 = gS_AddBuff4;
					num = 0;
					continue;
					IL_0166:
					flowOutput = flowOutput2;
					gS_AddBuff = gS_AddBuff3;
					num = 7;
					continue;
					IL_012e:
					valueInput4 = valueInput3;
					gS_AddBuff6 = gS_AddBuff5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((187386578));
			goto IL_00b5;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00a7;
			IL_00a7:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			GS_AddBuff gS_AddBuff = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).AddBuff((((ValueInput<int>)(gS_AddBuff.buffId)).value), (1), (IBlackboard)(null), (PassiveSkillInstance)(null), (((byte)(1))) != 0);
					goto IL_00c3;
				case 1:
					num = (gS_AddBuff.add ? 2 : 3);
					continue;
				case 4:
					gS_AddBuff = ((Flow*)((nint)(&flow)))->node as GS_AddBuff;
					unit = ((ValueInput<Unit>)(gS_AddBuff.target)).value;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					goto IL_00c3;
				case 3:
					((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).RemoveBuff((((ValueInput<int>)(gS_AddBuff.buffId)).value));
					goto IL_00c3;
				case 0:
					{
						((FlowOutput)(gS_AddBuff.output)).Call((flow));
						return;
					}
					IL_00c3:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((483112968));
			goto IL_00a7;
		}
	}
}
