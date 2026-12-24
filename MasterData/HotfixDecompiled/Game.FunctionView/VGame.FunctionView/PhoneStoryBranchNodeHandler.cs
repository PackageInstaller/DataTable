namespace VGame.FunctionView
{
	public class PhoneStoryBranchNodeHandler : AExecTriggerNodeHandler<PhoneStoryBranchNode>
	{
		protected unsafe override void Exec(Flow flow, PhoneStoryBranchNode node)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((FlowNode)(node)).isPreparing) ? 1 : 0);
					break;
				case 0:
				{
					FlowOutput output2 = node.output;
					Flow flow3 = flow;
					TraceRt.ViewEnter((ExprUtility.Add((681921445), (-199071603))));
					((FlowOutput)(output2)).Call((flow3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).StoryFinishInfo.BranchId = node.branchID;
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((336514787));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
