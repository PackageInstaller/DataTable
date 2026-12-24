namespace VGame.FunctionView
{
	public class ReportDiaryIdNodeHandler : AExecTriggerNodeHandler<ReportDiaryIdNode>
	{
		protected override void Exec(Flow flow, ReportDiaryIdNode node)
		{
			((Story)(((Node)(node)).GraphAgent<Story>())).StoryFinishInfo.DiaryId = node.DiaryId;
			FlowOutput output = node.output;
			TraceRt.ViewEnter((3236512));
			((FlowOutput)(output)).Call((flow));
			TraceRt.ViewExit();
		}
	}
}
