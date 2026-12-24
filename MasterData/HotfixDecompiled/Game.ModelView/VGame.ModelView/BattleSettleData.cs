namespace VGame.ModelView
{
	[Serializable]
	public class BattleSettleData
	{
		public int DungeonID;

		public EBattleResultType MatchResult;

		public List<CharacterSettleData> Characters;

		public List<TeamSettleInfo> Teams;

		public FightDetail FightDetail;

		public List<int> Bonds = new List<int>(0);

		public int RemainTimes;

		public int Fans;

		public int Points;

		public int UnlockShopLevel;

		public int Score;

		public int ScoreDelta;

		public int ChangePressure;

		public bool IsFinalScoreMatch;

		public bool IsPromotionPass;

		public int PromotionThreshold;

		public bool IsWin
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return MatchResult == (EBattleResultType)3;
					case 1:
						return (byte)(1) != 0;
					}
					num = ((MatchResult != (EBattleResultType)(1)) ? 2 : 1);
				}
			}
		}
	}
}
