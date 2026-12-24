namespace VGame.YIUI.CultivationSchedule
{
	public class Item_SubLiveOptionRewardData
	{
		public int Number;

		public cfg.Cultivation.ERewardType RewardType;

		public cfg.Cultivation.ERewardRarityType RarityType;

		public cfg.Cultivation.ERewardGainType GainType;

		public int SpecialTextID;

		public bool IsExtra;

		public bool Required;

		public bool IsGlobal;

		public string CardName;

		public int CardID;

		public int CardLevel;

		public int CardRarity;

		public void Update(int number, cfg.Cultivation.ERewardType rewardType, cfg.Cultivation.ERewardRarityType rarityType, cfg.Cultivation.ERewardGainType gainType = cfg.Cultivation.ERewardGainType.Increase, int specialTextID = 0, bool isExtra = false, bool required = false, int cardID = 0, int cardLevel = 0, string cardName = null, int cardRarity = 0, bool isGlobal = false)
		{
			Number = number;
			RewardType = rewardType;
			RarityType = rarityType;
			GainType = gainType;
			SpecialTextID = specialTextID;
			IsExtra = isExtra;
			Required = required;
			CardID = cardID;
			CardLevel = cardLevel;
			CardName = cardName;
			CardRarity = cardRarity;
			IsGlobal = isGlobal;
		}

		public void Reset()
		{
			Number = ExprUtility.Multiply((-1691519837), (0));
			RewardType = (cfg.Cultivation.ERewardType)(0);
			RarityType = (cfg.Cultivation.ERewardRarityType)ExprUtility.Multiply((-1691519837), (0));
			GainType = (cfg.Cultivation.ERewardGainType)ExprUtility.Multiply((-1691519837), (0));
			SpecialTextID = 0;
			IsExtra = (byte)(0) != 0;
			Required = (byte)(0) != 0;
			CardID = 0;
			CardLevel = 0;
			CardName = null;
			CardRarity = 0;
			IsGlobal = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
