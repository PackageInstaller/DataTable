namespace VGame.UniScript.Impl
{
	public class TS_SwitchInputHandler : AFlowNodeHandler<TS_SwitchInput>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_SwitchInput flowNode;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_000c;
				}
				goto IL_004c;
				IL_004c:
				num = 0;
				goto IL_000c;
				IL_000c:
				VirtualInputComponent virtualInputComponent = default;
				FSMComponent fSMComponent = default;
				int num2 = default;
				EInputKey eInputKey = default;
				SInputValue sInputValue2 = default;
				SInputValue sInputValue = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Entity entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
						virtualInputComponent = ((Entity)(entity)).GetComponent<VirtualInputComponent>();
						fSMComponent = ((Entity)(entity)).GetComponent<FSMComponent>();
						num2 = 0;
						goto IL_010e;
					}
					case 12:
						((FlowOutput)(flowNode.flowOutputs[num2])).Call((f));
						return;
					case 2:
						num = ((num2 < flowNode.inputKeys.Count) ? 10 : 8);
						continue;
					case 11:
						if (((FSMComponent)(fSMComponent)).HasManualCondition((EInputKey)((int)eInputKey)))
						{
							goto IL_015b;
						}
						goto IL_0199;
					case 1:
						num2 += 1;
						goto IL_010e;
					case 7:
						if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
						{
							num = 4;
							continue;
						}
						goto IL_0199;
					case 9:
						if (!sInputValue.BoolValue)
						{
							goto IL_009d;
						}
						goto IL_015b;
					case 4:
						if ((((TSVector*)((nint)(&sInputValue2.Vector3Value)))->sqrMagnitude) > (FP.EN4))
						{
							num = 3;
							continue;
						}
						goto IL_0199;
					case 10:
						eInputKey = flowNode.inputKeys[num2];
						num = ((eInputKey == (EInputKey)18) ? 7 : 5);
						continue;
					case 5:
						if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)eInputKey), out *(SInputValue*)((UIntPtr)(&sInputValue))))
						{
							num = 9;
							continue;
						}
						goto IL_009d;
					case 3:
						((FlowOutput)(flowNode.flowOutputs[num2])).Call((f));
						return;
					case 8:
						{
							((FlowOutput)(flowNode.defaultFlowOutput)).Call((f));
							return;
						}
						IL_0199:
						num = 1;
						continue;
						IL_010e:
						num = 2;
						continue;
						IL_009d:
						num = 11;
						continue;
						IL_015b:
						num = 12;
						continue;
					}
					break;
				}
				TraceRt.E0((15237610));
				goto IL_004c;
			}
		}

		public override void RegisterPorts(TS_SwitchInput flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_010a;
			IL_010a:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<FlowOutput> list2 = default;
			int num2 = default;
			TS_SwitchInput tS_SwitchInput = default;
			FlowOutput flowOutput = default;
			List<FlowOutput> list3 = default;
			FlowOutput flowOutput2 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				TS_SwitchInput tS_SwitchInput2;
				FlowOutput flowOutput3;
				List<FlowOutput> list4;
				FlowOutput flowOutput4;
				List<FlowOutput> list;
				switch (num)
				{
				case 7:
					list2.Clear();
					num2 = 0;
					goto IL_0194;
				case 3:
					tS_SwitchInput2 = tS_SwitchInput;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (419057030));
					goto IL_0251;
				case 9:
					list3.Add(flowOutput2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0194;
				case 8:
				{
					EInputKey eInputKey = obj.flowNode.inputKeys[num2];
					list4 = obj.flowNode.flowOutputs;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)(eInputKey.ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						list3 = list4;
						num = 4;
						continue;
					}
					goto IL_0233;
				}
				case 1:
					tS_SwitchInput2 = obj.flowNode;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("default"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						tS_SwitchInput = tS_SwitchInput2;
						num = 3;
						continue;
					}
					goto IL_0251;
				case 4:
					list4 = list3;
					flowOutput4 = flowOutput2;
					TraceRt.WS((496576222));
					goto IL_0233;
				case 10:
					num = ((num2 < obj.flowNode.inputKeys.Count) ? 8 : 1);
					continue;
				case 6:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					list = obj.flowNode.flowOutputs;
					if (TraceRt.On)
					{
						list2 = list;
						num = 5;
						continue;
					}
					goto IL_0217;
				case 5:
					list = list2;
					TraceRt.WS((ExprUtility.Xor((-6283725), (-131218749))));
					goto IL_0217;
				case 2:
					{
						tS_SwitchInput.defaultFlowOutput = flowOutput;
						return;
					}
					IL_0217:
					list2 = list;
					num = 7;
					continue;
					IL_0251:
					flowOutput = flowOutput3;
					tS_SwitchInput = tS_SwitchInput2;
					num = 2;
					continue;
					IL_0194:
					num = 10;
					continue;
					IL_0233:
					flowOutput2 = flowOutput4;
					list3 = list4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((58744934));
			goto IL_010a;
		}
	}
}
