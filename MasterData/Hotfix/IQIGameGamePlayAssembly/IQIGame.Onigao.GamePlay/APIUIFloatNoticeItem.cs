namespace IQIGame.Onigao.GamePlay;

public static class APIUIFloatNoticeItem
{
	public static string GetQualityBgPath(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_01.png", 
			2 => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_02.png", 
			3 => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_03.png", 
			4 => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_04.png", 
			5 => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_05.png", 
			_ => "Res/05_Images/Sprite/ComFrame/FloatItemNoticeUI_Quality_01.png", 
		};
	}
}
