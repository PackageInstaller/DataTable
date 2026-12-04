using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class APIUIFormationPopup
{
	public static string GetLvStr(int level, int maxLevel)
	{
		if (level < 10)
		{
			return $"0{level}";
		}
		return $"{level}";
	}

	public static string GetHeroClassIconBright(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.None => "Res/05_Images/Sprite/ComImage/Popup_Icon_08.png", 
			HeroClassType.Tank => "Res/05_Images/Sprite/ComImage/Popup_Icon_06.png", 
			HeroClassType.DPS => "Res/05_Images/Sprite/ComImage/Popup_Icon_04.png", 
			HeroClassType.Support => "Res/05_Images/Sprite/ComImage/Popup_Icon_02.png", 
			_ => null, 
		};
	}

	public static string GetHeroClassIconDark(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.None => "Res/05_Images/Sprite/ComImage/Popup_Icon_07.png", 
			HeroClassType.Tank => "Res/05_Images/Sprite/ComImage/Popup_Icon_05.png", 
			HeroClassType.DPS => "Res/05_Images/Sprite/ComImage/Popup_Icon_03.png", 
			HeroClassType.Support => "Res/05_Images/Sprite/ComImage/Popup_Icon_01.png", 
			_ => null, 
		};
	}

	public static string GetHeroElementTypeIcon(HeroElementType elementType)
	{
		return elementType switch
		{
			HeroElementType.Physical => "Res/05_Images/Sprite/Icon_Type/FormationType_01.png", 
			HeroElementType.Magic => "Res/05_Images/Sprite/Icon_Type/FormationType_02.png", 
			HeroElementType.Ice => "Res/05_Images/Sprite/Icon_Type/FormationType_03.png", 
			HeroElementType.Fire => "Res/05_Images/Sprite/Icon_Type/FormationType_04.png", 
			HeroElementType.Electricity => "Res/05_Images/Sprite/Icon_Type/FormationType_05.png", 
			_ => null, 
		};
	}

	public static string GetFormationCellQualityImgByBigStar(int heroBigStar)
	{
		return heroBigStar switch
		{
			1 => "Res/05_Images/Sprite/UIFormation/Formation_Quality_01.png", 
			2 => "Res/05_Images/Sprite/UIFormation/Formation_Quality_02.png", 
			3 => "Res/05_Images/Sprite/UIFormation/Formation_Quality_03.png", 
			4 => "Res/05_Images/Sprite/UIFormation/Formation_Quality_04.png", 
			5 => "Res/05_Images/Sprite/UIFormation/Formation_Quality_05.png", 
			_ => null, 
		};
	}
}
