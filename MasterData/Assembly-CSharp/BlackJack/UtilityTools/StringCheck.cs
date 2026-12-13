namespace BlackJack.UtilityTools;

public class StringCheck
{
	public static bool IsStringLegal(string _1)
	{
		for (int i = 0; i < _1.Length; i++)
		{
			char c = _1.get_Chars(i);
			if (!IsDigitChar(c) && !IsEnglishChar(c) && !IsChineseChar(c) && !IsJapaneseChar(c))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsDigitChar(char _1)
	{
		if (_1 >= '0')
		{
			return _1 <= '9';
		}
		return false;
	}

	public static bool IsEnglishChar(char _1)
	{
		if (_1 < 'A' || _1 > 'Z')
		{
			if (_1 >= 'a')
			{
				return _1 <= 'z';
			}
			return false;
		}
		return true;
	}

	public static bool IsChineseChar(char _1)
	{
		if (_1 >= '一')
		{
			return _1 <= '龥';
		}
		return false;
	}

	public static bool IsJapaneseChar(char _1)
	{
		if (_1 < '\u3040' || _1 > 'ゟ')
		{
			if (_1 >= '゠')
			{
				return _1 <= 'ヿ';
			}
			return false;
		}
		return true;
	}
}
