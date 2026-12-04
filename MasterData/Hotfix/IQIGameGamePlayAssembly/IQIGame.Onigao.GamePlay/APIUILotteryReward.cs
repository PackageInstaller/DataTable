namespace IQIGame.Onigao.GamePlay;

public static class APIUILotteryReward
{
	public const float SwitchCD = 1f;

	public static string GetDefaultHeroSubName()
	{
		return UIAPI.GetText(1000135);
	}

	public static string GetBackground(int quality, bool isHero)
	{
		return (isHero ? (quality + 2) : quality) switch
		{
			5 => "Res/05_Images/Texture/UILotteryShow/UILotteryShow_04.png", 
			4 => "Res/05_Images/Texture/UILotteryShow/UILotteryShow_03.png", 
			3 => "Res/05_Images/Texture/UILotteryShow/UILotteryShow_02.png", 
			_ => "Res/05_Images/Texture/UILotteryShow/UILotteryShow_01.png", 
		};
	}

	public static string GetHeroQualityBar(int quality)
	{
		return quality switch
		{
			3 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_HeroQuality03.png", 
			2 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_HeroQuality02.png", 
			_ => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_HeroQuality01.png", 
		};
	}

	public static string GetEquipQualityIcon(int quality)
	{
		return quality switch
		{
			5 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipQuality04.png", 
			4 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipQuality03.png", 
			3 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipQuality02.png", 
			_ => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipQuality01.png", 
		};
	}

	public static string GetEquipQualityIcon2(int quality)
	{
		return quality switch
		{
			5 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipRare04.png", 
			4 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipRare03.png", 
			3 => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipRare02.png", 
			_ => "Res/05_Images/Sprite/UIlottery/UILotteryShow/UILotteryShow_EquipRare01.png", 
		};
	}
}
