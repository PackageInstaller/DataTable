namespace VGame.UniScript.Impl
{
	public class TS_RegisterPerformHandler : AFlowNodeHandler<TS_RegisterPerform>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TS_RegisterPerform flowNode;

			internal unsafe void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_0009;
				}
				goto IL_006c;
				IL_006c:
				num = 1;
				goto IL_0009;
				IL_0009:
				VGame.Battle.Model.BuffGraph buffGraph = default;
				PassiveSkillInstance passiveSkillInstance = default;
				BattleScriptComponent battleScriptComponent = default;
				TS_RegisterPerform tS_RegisterPerform = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						passiveSkillInstance = null;
						if (buffGraph != null)
						{
							num = 4;
							continue;
						}
						goto IL_00e1;
					case 3:
						battleScriptComponent = ((Entity)(((Node)(tS_RegisterPerform)).GraphAgent<Entity>())).GetBattleScriptComponent();
						((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
						if (tS_RegisterPerform.regID == -1)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						passiveSkillInstance = buffGraph.buff.ownerSkill;
						goto IL_00e1;
					case 1:
						tS_RegisterPerform = ((Flow*)((nint)(&flow)))->node as TS_RegisterPerform;
						if (tS_RegisterPerform == null)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						if (buffGraph.buff.ownerSkill != null)
						{
							num = 5;
							continue;
						}
						goto IL_00e1;
					case 2:
						{
							((BattleScriptComponent)(battleScriptComponent)).RegisterPerformTrigger((Unit)(((Entity)(((ATargetScriptBase)(tS_RegisterPerform)).Owner<Entity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit), (EPerformType)((int)tS_RegisterPerform.perform), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref tS_RegisterPerform.regID)), (PassiveSkillInstance)(passiveSkillInstance), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((((ValueInput<bool>)(flowNode.ContinuePort)).value ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((((ValueInput<bool>)(flowNode.bIgnoreConditionPort)).value ? ((byte)1) : ((byte)0))) != 0, (PassiveSkillInstance)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
							((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform First Register] regID:"), (flowNode.regID));
							return;
						}
						IL_00e1:
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((72554386));
				goto IL_006c;
			}

			internal void <RegisterPorts>b__1(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_00ac;
				IL_00ac:
				num = 0;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				TS_RegisterPerform tS_RegisterPerform = default;
				while (true)
				{
					TS_RegisterPerform tS_RegisterPerform2;
					int num3;
					switch (num)
					{
					case 0:
						((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Reset] regID:"), (flowNode.regID));
						((BattleScriptComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
						tS_RegisterPerform2 = flowNode;
						num3 = -1;
						if (TraceRt.On)
						{
							num2 = num3;
							tS_RegisterPerform = tS_RegisterPerform2;
							num = 2;
							continue;
						}
						goto IL_00f1;
					case 2:
						tS_RegisterPerform2 = tS_RegisterPerform;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-71071275), (1537063866))));
						goto IL_00f1;
					case 1:
						{
							tS_RegisterPerform.regID = num2;
							return;
						}
						IL_00f1:
						num2 = num3;
						tS_RegisterPerform = tS_RegisterPerform2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((329233466));
				goto IL_00ac;
			}
		}

		public override void OnPostGraphStarted(TS_RegisterPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 4;
			goto IL_0008;
			IL_0008:
			TS_RegisterPerform tS_RegisterPerform2 = default;
			int num3 = default;
			TS_RegisterPerform tS_RegisterPerform = default;
			int num2 = default;
			while (true)
			{
				TS_RegisterPerform tS_RegisterPerform4;
				int num5;
				TS_RegisterPerform tS_RegisterPerform3;
				int num4;
				switch (num)
				{
				case 0:
					tS_RegisterPerform4 = tS_RegisterPerform2;
					num5 = TraceRt.WI((num3), (446760258));
					goto IL_00af;
				case 4:
					tS_RegisterPerform4 = flowNode;
					num5 = -1;
					if (TraceRt.On)
					{
						num3 = num5;
						tS_RegisterPerform2 = tS_RegisterPerform4;
						num = 0;
						continue;
					}
					goto IL_00af;
				case 3:
					tS_RegisterPerform3 = tS_RegisterPerform;
					num4 = TraceRt.WI((num2), (165870211));
					goto IL_00ca;
				case 5:
					tS_RegisterPerform2.regID = num3;
					tS_RegisterPerform3 = flowNode;
					num4 = -1;
					if (TraceRt.On)
					{
						num2 = num4;
						tS_RegisterPerform = tS_RegisterPerform3;
						num = 3;
						continue;
					}
					goto IL_00ca;
				case 2:
					{
						tS_RegisterPerform.lastRegID = num2;
						((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00ca:
					num2 = num4;
					tS_RegisterPerform = tS_RegisterPerform3;
					num = 2;
					continue;
					IL_00af:
					num3 = num5;
					tS_RegisterPerform2 = tS_RegisterPerform4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((386679303));
			goto IL_005c;
		}

		public override void OnGraphStoped(TS_RegisterPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0100;
			IL_0100:
			num = 6;
			goto IL_000b;
			IL_000b:
			TS_RegisterPerform tS_RegisterPerform4 = default;
			int num5 = default;
			TS_RegisterPerform tS_RegisterPerform = default;
			int num2 = default;
			while (true)
			{
				TS_RegisterPerform tS_RegisterPerform3;
				int num4;
				TS_RegisterPerform tS_RegisterPerform2;
				int num3;
				switch (num)
				{
				case 5:
					tS_RegisterPerform3 = tS_RegisterPerform4;
					num4 = TraceRt.WI((num5), (403070988));
					goto IL_0158;
				case 3:
					tS_RegisterPerform4.regID = num5;
					goto IL_010b;
				case 7:
					((BattleScriptComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
					tS_RegisterPerform3 = flowNode;
					num4 = -1;
					if (TraceRt.On)
					{
						num5 = num4;
						tS_RegisterPerform4 = tS_RegisterPerform3;
						num = 5;
						continue;
					}
					goto IL_0158;
				case 6:
					((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
					if (flowNode.regID != -1)
					{
						num = 7;
						continue;
					}
					goto IL_010b;
				case 4:
					tS_RegisterPerform2 = tS_RegisterPerform;
					num3 = TraceRt.WI((num2), (229053454));
					goto IL_0173;
				case 0:
					tS_RegisterPerform2 = flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num2 = num3;
						tS_RegisterPerform = tS_RegisterPerform2;
						num = 4;
						continue;
					}
					goto IL_0173;
				case 1:
					{
						tS_RegisterPerform.lastRegID = num2;
						return;
					}
					IL_010b:
					num = 0;
					continue;
					IL_0173:
					num2 = num3;
					tS_RegisterPerform = tS_RegisterPerform2;
					num = 1;
					continue;
					IL_0158:
					num5 = num4;
					tS_RegisterPerform4 = tS_RegisterPerform3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1881950330), (1958466647))));
			goto IL_0100;
		}

		public override void RegisterPorts(TS_RegisterPerform flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0117;
			IL_0117:
			num = 6;
			goto IL_000b;
			IL_000b:
			TS_RegisterPerform tS_RegisterPerform19 = default;
			FlowOutput flowOutput10 = default;
			<>c__DisplayClass2_0 obj = default;
			FlowInput flowInput3 = default;
			TS_RegisterPerform tS_RegisterPerform3 = default;
			TS_RegisterPerform tS_RegisterPerform16 = default;
			FlowOutput flowOutput7 = default;
			TS_RegisterPerform tS_RegisterPerform21 = default;
			ValueInput<bool> valueInput4 = default;
			TS_RegisterPerform tS_RegisterPerform5 = default;
			FlowOutput flowOutput2 = default;
			TS_RegisterPerform tS_RegisterPerform12 = default;
			FlowOutput flowOutput5 = default;
			TS_RegisterPerform tS_RegisterPerform17 = default;
			FlowOutput flowOutput8 = default;
			TS_RegisterPerform tS_RegisterPerform14 = default;
			int num5 = default;
			int num3 = default;
			TS_RegisterPerform tS_RegisterPerform7 = default;
			ValueInput<bool> valueInput2 = default;
			TS_RegisterPerform tS_RegisterPerform9 = default;
			FlowInput flowInput = default;
			TS_RegisterPerform tS_RegisterPerform = default;
			TS_RegisterPerform tS_RegisterPerform10 = default;
			FlowOutput flowOutput3 = default;
			while (true)
			{
				TS_RegisterPerform tS_RegisterPerform2;
				FlowInput flowInput2;
				TS_RegisterPerform tS_RegisterPerform24;
				FlowOutput flowOutput12;
				TS_RegisterPerform tS_RegisterPerform20;
				ValueInput<bool> valueInput3;
				TS_RegisterPerform tS_RegisterPerform15;
				FlowOutput flowOutput6;
				TS_RegisterPerform tS_RegisterPerform11;
				FlowOutput flowOutput4;
				TS_RegisterPerform tS_RegisterPerform4;
				FlowOutput flowOutput;
				TS_RegisterPerform tS_RegisterPerform23;
				FlowOutput flowOutput11;
				TS_RegisterPerform tS_RegisterPerform6;
				int num2;
				TS_RegisterPerform tS_RegisterPerform8;
				ValueInput<bool> valueInput;
				TS_RegisterPerform tS_RegisterPerform22;
				FlowInput flowInput4;
				TS_RegisterPerform tS_RegisterPerform13;
				int num4;
				TS_RegisterPerform tS_RegisterPerform18;
				FlowOutput flowOutput9;
				switch (num)
				{
				case 16:
					tS_RegisterPerform19.Fail = flowOutput10;
					tS_RegisterPerform2 = obj.flowNode;
					flowInput2 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						flowInput3 = flowInput2;
						tS_RegisterPerform3 = tS_RegisterPerform2;
						num = 17;
						continue;
					}
					goto IL_05e9;
				case 11:
					tS_RegisterPerform16.AttackEnd = flowOutput7;
					tS_RegisterPerform24 = obj.flowNode;
					flowOutput12 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Fail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput10 = flowOutput12;
						tS_RegisterPerform19 = tS_RegisterPerform24;
						num = 13;
						continue;
					}
					goto IL_05cb;
				case 2:
					tS_RegisterPerform20 = tS_RegisterPerform21;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (142717925));
					goto IL_0517;
				case 10:
					tS_RegisterPerform5.AtkInputOver = flowOutput2;
					tS_RegisterPerform15 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackEnd"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput7 = flowOutput6;
						tS_RegisterPerform16 = tS_RegisterPerform15;
						num = 25;
						continue;
					}
					goto IL_05ad;
				case 14:
					tS_RegisterPerform11 = tS_RegisterPerform12;
					flowOutput4 = flowOutput5;
					TraceRt.WO((flowOutput4), (131022523));
					goto IL_0571;
				case 3:
					tS_RegisterPerform12.AttackStart = flowOutput5;
					tS_RegisterPerform4 = obj.flowNode;
					flowOutput = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AtkInputOver"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						tS_RegisterPerform5 = tS_RegisterPerform4;
						num = 0;
						continue;
					}
					goto IL_058f;
				case 24:
					tS_RegisterPerform23 = tS_RegisterPerform17;
					flowOutput11 = flowOutput8;
					TraceRt.WO((flowOutput11), (335192384));
					goto IL_0535;
				case 4:
					tS_RegisterPerform14.regID = num5;
					tS_RegisterPerform6 = obj.flowNode;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						tS_RegisterPerform7 = tS_RegisterPerform6;
						num = 12;
						continue;
					}
					goto IL_04db;
				case 13:
					tS_RegisterPerform24 = tS_RegisterPerform19;
					flowOutput12 = flowOutput10;
					TraceRt.WO((flowOutput12), (ExprUtility.Xor((-350103921), (-61723517))));
					goto IL_05cb;
				case 20:
					tS_RegisterPerform7.lastRegID = num3;
					tS_RegisterPerform8 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("技能延续"), (string)("SkillContinue"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_RegisterPerform9 = tS_RegisterPerform8;
						num = 9;
						continue;
					}
					goto IL_04f9;
				case 19:
					tS_RegisterPerform3.In = flowInput3;
					tS_RegisterPerform22 = obj.flowNode;
					flowInput4 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput4;
						tS_RegisterPerform = tS_RegisterPerform22;
						num = 23;
						continue;
					}
					goto IL_0607;
				case 25:
					tS_RegisterPerform15 = tS_RegisterPerform16;
					flowOutput6 = flowOutput7;
					TraceRt.WO((flowOutput6), (71594192));
					goto IL_05ad;
				case 8:
					tS_RegisterPerform13 = tS_RegisterPerform14;
					num4 = TraceRt.WI((num5), (49646242));
					goto IL_04bf;
				case 15:
					tS_RegisterPerform21.bIgnoreConditionPort = valueInput4;
					tS_RegisterPerform23 = obj.flowNode;
					flowOutput11 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("TurnStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput8 = flowOutput11;
						tS_RegisterPerform17 = tS_RegisterPerform23;
						num = 24;
						continue;
					}
					goto IL_0535;
				case 23:
					tS_RegisterPerform22 = tS_RegisterPerform;
					flowInput4 = flowInput;
					TraceRt.WO((flowInput4), (49957366));
					goto IL_0607;
				case 18:
					tS_RegisterPerform18 = tS_RegisterPerform10;
					flowOutput9 = flowOutput3;
					TraceRt.WO((flowOutput9), (ExprUtility.Multiply((14865297), (-2130459705))));
					goto IL_0553;
				case 7:
					tS_RegisterPerform9.ContinuePort = valueInput2;
					tS_RegisterPerform20 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("忽略释放条件"), (string)("bIgnoreCondition"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_RegisterPerform21 = tS_RegisterPerform20;
						num = 2;
						continue;
					}
					goto IL_0517;
				case 21:
					tS_RegisterPerform17.TurnStart = flowOutput8;
					tS_RegisterPerform18 = obj.flowNode;
					flowOutput9 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("PreAttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput9;
						tS_RegisterPerform10 = tS_RegisterPerform18;
						num = 18;
						continue;
					}
					goto IL_0553;
				case 6:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNode;
					tS_RegisterPerform13 = obj.flowNode;
					num4 = -1;
					if (TraceRt.On)
					{
						num5 = num4;
						tS_RegisterPerform14 = tS_RegisterPerform13;
						num = 8;
						continue;
					}
					goto IL_04bf;
				case 1:
					tS_RegisterPerform10.PreAttackStart = flowOutput3;
					tS_RegisterPerform11 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput4;
						tS_RegisterPerform12 = tS_RegisterPerform11;
						num = 14;
						continue;
					}
					goto IL_0571;
				case 9:
					tS_RegisterPerform8 = tS_RegisterPerform9;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (475993682));
					goto IL_04f9;
				case 12:
					tS_RegisterPerform6 = tS_RegisterPerform7;
					num2 = TraceRt.WI((num3), (602215260 ^ 0x2498A5FF));
					goto IL_04db;
				case 0:
					tS_RegisterPerform4 = tS_RegisterPerform5;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (387902210));
					goto IL_058f;
				case 17:
					tS_RegisterPerform2 = tS_RegisterPerform3;
					flowInput2 = flowInput3;
					TraceRt.WO((flowInput2), (242189516));
					goto IL_05e9;
				case 22:
					{
						tS_RegisterPerform.Reset = flowInput;
						return;
					}
					IL_0571:
					flowOutput5 = flowOutput4;
					tS_RegisterPerform12 = tS_RegisterPerform11;
					num = 3;
					continue;
					IL_05ad:
					flowOutput7 = flowOutput6;
					tS_RegisterPerform16 = tS_RegisterPerform15;
					num = 11;
					continue;
					IL_0553:
					flowOutput3 = flowOutput9;
					tS_RegisterPerform10 = tS_RegisterPerform18;
					num = 1;
					continue;
					IL_04bf:
					num5 = num4;
					tS_RegisterPerform14 = tS_RegisterPerform13;
					num = 4;
					continue;
					IL_0517:
					valueInput4 = valueInput3;
					tS_RegisterPerform21 = tS_RegisterPerform20;
					num = 15;
					continue;
					IL_0607:
					flowInput = flowInput4;
					tS_RegisterPerform = tS_RegisterPerform22;
					num = 22;
					continue;
					IL_04f9:
					valueInput2 = valueInput;
					tS_RegisterPerform9 = tS_RegisterPerform8;
					num = 7;
					continue;
					IL_05e9:
					flowInput3 = flowInput2;
					tS_RegisterPerform3 = tS_RegisterPerform2;
					num = 19;
					continue;
					IL_04db:
					num3 = num2;
					tS_RegisterPerform7 = tS_RegisterPerform6;
					num = 20;
					continue;
					IL_0535:
					flowOutput8 = flowOutput11;
					tS_RegisterPerform17 = tS_RegisterPerform23;
					num = 21;
					continue;
					IL_05cb:
					flowOutput10 = flowOutput12;
					tS_RegisterPerform19 = tS_RegisterPerform24;
					num = 16;
					continue;
					IL_058f:
					flowOutput2 = flowOutput;
					tS_RegisterPerform5 = tS_RegisterPerform4;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((468056317), (140651607))));
			goto IL_0117;
		}
	}
}
