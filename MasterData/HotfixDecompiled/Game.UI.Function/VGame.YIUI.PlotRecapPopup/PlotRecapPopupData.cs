namespace VGame.YIUI.PlotRecapPopup
{
	public sealed class PlotRecapPopupData : PopupDataBase
	{
		public enum EContentMode
		{
			MixInfo,
			PlotInfo
		}

		public EContentMode Mode;

		public string Icon;

		public string Description;

		public PersonalStoryDisplayData DisplayData;

		public PlotInfoPopUpViewBase.ETwomodes TwoMode;

		public bool ShowTitleIcon;

		public Func<MessageBoxStyle, Func<ETTask>, ETTask> Callback;

		public Func<int> GetSelectedBranchId;

		public Func<List<int>> GetSelectedNodeIds;
	}
}
