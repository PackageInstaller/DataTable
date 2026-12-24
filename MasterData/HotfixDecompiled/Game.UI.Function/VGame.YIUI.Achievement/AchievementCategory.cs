namespace VGame.YIUI.Achievement
{
	public sealed class AchievementCategory
	{
		public EShowType ShowType;

		public string DisplayName;

		public int RedDotKey;

		public int Order;

		public readonly List<AchievementItemData> Items = new List<AchievementItemData>();
	}
}
