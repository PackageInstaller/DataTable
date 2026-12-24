namespace Game.Base.UniScript.FlowCanvas
{
	public interface IFlowReviewAgent
	{
		bool ShouldReviewSelectReachableBranch { get; }

		bool IsReviewPinReachable(FlowOutput pin);
	}
}
