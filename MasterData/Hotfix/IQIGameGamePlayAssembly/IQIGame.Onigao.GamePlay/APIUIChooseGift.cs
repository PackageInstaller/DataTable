namespace IQIGame.Onigao.GamePlay;

public static class APIUIChooseGift
{
	public static readonly int NoticeCid_NoChoose = 20081;

	public static readonly int NoticeCid_ChooseFull = 20082;

	public static string FmtItemUseNum => UIAPI.GetText(1000060);

	public static string GetChooseItemTitle(int num)
	{
		return string.Format(UIAPI.GetText(1000061), num);
	}

	public static string GetChooseEquipTitle(int num)
	{
		return string.Format(UIAPI.GetText(1000062), num);
	}

	public static string GetChooseHeroTitle(int num)
	{
		return string.Format(UIAPI.GetText(1000063), num);
	}
}
