namespace BlackJack.UtilityTools;

public class StringCheck
{
	public static bool IsStringLegal(string p1)
	{
		for (int i = 0; i < p1.Length; i++)
		{
			char p2 = p1.get_Chars(i);
			if (!IsDigitChar(p2) && !IsEnglishChar(p2) && !IsChineseChar(p2) && !IsJapaneseChar(p2))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsDigitChar(char p1)
	{
		if (p1 >= '0')
		{
			return p1 <= '9';
		}
		return false;
	}

	public static bool IsEnglishChar(char p1)
	{
		if (p1 < 'A' || p1 > 'Z')
		{
			if (p1 >= 'a')
			{
				return p1 <= 'z';
			}
			return false;
		}
		return true;
	}

	public static bool IsChineseChar(char p1)
	{
		if (p1 >= '一')
		{
			return p1 <= '龥';
		}
		return false;
	}

	public static bool IsJapaneseChar(char p1)
	{
		if (p1 < '\u3040' || p1 > 'ゟ')
		{
			if (p1 >= '゠')
			{
				return p1 <= 'ヿ';
			}
			return false;
		}
		return true;
	}
}
