namespace IQIGame.Onigao.GamePlay;

public class APIUIBuyExchangePanel
{
	public static string ExchangeCount(int count, int limitCount)
	{
		return string.Format(UIAPI.GetText(1000046), count, limitCount);
	}

	public static string RemainingItemsCount(int count)
	{
		return string.Format(UIAPI.GetText(1000047), count);
	}

	public static string ExchangeCost(int has, int cost)
	{
		if (has >= cost)
		{
			return $"<color=#000000>{has}/{cost}</color>";
		}
		return $"<color=#D94634>{has}/{cost}</color>";
	}
}
