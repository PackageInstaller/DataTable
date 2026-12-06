using System.Collections.Generic;
using System.Text;

public static class ACIECFNPBJD
{
	private static readonly Dictionary<char, char> DDFIDIIGCNJ = new Dictionary<char, char>(1024);

	private static readonly StringBuilder AKOADFODKHH = new StringBuilder(256);

	private static bool LCKPHHKFBAH(char EPCMFJADIGC)
	{
		if (!char.IsPunctuation(EPCMFJADIGC) && !char.IsSymbol(EPCMFJADIGC) && (EPCMFJADIGC < '\u2000' || EPCMFJADIGC > '\u206f') && (EPCMFJADIGC < '\u3000' || EPCMFJADIGC > '〿'))
		{
			if (EPCMFJADIGC >= '\uff00')
			{
				return EPCMFJADIGC <= '\uffef';
			}
			return false;
		}
		return true;
	}

	private static char KLGEJIDIBDA(char EPCMFJADIGC, string NAHIIKEFHGE, int ILPAPLLGIEP)
	{
		if (DDFIDIIGCNJ.TryGetValue(EPCMFJADIGC, out var value))
		{
			return value;
		}
		int index = ((EPCMFJADIGC < '\0') ? (0 - EPCMFJADIGC) : EPCMFJADIGC) % ILPAPLLGIEP;
		char c = NAHIIKEFHGE.get_Chars(index);
		if (DDFIDIIGCNJ.Count < 10000)
		{
			DDFIDIIGCNJ.set_Item(EPCMFJADIGC, c);
		}
		return c;
	}

	public static string NKABGDJGNBC(string PGHJODDHEID, string NAHIIKEFHGE = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz")
	{
		if (string.IsNullOrEmpty(PGHJODDHEID))
		{
			return PGHJODDHEID;
		}
		if (string.IsNullOrEmpty(NAHIIKEFHGE))
		{
			NAHIIKEFHGE = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
		}
		int length = NAHIIKEFHGE.Length;
		if (length == 0)
		{
			return PGHJODDHEID;
		}
		StringBuilder aKOADFODKHH = AKOADFODKHH;
		aKOADFODKHH.Clear();
		if (aKOADFODKHH.Capacity < PGHJODDHEID.Length)
		{
			aKOADFODKHH.Capacity = PGHJODDHEID.Length;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < PGHJODDHEID.Length; i++)
		{
			char c = PGHJODDHEID.get_Chars(i);
			switch (c)
			{
			case '<':
				flag = true;
				aKOADFODKHH.Append(c);
				continue;
			case '>':
				flag = false;
				aKOADFODKHH.Append(c);
				continue;
			}
			if (flag)
			{
				aKOADFODKHH.Append(c);
				continue;
			}
			if (flag2)
			{
				if (c == '}')
				{
					flag2 = false;
					aKOADFODKHH.Append(c);
				}
				else
				{
					aKOADFODKHH.Append(c);
				}
				continue;
			}
			if (c == '{')
			{
				if (i + 1 < PGHJODDHEID.Length && char.IsDigit(PGHJODDHEID.get_Chars(i + 1)))
				{
					flag2 = true;
					aKOADFODKHH.Append(c);
					continue;
				}
				bool flag3 = false;
				for (int j = 0; j < length; j++)
				{
					if (NAHIIKEFHGE.get_Chars(j) == c)
					{
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					aKOADFODKHH.Append(c);
					continue;
				}
				if (LCKPHHKFBAH(c))
				{
					aKOADFODKHH.Append(c);
					continue;
				}
				char value = KLGEJIDIBDA(c, NAHIIKEFHGE, length);
				aKOADFODKHH.Append(value);
				continue;
			}
			bool flag4 = false;
			for (int k = 0; k < length; k++)
			{
				if (NAHIIKEFHGE.get_Chars(k) == c)
				{
					flag4 = true;
					break;
				}
			}
			if (flag4)
			{
				aKOADFODKHH.Append(c);
				continue;
			}
			if (LCKPHHKFBAH(c))
			{
				aKOADFODKHH.Append(c);
				continue;
			}
			char value2 = KLGEJIDIBDA(c, NAHIIKEFHGE, length);
			aKOADFODKHH.Append(value2);
		}
		return aKOADFODKHH.ToString();
	}
}
