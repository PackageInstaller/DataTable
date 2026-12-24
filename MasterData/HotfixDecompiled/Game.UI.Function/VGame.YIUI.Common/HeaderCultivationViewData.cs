namespace VGame.YIUI.Common
{
	public class HeaderCultivationViewData
	{
		public int Fans;

		public int AddedFans;

		public int Points;

		public int AddedPoints;

		public bool ShowCoreBoxStars;

		public bool IsMatchDay;

		public int ScheduleID;

		public int MatchScheduleID;

		public int MatchLeftDay;

		public List<CultivationMatchConditionData> Conditions;

		public cfg.Cultivation.EScheduleMomentType MomentType;

		public bool ShowLeftPart = (byte)(1) != 0;

		public bool ShowCenterPart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool ShowRightPart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool NoInteractEvent;

		public bool ShowHomeButton;

		public bool ShowBackButton;

		public bool ShowNewIntelligenceTips;

		public Func<ETTask> HomeCallback;

		public Func<ETTask> BackCallback;

		public string Title;

		public string SubTitle;
	}
}
