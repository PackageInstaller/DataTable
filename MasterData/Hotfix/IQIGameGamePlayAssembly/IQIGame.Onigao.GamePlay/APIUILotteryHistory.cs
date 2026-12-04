namespace IQIGame.Onigao.GamePlay;

public static class APIUILotteryHistory
{
	public const int NumInPage = 5;

	public static string GetCardHeroTypeStr()
	{
		return UIAPI.GetText(1000132);
	}

	public static string GetQualityColorText(string text, int quality)
	{
		return string.Format("<color=#{0}>{1}</color>", quality switch
		{
			5 => (object)"E59F28", 
			4 => "AE4CD7", 
			3 => "52C0FF", 
			2 => "666666", 
			_ => "666666", 
		}, text);
	}
}
