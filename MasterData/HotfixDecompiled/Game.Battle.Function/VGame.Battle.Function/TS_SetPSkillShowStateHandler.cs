namespace VGame.Battle.Function
{
	[FriendOf(typeof(PassiveSkillInstance))]
	public class TS_SetPSkillShowStateHandler : AFlowNodeHandler<TS_SetPSkillShowState>
	{
		public override void RegisterPorts(TS_SetPSkillShowState flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00ce;
			IL_00ce:
			num = 2;
			goto IL_000b;
			IL_000b:
			ValueInput<int> valueInput2 = default;
			TS_SetPSkillShowState tS_SetPSkillShowState3 = default;
			FlowOutput flowOutput = default;
			TS_SetPSkillShowState tS_SetPSkillShowState = default;
			while (true)
			{
				TS_SetPSkillShowState tS_SetPSkillShowState2;
				ValueInput<int> valueInput;
				TS_SetPSkillShowState tS_SetPSkillShowState4;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tS_SetPSkillShowState2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("state"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_SetPSkillShowState3 = tS_SetPSkillShowState2;
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 4:
					tS_SetPSkillShowState3.state = valueInput2;
					tS_SetPSkillShowState4 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetPSkillShowState = tS_SetPSkillShowState4;
						num = 1;
						continue;
					}
					goto IL_0101;
				case 1:
					tS_SetPSkillShowState4 = tS_SetPSkillShowState;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (174446472));
					goto IL_0101;
				case 3:
					tS_SetPSkillShowState2 = tS_SetPSkillShowState3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (218232975));
					goto IL_00e6;
				case 0:
					{
						tS_SetPSkillShowState.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00e6:
					valueInput2 = valueInput;
					tS_SetPSkillShowState3 = tS_SetPSkillShowState2;
					num = 4;
					continue;
					IL_0101:
					flowOutput = flowOutput2;
					tS_SetPSkillShowState = tS_SetPSkillShowState4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((326867341));
			goto IL_00ce;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_0192;
			IL_0192:
			num = 2;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			SimpleBuff simpleBuff = default;
			PassiveSkillInstance passiveSkillInstance5 = default;
			int num3 = default;
			PassiveSkillInstance passiveSkillInstance4 = default;
			object obj2 = default;
			TS_SetPSkillShowState tS_SetPSkillShowState = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			while (true)
			{
				PassiveSkillInstance passiveSkillInstance;
				int num2;
				object obj;
				switch (num)
				{
				case 10:
				{
					SimpleBuff buff = buffGraph.buff;
					if (buff == null)
					{
						simpleBuff = buff;
						num = 13;
					}
					else
					{
						simpleBuff = buff;
						num = 7;
					}
					continue;
				}
				case 12:
					((PassiveSkillInstance)(passiveSkillInstance5)).showState = (num3);
					goto IL_0096;
				case 3:
					passiveSkillInstance4 = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance4 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0187;
				case 1:
					if (((Entity)(passiveSkillInstance4)).IsDisposed)
					{
						goto IL_0187;
					}
					num = 0;
					continue;
				case 2:
				{
					tS_SetPSkillShowState = ((Flow*)((nint)(&f)))->node as TS_SetPSkillShowState;
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(tS_SetPSkillShowState)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 4;
					}
					else
					{
						buffGraph = obj3;
						num = 10;
					}
					continue;
				}
				case 8:
					passiveSkillInstance = passiveSkillInstance2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0207;
				case 7:
					obj = simpleBuff.ownerSkill;
					goto IL_01e0;
				case 6:
					((Node)(tS_SetPSkillShowState)).LogInfo((BattleLogTag)(20), (string)("TS_SetPSkillShowState 未找到当前buff所属PSkill"));
					goto IL_0096;
				case 4:
					obj = null;
					goto IL_01e0;
				case 0:
				{
					PassiveSkillInstance passiveSkillInstance3 = passiveSkillInstance4;
					if (((ValueInput<int>)(tS_SetPSkillShowState.state)).value >= 0)
					{
						passiveSkillInstance2 = passiveSkillInstance3;
						num = 9;
					}
					else
					{
						passiveSkillInstance2 = passiveSkillInstance3;
						num = 8;
					}
					continue;
				}
				case 9:
					passiveSkillInstance = passiveSkillInstance2;
					num2 = ((ValueInput<int>)(tS_SetPSkillShowState.state)).value;
					goto IL_0207;
				case 13:
					obj = null;
					goto IL_01e0;
				case 5:
					{
						((FlowOutput)(tS_SetPSkillShowState.output)).Call((f));
						return;
					}
					IL_01e0:
					obj2 = obj;
					num = 3;
					continue;
					IL_0207:
					num3 = num2;
					passiveSkillInstance5 = passiveSkillInstance;
					num = 12;
					continue;
					IL_0187:
					num = 6;
					continue;
					IL_0096:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((402667461));
			goto IL_0192;
		}
	}
}
