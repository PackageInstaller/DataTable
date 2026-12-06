using System;
using System.Text;
using Google.Protobuf.Collections;
using LogEngine;

public static class GJGPDDAFGEK
{
	private static StringBuilder NLPHAFMBOPM = new StringBuilder();

	public static T[][] GMAMFJLPGLD<T>(int MBGNAOPMGKG, int IJJOKMHFOKD)
	{
		T[][] array = new T[MBGNAOPMGKG][];
		for (int i = 0; i < MBGNAOPMGKG; i++)
		{
			array[i] = new T[IJJOKMHFOKD];
		}
		return array;
	}

	public static string LLGLLCJHIPL(int IPHIGCPAMGO)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(IPHIGCPAMGO);
		string MJJGDDEEIML = text;
		try
		{
			LKPIHHKNLOL(IPHIGCPAMGO, ref MJJGDDEEIML);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			MJJGDDEEIML = text;
		}
		return MJJGDDEEIML;
	}

	public static bool JKLDDACAEPH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static string LKPIHHKNLOL(int IPHIGCPAMGO, ref string MJJGDDEEIML, string HHENFOPAKGD = "")
	{
		if (string.IsNullOrEmpty(MJJGDDEEIML))
		{
			return MJJGDDEEIML;
		}
		KOAJEBHJKIH dataById = LKPKEOCIFAI.EACHBCCOMBO.GetDataById(IPHIGCPAMGO, ignoreEmpty: true);
		if (dataById == null)
		{
			return MJJGDDEEIML;
		}
		RepeatedField<string> repeatedField = dataById.MJKMAELMABP;
		int? num = repeatedField?.Length;
		ReadOnlySpan<char> readOnlySpan = MJJGDDEEIML;
		NLPHAFMBOPM.Clear();
		int num2 = 0;
		try
		{
			while (num2 < readOnlySpan.Length)
			{
				if (readOnlySpan.get_Item(num2) == '[' && num2 + 6 <= readOnlySpan.Length)
				{
					int num3 = num2 + 1;
					if (num3 + 3 <= readOnlySpan.Length && readOnlySpan.get_Item(num3) == 'V' && readOnlySpan.get_Item(num3 + 1) == 'A' && readOnlySpan.get_Item(num3 + 2) == 'L')
					{
						num3 += 3;
						int num4 = 0;
						int num5 = num3;
						for (; num3 < readOnlySpan.Length && (uint)(readOnlySpan.get_Item(num3) - 48) <= 9u; num3++)
						{
							int num6 = readOnlySpan.get_Item(num3) - 48;
							if (num4 > (int.MaxValue - num6) / 10)
							{
								break;
							}
							num4 = num4 * 10 + num6;
						}
						if (num3 > num5 && num3 < readOnlySpan.Length && readOnlySpan.get_Item(num3) == ']')
						{
							string value = HHENFOPAKGD ?? string.Empty;
							if (num4 >= 1 && num4 <= num)
							{
								string text = repeatedField[num4 - 1];
								if (!string.IsNullOrEmpty(text))
								{
									value = text;
								}
							}
							NLPHAFMBOPM.Append(value);
							num2 = num3 + 1;
							continue;
						}
					}
				}
				NLPHAFMBOPM.Append(readOnlySpan.get_Item(num2));
				num2++;
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		MJJGDDEEIML = NLPHAFMBOPM.ToString();
		return MJJGDDEEIML;
	}
}
