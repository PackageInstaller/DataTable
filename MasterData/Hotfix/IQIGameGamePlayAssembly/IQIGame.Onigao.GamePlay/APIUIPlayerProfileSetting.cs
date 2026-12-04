using System;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIPlayerProfileSetting
{
	public static readonly int Notice_HeroSlotsFull = 20157;

	public static readonly int Notice_CoptyGuid = 20160;

	public static readonly int NoticeCid_RemoveLastKanbanGirl = 20115;

	public static readonly int DefaultBirthTime = 20000101;

	public static readonly int Default_PhoneBackground = 1001;

	public static readonly int Default_kanban = 10020101;

	public static readonly float MaxDelayTime = 0.3f;

	public static string NoSetBirthTime()
	{
		return UIAPI.GetText(1000194);
	}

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
		return $"{haveCount}<color=#ffffff>/{maxCount}</color>";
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
