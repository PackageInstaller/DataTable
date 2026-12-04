using System;

namespace IQIGame.Onigao.GamePlay;

public class APIUIPlayerProfileCardEdit
{
	public static string GetPlayerLvText(int lv)
	{
		return $"{lv}";
	}

	public static string GetPlayerExpText(int exp, int maxExp)
	{
		return $"{exp}/{maxExp}";
	}

	public static string GetCollectHeros(int haveCount, int maxCount)
	{
		return $"{haveCount}<color=#6a6a6a>/{maxCount}</color>";
	}

	public static string ShowBirthTime(DateTime birthDayDate)
	{
		return birthDayDate.ToString(UIAPI.GetText(1000193));
	}

	public static string ShowCreateTime(DateTime createDate)
	{
		return createDate.ToString("yyyy/MM/dd");
	}

	public static string ShowWorldBossHighRank(int type, int value)
	{
		return type switch
		{
			1 => value.ToString(), 
			2 => $"{value}%", 
			_ => "--", 
		};
	}
}
