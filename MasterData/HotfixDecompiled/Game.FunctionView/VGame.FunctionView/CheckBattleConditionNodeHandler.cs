namespace VGame.FunctionView
{
	public class CheckBattleConditionNodeHandler : ATriggerNodeHandler<CheckBattleConditionNode>
	{
		public override void RegisterPorts(CheckBattleConditionNode flowNode)
		{
			ValueHandler<bool> valueHandler = CheckBattleCondition;
			TraceRt.ViewEnter((438554959));
			((FlowNode)(flowNode)).AddValueOutput((string)("结果"), (ValueHandler<bool>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private bool CheckBattleCondition()
		{
			int num = 1;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return ((IStoryDataProvider)(storyDataProvider)).IsAnyMatchConditionArchived();
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider == null) ? 2 : 0);
			}
		}
	}
}
