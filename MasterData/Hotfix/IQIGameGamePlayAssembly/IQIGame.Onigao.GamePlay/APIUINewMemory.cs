namespace IQIGame.Onigao.GamePlay;

public static class APIUINewMemory
{
	public static string StartChapter_Quest => UIAPI.GetText(1000174);

	public static string CompleteChapter_Quest => UIAPI.GetText(1000175);

	public static string StartChapter_Story => UIAPI.GetText(1000176);

	public static string GetChapterCondition_LastChapter(string lastName)
	{
		return string.Format(UIAPI.GetText(1000170), lastName);
	}

	public static string GetChapterCondition_AnyHeroLevel(string soulName, int level)
	{
		return string.Format(UIAPI.GetText(1000171), soulName, level);
	}

	public static string GetChapterCondition_HeroLevel(string heroName, int level)
	{
		return string.Format(UIAPI.GetText(1000172), heroName, level);
	}

	public static string GetChapterCondition_FavorLevel(int level)
	{
		return string.Format(UIAPI.GetText(1000173), level);
	}

	public static string GetChapterIndexText(int index)
	{
		return index switch
		{
			1 => "01", 
			2 => "02", 
			3 => "03", 
			4 => "04", 
			5 => "05", 
			6 => "06", 
			_ => index.ToString("00"), 
		};
	}
}
