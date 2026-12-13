using System;

namespace BlackJack.UtilityTools;

public class LoginQueueHelper
{
	public static string MakeUrlSign(string _1, string _1, string _1, string _1)
	{
		return $"{_1}|{_1}|{_1}|{_1}";
	}

	public static string GetTimeStrFromExpiredTime(DateTime _1)
	{
		return _1.ToString("yyyy-MM-dd-HH-mm-ss");
	}
}
