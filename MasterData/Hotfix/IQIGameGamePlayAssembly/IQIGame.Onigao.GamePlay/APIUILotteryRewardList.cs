namespace IQIGame.Onigao.GamePlay;

public static class APIUILotteryRewardList
{
	public const float ItemAnimDelay = 0.08f;

	public const float ItemAnimDuration = 0.2f;

	public static string GetRewardCountText(int count)
	{
		return $"x{count}";
	}

	public static string GetQualityIcon(int quality, bool isHero)
	{
		if (isHero)
		{
			return quality switch
			{
				3 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Role01.png", 
				2 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Role02.png", 
				_ => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Role03.png", 
			};
		}
		return quality switch
		{
			5 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Equip01.png", 
			4 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Equip02.png", 
			3 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Equip03.png", 
			_ => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_Equip04.png", 
		};
	}

	public static string GetQualityBg(int quality, bool isHero)
	{
		if (isHero)
		{
			return quality switch
			{
				3 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_RoleBG01.png", 
				2 => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_RoleBG02.png", 
				_ => "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_RoleBG03.png", 
			};
		}
		return "Res/05_Images/Sprite/UIlottery/UILotteryRewardList/UILotteryRewardList_EquipBG.png";
	}

	public static string GetQualityEffect(int quality, bool isHero)
	{
		if (isHero)
		{
			return quality switch
			{
				3 => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_jiaose_jin.prefab", 
				2 => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_jiaose_zi.prefab", 
				_ => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_jiaose_lan.prefab", 
			};
		}
		return quality switch
		{
			5 => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_yunling_jin.prefab", 
			4 => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_yunling_zi.prefab", 
			3 => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_yunling_lan.prefab", 
			_ => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UILotteryRewardList_yunling_lv.prefab", 
		};
	}
}
