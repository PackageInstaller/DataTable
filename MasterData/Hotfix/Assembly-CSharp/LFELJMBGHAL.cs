using System;
using System.Text;
using UnityEngine;

public static class LFELJMBGHAL
{
	public static Vector2 CKDNMEGLJNI(string EFAOABPGIJN, Vector2 ILCDJPJKMIA)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return ILCDJPJKMIA;
		}
		Vector2 GKJIFONJBBI = ILCDJPJKMIA;
		if (JOEMPAMKFGD.LMJJHDPMPHD(EFAOABPGIJN, out var AANCOLACKNB))
		{
			return Vector2.one * AANCOLACKNB;
		}
		if (MFEJHOKNFGF(EFAOABPGIJN, GKJIFONJBBI, out GKJIFONJBBI))
		{
			return GKJIFONJBBI;
		}
		throw new Exception("Parse Scale2D Error " + EFAOABPGIJN);
	}

	public static bool MFEJHOKNFGF(string EFAOABPGIJN, Vector2 ILCDJPJKMIA, out Vector2 GKJIFONJBBI)
	{
		GKJIFONJBBI = ILCDJPJKMIA;
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return false;
		}
		bool result = false;
		char[] separator = new char[1] { ' ' };
		string[] array = EFAOABPGIJN.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			char[] separator2 = new char[1] { '=' };
			string[] array2 = text.Split(separator2, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 2)
			{
				string text2 = array2[0];
				if (!(text2 == "x"))
				{
					if (!(text2 == "y"))
					{
						return false;
					}
					if (!JOEMPAMKFGD.LMJJHDPMPHD(array2[1], out GKJIFONJBBI.y))
					{
						return false;
					}
					result = true;
				}
				else
				{
					if (!JOEMPAMKFGD.LMJJHDPMPHD(array2[1], out GKJIFONJBBI.x))
					{
						return false;
					}
					result = true;
				}
				continue;
			}
			return false;
		}
		return result;
	}

	public static int NFLFLHHJKBI(string EFAOABPGIJN, int CONEILLICCH, Func<string, string, bool> HFIJMOBDBJK)
	{
		if (EFAOABPGIJN.get_Chars(CONEILLICCH) != '<')
		{
			return CONEILLICCH;
		}
		int num = CONEILLICCH + 1;
		int num2 = EFAOABPGIJN.IndexOf('>', num);
		if (num2 < 0)
		{
			return CONEILLICCH;
		}
		char[] separator = new char[1] { '=' };
		string[] array = EFAOABPGIJN.Substring(num, num2 - num).Split(separator, 2, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 1 || array.Length > 2)
		{
			return CONEILLICCH;
		}
		string arg = array[0];
		string arg2 = ((array.Length > 1) ? array[1] : "");
		if (HFIJMOBDBJK(arg, arg2))
		{
			return num2;
		}
		return CONEILLICCH;
	}

	public static int FFBLIBMBAFK(char AEDBEBHEOKH, char MKJLNKAAMFB, char LBJPCHLLKIA, char IOOHKJHCPOC)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid calli metadata token*/;
	}

	public static Vector2 BMCFPLAAMAO(string EFAOABPGIJN, Vector2 ILCDJPJKMIA)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return ILCDJPJKMIA;
		}
		Vector2 GKJIFONJBBI = Vector2.one * 0.5f;
		if (DFBJCBBBLIN<GGGMOLEHPAO>(EFAOABPGIJN, out var AANCOLACKNB))
		{
			return NHMPIALLAMI.NNCHHAECEPL(AANCOLACKNB);
		}
		if (MFEJHOKNFGF(EFAOABPGIJN, GKJIFONJBBI, out GKJIFONJBBI))
		{
			return GKJIFONJBBI;
		}
		throw new Exception(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.PivotParse, EFAOABPGIJN));
	}

	public static string OODFFJALLOD(string EFAOABPGIJN, Func<string, string, bool> EGHHEIAONNO)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return EFAOABPGIJN;
		}
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		while (num < EFAOABPGIJN.Length)
		{
			int num2 = NFLFLHHJKBI(EFAOABPGIJN, num, EGHHEIAONNO);
			if (num2 == num)
			{
				stringBuilder.Append(EFAOABPGIJN.get_Chars(num));
				num++;
			}
			else
			{
				num = num2 + 1;
			}
		}
		return stringBuilder.ToString();
	}

	public static bool AJPOGGMJIDD(string EFAOABPGIJN, Vector3 ILCDJPJKMIA, out Vector3 PDHLMMLEFML)
	{
		PDHLMMLEFML = ILCDJPJKMIA;
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return false;
		}
		bool result = false;
		char[] separator = new char[1] { ' ' };
		string[] array = EFAOABPGIJN.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			char[] separator2 = new char[1] { '=' };
			string[] array2 = text.Split(separator2, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 2)
			{
				switch (array2[0])
				{
				case "x":
					if (!JOEMPAMKFGD.LMJJHDPMPHD(array2[1], out PDHLMMLEFML.x))
					{
						return false;
					}
					result = true;
					break;
				case "y":
					if (!JOEMPAMKFGD.LMJJHDPMPHD(array2[1], out PDHLMMLEFML.y))
					{
						return false;
					}
					result = true;
					break;
				case "z":
					if (!JOEMPAMKFGD.LMJJHDPMPHD(array2[1], out PDHLMMLEFML.z))
					{
						return false;
					}
					result = true;
					break;
				default:
					return false;
				}
				continue;
			}
			return false;
		}
		return result;
	}

	public static Vector3 FPOJKIKJKBP(string EFAOABPGIJN, Vector3 ILCDJPJKMIA)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return ILCDJPJKMIA;
		}
		Vector3 PDHLMMLEFML = ILCDJPJKMIA;
		if (JOEMPAMKFGD.LMJJHDPMPHD(EFAOABPGIJN, out var AANCOLACKNB))
		{
			return Vector3.one * AANCOLACKNB;
		}
		if (AJPOGGMJIDD(EFAOABPGIJN, PDHLMMLEFML, out PDHLMMLEFML))
		{
			return PDHLMMLEFML;
		}
		throw new Exception("Parse Scale3D Error " + EFAOABPGIJN);
	}

	public static bool DFBJCBBBLIN<T>(string EFBNCCHMFCE, out T AANCOLACKNB) where T : struct
	{
		return Enum.TryParse<T>(EFBNCCHMFCE, out AANCOLACKNB);
	}
}
