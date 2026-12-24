namespace VGame.UniScript.Impl
{
	public class TS_UseTokenHandler : AFlowNodeHandler<TS_UseToken>
	{
		public override void RegisterPorts(TS_UseToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0149;
			IL_0149:
			num = 0;
			goto IL_000b;
			IL_000b:
			ValueInput<ETokenType> valueInput2 = default;
			TS_UseToken tS_UseToken4 = default;
			ValueInput<int> valueInput3 = default;
			TS_UseToken tS_UseToken5 = default;
			FlowOutput flowOutput = default;
			TS_UseToken tS_UseToken = default;
			while (true)
			{
				TS_UseToken tS_UseToken3;
				ValueInput<ETokenType> valueInput;
				TS_UseToken tS_UseToken6;
				ValueInput<int> valueInput4;
				TS_UseToken tS_UseToken2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tS_UseToken3 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<ETokenType>((string)("type"), (string)("type"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_UseToken4 = tS_UseToken3;
						num = 6;
						continue;
					}
					goto IL_0161;
				case 5:
					tS_UseToken4.type = valueInput2;
					tS_UseToken6 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("num"), (string)("num"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						tS_UseToken5 = tS_UseToken6;
						num = 7;
						continue;
					}
					goto IL_017c;
				case 7:
					tS_UseToken6 = tS_UseToken5;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (ExprUtility.Multiply((1645360471), (-1145744468))));
					goto IL_017c;
				case 4:
					tS_UseToken5.num = valueInput3;
					tS_UseToken2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_UseToken = tS_UseToken2;
						num = 1;
						continue;
					}
					goto IL_0199;
				case 6:
					tS_UseToken3 = tS_UseToken4;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Multiply((1767765939), (-439465901))));
					goto IL_0161;
				case 1:
					tS_UseToken2 = tS_UseToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (120322625));
					goto IL_0199;
				case 2:
					{
						tS_UseToken.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0199:
					flowOutput = flowOutput2;
					tS_UseToken = tS_UseToken2;
					num = 2;
					continue;
					IL_0161:
					valueInput2 = valueInput;
					tS_UseToken4 = tS_UseToken3;
					num = 5;
					continue;
					IL_017c:
					valueInput3 = valueInput4;
					tS_UseToken5 = tS_UseToken6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((758317665), (-299178195))));
			goto IL_0149;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0120;
			IL_0120:
			num = 2;
			goto IL_000c;
			IL_000c:
			TS_UseToken tS_UseToken = default;
			PassiveSkill passiveSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			Unit unit = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					Entity entity = ((ATargetScriptBase)(tS_UseToken)).Owner<Entity>();
					passiveSkill = ((PassiveSkillInstance)(passiveSkillInstance)).GetConf();
					unit = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0) as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_008a;
				}
				case 0:
				{
					BuffViewComponent buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					Log.Info((string)(ZString.Format((string)("UseToken: {0} {1} {2}"), (ETokenType)((int)((ValueInput<ETokenType>)(tS_UseToken.type)).value), (((ValueInput<int>)(tS_UseToken.num)).value), (EPSkillType)((int)((PassiveSkill)(passiveSkill)).Type))));
					((BuffViewComponent)(buffViewComponent)).UseToken((ETokenType)((int)((ValueInput<ETokenType>)(tS_UseToken.type)).value), (((ValueInput<int>)(tS_UseToken.num)).value), (PassiveSkillInstance)(passiveSkillInstance));
					goto IL_008a;
				}
				case 4:
					if (((Unit)(unit)).Type == (EEntityType)(1))
					{
						num = 0;
						continue;
					}
					goto IL_008a;
				case 2:
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					tS_UseToken = ((Flow*)((nint)(&flow)))->node as TS_UseToken;
					passiveSkillInstance = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_012c;
				case 3:
					passiveSkillInstance = buffGraph.buff.ownerSkill;
					goto IL_012c;
				case 1:
					{
						((FlowOutput)(tS_UseToken.output)).Call((flow));
						return;
					}
					IL_012c:
					num = 6;
					continue;
					IL_008a:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((95111099));
			goto IL_0120;
		}
	}
}
