namespace VGame.FunctionView
{
	public class JudgeHeroJoinBattleNodeHandler : AExecTriggerNodeHandler<JudgeHeroJoinBattleNode>
	{
		protected override bool RegisterDefaultOutput => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override void RegisterCustomPorts(JudgeHeroJoinBattleNode flowNode)
		{
			TraceRt.ViewEnter((208199592));
			FlowOutput outputTrue = ((FlowNode)(flowNode)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			flowNode.outputTrue = outputTrue;
			TraceRt.ViewEnter((149621855));
			FlowOutput outputFalse = ((FlowNode)(flowNode)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			flowNode.outputFalse = outputFalse;
		}

		protected override void Exec(Flow flow, JudgeHeroJoinBattleNode node)
		{
			int num = 1;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
				{
					FlowOutput flowOutput = flowOutput2;
					TraceRt.ViewEnter((348599022));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(node), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((JudgeHeroJoinBattleNodeHandler)(this)).SelectOutputPort((JudgeHeroJoinBattleNode)(node)))));
				if (flowOutput3 == null)
				{
					flowOutput2 = flowOutput3;
					num = 2;
				}
				else
				{
					flowOutput2 = flowOutput3;
					num = 0;
				}
			}
		}

		private FlowOutput SelectOutputPort(JudgeHeroJoinBattleNode node)
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return node.outputFalse;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 4 : 1);
					break;
				case 4:
					num = (((IStoryDataProvider)(storyDataProvider)).GetMatchScheduleHasCharacterByDungeonID((node.DungeonID), (IPCharacterEnum)((int)node.CharacterID)) ? 3 : 0);
					break;
				case 0:
					return node.outputFalse;
				case 3:
					return node.outputTrue;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(JudgeHeroJoinBattleNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((JudgeHeroJoinBattleNodeHandler)(this)).SelectOutputPort((JudgeHeroJoinBattleNode)(flowNode))));
		}
	}
}
