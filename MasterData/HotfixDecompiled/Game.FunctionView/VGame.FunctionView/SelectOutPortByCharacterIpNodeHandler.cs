namespace VGame.FunctionView
{
	public class SelectOutPortByCharacterIpNodeHandler : CutsceneNodeBaseHandler<SelectOutPortByCharacterIpNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public SelectOutPortByCharacterIpNodeHandler <>4__this;

			public SelectOutPortByCharacterIpNode node;

			internal FlowOutput <Exec>b__0()
			{
				return ((SelectOutPortByCharacterIpNodeHandler)(<>4__this)).SelectOutputPort((SelectOutPortByCharacterIpNode)(node));
			}
		}

		protected override void RegisterCustomPorts(SelectOutPortByCharacterIpNode flowNode)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!flowNode.ipOutPorts.ContainsKey(flowNode.OutIPCharacterEnums[num2]))
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 += 1;
					goto IL_0127;
				default:
				{
					TraceRt.ViewEnter((481931752));
					ValueInput<int> ipInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("输入角色IP"), (string)(""));
					TraceRt.ViewExit();
					flowNode.ipInput = ipInput;
					flowNode.ipOutPorts = new Dictionary<int, FlowOutput>();
					num2 = 0;
					goto IL_0127;
				}
				case 0:
					if (num2 < flowNode.OutIPCharacterEnums.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					{
						Dictionary<int, FlowOutput> ipOutPorts = flowNode.ipOutPorts;
						int key = flowNode.OutIPCharacterEnums[num2];
						string text = DialogueUtil.GetIpCharacterName((IPCharacterEnum)(flowNode.OutIPCharacterEnums[num2]));
						TraceRt.ViewEnter((332885487));
						FlowOutput value = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
						TraceRt.ViewExit();
						ipOutPorts.Add(key, value);
						break;
					}
					IL_0127:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		protected override void Exec(Flow flow, SelectOutPortByCharacterIpNode node)
		{
			int num = 1;
			int num2 = default;
			<>c__DisplayClass1_0 obj = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Info((string)(ZString.Format((string)("[Story][SelectOutPortByCharacterIpNodeHandler]call: input ip is {0}"), (IPCharacterEnum)(num2))));
					goto IL_005d;
				case 4:
					return;
				case 6:
					Log.Error((string)(ZString.Format((string)("[Story][SelectOutPortByCharacterIpNodeHandler]error: input ip is {0}"), (IPCharacterEnum)(num2))));
					goto IL_005d;
				default:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.node = node;
					num2 = ((ValueInput<int>)(obj.node.ipInput)).value;
					num = ((num2 != 0) ? 0 : 5);
					break;
				case 0:
					num = (obj.node.ipOutPorts.ContainsKey(num2) ? 3 : 6);
					break;
				case 2:
				{
					FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(obj.node), (Func<FlowOutput>)(new Func<FlowOutput>(obj.<Exec>b__0)));
					if (flowOutput3 == null)
					{
						flowOutput2 = flowOutput3;
						num = 4;
					}
					else
					{
						flowOutput2 = flowOutput3;
						num = 7;
					}
					break;
				}
				case 5:
					Log.Error((string)(ZString.Format((string)("[Story][SelectOutPortByCharacterIpNodeHandler]error: input ip is {0}"), (IPCharacterEnum)(0))));
					goto IL_005d;
				case 7:
					{
						FlowOutput flowOutput = flowOutput2;
						TraceRt.ViewEnter((472670419));
						((FlowOutput)(flowOutput)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_005d:
					num = 2;
					break;
				}
			}
		}

		private FlowOutput SelectOutputPort(SelectOutPortByCharacterIpNode node)
		{
			int num2 = default;
						goto __obf_state_256_default;
			__obf_state_256_default:
				num2 = ((ValueInput<int>)(node.ipInput)).value;
				if (num2 != 0)
				{
					goto __obf_state_256_2;
				}
				goto IL_001e;
			__obf_state_256_0:
				return node.output;
			__obf_state_256_2:
				if (!node.ipOutPorts.ContainsKey(num2))
				{
					goto IL_001e;
				}
				goto __obf_state_256_3;
			__obf_state_256_3:
				{
					return node.ipOutPorts[num2];
				}
			IL_001e:
				goto __obf_state_256_0;


		}

		public override FlowNode GetSimulatedNextNode(SelectOutPortByCharacterIpNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((SelectOutPortByCharacterIpNodeHandler)(this)).SelectOutputPort((SelectOutPortByCharacterIpNode)(flowNode))));
		}
	}
}
