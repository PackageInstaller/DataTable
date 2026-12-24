namespace VGame.Model.NewbieGuide
{
	[NodeGroup("NewbieGuide")]
	public abstract class GuideNodeBase : FlowControlNode
	{
		[fsIgnore]
		public FlowInput input;

		[fsIgnore]
		public FlowOutput output;
	}
}
