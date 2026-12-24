namespace VGame.UniScript.Impl
{
	public class GS_TryUseSkillChargeHandler : AFlowNodeHandler<GS_TryUseSkillCharge>
	{
		public override void OnPostGraphStarted(GS_TryUseSkillCharge flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_TriggerPSkillEvent>)(new Action<Evt_TriggerPSkillEvent>(flowNode.OnTriggerPSkill)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((122446359));
			goto IL_0018;
		}

		public override void OnGraphStoped(GS_TryUseSkillCharge flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_TriggerPSkillEvent>)(new Action<Evt_TriggerPSkillEvent>(flowNode.OnTriggerPSkill)));
				return;
			}
			TraceRt.E0((20438013));
			goto IL_0020;
		}

		public override void RegisterPorts(GS_TryUseSkillCharge flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00e8;
			IL_00e8:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_TryUseSkillCharge gS_TryUseSkillCharge8 = default;
			ValueInput<FP> valueInput4 = default;
			ValueInput<int> valueInput2 = default;
			GS_TryUseSkillCharge gS_TryUseSkillCharge3 = default;
			GS_TryUseSkillCharge gS_TryUseSkillCharge9 = default;
			ValueInput<int> valueInput5 = default;
			GS_TryUseSkillCharge gS_TryUseSkillCharge = default;
			FlowOutput flowOutput = default;
			FlowOutput flowOutput2 = default;
			GS_TryUseSkillCharge gS_TryUseSkillCharge4 = default;
			while (true)
			{
				GS_TryUseSkillCharge gS_TryUseSkillCharge2;
				ValueInput<int> valueInput;
				GS_TryUseSkillCharge gS_TryUseSkillCharge10;
				ValueInput<int> valueInput6;
				GS_TryUseSkillCharge gS_TryUseSkillCharge5;
				FlowOutput flowOutput3;
				GS_TryUseSkillCharge gS_TryUseSkillCharge7;
				ValueInput<FP> valueInput3;
				GS_TryUseSkillCharge gS_TryUseSkillCharge6;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 6:
					gS_TryUseSkillCharge8.randNumPort = valueInput4;
					((ValueInput)(flowNode.randNumPort)).defaultValue = (FP.One);
					((ValueInput)(flowNode.randNumPort)).serializedValue = (FP.One);
					gS_TryUseSkillCharge2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("Idx"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_TryUseSkillCharge3 = gS_TryUseSkillCharge2;
						num = 4;
						continue;
					}
					goto IL_02c2;
				case 11:
					gS_TryUseSkillCharge10 = gS_TryUseSkillCharge9;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (ExprUtility.Multiply((848478489), (1524955734))));
					goto IL_028a;
				case 10:
					gS_TryUseSkillCharge5 = gS_TryUseSkillCharge;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (0x51BB06FA ^ 1089508843));
					goto IL_02fe;
				case 0:
					if (!flowNode.bTestOnly)
					{
						num = 2;
						continue;
					}
					goto IL_0251;
				case 7:
					gS_TryUseSkillCharge10 = flowNode;
					valueInput6 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("消耗充能值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_TryUseSkillCharge9 = gS_TryUseSkillCharge10;
						num = 11;
						continue;
					}
					goto IL_028a;
				case 8:
					if (flowNode.bOverride)
					{
						num = 7;
						continue;
					}
					goto IL_00dd;
				case 2:
					gS_TryUseSkillCharge7 = flowNode;
					valueInput3 = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("RandNum"), (string)(""));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_TryUseSkillCharge8 = gS_TryUseSkillCharge7;
						num = 3;
						continue;
					}
					goto IL_02a5;
				case 15:
					gS_TryUseSkillCharge3.idxPort = valueInput2;
					goto IL_0251;
				case 1:
					gS_TryUseSkillCharge9.Value = valueInput5;
					goto IL_00dd;
				case 13:
					gS_TryUseSkillCharge6 = flowNode;
					flowOutput4 = ((FlowNode)(flowNode)).AddFlowOutput((string)("成功"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						gS_TryUseSkillCharge4 = gS_TryUseSkillCharge6;
						num = 14;
						continue;
					}
					goto IL_02e0;
				case 3:
					gS_TryUseSkillCharge7 = gS_TryUseSkillCharge8;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (189375212));
					goto IL_02a5;
				case 14:
					gS_TryUseSkillCharge6 = gS_TryUseSkillCharge4;
					flowOutput4 = flowOutput2;
					TraceRt.WO((flowOutput4), (125022747));
					goto IL_02e0;
				case 5:
					gS_TryUseSkillCharge4.successOutput = flowOutput2;
					gS_TryUseSkillCharge5 = flowNode;
					flowOutput3 = ((FlowNode)(flowNode)).AddFlowOutput((string)("失败"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						gS_TryUseSkillCharge = gS_TryUseSkillCharge5;
						num = 10;
						continue;
					}
					goto IL_02fe;
				case 4:
					gS_TryUseSkillCharge2 = gS_TryUseSkillCharge3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (121130618));
					goto IL_02c2;
				case 12:
					{
						gS_TryUseSkillCharge.failOutput = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_02fe:
					flowOutput = flowOutput3;
					gS_TryUseSkillCharge = gS_TryUseSkillCharge5;
					num = 12;
					continue;
					IL_02e0:
					flowOutput2 = flowOutput4;
					gS_TryUseSkillCharge4 = gS_TryUseSkillCharge6;
					num = 5;
					continue;
					IL_02a5:
					valueInput4 = valueInput3;
					gS_TryUseSkillCharge8 = gS_TryUseSkillCharge7;
					num = 6;
					continue;
					IL_028a:
					valueInput5 = valueInput6;
					gS_TryUseSkillCharge9 = gS_TryUseSkillCharge10;
					num = 1;
					continue;
					IL_00dd:
					num = 0;
					continue;
					IL_02c2:
					valueInput2 = valueInput;
					gS_TryUseSkillCharge3 = gS_TryUseSkillCharge2;
					num = 15;
					continue;
					IL_0251:
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((353474442));
			goto IL_00e8;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_0064;
			IL_0064:
			num = 11;
			goto IL_000c;
			IL_000c:
			GS_TryUseSkillCharge gS_TryUseSkillCharge = default;
			bool flag2 = default;
			PassiveSkillInstance ownerSkill = default;
			bool flag = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!gS_TryUseSkillCharge.bOverride) ? 0 : 6);
					continue;
				case 9:
					flag2 = ((PassiveSkillInstance)(ownerSkill)).TryUseCharge((((ValueInput<int>)(gS_TryUseSkillCharge.Value)).value));
					goto IL_00f8;
				case 6:
					flag = ((PassiveSkillInstance)(ownerSkill)).CanUseCharge((((ValueInput<int>)(gS_TryUseSkillCharge.Value)).value));
					goto IL_004e;
				case 1:
					if (!gS_TryUseSkillCharge.bTestOnly)
					{
						num = 5;
						continue;
					}
					flag2 = flag;
					goto IL_00f8;
				case 3:
					num = ((!gS_TryUseSkillCharge.bOverride) ? 10 : 9);
					continue;
				case 7:
					((FlowOutput)(gS_TryUseSkillCharge.successOutput)).Call((flow));
					return;
				case 10:
					flag2 = ((PassiveSkillInstance)(ownerSkill)).TryUseCharge((-1));
					goto IL_00f8;
				case 5:
					if (NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (((ValueInput<int>)(gS_TryUseSkillCharge.idxPort)).value), (((ValueInput<FP>)(gS_TryUseSkillCharge.randNumPort)).value), (Entity)(entity), (string)(BattleTestSession.RandomSite((Node)(gS_TryUseSkillCharge)))))
					{
						num = 3;
						continue;
					}
					goto IL_00f8;
				case 11:
					gS_TryUseSkillCharge = ((Flow*)((nint)(&flow)))->node as GS_TryUseSkillCharge;
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					flag2 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					ownerSkill = buffGraph.buff.ownerSkill;
					entity = ((PassiveSkillInstance)(ownerSkill)).GetOwner();
					if (ownerSkill != null)
					{
						num = 4;
						continue;
					}
					goto IL_00f8;
				case 0:
					flag = ((PassiveSkillInstance)(ownerSkill)).CanUseCharge((-1));
					goto IL_004e;
				case 2:
					{
						((FlowOutput)(gS_TryUseSkillCharge.failOutput)).Call((flow));
						return;
					}
					IL_004e:
					num = 1;
					continue;
					IL_00f8:
					num = (flag2 ? 7 : 2);
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1589187236), (-1319912921))));
			goto IL_0064;
		}
	}
}
