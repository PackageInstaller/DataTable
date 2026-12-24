namespace VGame.FunctionView
{
	public class CharacterScheduleDataNodeHandler : AFlowNodeHandler<CharacterScheduleDataNode>
	{
		private CharacterScheduleDataNode flowNode;

		public override void RegisterPorts(CharacterScheduleDataNode flowNode)
		{
			this.flowNode = flowNode;
			ValueHandler<int> valueHandler = GetScheduleDataCount;
			TraceRt.ViewEnter((0x7012A9BB ^ 2053095299));
			((FlowNode)(flowNode)).AddValueOutput((string)("ScheduleDataCount"), (ValueHandler<int>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private int GetScheduleDataCount()
		{
			int num = 1;
			IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition(((int)flowNode.Position));
					goto IL_006a;
				case 0:
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum))) ? 6 : 5);
					break;
				case 7:
					iPCharacterEnum = flowNode.CharacterIP;
					goto IL_006a;
				case 6:
					return 0;
				case 3:
					return 0;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 3 : 2);
					break;
				case 2:
					num = ((flowNode.Position == (Position)ExprUtility.Add((2018297415), (-2018297411))) ? 7 : 4);
					break;
				case 5:
					{
						return ((IStoryDataProvider)(storyDataProvider)).GetCharacterScheduleCountInHistoryRange((IPCharacterEnum)((int)iPCharacterEnum), (cfg.Cultivation.ECharacterScheduleType)((int)flowNode.ScheduleType), (flowNode.ScheduleChildType), (flowNode.BeginDate), (flowNode.EndDate));
					}
					IL_006a:
					num = 0;
					break;
				}
			}
		}
	}
}
