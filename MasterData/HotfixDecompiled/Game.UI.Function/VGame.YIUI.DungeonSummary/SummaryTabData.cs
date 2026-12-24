namespace VGame.YIUI.DungeonSummary
{
	public sealed class SummaryTabData
	{
		public Item_Summary_TabBase.ETabType Type;

		public bool IsComplete;

		public string RecordScoreText;

		public string SpaceNumText;

		public string SpaceNameText;

		public string ChallengeLevelText;

		public string AssistName1;

		public string AssistRank1;

		public string AssistName2;

		public string AssistRank2;

		public Func<ETTask> OnClick;
	}
}
