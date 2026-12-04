using System;

namespace IQIGame.Onigao.GamePlay;

public class APIUITrial
{
	public static string GetOpEventWorldBossTime(DateTime startTime, DateTime endTime, DateTime closeTime)
	{
		return string.Format(UIAPI.GetText(1000227), endTime.ToString("yyyy-MM-dd HH:mm:ss"));
	}
}
