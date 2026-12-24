namespace VGame.Battle.Model.EventDef
{
	public struct PVPFinalSettlementEvent
	{
		public PVPArenaRewardData RewardData;

		public int TotalWinCount;

		public int TotalBattleCount;

		public bool IsGiveUp;
	}
}
