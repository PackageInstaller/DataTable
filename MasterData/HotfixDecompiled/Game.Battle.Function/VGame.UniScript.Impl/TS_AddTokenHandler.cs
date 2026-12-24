namespace VGame.UniScript.Impl
{
	public class TS_AddTokenHandler : AFlowNodeHandler<TS_AddToken>
	{
		public override void RegisterPorts(TS_AddToken flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_009a;
			IL_009a:
			num = 4;
			goto IL_0008;
			IL_0008:
			TS_AddToken tS_AddToken4 = default;
			ValueInput<int> valueInput3 = default;
			TS_AddToken tS_AddToken3 = default;
			ValueInput<ETokenType> valueInput2 = default;
			FlowOutput flowOutput = default;
			TS_AddToken tS_AddToken = default;
			while (true)
			{
				TS_AddToken tS_AddToken5;
				ValueInput<int> valueInput4;
				TS_AddToken tS_AddToken6;
				FlowOutput flowOutput2;
				TS_AddToken tS_AddToken2;
				ValueInput<ETokenType> valueInput;
				switch (num)
				{
				case 1:
					tS_AddToken5 = tS_AddToken4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (ExprUtility.Multiply((1321590197), (1011763247))));
					goto IL_015b;
				case 7:
					tS_AddToken3.type = valueInput2;
					tS_AddToken5 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("num"), (string)("num"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						tS_AddToken4 = tS_AddToken5;
						num = 1;
						continue;
					}
					goto IL_015b;
				case 2:
					tS_AddToken4.num = valueInput3;
					tS_AddToken6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_AddToken = tS_AddToken6;
						num = 3;
						continue;
					}
					goto IL_0178;
				case 3:
					tS_AddToken6 = tS_AddToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (516081648));
					goto IL_0178;
				case 5:
					tS_AddToken2 = tS_AddToken3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (402019570));
					goto IL_0140;
				case 4:
					tS_AddToken2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<ETokenType>((string)("type"), (string)("type"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_AddToken3 = tS_AddToken2;
						num = 5;
						continue;
					}
					goto IL_0140;
				case 6:
					{
						tS_AddToken.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_015b:
					valueInput3 = valueInput4;
					tS_AddToken4 = tS_AddToken5;
					num = 2;
					continue;
					IL_0140:
					valueInput2 = valueInput;
					tS_AddToken3 = tS_AddToken2;
					num = 7;
					continue;
					IL_0178:
					flowOutput = flowOutput2;
					tS_AddToken = tS_AddToken6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((41905794));
			goto IL_009a;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_007b;
			IL_007b:
			num = 2;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			TS_AddToken tS_AddToken = default;
			PassiveSkill passiveSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Unit)(unit)).Type == (EEntityType)(1))
					{
						num = 4;
						continue;
					}
					goto IL_0084;
				case 4:
				{
					BuffViewComponent buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					Log.Info((string)(ZString.Format((string)("AddToken: {0} {1} {2}"), (ETokenType)((int)((ValueInput<ETokenType>)(tS_AddToken.type)).value), (((ValueInput<int>)(tS_AddToken.num)).value), (EPSkillType)((int)((PassiveSkill)(passiveSkill)).Type))));
					((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)((int)((ValueInput<ETokenType>)(tS_AddToken.type)).value), (((ValueInput<int>)(tS_AddToken.num)).value), (PassiveSkillInstance)(passiveSkillInstance));
					goto IL_0084;
				}
				case 2:
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					tS_AddToken = ((Flow*)((nint)(&flow)))->node as TS_AddToken;
					passiveSkillInstance = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_01c3;
				case 3:
					passiveSkillInstance = buffGraph.buff.ownerSkill;
					goto IL_01c3;
				case 1:
				{
					Entity entity = ((ATargetScriptBase)(tS_AddToken)).Owner<Entity>();
					passiveSkill = ((PassiveSkillInstance)(passiveSkillInstance)).GetConf();
					unit = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0) as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				}
				case 5:
					{
						((FlowOutput)(tS_AddToken.output)).Call((flow));
						return;
					}
					IL_0084:
					num = 5;
					continue;
					IL_01c3:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((240034875));
			goto IL_007b;
		}
	}
}
