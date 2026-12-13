namespace BlackJack.ProjectU.Utility;

public class StringFormatUtil
{
	public static string ConvertCountToUnitString(long _1, DigitFormatUtil.DigitFormatType _1 = DigitFormatUtil.DigitFormatType.None)
	{
		return DigitFormatUtil.GetDigitFormatResult(_1, ref _1);
	}

	public static string GetItemCountStringWithColor(int _1, int _1, DigitFormatUtil.DigitFormatType _1 = DigitFormatUtil.DigitFormatType.None)
	{
		if (_1 < _1)
		{
			return $"<color=#EC673EFF>{ConvertCountToUnitString(_1, _1)}</color>/{ConvertCountToUnitString(_1, _1)}";
		}
		return $"<color=white>{ConvertCountToUnitString(_1, _1)}</color>/{ConvertCountToUnitString(_1, _1)}";
	}

	public static string GetStringWithCarriageReturn(string _1)
	{
		string text = "&";
		if (_1.Contains(text))
		{
			_1 = _1.Replace(text, "\n");
		}
		return _1;
	}
}
