namespace VGame.UniScript.Impl
{
	public class TS_SwitchFSMEventHandler : AFlowNodeHandler<TS_SwitchFSMEvent>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_SwitchFSMEvent flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_00b2;
				IL_00b2:
				num = 4;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				FSMComponent fSMComponent = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 < flowNode.fsmKeys.Count) ? 2 : 6);
						continue;
					case 4:
						fSMComponent = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<FSMComponent>();
						num2 = 0;
						goto IL_0053;
					case 0:
						((FlowOutput)(flowNode.flowOutputs[num2])).Call((f));
						return;
					case 2:
					{
						EInputKey eInputKey = flowNode.fsmKeys[num2];
						num = (((FSMComponent)(fSMComponent)).HasManualCondition((EInputKey)((int)eInputKey)) ? 0 : 3);
						continue;
					}
					case 3:
						num2 += 1;
						goto IL_0053;
					case 6:
						{
							((FlowOutput)(flowNode.defaultFlowOutput)).Call((f));
							return;
						}
						IL_0053:
						num = 5;
						continue;
					}
					break;
				}
				TraceRt.E0((210172924));
				goto IL_00b2;
			}
		}

		public override void RegisterPorts(TS_SwitchFSMEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000b;
			}
			goto IL_0125;
			IL_0125:
			num = 0;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			List<FlowOutput> list3 = default;
			int num3 = default;
			int num2 = default;
			TS_SwitchFSMEvent tS_SwitchFSMEvent = default;
			FlowOutput flowOutput = default;
			List<EInputKey> list4 = default;
			int num4 = default;
			List<FlowOutput> list8 = default;
			FlowOutput flowOutput4 = default;
			List<EInputKey> list2 = default;
			while (true)
			{
				List<FlowOutput> list6;
				TS_SwitchFSMEvent tS_SwitchFSMEvent2;
				FlowOutput flowOutput2;
				List<EInputKey> list5;
				int num5;
				List<FlowOutput> list7;
				FlowOutput flowOutput3;
				List<EInputKey> list;
				switch (num)
				{
				case 9:
					((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					list6 = obj.flowNode.flowOutputs;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 16;
						continue;
					}
					goto IL_033b;
				case 7:
					num = ((num3 >= obj.flowNode.fsmEvents.Count) ? 2 : 12);
					continue;
				case 1:
					num = ((num2 < obj.flowNode.fsmEvents.Count) ? 3 : 9);
					continue;
				case 5:
					tS_SwitchFSMEvent2 = tS_SwitchFSMEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (530344351));
					goto IL_0375;
				case 10:
					list5 = list4;
					num5 = num4;
					TraceRt.WS((376027582));
					goto IL_031f;
				case 6:
					list7 = list8;
					flowOutput3 = flowOutput4;
					TraceRt.WS((53062037));
					goto IL_0357;
				case 14:
					list8.Add(flowOutput4);
					num3 += 1;
					goto IL_02b0;
				case 12:
					list7 = obj.flowNode.flowOutputs;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)(obj.flowNode.fsmEvents[num3]), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						list8 = list7;
						num = 6;
						continue;
					}
					goto IL_0357;
				case 16:
					list6 = list3;
					TraceRt.WS((411200506));
					goto IL_033b;
				case 2:
					tS_SwitchFSMEvent2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("default"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SwitchFSMEvent = tS_SwitchFSMEvent2;
						num = 5;
						continue;
					}
					goto IL_0375;
				case 17:
					list2.Clear();
					num2 = 0;
					goto IL_0219;
				case 3:
					list5 = obj.flowNode.fsmKeys;
					num5 = (int)FSMComponent.GetKeyByStr((string)(obj.flowNode.fsmEvents[num2]));
					if (TraceRt.On)
					{
						num4 = num5;
						list4 = list5;
						num = 10;
						continue;
					}
					goto IL_031f;
				case 8:
					list4.Add((EInputKey)num4);
					num2 += 1;
					goto IL_0219;
				case 4:
					list3.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02b0;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					list = obj.flowNode.fsmKeys;
					if (TraceRt.On)
					{
						list2 = list;
						num = 13;
						continue;
					}
					goto IL_0303;
				case 13:
					list = list2;
					TraceRt.WS((140613687));
					goto IL_0303;
				case 11:
					{
						tS_SwitchFSMEvent.defaultFlowOutput = flowOutput;
						return;
					}
					IL_0303:
					list2 = list;
					num = 17;
					continue;
					IL_0219:
					num = 1;
					continue;
					IL_033b:
					list3 = list6;
					num = 4;
					continue;
					IL_02b0:
					num = 7;
					continue;
					IL_0357:
					flowOutput4 = flowOutput3;
					list8 = list7;
					num = 14;
					continue;
					IL_031f:
					num4 = num5;
					list4 = list5;
					num = 8;
					continue;
					IL_0375:
					flowOutput = flowOutput2;
					tS_SwitchFSMEvent = tS_SwitchFSMEvent2;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((497756942));
			goto IL_0125;
		}
	}
}
