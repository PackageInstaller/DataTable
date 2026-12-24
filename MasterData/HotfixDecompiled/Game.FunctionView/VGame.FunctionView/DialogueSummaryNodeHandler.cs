namespace VGame.FunctionView
{
	[FriendOf(typeof(StoryComponent))]
	public class DialogueSummaryNodeHandler : AExecTriggerNodeHandler<DialogueSummaryNode>
	{
		protected override void Exec(Flow flow, DialogueSummaryNode flowNode)
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					action();
					goto case 3;
				case 2:
				{
					FlowOutput output = flowNode.output;
					TraceRt.ViewEnter((ExprUtility.Add((921871860), (-453864313))));
					((FlowOutput)(output)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				System.Action callback = flowNode.callback;
				if (callback == null)
				{
					action = callback;
					num = 3;
				}
				else
				{
					action = callback;
					num = 1;
				}
			}
		}
	}
}
