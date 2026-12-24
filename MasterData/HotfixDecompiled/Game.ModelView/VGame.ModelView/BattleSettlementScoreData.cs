namespace VGame.ModelView
{
	[Serializable]
	public class BattleSettlementScoreData
	{
		public bool isWin;

		public List<BattleSettlementScore> dataList = new List<BattleSettlementScore>();
	}
}
