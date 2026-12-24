namespace VGame.YIUI.ClaimReward
{
	public sealed class ClaimRewardOpenArgs
	{
		public int ActId;

		public string TitleText;

		public long EndTimeMs;

		public IReadOnlyList<ClaimRewardTabData> Tabs;

		public int DefaultIndex;

		public string BackgroundPrefabPath;

		public Action<ClaimRewardTabData, ClaimRewardItemData> OnGoTo;
	}
}
