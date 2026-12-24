namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	[YIUIRetainedComponent]
	public class UILoadingComponent : Entity, IAwake
	{
		public LoadingOptions LoadingOptions;

		public ELoadingState LoadingState;

		public bool ShouldWaitHide;

		public bool ShouldWaitMinLoop;

		public int MinLoopWaitTime;

		public ETCancellationToken MinLoopWaitToken;
	}
}
