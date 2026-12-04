namespace IQIGame.Onigao.GamePlay;

public static class APIUIEquipInfo
{
	public static string GetTabIconPath(bool isOn, int tabIndex)
	{
		if (isOn)
		{
			return tabIndex switch
			{
				0 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle02_02.png", 
				1 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
				2 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
				3 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
				4 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
				5 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
				_ => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_02.png", 
			};
		}
		return tabIndex switch
		{
			0 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle02_01.png", 
			1 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
			2 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
			3 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
			4 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
			5 => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
			_ => "Res/05_Images/Sprite/ComImage/ComImage_Toggle01_01.png", 
		};
	}
}
