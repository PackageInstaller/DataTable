namespace VGame.UniScript.Impl
{
	public class TS_TriggerAgainstHandler : AFlowNodeHandler<TS_TriggerAgainst>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TS_TriggerAgainst flowNode;

			public ValueInput<bool> bAddEnemy;

			internal unsafe void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 15;
					goto IL_000c;
				}
				goto IL_0222;
				IL_0222:
				num = 4;
				goto IL_000c;
				IL_000c:
				EPerformType ePerformType = default;
				int num3 = default;
				TS_TriggerAgainst tS_TriggerAgainst = default;
				BattleScriptComponent battleScriptComponent = default;
				Entity entity = default;
				BattleTurnInfo battleTurnInfo = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 0:
						ePerformType = (EPerformType)num3;
						num = (flowNode.bForceNid ? 13 : 8);
						continue;
					case 5:
						((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform Re Register] regID:"), (flowNode.regID));
						goto IL_0348;
					case 4:
						tS_TriggerAgainst = ((Flow*)((nint)(&flow)))->node as TS_TriggerAgainst;
						if (tS_TriggerAgainst == null)
						{
							return;
						}
						num = 6;
						continue;
					case 13:
						((BattleScriptComponent)(battleScriptComponent)).TriggerAgainst((TeamEntity)(entity as TeamEntity), ((((ValueInput<bool>)(bAddEnemy)).value ? ((byte)1) : ((byte)0))) != 0, ref *(int*)((UIntPtr)Unsafe.AsPointer(ref flowNode.regID)), (ENumericId)((int)((ValueInput<ENumericId>)(flowNode.ForceNid)).value), ((((ValueInput<bool>)(flowNode.ContinuePort)).value ? ((byte)1) : ((byte)0))) != 0, (EPerformType)((int)ePerformType));
						return;
					case 17:
						num2 = 12;
						goto IL_0354;
					case 2:
						num = ((entity != ((BattleScriptComponent)(battleScriptComponent)).GetDirector()) ? 16 : 3);
						continue;
					case 16:
						entity = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_02be;
					case 7:
						if (tS_TriggerAgainst.regID > 0)
						{
							num = 10;
							continue;
						}
						goto IL_01ad;
					case 1:
						((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform First Register] regID:"), (flowNode.regID));
						goto IL_0348;
					case 12:
						entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
						if (entity != null)
						{
							num = 2;
							continue;
						}
						goto IL_02be;
					case 3:
						entity = null;
						goto IL_02be;
					case 10:
						if (battleTurnInfo.performRegID == tS_TriggerAgainst.regID)
						{
							return;
						}
						goto IL_01ad;
					case 11:
						num = ((tS_TriggerAgainst.regID == -1) ? 1 : 5);
						continue;
					case 9:
						num = ((flowNode.performType != EPerformType.Nan) ? 14 : 17);
						continue;
					case 6:
						battleScriptComponent = ((Entity)(((ATargetScriptBase)(tS_TriggerAgainst)).Owner<Entity>())).GetBattleScriptComponent();
						battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
						if (battleTurnInfo != null)
						{
							num = 7;
							continue;
						}
						goto IL_01ad;
					case 14:
						num2 = (int)flowNode.performType;
						goto IL_0354;
					case 8:
						{
							((BattleScriptComponent)(battleScriptComponent)).TriggerAgainst((TeamEntity)(entity as TeamEntity), ((((ValueInput<bool>)(bAddEnemy)).value ? ((byte)1) : ((byte)0))) != 0, ref *(int*)((UIntPtr)Unsafe.AsPointer(ref flowNode.regID)), (ENumericId)(ExprUtility.Multiply((-1691519837), (0))), ((((ValueInput<bool>)(flowNode.ContinuePort)).value ? ((byte)1) : ((byte)0))) != 0, (EPerformType)((int)ePerformType));
							return;
						}
						IL_0348:
						num = 12;
						continue;
						IL_0354:
						num3 = num2;
						num = 0;
						continue;
						IL_01ad:
						num = 11;
						continue;
						IL_02be:
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((404817567));
				goto IL_0222;
			}

			internal void <RegisterPorts>b__1(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_00bb;
				IL_00bb:
				num = 0;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				TS_TriggerAgainst tS_TriggerAgainst = default;
				while (true)
				{
					TS_TriggerAgainst tS_TriggerAgainst2;
					int num3;
					switch (num)
					{
					case 0:
						((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform Reset] regID:"), (flowNode.regID));
						((BattleScriptComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
						tS_TriggerAgainst2 = flowNode;
						num3 = -1;
						if (TraceRt.On)
						{
							num2 = num3;
							tS_TriggerAgainst = tS_TriggerAgainst2;
							num = 2;
							continue;
						}
						goto IL_00f7;
					case 2:
						tS_TriggerAgainst2 = tS_TriggerAgainst;
						num3 = TraceRt.WI((num2), (403265041));
						goto IL_00f7;
					case 1:
						{
							tS_TriggerAgainst.regID = num2;
							return;
						}
						IL_00f7:
						num2 = num3;
						tS_TriggerAgainst = tS_TriggerAgainst2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((229816830));
				goto IL_00bb;
			}
		}

		public override void OnPostGraphStarted(TS_TriggerAgainst flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TS_TriggerAgainst tS_TriggerAgainst = default;
			while (true)
			{
				TS_TriggerAgainst tS_TriggerAgainst2;
				int num3;
				switch (num)
				{
				case 3:
					tS_TriggerAgainst2 = flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num2 = num3;
						tS_TriggerAgainst = tS_TriggerAgainst2;
						num = 0;
						continue;
					}
					goto IL_0083;
				case 0:
					tS_TriggerAgainst2 = tS_TriggerAgainst;
					num3 = TraceRt.WI((num2), (65434098));
					goto IL_0083;
				case 1:
					{
						tS_TriggerAgainst.regID = num2;
						((EventDispatcherComponent)(((Entity)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
						return;
					}
					IL_0083:
					num2 = num3;
					tS_TriggerAgainst = tS_TriggerAgainst2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((431270425));
			goto IL_0020;
		}

		public override void OnGraphStoped(TS_TriggerAgainst flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleScriptComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetBattleScriptComponent())).UnRegisterPerformTrigger((flowNode.regID));
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
					if (flowNode.regID != -1)
					{
						goto IL_00b8;
					}
					return;
				}
				break;
				IL_00b8:
				num = 1;
			}
			TraceRt.E0((212611893));
			goto IL_001c;
		}

		public override void RegisterPorts(TS_TriggerAgainst flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000b;
			}
			goto IL_039c;
			IL_039c:
			num = 5;
			goto IL_000b;
			IL_000b:
			TS_TriggerAgainst tS_TriggerAgainst17 = default;
			ValueInput<bool> valueInput4 = default;
			TS_TriggerAgainst tS_TriggerAgainst12 = default;
			FlowOutput flowOutput8 = default;
			TS_TriggerAgainst tS_TriggerAgainst15 = default;
			FlowOutput flowOutput9 = default;
			<>c__DisplayClass2_0 obj = default;
			ValueInput<ENumericId> valueInput = default;
			TS_TriggerAgainst tS_TriggerAgainst6 = default;
			TS_TriggerAgainst tS_TriggerAgainst3 = default;
			int num3 = default;
			TS_TriggerAgainst tS_TriggerAgainst19 = default;
			FlowOutput flowOutput11 = default;
			FlowOutput flowOutput6 = default;
			TS_TriggerAgainst tS_TriggerAgainst10 = default;
			TS_TriggerAgainst tS_TriggerAgainst22 = default;
			FlowInput flowInput4 = default;
			FlowInput flowInput = default;
			TS_TriggerAgainst tS_TriggerAgainst = default;
			TS_TriggerAgainst tS_TriggerAgainst8 = default;
			FlowOutput flowOutput4 = default;
			FlowOutput flowOutput2 = default;
			TS_TriggerAgainst tS_TriggerAgainst5 = default;
			while (true)
			{
				TS_TriggerAgainst tS_TriggerAgainst16;
				ValueInput<bool> valueInput3;
				TS_TriggerAgainst tS_TriggerAgainst11;
				FlowOutput flowOutput7;
				TS_TriggerAgainst tS_TriggerAgainst20;
				FlowOutput flowOutput12;
				TS_TriggerAgainst tS_TriggerAgainst14;
				ValueInput<ENumericId> valueInput2;
				TS_TriggerAgainst tS_TriggerAgainst2;
				int num2;
				TS_TriggerAgainst tS_TriggerAgainst9;
				FlowOutput flowOutput5;
				TS_TriggerAgainst tS_TriggerAgainst13;
				FlowInput flowInput2;
				TS_TriggerAgainst tS_TriggerAgainst21;
				FlowInput flowInput3;
				TS_TriggerAgainst tS_TriggerAgainst7;
				FlowOutput flowOutput3;
				TS_TriggerAgainst tS_TriggerAgainst18;
				FlowOutput flowOutput10;
				TS_TriggerAgainst tS_TriggerAgainst4;
				FlowOutput flowOutput;
				switch (num)
				{
				case 0:
					tS_TriggerAgainst16 = tS_TriggerAgainst17;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (150749509));
					goto IL_04d8;
				case 14:
					tS_TriggerAgainst11 = tS_TriggerAgainst12;
					flowOutput7 = flowOutput8;
					TraceRt.WO((flowOutput7), (321858008));
					goto IL_058c;
				case 4:
					tS_TriggerAgainst20 = tS_TriggerAgainst15;
					flowOutput12 = flowOutput9;
					TraceRt.WO((flowOutput12), (306688939));
					goto IL_0532;
				case 11:
					tS_TriggerAgainst14 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<ENumericId>((string)("指定僵持属性"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_TriggerAgainst6 = tS_TriggerAgainst14;
						num = 13;
						continue;
					}
					goto IL_05aa;
				case 18:
					tS_TriggerAgainst2 = tS_TriggerAgainst3;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((-2086634892), (-1930205297))));
					goto IL_04bc;
				case 3:
					tS_TriggerAgainst12.Fail = flowOutput8;
					if (obj.flowNode.bForceNid)
					{
						num = 11;
						continue;
					}
					goto IL_0207;
				case 22:
					tS_TriggerAgainst19.TurnStart = flowOutput11;
					tS_TriggerAgainst9 = obj.flowNode;
					flowOutput5 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("PreAttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput6 = flowOutput5;
						tS_TriggerAgainst10 = tS_TriggerAgainst9;
						num = 21;
						continue;
					}
					goto IL_0514;
				case 1:
					tS_TriggerAgainst22.In = flowInput4;
					tS_TriggerAgainst13 = obj.flowNode;
					flowInput2 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput2;
						tS_TriggerAgainst = tS_TriggerAgainst13;
						num = 7;
						continue;
					}
					goto IL_05e6;
				case 25:
					tS_TriggerAgainst21 = tS_TriggerAgainst22;
					flowInput3 = flowInput4;
					TraceRt.WO((flowInput3), (372841912));
					goto IL_05c8;
				case 23:
					obj.bAddEnemy = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("补充双方数值"), (string)(""));
					tS_TriggerAgainst21 = obj.flowNode;
					flowInput3 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						flowInput4 = flowInput3;
						tS_TriggerAgainst22 = tS_TriggerAgainst21;
						num = 25;
						continue;
					}
					goto IL_05c8;
				case 10:
					tS_TriggerAgainst7 = tS_TriggerAgainst8;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (458405692));
					goto IL_056e;
				case 8:
					tS_TriggerAgainst17.ContinuePort = valueInput4;
					tS_TriggerAgainst18 = obj.flowNode;
					flowOutput10 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("TurnStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput11 = flowOutput10;
						tS_TriggerAgainst19 = tS_TriggerAgainst18;
						num = 12;
						continue;
					}
					goto IL_04f6;
				case 15:
					tS_TriggerAgainst10.PreAttackStart = flowOutput6;
					tS_TriggerAgainst20 = obj.flowNode;
					flowOutput12 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackStart"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput9 = flowOutput12;
						tS_TriggerAgainst15 = tS_TriggerAgainst20;
						num = 4;
						continue;
					}
					goto IL_0532;
				case 12:
					tS_TriggerAgainst18 = tS_TriggerAgainst19;
					flowOutput10 = flowOutput11;
					TraceRt.WO((flowOutput10), (19428036));
					goto IL_04f6;
				case 2:
					tS_TriggerAgainst3.regID = num3;
					tS_TriggerAgainst16 = obj.flowNode;
					valueInput3 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("技能延续"), (string)("SkillContinue"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						tS_TriggerAgainst17 = tS_TriggerAgainst16;
						num = 0;
						continue;
					}
					goto IL_04d8;
				case 24:
					tS_TriggerAgainst15.AttackStart = flowOutput9;
					tS_TriggerAgainst4 = obj.flowNode;
					flowOutput = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AtkInputOver"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						tS_TriggerAgainst5 = tS_TriggerAgainst4;
						num = 16;
						continue;
					}
					goto IL_0550;
				case 13:
					tS_TriggerAgainst14 = tS_TriggerAgainst6;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (318759691));
					goto IL_05aa;
				case 7:
					tS_TriggerAgainst13 = tS_TriggerAgainst;
					flowInput2 = flowInput;
					TraceRt.WO((flowInput2), (242797368 ^ 0x6DC6627));
					goto IL_05e6;
				case 9:
					tS_TriggerAgainst8.AttackEnd = flowOutput4;
					tS_TriggerAgainst11 = obj.flowNode;
					flowOutput7 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Fail"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput8 = flowOutput7;
						tS_TriggerAgainst12 = tS_TriggerAgainst11;
						num = 14;
						continue;
					}
					goto IL_058c;
				case 21:
					tS_TriggerAgainst9 = tS_TriggerAgainst10;
					flowOutput5 = flowOutput6;
					TraceRt.WO((flowOutput5), (385119955));
					goto IL_0514;
				case 17:
					tS_TriggerAgainst5.AtkInputOver = flowOutput2;
					tS_TriggerAgainst7 = obj.flowNode;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("AttackEnd"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						tS_TriggerAgainst8 = tS_TriggerAgainst7;
						num = 10;
						continue;
					}
					goto IL_056e;
				case 19:
					tS_TriggerAgainst6.ForceNid = valueInput;
					goto IL_0207;
				case 16:
					tS_TriggerAgainst4 = tS_TriggerAgainst5;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (318168434));
					goto IL_0550;
				case 5:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNode;
					tS_TriggerAgainst2 = obj.flowNode;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						tS_TriggerAgainst3 = tS_TriggerAgainst2;
						num = 18;
						continue;
					}
					goto IL_04bc;
				case 6:
					{
						tS_TriggerAgainst.Reset = flowInput;
						return;
					}
					IL_0207:
					num = 23;
					continue;
					IL_04bc:
					num3 = num2;
					tS_TriggerAgainst3 = tS_TriggerAgainst2;
					num = 2;
					continue;
					IL_0550:
					flowOutput2 = flowOutput;
					tS_TriggerAgainst5 = tS_TriggerAgainst4;
					num = 17;
					continue;
					IL_04d8:
					valueInput4 = valueInput3;
					tS_TriggerAgainst17 = tS_TriggerAgainst16;
					num = 8;
					continue;
					IL_05aa:
					valueInput = valueInput2;
					tS_TriggerAgainst6 = tS_TriggerAgainst14;
					num = 19;
					continue;
					IL_04f6:
					flowOutput11 = flowOutput10;
					tS_TriggerAgainst19 = tS_TriggerAgainst18;
					num = 22;
					continue;
					IL_056e:
					flowOutput4 = flowOutput3;
					tS_TriggerAgainst8 = tS_TriggerAgainst7;
					num = 9;
					continue;
					IL_0532:
					flowOutput9 = flowOutput12;
					tS_TriggerAgainst15 = tS_TriggerAgainst20;
					num = 24;
					continue;
					IL_05c8:
					flowInput4 = flowInput3;
					tS_TriggerAgainst22 = tS_TriggerAgainst21;
					num = 1;
					continue;
					IL_05e6:
					flowInput = flowInput2;
					tS_TriggerAgainst = tS_TriggerAgainst13;
					num = 6;
					continue;
					IL_058c:
					flowOutput8 = flowOutput7;
					tS_TriggerAgainst12 = tS_TriggerAgainst11;
					num = 3;
					continue;
					IL_0514:
					flowOutput6 = flowOutput5;
					tS_TriggerAgainst10 = tS_TriggerAgainst9;
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E0((28363784));
			goto IL_039c;
		}
	}
}
