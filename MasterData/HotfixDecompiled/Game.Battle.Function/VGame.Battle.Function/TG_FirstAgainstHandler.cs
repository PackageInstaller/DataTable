namespace VGame.Battle.Function
{
	public class TG_FirstAgainstHandler : AFlowNodeHandler<TG_FirstAgainst>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_FirstAgainst flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_010d;
			IL_010d:
			num = 9;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			TG_FirstAgainst tG_FirstAgainst = default;
			TG_FirstAgainst tG_FirstAgainst3 = default;
			int num4 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			TG_FirstAgainst tG_FirstAgainst8 = default;
			int num9 = default;
			TG_FirstAgainst tG_FirstAgainst6 = default;
			int num7 = default;
			while (true)
			{
				TG_FirstAgainst tG_FirstAgainst4;
				int num5;
				TG_FirstAgainst tG_FirstAgainst7;
				int num8;
				TG_FirstAgainst tG_FirstAgainst5;
				int num6;
				TG_FirstAgainst tG_FirstAgainst2;
				int num3;
				switch (num)
				{
				case 10:
					tG_FirstAgainst4 = flowNode;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num5;
						tG_FirstAgainst = tG_FirstAgainst4;
						num = 6;
						continue;
					}
					goto IL_0295;
				case 2:
					tG_FirstAgainst3.tacticType = (EAgainstTag)num4;
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 0:
					passiveSkillInstance = buffGraph.buff.ownerSkill;
					goto IL_0212;
				case 11:
					tG_FirstAgainst7 = tG_FirstAgainst8;
					num8 = TraceRt.WI((num9), (644314069 ^ 0x2E17F617));
					goto IL_0277;
				case 5:
					tG_FirstAgainst8.bReg = (byte)num9 != 0;
					if (buffGraph != null)
					{
						num = 0;
						continue;
					}
					goto IL_0212;
				case 12:
					tG_FirstAgainst5 = tG_FirstAgainst6;
					num6 = TraceRt.WI((num7), (ExprUtility.Xor((2070500720), (1649356263))));
					goto IL_025a;
				case 8:
					tG_FirstAgainst2 = tG_FirstAgainst3;
					num3 = TraceRt.WI((num4), (ExprUtility.Add((748858306), (-713894921))));
					goto IL_02b3;
				case 7:
					tG_FirstAgainst6.tacticType = (EAgainstTag)num7;
					tG_FirstAgainst7 = flowNode;
					num8 = 0;
					if (TraceRt.On)
					{
						num9 = num8;
						tG_FirstAgainst8 = tG_FirstAgainst7;
						num = 11;
						continue;
					}
					goto IL_0277;
				case 9:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					passiveSkillInstance = null;
					tG_FirstAgainst5 = flowNode;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						tG_FirstAgainst6 = tG_FirstAgainst5;
						num = 12;
						continue;
					}
					goto IL_025a;
				case 6:
					tG_FirstAgainst4 = tG_FirstAgainst;
					num5 = TraceRt.WI((num2), (ExprUtility.Xor((-291345733), (-352105597))));
					goto IL_0295;
				case 1:
					if (((PassiveSkillInstance)(passiveSkillInstance)).tacticType != EAgainstTag.Nan)
					{
						num = 10;
						continue;
					}
					return;
				case 3:
					{
						tG_FirstAgainst.bReg = (byte)num2 != 0;
						tG_FirstAgainst2 = flowNode;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						if (TraceRt.On)
						{
							num4 = num3;
							tG_FirstAgainst3 = tG_FirstAgainst2;
							num = 8;
							continue;
						}
						goto IL_02b3;
					}
					IL_0212:
					if (passiveSkillInstance != null)
					{
						num = 1;
						continue;
					}
					return;
					IL_0295:
					num2 = num5;
					tG_FirstAgainst = tG_FirstAgainst4;
					num = 3;
					continue;
					IL_02b3:
					num4 = num3;
					tG_FirstAgainst3 = tG_FirstAgainst2;
					num = 2;
					continue;
					IL_025a:
					num7 = num6;
					tG_FirstAgainst6 = tG_FirstAgainst5;
					num = 7;
					continue;
					IL_0277:
					num9 = num8;
					tG_FirstAgainst8 = tG_FirstAgainst7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((140965882));
			goto IL_010d;
		}

		public override void OnGraphStoped(TG_FirstAgainst flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00c3;
			IL_00c3:
			num = 1;
			goto IL_000b;
			IL_000b:
			TG_FirstAgainst tG_FirstAgainst2 = default;
			int num3 = default;
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				TG_FirstAgainst tG_FirstAgainst;
				int num2;
				switch (num)
				{
				case 6:
					tG_FirstAgainst2.bReg = (byte)num3 != 0;
					return;
				case 4:
					if (flowNode.bReg)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					tG_FirstAgainst = tG_FirstAgainst2;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((123969767), (166271043))));
					goto IL_0139;
				case 3:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0123;
				case 1:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_0123;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
						tG_FirstAgainst = flowNode;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							tG_FirstAgainst2 = tG_FirstAgainst;
							num = 0;
							continue;
						}
						goto IL_0139;
					}
					IL_0139:
					num3 = num2;
					tG_FirstAgainst2 = tG_FirstAgainst;
					num = 6;
					continue;
					IL_0123:
					if (entity != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((116710136));
			goto IL_00c3;
		}

		public override void RegisterPorts(TG_FirstAgainst flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00b0;
			IL_00b0:
			num = 5;
			goto IL_000b;
			IL_000b:
			TG_FirstAgainst tG_FirstAgainst5 = default;
			TG_FirstAgainst tG_FirstAgainst4 = default;
			FlowOutput flowOutput3 = default;
			FlowOutput flowOutput = default;
			TG_FirstAgainst tG_FirstAgainst = default;
			while (true)
			{
				TG_FirstAgainst tG_FirstAgainst2;
				TG_FirstAgainst tG_FirstAgainst3;
				FlowOutput flowOutput2;
				TG_FirstAgainst tG_FirstAgainst6;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 1:
					tG_FirstAgainst2 = tG_FirstAgainst5;
					tG_FirstAgainst3 = tG_FirstAgainst4;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (200210020));
					goto IL_00ea;
				case 3:
					tG_FirstAgainst6 = tG_FirstAgainst5;
					tG_FirstAgainst4.Success = flowOutput3;
					flowOutput4 = ((FlowNode)(tG_FirstAgainst6)).AddFlowOutput((string)("Fail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						tG_FirstAgainst = tG_FirstAgainst6;
						num = 4;
						continue;
					}
					goto IL_0107;
				case 4:
					tG_FirstAgainst6 = tG_FirstAgainst;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (78068640));
					goto IL_0107;
				case 5:
					tG_FirstAgainst2 = flowNodeBase;
					tG_FirstAgainst3 = tG_FirstAgainst2;
					flowOutput2 = ((FlowNode)(tG_FirstAgainst3)).AddFlowOutput((string)("Success"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						tG_FirstAgainst4 = tG_FirstAgainst3;
						tG_FirstAgainst5 = tG_FirstAgainst2;
						num = 1;
						continue;
					}
					goto IL_00ea;
				case 0:
					{
						tG_FirstAgainst.Fail = flowOutput;
						return;
					}
					IL_00ea:
					flowOutput3 = flowOutput2;
					tG_FirstAgainst4 = tG_FirstAgainst3;
					tG_FirstAgainst5 = tG_FirstAgainst2;
					num = 3;
					continue;
					IL_0107:
					flowOutput = flowOutput4;
					tG_FirstAgainst = tG_FirstAgainst6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((249209905));
			goto IL_00b0;
		}
	}
}
