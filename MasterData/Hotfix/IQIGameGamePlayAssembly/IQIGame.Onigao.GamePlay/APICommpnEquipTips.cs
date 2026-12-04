namespace IQIGame.Onigao.GamePlay;

public class APICommpnEquipTips
{
	public static string GetTipTopQualityBar(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_01.png", 
			2 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_02.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_03.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_04.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Equip_PopQuality_05.png", 
			_ => null, 
		};
	}
}
