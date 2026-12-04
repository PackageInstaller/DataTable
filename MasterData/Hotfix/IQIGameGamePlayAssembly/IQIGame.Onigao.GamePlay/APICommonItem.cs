namespace IQIGame.Onigao.GamePlay;

public static class APICommonItem
{
	public static string GetItemCellQualityIcon(int quality)
	{
		return quality switch
		{
			2 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_2.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_3.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_4.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_5.png", 
			_ => "Res/05_Images/Sprite/ComQualityImage/Icon_Quality_1.png", 
		};
	}

	public static string GetItemCellEquipType(int type)
	{
		return type switch
		{
			2 => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_02.png", 
			3 => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_03.png", 
			_ => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_01.png", 
		};
	}

	public static string GetItemTipQualityBgPath(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_01.png", 
			2 => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_02.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_03.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_04.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_05.png", 
			_ => "Res/05_Images/Sprite/ComQualityImage/Item_TipQuality_01.png", 
		};
	}

	public static string GetItemEquipQualityIcon(int quality)
	{
		return quality switch
		{
			2 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_02.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_03.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_04.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_05.png", 
			_ => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_01.png", 
		};
	}
}
