namespace VGame.YIUI.PlotRecap
{
	public struct Evt_PlotRecapPlayReviewStory
	{
		public int StoryId;

		public int BranchId;

		public System.Action BeforePlayCallback;

		public Func<ETTask> ClosePopupCallback;
	}
}
