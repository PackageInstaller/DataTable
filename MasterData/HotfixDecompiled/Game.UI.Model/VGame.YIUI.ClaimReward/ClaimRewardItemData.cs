namespace VGame.YIUI.ClaimReward
{
	public sealed class ClaimRewardItemData
	{
		public string Desc;

		public string ProgressText;

		public EClaimRewardState State;

		public int TaskId;

		public int JumpId;

		public readonly List<ClaimRewardPropData> Props = new List<ClaimRewardPropData>();
	}
}
