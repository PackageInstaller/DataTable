namespace IQIGame.Onigao.GamePlay;

public class APIUILotteryTips
{
	public static string GetCategoryName(UILotteryTips.Category category)
	{
		return category switch
		{
			UILotteryTips.Category.Up => "Up", 
			UILotteryTips.Category.Hero => UIAPI.GetText(1000136), 
			UILotteryTips.Category.Equip => UIAPI.GetText(1000133), 
			_ => string.Empty, 
		};
	}

	public static string GetItemQualityBg(int quality, bool isHero)
	{
		if (isHero)
		{
			return quality switch
			{
				3 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_5.png", 
				2 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_4.png", 
				_ => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_3.png", 
			};
		}
		return quality switch
		{
			5 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_5.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_4.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_3.png", 
			2 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_2.png", 
			_ => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_1.png", 
		};
	}
}
