namespace IQIGame.Onigao.GamePlay;

public static class APIUISecondarySystemNoticePanel
{
	public static float ItemShowDuration = 4f;

	public static float ItemFadeoutDuration = 0.3f;

	public static float ItemMoveUpSpeed = 150f;

	public static string GetAddItemText(string name, int quality, int itemNum)
	{
		return string.Format(UIAPI.GetText(1000209), name, itemNum);
	}

	public static string GetCostItemText(string name, int quality, int itemNum)
	{
		return string.Format(UIAPI.GetText(1000210), name, itemNum);
	}

	public static string GetLevelUpText(int oldValue, int newValue)
	{
		return string.Format(UIAPI.GetText(1000211), oldValue, newValue, "➝");
	}

	public static string GetMaxEnergyChangeText(int oldValue, int newValue)
	{
		return string.Format(UIAPI.GetText(1000212), oldValue, newValue, "➝");
	}

	public static string GetEnergyFullText()
	{
		return UIAPI.GetText(1000213);
	}

	public static string GetCanFailQuestIcon()
	{
		return "Res/05_Images/Sprite/ComImage/Map_CantMove.png";
	}

	public static (string, string) GetAddCanFailQuestNoticeText()
	{
		return (UIAPI.GetText(1000214), UIAPI.GetText(1000215));
	}
}
