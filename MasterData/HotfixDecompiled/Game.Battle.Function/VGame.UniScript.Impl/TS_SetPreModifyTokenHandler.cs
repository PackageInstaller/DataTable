namespace VGame.UniScript.Impl
{
	public class TS_SetPreModifyTokenHandler : AFlowNodeHandler<TS_SetPreModifyToken>
	{
		public override void RegisterPorts(TS_SetPreModifyToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_005c;
			IL_005c:
			num = 4;
			goto IL_000b;
			IL_000b:
			TS_SetPreModifyToken tS_SetPreModifyToken4 = default;
			ValueInput<int> valueInput3 = default;
			TS_SetPreModifyToken tS_SetPreModifyToken2 = default;
			ValueInput<ETokenType> valueInput = default;
			FlowOutput flowOutput = default;
			TS_SetPreModifyToken tS_SetPreModifyToken = default;
			while (true)
			{
				TS_SetPreModifyToken tS_SetPreModifyToken3;
				ValueInput<int> valueInput2;
				TS_SetPreModifyToken tS_SetPreModifyToken5;
				ValueInput<ETokenType> valueInput4;
				TS_SetPreModifyToken tS_SetPreModifyToken6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					tS_SetPreModifyToken3 = tS_SetPreModifyToken4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (470174398));
					goto IL_0146;
				case 2:
					tS_SetPreModifyToken5 = tS_SetPreModifyToken2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (0x1F63DEF6 ^ 311460443));
					goto IL_012b;
				case 0:
					tS_SetPreModifyToken4.num = valueInput3;
					tS_SetPreModifyToken6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetPreModifyToken = tS_SetPreModifyToken6;
						num = 5;
						continue;
					}
					goto IL_0163;
				case 4:
					tS_SetPreModifyToken5 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<ETokenType>((string)("type"), (string)("type"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						tS_SetPreModifyToken2 = tS_SetPreModifyToken5;
						num = 2;
						continue;
					}
					goto IL_012b;
				case 5:
					tS_SetPreModifyToken6 = tS_SetPreModifyToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (496584527));
					goto IL_0163;
				case 7:
					tS_SetPreModifyToken2.type = valueInput;
					tS_SetPreModifyToken3 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("num"), (string)("num"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						tS_SetPreModifyToken4 = tS_SetPreModifyToken3;
						num = 1;
						continue;
					}
					goto IL_0146;
				case 3:
					{
						tS_SetPreModifyToken.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_012b:
					valueInput = valueInput4;
					tS_SetPreModifyToken2 = tS_SetPreModifyToken5;
					num = 7;
					continue;
					IL_0146:
					valueInput3 = valueInput2;
					tS_SetPreModifyToken4 = tS_SetPreModifyToken3;
					num = 0;
					continue;
					IL_0163:
					flowOutput = flowOutput2;
					tS_SetPreModifyToken = tS_SetPreModifyToken6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((302710886));
			goto IL_005c;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00d7;
			IL_00d7:
			num = 6;
			goto IL_000c;
			IL_000c:
			TS_SetPreModifyToken tS_SetPreModifyToken = default;
			PassiveSkill passiveSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			Unit unit = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Entity entity = ((ATargetScriptBase)(tS_SetPreModifyToken)).Owner<Entity>();
					passiveSkill = ((PassiveSkillInstance)(passiveSkillInstance)).GetConf();
					unit = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0) as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_01d0;
				}
				case 5:
					passiveSkillInstance = buffGraph.buff.ownerSkill;
					goto IL_00b3;
				case 3:
					if (((Unit)(unit)).Type == (EEntityType)(1))
					{
						num = 4;
						continue;
					}
					goto IL_01d0;
				case 6:
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					tS_SetPreModifyToken = ((Flow*)((nint)(&flow)))->node as TS_SetPreModifyToken;
					passiveSkillInstance = null;
					if (buffGraph != null)
					{
						num = 5;
						continue;
					}
					goto IL_00b3;
				case 4:
				{
					BuffViewComponent buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					Log.Info((string)(ZString.Format((string)("ResetPreModifyToken: {0} {1} {2}"), (ETokenType)((int)((ValueInput<ETokenType>)(tS_SetPreModifyToken.type)).value), (((ValueInput<int>)(tS_SetPreModifyToken.num)).value), (EPSkillType)((int)((PassiveSkill)(passiveSkill)).Type))));
					((BuffViewComponent)(buffViewComponent)).ResetPreModifyToken((ETokenType)((int)((ValueInput<ETokenType>)(tS_SetPreModifyToken.type)).value), (((ValueInput<int>)(tS_SetPreModifyToken.num)).value));
					goto IL_01d0;
				}
				case 2:
					{
						((FlowOutput)(tS_SetPreModifyToken.output)).Call((flow));
						return;
					}
					IL_01d0:
					num = 2;
					continue;
					IL_00b3:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((259034033));
			goto IL_00d7;
		}
	}
}
