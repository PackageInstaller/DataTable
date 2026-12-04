using System;
using System.Collections.Generic;
using System.Linq;

namespace IQIGame.Onigao.GamePlay;

public class APIUIActivitySign
{
	private const string playerBirthdayNumberSpriteRoot = "Res/05_Images/Sprite/ActivitySign/ActivitySignNum/PlayerBirth/Player_Num_";

	private static string[] _localizedMonths;

	private static Dictionary<DayOfWeek, string> _localizedDayOfWeek;

	public static List<int> assetBarItems = new List<int> { 120 };

	private static string[] months
	{
		get
		{
			string[] array = _localizedMonths;
			if (array == null)
			{
				array = new string[12]
				{
					UIAPI.GetText(1000024),
					UIAPI.GetText(1000025),
					UIAPI.GetText(1000026),
					UIAPI.GetText(1000027),
					UIAPI.GetText(1000028),
					UIAPI.GetText(1000029),
					UIAPI.GetText(1000030),
					UIAPI.GetText(1000031),
					UIAPI.GetText(1000032),
					UIAPI.GetText(1000033),
					UIAPI.GetText(1000034),
					UIAPI.GetText(1000035)
				};
				_localizedMonths = array;
			}
			return array;
		}
	}

	private static Dictionary<DayOfWeek, string> _dayOfWeek
	{
		get
		{
			Dictionary<DayOfWeek, string> dictionary = _localizedDayOfWeek;
			if (dictionary == null)
			{
				dictionary = new Dictionary<DayOfWeek, string>
				{
					{
						DayOfWeek.Monday,
						UIAPI.GetText(1000024)
					},
					{
						DayOfWeek.Tuesday,
						UIAPI.GetText(1000025)
					},
					{
						DayOfWeek.Wednesday,
						UIAPI.GetText(1000026)
					},
					{
						DayOfWeek.Thursday,
						UIAPI.GetText(1000027)
					},
					{
						DayOfWeek.Friday,
						UIAPI.GetText(1000028)
					},
					{
						DayOfWeek.Saturday,
						UIAPI.GetText(1000029)
					},
					{
						DayOfWeek.Sunday,
						UIAPI.GetText(1000036)
					}
				};
				_localizedDayOfWeek = dictionary;
			}
			return dictionary;
		}
	}

	public static List<DayOfWeek> GetDayOfWeekList()
	{
		return _dayOfWeek.Keys.ToList();
	}

	public static string GetDayOfWeekTitle(DayOfWeek dayOfWeek)
	{
		if (!_dayOfWeek.TryGetValue(dayOfWeek, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public static string GetRewardNum(int num)
	{
		return $"x{num}";
	}

	public static string GetShowDay(DateTime dateTime)
	{
		return dateTime.ToString("dd");
	}

	public static string GetShowYearAndMoteh(DateTime dateTime)
	{
		int year = dateTime.Year;
		int month = dateTime.Month;
		return $"{month}/\n{year}";
	}

	public static string GetPlayerBirthdayNumberSpritePath(int number)
	{
		return "Res/05_Images/Sprite/ActivitySign/ActivitySignNum/PlayerBirth/Player_Num_" + number + ".png";
	}

	public static string GetShowMonth(DateTime dateTime)
	{
		int month = dateTime.Month;
		return string.Format(UIAPI.GetText(1000037), months[month - 1]);
	}

	public static string GetShowSignInTotalDays(int num)
	{
		return string.Format(UIAPI.GetText(1000038), num);
	}

	public static string GetContinuouslySignNum(int num)
	{
		return string.Format(UIAPI.GetText(1000039), num);
	}
}
