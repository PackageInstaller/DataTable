namespace VGame.YIUI.DungeonPrep
{
	public readonly struct RewardTextData(string title, string value, Item_Reward_TextBase.ETextColot state)
	{
		public readonly string Title = title;

		public readonly string Value = value;

		public readonly Item_Reward_TextBase.ETextColot State = state;
	}
}
