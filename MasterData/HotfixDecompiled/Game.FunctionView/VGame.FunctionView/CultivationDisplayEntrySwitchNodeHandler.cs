namespace VGame.FunctionView
{
	public class CultivationDisplayEntrySwitchNodeHandler : AFlowNodeHandler<CultivationDisplayEntrySwitchNode>
	{
		public override void RegisterPorts(CultivationDisplayEntrySwitchNode node)
		{
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((355137008));
			FlowInput input = ((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			node.input = input;
			TraceRt.ViewEnter((66310719));
			FlowOutput globalCamOutput = ((FlowNode)(node)).AddFlowOutput((string)("GlobalCamOut"), (string)(""));
			TraceRt.ViewExit();
			node.globalCamOutput = globalCamOutput;
		}

		private unsafe void Exec(Flow flow)
		{
			IStoryDataProvider storyDataProvider = default;
			CultivationDisplayEntrySwitchNode cultivationDisplayEntrySwitchNode = default;
						goto __obf_state_153_default;
			__obf_state_153_0:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return;
				}
				goto __obf_state_153_3;
			__obf_state_153_3:
				if (((IStoryDataProvider)(storyDataProvider)).GetEditingCharacterPosition() == -1)
				{
					goto __obf_state_153_4;
				}
				return;
			__obf_state_153_default:
				cultivationDisplayEntrySwitchNode = ((Flow*)((nint)(&flow)))->node as CultivationDisplayEntrySwitchNode;
				if (cultivationDisplayEntrySwitchNode != null)
				{
					goto __obf_state_153_0;
				}
				return;
			__obf_state_153_2:
				{
					FlowOutput globalCamOutput = cultivationDisplayEntrySwitchNode.globalCamOutput;
					Flow flow2 = flow;
					TraceRt.ViewEnter((0x701C1EDB ^ 1941134979));
					((FlowOutput)(globalCamOutput)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_153_4:
				if (cultivationDisplayEntrySwitchNode.globalCamOutput != null)
				{
					goto __obf_state_153_2;
				}
				return;


		}
	}
}
