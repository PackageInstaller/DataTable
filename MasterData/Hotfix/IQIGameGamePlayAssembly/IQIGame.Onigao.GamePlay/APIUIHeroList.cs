using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIHeroList
{
	public static string GetHeroClassName(HeroClassType classType)
	{
		return classType switch
		{
			HeroClassType.None => UIAPI.GetText(1000018), 
			HeroClassType.Tank => UIAPI.GetText(1000069), 
			HeroClassType.DPS => UIAPI.GetText(1000118), 
			HeroClassType.Support => UIAPI.GetText(1000119), 
			_ => "", 
		};
	}

	public static string GetHeroClassEnName(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.None => "all", 
			HeroClassType.Tank => "tank", 
			HeroClassType.DPS => "attack", 
			HeroClassType.Support => "assistant", 
			_ => "", 
		};
	}

	public static string GetHeroElementName(HeroElementType elementType)
	{
		return elementType switch
		{
			HeroElementType.Physical => UIAPI.GetText(1000120), 
			HeroElementType.Magic => UIAPI.GetText(1000121), 
			HeroElementType.Ice => UIAPI.GetText(1000122), 
			HeroElementType.Fire => UIAPI.GetText(1000123), 
			HeroElementType.Electricity => UIAPI.GetText(1000124), 
			_ => "", 
		};
	}

	public static string GetHeroClassIconBright(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.None => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_8.png", 
			HeroClassType.Tank => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_2.png", 
			HeroClassType.DPS => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_4.png", 
			HeroClassType.Support => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_6.png", 
			_ => null, 
		};
	}

	public static string GetHeroClassIconDark(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.None => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_7.png", 
			HeroClassType.Tank => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_1.png", 
			HeroClassType.DPS => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_3.png", 
			HeroClassType.Support => "Res/05_Images/Sprite/UIHeroList/HeroInfo_LeftToggle_5.png", 
			_ => null, 
		};
	}

	public static (string, string) GetHeroCellBgByBigStar(int heroBigStar)
	{
		return heroBigStar switch
		{
			1 => ("Res/05_Images/Sprite/UIHeroList/HeroList_Frame_1.png", "Res/05_Images/Sprite/UIHeroList/HeroList_Quality_01.png"), 
			2 => ("Res/05_Images/Sprite/UIHeroList/HeroList_Frame_1.png", "Res/05_Images/Sprite/UIHeroList/HeroList_Quality_02.png"), 
			3 => ("Res/05_Images/Sprite/UIHeroList/HeroList_Frame_1.png", "Res/05_Images/Sprite/UIHeroList/HeroList_Quality_03.png"), 
			4 => ("Res/05_Images/Sprite/UIHeroList/HeroList_Frame_2.png", "Res/05_Images/Sprite/UIHeroList/HeroList_Quality_04.png"), 
			5 => ("Res/05_Images/Sprite/UIHeroList/HeroList_Frame_2.png", "Res/05_Images/Sprite/UIHeroList/HeroList_Quality_05.png"), 
			_ => (null, null), 
		};
	}

	public static (string, string) GetHeroSmallCellBgByBigStar(int heroBigStar)
	{
		return heroBigStar switch
		{
			1 => ("Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_Bg01.png", "Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_1.png"), 
			2 => ("Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_Bg01.png", "Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_2.png"), 
			3 => ("Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_Bg01.png", "Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_3.png"), 
			4 => ("Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_Bg02.png", "Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_4.png"), 
			5 => ("Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_Bg02.png", "Res/05_Images/Sprite/ComQualityImage/Icon_HeroQuality_5.png"), 
			_ => (null, null), 
		};
	}

	public static string GetHeroSortTypeName(HeroSortType sortType)
	{
		return sortType switch
		{
			HeroSortType.FightPower => UIAPI.GetText(1000125), 
			HeroSortType.Level => UIAPI.GetText(1000067), 
			HeroSortType.Star => UIAPI.GetText(1000066), 
			_ => "", 
		};
	}
}
