namespace VGame.ModelView
{
	public struct BattleSettlementData
	{
		public List<BattleSettlementReward> RewardList;

		public List<BattleSettlementUnlock> UnlockList;

		public BattleSettleData SettleData;

		public bool IsPreview;

		public int PreviewRetryLimit;

		public int PreviewRetryUsed;
	}
}
