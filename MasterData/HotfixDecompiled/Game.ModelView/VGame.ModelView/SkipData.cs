namespace VGame.ModelView
{
	public struct SkipData(string fromTag, int skipTextID, int priority, Action<SkipOperation, SkipData> onSkip = null, SkipPanelStyle style = SkipPanelStyle.SkipBtn, int skipTipTextID = 0)
	{
		public string FromTag = fromTag;

		public int SkipTextID = skipTextID;

		public SkipPanelStyle Style = style;

		public int Priority = priority;

		public Action<SkipOperation, SkipData> OnSkip = onSkip;

		public int SkipTipTextID = skipTipTextID;
	}
}
