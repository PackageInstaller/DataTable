namespace BlackJack.ProjectU.Utility;

public class StringFormatUtil
{
	public static string ConvertCountToUnitString(long p1, DigitFormatUtil.DigitFormatType p2 = DigitFormatUtil.DigitFormatType.None)
	{
		return DigitFormatUtil.GetDigitFormatResult(p2, ref p1);
	}

	public static string GetItemCountStringWithColor(int p1, int p2, DigitFormatUtil.DigitFormatType p3 = DigitFormatUtil.DigitFormatType.None)
	{
		if (p2 < p1)
		{
			return $"<color=#EC673EFF>{ConvertCountToUnitString(p2, p3)}</color>/{ConvertCountToUnitString(p1, p3)}";
		}
		return $"<color=white>{ConvertCountToUnitString(p2, p3)}</color>/{ConvertCountToUnitString(p1, p3)}";
	}

	public static string GetStringWithCarriageReturn(string p1)
	{
		string text = "&";
		if (p1.Contains(text))
		{
			p1 = p1.Replace(text, "\n");
		}
		return p1;
	}
}
