namespace VGame.ModelView.NewbieGuide
{
	public abstract class GuideBoolCondNodeBase : GuideConditionNodeBase
	{
		[fsIgnore]
		public FlowOutput TrueOutput;

		[fsIgnore]
		public FlowOutput FalseOutput;
	}
}
