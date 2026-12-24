namespace VGame.YIUI
{
	public static class TxtEmojiHelper
	{
		public const string icon_star = "icon_star";

		public const string icon_star2 = "icon_star2";

		public static string WhiteToBlackStar(string desc)
		{
			return desc.Replace("icon_star", "icon_star2");
		}
	}
}
