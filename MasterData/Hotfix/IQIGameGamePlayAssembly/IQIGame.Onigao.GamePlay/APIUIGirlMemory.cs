namespace IQIGame.Onigao.GamePlay;

public class APIUIGirlMemory
{
	public static string GetPageTurningButtonSpritePath(int soulid)
	{
		return soulid switch
		{
			1004 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_14.png", 
			1012 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_14_1012.png", 
			_ => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_14.png", 
		};
	}

	public static string GetBtnGiftSpritePath(int soulid)
	{
		return soulid switch
		{
			1004 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_01.png", 
			1012 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_01.png", 
			_ => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_01.png", 
		};
	}

	public static string GetPlayVideoSpritePath(int soulid)
	{
		return soulid switch
		{
			1004 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_15.png", 
			1012 => "Res/05_Images/Sprite/UIGirlMemory/MemoryBookPage/1012/Des_Common/play.png", 
			_ => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_15.png", 
		};
	}

	public static string GetPlayBookSpritePath(int soulid)
	{
		return soulid switch
		{
			1004 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_15.png", 
			1012 => "Res/05_Images/Sprite/UIGirlMemory/MemoryBookPage/1012/Des_Common/play.png", 
			_ => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_15.png", 
		};
	}

	public static string GetStopBookSpritePath(int soulid)
	{
		return soulid switch
		{
			1004 => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_16.png", 
			1012 => "Res/05_Images/Sprite/UIGirlMemory/MemoryBookPage/1012/Des_Common/pause.png", 
			_ => "Res/05_Images/Sprite/UIGirl/UIGirlMemory_16.png", 
		};
	}
}
