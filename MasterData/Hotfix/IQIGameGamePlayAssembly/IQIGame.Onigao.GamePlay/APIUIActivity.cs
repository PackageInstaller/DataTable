using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class APIUIActivity
{
	public static List<int> assetBarItems = new List<int> { 1, 2, 3, 4 };

	private static readonly string[] dayPath = new string[7] { "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_01.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_02.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_03.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_04.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_05.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_06.png", "Res/05_Images/Sprite/Activity/SignInEvent_Test/HundredDay_Num_07.png" };

	public static string GetOpEventGachaPoolFreeDraw()
	{
		return UIAPI.GetText(1000020);
	}

	public static string GetOpEventGachaPoolTime(DateTime startTime, DateTime endTime, DateTime closeTime)
	{
		return string.Format(UIAPI.GetText(1000021), startTime.ToString("yyyy-MM-dd HH:mm:ss"), endTime.ToString("yyyy-MM-dd HH:mm:ss"), closeTime.ToString("yyyy-MM-dd HH:mm:ss"));
	}

	public static string GetOpEventDailySignInTime(DateTime startTime, DateTime endTime, DateTime closeTime)
	{
		return string.Format(UIAPI.GetText(1000022), endTime.ToString("yyyy-MM-dd HH:mm:ss"));
	}

	public static string GetOpEventDailySignInDayPath(int index)
	{
		if (index >= dayPath.Length || index < 0)
		{
			LogGame.LogError(string.Format(UIAPI.GetText(1000023), index));
			index = 0;
		}
		return dayPath[index];
	}
}
