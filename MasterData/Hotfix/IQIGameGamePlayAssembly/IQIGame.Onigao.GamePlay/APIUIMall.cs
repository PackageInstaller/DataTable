using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIMall
{
	public static string RechargeTitle = "￥";

	public static string ItemNumStyle = "x{0}";

	public static string Free => UIAPI.GetText(1000020);

	public static string MonthCardUnLockDesc => UIAPI.GetText(1000138);

	public static string GetMallMainTypeTabName(MallOriginalType originalType, int mainType)
	{
		if (originalType == MallOriginalType.Mall)
		{
			return GetNormalMallMainTypeTabName(mainType);
		}
		return "";
	}

	private static string GetNormalMallMainTypeTabName(int mainType)
	{
		return ((MallNormalMainType)mainType) switch
		{
			MallNormalMainType.MallActive => UIAPI.GetText(1000139), 
			MallNormalMainType.MonthCard => UIAPI.GetText(1000140), 
			MallNormalMainType.Recharge => UIAPI.GetText(1000141), 
			MallNormalMainType.MallNormal => UIAPI.GetText(1000142), 
			_ => "", 
		};
	}

	public static string GetMallItemTagName(MallItemTag mallItemTag)
	{
		return mallItemTag switch
		{
			MallItemTag.Discount => UIAPI.GetText(1000143), 
			MallItemTag.Hot => UIAPI.GetText(1000144), 
			MallItemTag.New => UIAPI.GetText(1000145), 
			MallItemTag.TimeLimit => UIAPI.GetText(1000146), 
			_ => "", 
		};
	}

	public static string GetStrMallLimitBuyCount(MallLimitBuyCountType limitType, int limitCount, int count)
	{
		return limitType switch
		{
			MallLimitBuyCountType.Day => string.Format(UIAPI.GetText(1000147), count, limitCount), 
			MallLimitBuyCountType.Life => string.Format(UIAPI.GetText(1000148), count, limitCount), 
			MallLimitBuyCountType.Weekly => string.Format(UIAPI.GetText(1000149), count, limitCount), 
			MallLimitBuyCountType.Month => string.Format(UIAPI.GetText(1000150), count, limitCount), 
			_ => "", 
		};
	}

	public static string GetImgQualityLinePath(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/UIMall/Quality_Line_01.png", 
			2 => "Res/05_Images/Sprite/UIMall/Quality_Line_02.png", 
			3 => "Res/05_Images/Sprite/UIMall/Quality_Line_03.png", 
			4 => "Res/05_Images/Sprite/UIMall/Quality_Line_04.png", 
			5 => "Res/05_Images/Sprite/UIMall/Quality_Line_05.png", 
			_ => "Res/05_Images/Sprite/UIMall/Quality_Line_01.png", 
		};
	}

	public static string GetMailItemTagIconPath(int tag)
	{
		return tag switch
		{
			1 => "Res/05_Images/Sprite/UIMall/MallUI_Image_1.png", 
			2 => "Res/05_Images/Sprite/UIMall/MallUI_Image_2.png", 
			3 => "Res/05_Images/Sprite/UIMall/MallUI_Image_3.png", 
			4 => "Res/05_Images/Sprite/UIMall/MallUI_Image_4.png", 
			_ => "Res/05_Images/Sprite/UIMall/MallUI_Image_1.png", 
		};
	}
}
