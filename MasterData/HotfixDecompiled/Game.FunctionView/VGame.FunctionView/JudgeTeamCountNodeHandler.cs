namespace VGame.FunctionView
{
	public class JudgeTeamCountNodeHandler : AExecTriggerNodeHandler<JudgeTeamCountNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(JudgeTeamCountNode flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((-1584377510), (-1546296277))));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			TraceRt.ViewEnter((91634688));
			FlowOutput output2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("一个人"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output1 = output2;
			TraceRt.ViewEnter((ExprUtility.Xor((565092144), (1014899559))));
			FlowOutput output3 = ((FlowNode)(flowNode)).AddFlowOutput((string)("两个人"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output2 = output3;
			TraceRt.ViewEnter((168238366));
			FlowOutput output4 = ((FlowNode)(flowNode)).AddFlowOutput((string)("三个人"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output3 = output4;
			TraceRt.ViewEnter((ExprUtility.Xor((-175932658), (-246347221))));
			FlowOutput output5 = ((FlowNode)(flowNode)).AddFlowOutput((string)("四个人"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output4 = output5;
		}

		protected override void Exec(Flow flow, JudgeTeamCountNode node)
		{
			int num = 1;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
				{
					FlowOutput flowOutput = flowOutput2;
					TraceRt.ViewEnter((402768074));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(node), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((JudgeTeamCountNodeHandler)(this)).SelectOutputPort((JudgeTeamCountNode)(node)))));
				if (flowOutput3 == null)
				{
					flowOutput2 = flowOutput3;
					num = 0;
				}
				else
				{
					flowOutput2 = flowOutput3;
					num = 2;
				}
			}
		}

		private FlowOutput SelectOutputPort(JudgeTeamCountNode node)
		{
			int num = 3;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return node.output4;
				case 0:
					return node.output;
				case 6:
					return node.output1;
				case 7:
					return node.output2;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 4 : 0);
					break;
				case 1:
					return node.output3;
				case 4:
				{
					int num2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterCount((Func<CultivationCharacterData, bool>)(new Func<CultivationCharacterData, bool>(CheckCharAtTeam)));
					num = ExprUtility.Subtract((num2), (1)) switch
					{
						1 => 7, 
						3 => 5, 
						2 => 1, 
						0 => 6, 
						_ => 2, 
					};
					break;
				}
				case 2:
					return node.output;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(JudgeTeamCountNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((JudgeTeamCountNodeHandler)(this)).SelectOutputPort((JudgeTeamCountNode)(flowNode))));
		}

		private bool CheckCharAtTeam(CultivationCharacterData characterData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((characterData.FormInTeam != (cfg.Cultivation.EFormInTeam)2) ? 0 : 2);
			}
		}
	}
}
