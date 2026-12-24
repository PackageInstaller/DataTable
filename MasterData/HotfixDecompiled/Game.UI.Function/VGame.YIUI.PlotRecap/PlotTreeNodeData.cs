namespace VGame.YIUI.PlotRecap
{
	public class PlotTreeNodeData
	{
		public int StoryId;

		public int StoryLevel;

		public bool IsImportant;

		public int StoryTitle;

		public string Icon;

		public int SubscriptText;

		public EPlotNodeState State;

		public string LockedTitle;

		public string LockedText;

		public Action<PlotTreeNodeData> ClickAction;
	}
}
