namespace VGame.Battle.Function
{
	public class TS_AddPassiveSkillHandler : AFlowNodeHandler<TS_AddPassiveSkill>
	{
		public override void RegisterPorts(TS_AddPassiveSkill flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 0;
			goto IL_000b;
			IL_000b:
			TS_AddPassiveSkill tS_AddPassiveSkill4 = default;
			ValueInput<int> valueInput3 = default;
			FlowOutput flowOutput = default;
			TS_AddPassiveSkill tS_AddPassiveSkill = default;
			TS_AddPassiveSkill tS_AddPassiveSkill3 = default;
			ValueInput<int> valueInput2 = default;
			while (true)
			{
				TS_AddPassiveSkill tS_AddPassiveSkill5;
				FlowOutput flowOutput2;
				TS_AddPassiveSkill tS_AddPassiveSkill6;
				ValueInput<int> valueInput4;
				TS_AddPassiveSkill tS_AddPassiveSkill2;
				ValueInput<int> valueInput;
				switch (num)
				{
				case 6:
					tS_AddPassiveSkill4.level = valueInput3;
					tS_AddPassiveSkill5 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_AddPassiveSkill = tS_AddPassiveSkill5;
						num = 4;
						continue;
					}
					goto IL_016f;
				case 7:
					tS_AddPassiveSkill6 = tS_AddPassiveSkill4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (107065669));
					goto IL_0152;
				case 5:
					tS_AddPassiveSkill3.pskillID = valueInput2;
					tS_AddPassiveSkill6 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("技能等级"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						tS_AddPassiveSkill4 = tS_AddPassiveSkill6;
						num = 7;
						continue;
					}
					goto IL_0152;
				case 4:
					tS_AddPassiveSkill5 = tS_AddPassiveSkill;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((-1764800923), (749081391))));
					goto IL_016f;
				case 0:
					tS_AddPassiveSkill2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("被动技能ID"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_AddPassiveSkill3 = tS_AddPassiveSkill2;
						num = 1;
						continue;
					}
					goto IL_0137;
				case 1:
					tS_AddPassiveSkill2 = tS_AddPassiveSkill3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (400005092));
					goto IL_0137;
				case 2:
					{
						tS_AddPassiveSkill.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0137:
					valueInput2 = valueInput;
					tS_AddPassiveSkill3 = tS_AddPassiveSkill2;
					num = 5;
					continue;
					IL_016f:
					flowOutput = flowOutput2;
					tS_AddPassiveSkill = tS_AddPassiveSkill5;
					num = 2;
					continue;
					IL_0152:
					valueInput3 = valueInput4;
					tS_AddPassiveSkill4 = tS_AddPassiveSkill6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((456855995));
			goto IL_0033;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0136;
			IL_0136:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			TS_AddPassiveSkill tS_AddPassiveSkill = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					entity = ((ATargetScriptBase)(tS_AddPassiveSkill)).Owner<Entity>();
					if (entity == null)
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 2:
					entity = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetOwner();
					goto IL_005a;
				case 0:
					tS_AddPassiveSkill = ((Flow*)((nint)(&flow)))->node as TS_AddPassiveSkill;
					buffGraph = ((Node)(tS_AddPassiveSkill)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 4:
					((PassiveSkillMgrComponent)(((Entity)(((Entity)(entity)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).AddPassiveByID((Entity)(entity), (((ValueInput<int>)(tS_AddPassiveSkill.pskillID)).value), (((ValueInput<int>)(tS_AddPassiveSkill.level)).value), (((byte)(0))) != 0, (PassiveSkillInstance)(buffGraph.buff.ownerSkill));
					goto IL_00a5;
				case 5:
					{
						((FlowOutput)(tS_AddPassiveSkill.output)).Call((flow));
						return;
					}
					IL_005a:
					num = 4;
					continue;
					IL_00a5:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((278640897));
			goto IL_0136;
		}
	}
}
