namespace IQIGame.Onigao.GamePlay;

public static class APIUIItemUse
{
	public static string GetStrLimitUse(int num)
	{
		return string.Format(UIAPI.GetText(1000130), num);
	}

	public static string GetStrUsing(int num)
	{
		return $"{num}";
	}
}
