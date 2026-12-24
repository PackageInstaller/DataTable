namespace VGame.UniScript.Impl
{
	public class TS_TriggerSkillPerformHandler : AFlowNodeHandler<TS_TriggerSkillPerform>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public TS_TriggerSkillPerform flowNode;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_00d3;
				IL_00d3:
				num = 0;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
				while (true)
				{
					TS_TriggerSkillPerform tS_TriggerSkillPerform2;
					int num3;
					switch (num)
					{
					case 0:
						((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Reset] regID:"), (flowNode.regID));
						((BattleScriptComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
						tS_TriggerSkillPerform2 = flowNode;
						num3 = -1;
						if (TraceRt.On)
						{
							num2 = num3;
							tS_TriggerSkillPerform = tS_TriggerSkillPerform2;
							num = 1;
							continue;
						}
						goto IL_00eb;
					case 1:
						tS_TriggerSkillPerform2 = tS_TriggerSkillPerform;
						num3 = TraceRt.WI((num2), (396518796));
						goto IL_00eb;
					case 2:
						{
							tS_TriggerSkillPerform.regID = num2;
							return;
						}
						IL_00eb:
						num2 = num3;
						tS_TriggerSkillPerform = tS_TriggerSkillPerform2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((423078927));
				goto IL_00d3;
			}
		}

		public override void OnPostGraphStarted(TS_TriggerSkillPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_008d;
			IL_008d:
			num = 9;
			goto IL_000b;
			IL_000b:
			TS_TriggerSkillPerform tS_TriggerSkillPerform5 = default;
			int num6 = default;
			object obj2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform8 = default;
			int num2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
			int num4 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform3 = default;
			while (true)
			{
				TS_TriggerSkillPerform tS_TriggerSkillPerform7;
				object obj;
				TS_TriggerSkillPerform tS_TriggerSkillPerform6;
				int num7;
				TS_TriggerSkillPerform tS_TriggerSkillPerform2;
				int num3;
				TS_TriggerSkillPerform tS_TriggerSkillPerform4;
				int num5;
				switch (num)
				{
				case 0:
					tS_TriggerSkillPerform5.lastRegID = num6;
					tS_TriggerSkillPerform7 = flowNode;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						tS_TriggerSkillPerform8 = tS_TriggerSkillPerform7;
						num = 3;
						continue;
					}
					goto IL_019b;
				case 3:
					tS_TriggerSkillPerform7 = tS_TriggerSkillPerform8;
					obj = obj2;
					TraceRt.WO((obj), (246333047));
					goto IL_019b;
				case 1:
					tS_TriggerSkillPerform8.resolvedStatOwner = (PassiveSkillInstance)obj2;
					tS_TriggerSkillPerform6 = flowNode;
					num7 = 0;
					if (TraceRt.On)
					{
						num2 = num7;
						tS_TriggerSkillPerform = tS_TriggerSkillPerform6;
						num = 4;
						continue;
					}
					goto IL_01b9;
				case 9:
					tS_TriggerSkillPerform2 = flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num4 = num3;
						tS_TriggerSkillPerform3 = tS_TriggerSkillPerform2;
						num = 5;
						continue;
					}
					goto IL_0163;
				case 8:
					tS_TriggerSkillPerform3.regID = num4;
					tS_TriggerSkillPerform4 = flowNode;
					num5 = -1;
					if (TraceRt.On)
					{
						num6 = num5;
						tS_TriggerSkillPerform5 = tS_TriggerSkillPerform4;
						num = 2;
						continue;
					}
					goto IL_017e;
				case 4:
					tS_TriggerSkillPerform6 = tS_TriggerSkillPerform;
					num7 = TraceRt.WI((num2), (1561508483 ^ 0x473B2063));
					goto IL_01b9;
				case 2:
					tS_TriggerSkillPerform4 = tS_TriggerSkillPerform5;
					num5 = TraceRt.WI((num6), (202130868));
					goto IL_017e;
				case 5:
					tS_TriggerSkillPerform2 = tS_TriggerSkillPerform3;
					num3 = TraceRt.WI((num4), (ExprUtility.Multiply((-1515049523), (-1195511425))));
					goto IL_0163;
				case 6:
					{
						tS_TriggerSkillPerform.bStatOwnerErrorLogged = (byte)num2 != 0;
						((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_TriggerPSkillEvent>)(new Action<Evt_TriggerPSkillEvent>(flowNode.OnTriggerPSkill)), (((byte)(0))) != 0);
						return;
					}
					IL_017e:
					num6 = num5;
					tS_TriggerSkillPerform5 = tS_TriggerSkillPerform4;
					num = 0;
					continue;
					IL_0163:
					num4 = num3;
					tS_TriggerSkillPerform3 = tS_TriggerSkillPerform2;
					num = 8;
					continue;
					IL_019b:
					obj2 = obj;
					tS_TriggerSkillPerform8 = tS_TriggerSkillPerform7;
					num = 1;
					continue;
					IL_01b9:
					num2 = num7;
					tS_TriggerSkillPerform = tS_TriggerSkillPerform6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1355114825), (1356054615))));
			goto IL_008d;
		}

		public override void OnGraphStoped(TS_TriggerSkillPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_01d0;
			IL_01d0:
			num = 4;
			goto IL_0008;
			IL_0008:
			TS_TriggerSkillPerform tS_TriggerSkillPerform3 = default;
			int num4 = default;
			object obj2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform8 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
			int num2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform5 = default;
			int num6 = default;
			while (true)
			{
				TS_TriggerSkillPerform tS_TriggerSkillPerform7;
				object obj;
				TS_TriggerSkillPerform tS_TriggerSkillPerform6;
				int num7;
				TS_TriggerSkillPerform tS_TriggerSkillPerform4;
				int num5;
				TS_TriggerSkillPerform tS_TriggerSkillPerform2;
				int num3;
				switch (num)
				{
				case 3:
					tS_TriggerSkillPerform3.lastRegID = num4;
					tS_TriggerSkillPerform7 = flowNode;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						tS_TriggerSkillPerform8 = tS_TriggerSkillPerform7;
						num = 2;
						continue;
					}
					goto IL_0245;
				case 9:
					tS_TriggerSkillPerform6 = tS_TriggerSkillPerform;
					num7 = TraceRt.WI((num2), (ExprUtility.Add((1578060198), (-1337241769))));
					goto IL_0263;
				case 8:
					tS_TriggerSkillPerform8.resolvedStatOwner = (PassiveSkillInstance)obj2;
					tS_TriggerSkillPerform6 = flowNode;
					num7 = 0;
					if (TraceRt.On)
					{
						num2 = num7;
						tS_TriggerSkillPerform = tS_TriggerSkillPerform6;
						num = 9;
						continue;
					}
					goto IL_0263;
				case 10:
					tS_TriggerSkillPerform4 = tS_TriggerSkillPerform5;
					num5 = TraceRt.WI((num6), (163191450));
					goto IL_020d;
				case 2:
					tS_TriggerSkillPerform7 = tS_TriggerSkillPerform8;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Add((-1755368025), (1998688189))));
					goto IL_0245;
				case 0:
					tS_TriggerSkillPerform2 = flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num4 = num3;
						tS_TriggerSkillPerform3 = tS_TriggerSkillPerform2;
						num = 6;
						continue;
					}
					goto IL_0228;
				case 4:
					((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
					((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_TriggerPSkillEvent>)(new Action<Evt_TriggerPSkillEvent>(flowNode.OnTriggerPSkill)));
					if (flowNode.regID != -1)
					{
						num = 1;
						continue;
					}
					goto IL_0070;
				case 7:
					tS_TriggerSkillPerform5.regID = num6;
					goto IL_0070;
				case 1:
					((BattleScriptComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
					tS_TriggerSkillPerform4 = flowNode;
					num5 = -1;
					if (TraceRt.On)
					{
						num6 = num5;
						tS_TriggerSkillPerform5 = tS_TriggerSkillPerform4;
						num = 10;
						continue;
					}
					goto IL_020d;
				case 6:
					tS_TriggerSkillPerform2 = tS_TriggerSkillPerform3;
					num3 = TraceRt.WI((num4), (265176288));
					goto IL_0228;
				case 5:
					{
						tS_TriggerSkillPerform.bStatOwnerErrorLogged = (byte)num2 != 0;
						return;
					}
					IL_0263:
					num2 = num7;
					tS_TriggerSkillPerform = tS_TriggerSkillPerform6;
					num = 5;
					continue;
					IL_0070:
					num = 0;
					continue;
					IL_0228:
					num4 = num3;
					tS_TriggerSkillPerform3 = tS_TriggerSkillPerform2;
					num = 3;
					continue;
					IL_020d:
					num6 = num5;
					tS_TriggerSkillPerform5 = tS_TriggerSkillPerform4;
					num = 7;
					continue;
					IL_0245:
					obj2 = obj;
					tS_TriggerSkillPerform8 = tS_TriggerSkillPerform7;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((37974981));
			goto IL_01d0;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_008b;
			IL_008b:
			num = 0;
			goto IL_000c;
			IL_000c:
			TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
			Entity entity = default;
			PassiveSkillInstance ownerSkill = default;
			PassiveSkillInstance passiveSkillInstance = default;
			bool flag3 = default;
			bool flag = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				bool flag2;
				switch (num)
				{
				case 12:
					((TS_TriggerSkillPerform)(tS_TriggerSkillPerform)).TriggerPSkill((((byte)(0))) != 0);
					return;
				case 11:
					entity = ((PassiveSkillInstance)(ownerSkill)).GetOwner();
					passiveSkillInstance = ((TS_TriggerSkillPerform)(tS_TriggerSkillPerform)).ResolveStatOwner(out *(bool*)((UIntPtr)(&flag3)));
					if (flag3)
					{
						if (passiveSkillInstance == null)
						{
							passiveSkillInstance = ownerSkill;
						}
						num = 4;
						continue;
					}
					goto IL_01a0;
				case 1:
					flag = ((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((((ValueInput<int>)(tS_TriggerSkillPerform.Value)).value));
					goto IL_01a0;
				case 8:
					flag2 = ((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((-1));
					goto IL_02d5;
				case 0:
					tS_TriggerSkillPerform = ((Flow*)((nint)(&flow)))->node as TS_TriggerSkillPerform;
					buffGraph = ((Node)(tS_TriggerSkillPerform)).rootGraph as VGame.Battle.Model.BuffGraph;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (buffGraph != null)
					{
						num = 6;
						continue;
					}
					goto IL_01a0;
				case 10:
					flag2 = ((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((((ValueInput<int>)(tS_TriggerSkillPerform.Value)).value));
					goto IL_02d5;
				case 7:
					if (NumericComponentSystem.GetSkillRandResult((buffGraph.buff.buffConfigId), (buffGraph.buff.level), (((ValueInput<int>)(tS_TriggerSkillPerform.idxPort)).value), (((ValueInput<FP>)(tS_TriggerSkillPerform.randNumPort)).value), (Entity)(entity), (string)(BattleTestSession.RandomSite((Node)(tS_TriggerSkillPerform)))))
					{
						num = 2;
						continue;
					}
					goto IL_01a0;
				case 5:
					if (((PassiveSkillInstance)(ownerSkill)).CheckAttrCondition())
					{
						num = 11;
						continue;
					}
					goto IL_01a0;
				case 9:
					flag = ((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((-1));
					goto IL_01a0;
				case 4:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((!tS_TriggerSkillPerform.bOverride) ? 8 : 10);
					continue;
				case 6:
					ownerSkill = buffGraph.buff.ownerSkill;
					if (ownerSkill != null)
					{
						num = 5;
						continue;
					}
					goto IL_01a0;
				case 2:
					num = ((!tS_TriggerSkillPerform.bOverride) ? 9 : 1);
					continue;
				case 13:
					{
						((FlowOutput)(tS_TriggerSkillPerform.Fail)).Call((flow));
						return;
					}
					IL_01a0:
					num = ((!flag) ? 13 : 12);
					continue;
					IL_02d5:
					if (flag2)
					{
						num = 7;
						continue;
					}
					goto IL_01a0;
				}
				break;
			}
			TraceRt.E0((350567119));
			goto IL_008b;
		}

		public override void RegisterPorts(TS_TriggerSkillPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_044c;
			IL_044c:
			num = 22;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass3_0 obj = default;
			ValueInput<bool> valueInput10 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform25 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform7 = default;
			FlowOutput flowOutput6 = default;
			ValueInput<int> valueInput5 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform18 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform26 = default;
			int num2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform14 = default;
			ValueInput<FP> valueInput2 = default;
			ValueInput<int> valueInput = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform5 = default;
			FlowOutput flowOutput4 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform11 = default;
			FlowInput flowInput2 = default;
			FlowInput flowInput4 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform23 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform4 = default;
			FlowOutput flowOutput3 = default;
			FlowOutput flowOutput10 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform13 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform21 = default;
			ValueInput<bool> valueInput8 = default;
			FlowOutput flowOutput7 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform8 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform2 = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_TriggerSkillPerform tS_TriggerSkillPerform24;
				ValueInput<bool> valueInput9;
				TS_TriggerSkillPerform tS_TriggerSkillPerform6;
				FlowOutput flowOutput5;
				TS_TriggerSkillPerform tS_TriggerSkillPerform17;
				ValueInput<int> valueInput4;
				TS_TriggerSkillPerform tS_TriggerSkillPerform27;
				int num3;
				TS_TriggerSkillPerform tS_TriggerSkillPerform15;
				ValueInput<int> valueInput3;
				TS_TriggerSkillPerform tS_TriggerSkillPerform22;
				FlowInput flowInput3;
				TS_TriggerSkillPerform tS_TriggerSkillPerform16;
				FlowOutput flowOutput11;
				TS_TriggerSkillPerform tS_TriggerSkillPerform28;
				FlowOutput flowOutput12;
				TS_TriggerSkillPerform tS_TriggerSkillPerform12;
				FlowOutput flowOutput9;
				TS_TriggerSkillPerform tS_TriggerSkillPerform9;
				FlowOutput flowOutput8;
				TS_TriggerSkillPerform tS_TriggerSkillPerform20;
				ValueInput<bool> valueInput7;
				TS_TriggerSkillPerform tS_TriggerSkillPerform19;
				ValueInput<FP> valueInput6;
				TS_TriggerSkillPerform tS_TriggerSkillPerform10;
				FlowInput flowInput;
				TS_TriggerSkillPerform tS_TriggerSkillPerform3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 7:
					tS_TriggerSkillPerform24 = obj.flowNode;
					valueInput9 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("技能延续"), (string)("SkillContinue"));
					if (TraceRt.On)
					{
						valueInput10 = valueInput9;
						tS_TriggerSkillPerform25 = tS_TriggerSkillPerform24;
						num = 1;
						continue;
					}
					goto IL_0643;
				case 28:
					tS_TriggerSkillPerform6 = tS_TriggerSkillPerform7;
					flowOutput5 = flowOutput6;
					TraceRt.WO((flowOutput5), (423080412));
					goto IL_069d;
				case 8:
					tS_TriggerSkillPerform17 = obj.flowNode;
					valueInput4 = ((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("消耗充能值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						tS_TriggerSkillPerform18 = tS_TriggerSkillPerform17;
						num = 10;
						continue;
					}
					goto IL_0625;
				case 16:
					tS_TriggerSkillPerform27 = tS_TriggerSkillPerform26;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((690058458), (945146155))));
					goto IL_0609;
				case 15:
					tS_TriggerSkillPerform14.randNumPort = valueInput2;
					((ValueInput)(obj.flowNode.randNumPort)).defaultValue = (FP.One);
					((ValueInput)(obj.flowNode.randNumPort)).serializedValue = (FP.One);
					tS_TriggerSkillPerform15 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("Idx"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput3;
						tS_TriggerSkillPerform = tS_TriggerSkillPerform15;
						num = 5;
						continue;
					}
					goto IL_078d;
				case 31:
					tS_TriggerSkillPerform5.TurnStart = flowOutput4;
					tS_TriggerSkillPerform6 = obj.flowNode;
					flowOutput5 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("PreAttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput6 = flowOutput5;
						tS_TriggerSkillPerform7 = tS_TriggerSkillPerform6;
						num = 28;
						continue;
					}
					goto IL_069d;
				case 4:
					tS_TriggerSkillPerform11.In = flowInput2;
					tS_TriggerSkillPerform22 = obj.flowNode;
					flowInput3 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						flowInput4 = flowInput3;
						tS_TriggerSkillPerform23 = tS_TriggerSkillPerform22;
						num = 20;
						continue;
					}
					goto IL_0751;
				case 25:
					tS_TriggerSkillPerform4.AttackEnd = flowOutput3;
					tS_TriggerSkillPerform16 = obj.flowNode;
					flowOutput11 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Fail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput10 = flowOutput11;
						tS_TriggerSkillPerform13 = tS_TriggerSkillPerform16;
						num = 29;
						continue;
					}
					goto IL_0715;
				case 2:
					tS_TriggerSkillPerform21.bIgnoreConditionPort = valueInput8;
					tS_TriggerSkillPerform28 = obj.flowNode;
					flowOutput12 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("TurnStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput12;
						tS_TriggerSkillPerform5 = tS_TriggerSkillPerform28;
						num = 18;
						continue;
					}
					goto IL_067f;
				case 3:
					tS_TriggerSkillPerform18.Value = valueInput5;
					goto IL_0470;
				case 18:
					tS_TriggerSkillPerform28 = tS_TriggerSkillPerform5;
					flowOutput12 = flowOutput4;
					TraceRt.WO((flowOutput12), (207416487));
					goto IL_067f;
				case 22:
					obj = new <>c__DisplayClass3_0();
					obj.flowNode = flowNode;
					tS_TriggerSkillPerform27 = obj.flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num2 = num3;
						tS_TriggerSkillPerform26 = tS_TriggerSkillPerform27;
						num = 16;
						continue;
					}
					goto IL_0609;
				case 1:
					tS_TriggerSkillPerform24 = tS_TriggerSkillPerform25;
					valueInput9 = valueInput10;
					TraceRt.WO((valueInput9), (335742452));
					goto IL_0643;
				case 11:
					tS_TriggerSkillPerform7.PreAttackStart = flowOutput6;
					tS_TriggerSkillPerform12 = obj.flowNode;
					flowOutput9 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput7 = flowOutput9;
						tS_TriggerSkillPerform8 = tS_TriggerSkillPerform12;
						num = 13;
						continue;
					}
					goto IL_06bb;
				case 12:
					tS_TriggerSkillPerform26.regID = num2;
					if (obj.flowNode.bOverride)
					{
						num = 8;
						continue;
					}
					goto IL_0470;
				case 24:
					tS_TriggerSkillPerform9 = tS_TriggerSkillPerform2;
					flowOutput8 = flowOutput;
					TraceRt.WO((flowOutput8), (106255133));
					goto IL_06d9;
				case 14:
					tS_TriggerSkillPerform25.ContinuePort = valueInput10;
					tS_TriggerSkillPerform20 = obj.flowNode;
					valueInput7 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("忽略释放条件"), (string)("bIgnoreCondition"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput7;
						tS_TriggerSkillPerform21 = tS_TriggerSkillPerform20;
						num = 21;
						continue;
					}
					goto IL_0661;
				case 19:
					tS_TriggerSkillPerform23.Reset = flowInput4;
					tS_TriggerSkillPerform19 = obj.flowNode;
					valueInput6 = ((FlowNode)(obj.flowNode)).AddValueInput<FP>((string)("RandNum"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput6;
						tS_TriggerSkillPerform14 = tS_TriggerSkillPerform19;
						num = 6;
						continue;
					}
					goto IL_076f;
				case 5:
					tS_TriggerSkillPerform15 = tS_TriggerSkillPerform;
					valueInput3 = valueInput;
					TraceRt.WO((valueInput3), (ExprUtility.Xor((-964484459), (-744936937))));
					goto IL_078d;
				case 20:
					tS_TriggerSkillPerform22 = tS_TriggerSkillPerform23;
					flowInput3 = flowInput4;
					TraceRt.WO((flowInput3), (511294746));
					goto IL_0751;
				case 21:
					tS_TriggerSkillPerform20 = tS_TriggerSkillPerform21;
					valueInput7 = valueInput8;
					TraceRt.WO((valueInput7), (504137311));
					goto IL_0661;
				case 6:
					tS_TriggerSkillPerform19 = tS_TriggerSkillPerform14;
					valueInput6 = valueInput2;
					TraceRt.WO((valueInput6), (190191787));
					goto IL_076f;
				case 10:
					tS_TriggerSkillPerform17 = tS_TriggerSkillPerform18;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (172850027));
					goto IL_0625;
				case 29:
					tS_TriggerSkillPerform16 = tS_TriggerSkillPerform13;
					flowOutput11 = flowOutput10;
					TraceRt.WO((flowOutput11), (200400331));
					goto IL_0715;
				case 26:
					tS_TriggerSkillPerform13.Fail = flowOutput10;
					tS_TriggerSkillPerform10 = obj.flowNode;
					flowInput = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					if (TraceRt.On)
					{
						flowInput2 = flowInput;
						tS_TriggerSkillPerform11 = tS_TriggerSkillPerform10;
						num = 9;
						continue;
					}
					goto IL_0733;
				case 13:
					tS_TriggerSkillPerform12 = tS_TriggerSkillPerform8;
					flowOutput9 = flowOutput7;
					TraceRt.WO((flowOutput9), (50319900));
					goto IL_06bb;
				case 9:
					tS_TriggerSkillPerform10 = tS_TriggerSkillPerform11;
					flowInput = flowInput2;
					TraceRt.WO((flowInput), (288245029));
					goto IL_0733;
				case 30:
					tS_TriggerSkillPerform8.AttackStart = flowOutput7;
					tS_TriggerSkillPerform9 = obj.flowNode;
					flowOutput8 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AtkInputOver"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput8;
						tS_TriggerSkillPerform2 = tS_TriggerSkillPerform9;
						num = 24;
						continue;
					}
					goto IL_06d9;
				case 27:
					tS_TriggerSkillPerform3 = tS_TriggerSkillPerform4;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (44149283));
					goto IL_06f7;
				case 23:
					tS_TriggerSkillPerform2.AtkInputOver = flowOutput;
					tS_TriggerSkillPerform3 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackEnd"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
						num = 27;
						continue;
					}
					goto IL_06f7;
				case 0:
					{
						tS_TriggerSkillPerform.idxPort = valueInput;
						return;
					}
					IL_06f7:
					flowOutput3 = flowOutput2;
					tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
					num = 25;
					continue;
					IL_069d:
					flowOutput6 = flowOutput5;
					tS_TriggerSkillPerform7 = tS_TriggerSkillPerform6;
					num = 11;
					continue;
					IL_0733:
					flowInput2 = flowInput;
					tS_TriggerSkillPerform11 = tS_TriggerSkillPerform10;
					num = 4;
					continue;
					IL_076f:
					valueInput2 = valueInput6;
					tS_TriggerSkillPerform14 = tS_TriggerSkillPerform19;
					num = 15;
					continue;
					IL_078d:
					valueInput = valueInput3;
					tS_TriggerSkillPerform = tS_TriggerSkillPerform15;
					num = 0;
					continue;
					IL_0661:
					valueInput8 = valueInput7;
					tS_TriggerSkillPerform21 = tS_TriggerSkillPerform20;
					num = 2;
					continue;
					IL_06d9:
					flowOutput = flowOutput8;
					tS_TriggerSkillPerform2 = tS_TriggerSkillPerform9;
					num = 23;
					continue;
					IL_0609:
					num2 = num3;
					tS_TriggerSkillPerform26 = tS_TriggerSkillPerform27;
					num = 12;
					continue;
					IL_06bb:
					flowOutput7 = flowOutput9;
					tS_TriggerSkillPerform8 = tS_TriggerSkillPerform12;
					num = 30;
					continue;
					IL_0470:
					num = 7;
					continue;
					IL_0643:
					valueInput10 = valueInput9;
					tS_TriggerSkillPerform25 = tS_TriggerSkillPerform24;
					num = 14;
					continue;
					IL_067f:
					flowOutput4 = flowOutput12;
					tS_TriggerSkillPerform5 = tS_TriggerSkillPerform28;
					num = 31;
					continue;
					IL_0625:
					valueInput5 = valueInput4;
					tS_TriggerSkillPerform18 = tS_TriggerSkillPerform17;
					num = 3;
					continue;
					IL_0715:
					flowOutput10 = flowOutput11;
					tS_TriggerSkillPerform13 = tS_TriggerSkillPerform16;
					num = 26;
					continue;
					IL_0751:
					flowInput4 = flowInput3;
					tS_TriggerSkillPerform23 = tS_TriggerSkillPerform22;
					num = 19;
					continue;
				}
				break;
			}
			TraceRt.E0((138953570));
			goto IL_044c;
		}
	}
}
