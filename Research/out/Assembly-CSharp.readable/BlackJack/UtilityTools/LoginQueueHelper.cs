using System;

namespace BlackJack.UtilityTools;

public class LoginQueueHelper
{
	public static string MakeUrlSign(string p1, string p2, string p3, string p4)
	{
		return $"{p1}|{p2}|{p3}|{p4}";
	}

	public static string GetTimeStrFromExpiredTime(DateTime p1)
	{
		return p1.ToString("yyyy-MM-dd-HH-mm-ss");
	}
}
