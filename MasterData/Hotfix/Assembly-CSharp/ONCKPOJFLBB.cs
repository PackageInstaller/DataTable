using System;
using System.IO;

public static class ONCKPOJFLBB
{
	public static readonly string MEGEHMOCPJI = "Assets/ArtsResource/Player/";

	public static readonly string JIBPOCPPKKH = "Assets/ArtsResource/Enemy/";

	public static readonly string OLNKPMPKMDJ = "Assets/ArtsResource/BattleAnimatorShared_Gen/";

	public static bool AIGBICFPGED(string LIDCGLCPCMA, bool NBBGKMOIGJP, string FELIPEHMNED, out string CNDLFDHBOAG, out string PGJKIKKCAPJ)
	{
		CNDLFDHBOAG = null;
		PGJKIKKCAPJ = null;
		string text = Path.GetFileNameWithoutExtension(LIDCGLCPCMA).ToLowerInvariant();
		int num = text.IndexOf("slg_", StringComparison.Ordinal);
		int num2 = text.IndexOf("interact", StringComparison.Ordinal);
		if (!NBBGKMOIGJP && num < 0 && num2 < 0)
		{
			PGJKIKKCAPJ = "Animation name must contain slg_ or interact: " + text;
			return false;
		}
		int num3 = 0;
		if (num >= 0)
		{
			num3 = num + "slg_".Length;
		}
		if (num2 >= 0 && num2 > num3)
		{
			num3 = num2 + "interact".Length;
		}
		if (!string.IsNullOrEmpty(FELIPEHMNED))
		{
			int num4 = text.IndexOf(FELIPEHMNED, StringComparison.OrdinalIgnoreCase);
			if (num4 >= 0 && num4 > num3)
			{
				num3 = num4 + FELIPEHMNED.Length + 1;
			}
		}
		int num5 = text.Length;
		if (num5 - num3 >= 2 && text.EndsWith("_n", StringComparison.Ordinal))
		{
			num5 -= 2;
		}
		string text2 = text.Substring(num3, num5 - num3);
		CNDLFDHBOAG = text2 + KFPMNCJDBGB.OINHJLKJBGJ + ".anim";
		return true;
	}

	public static string OGDHOMNOFCN(string KHEMPGKIBFP)
	{
		string path = EIOKGICPCCL(Path.GetDirectoryName(KHEMPGKIBFP));
		string path2 = JALKPKEGHLP(Path.GetFileNameWithoutExtension(KHEMPGKIBFP));
		return Path.Combine(path, path2).Replace('\\', '/');
	}

	public static string EIOKGICPCCL(string BFCLKNPLCJF)
	{
		return BFCLKNPLCJF + KFPMNCJDBGB.OINHJLKJBGJ;
	}

	public static bool IPFFBKEANMJ(string FBIHLBMACFJ)
	{
		if (!FBIHLBMACFJ.StartsWith(MEGEHMOCPJI, StringComparison.OrdinalIgnoreCase) && !FBIHLBMACFJ.StartsWith(JIBPOCPPKKH, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (Path.GetFileNameWithoutExtension(FBIHLBMACFJ).EndsWith(KFPMNCJDBGB.OINHJLKJBGJ, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] array = CIJEMNIJFOH(FBIHLBMACFJ).Split('/');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].EndsWith(KFPMNCJDBGB.OINHJLKJBGJ, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	private static string JALKPKEGHLP(string AKAMKODDIII)
	{
		return AKAMKODDIII + KFPMNCJDBGB.OINHJLKJBGJ + ".controller";
	}

	public static string DMODHDJHJPJ(string BBDELPNICGF)
	{
		string text = Path.ChangeExtension(BBDELPNICGF.Replace('\\', '/'), ".json");
		if (text.StartsWith(MEGEHMOCPJI, StringComparison.OrdinalIgnoreCase))
		{
			return "Assets/Config/ConfigPlayer/" + text.Substring(MEGEHMOCPJI.Length);
		}
		if (text.StartsWith(JIBPOCPPKKH, StringComparison.OrdinalIgnoreCase))
		{
			return "Assets/Config/ConfigEnemy/" + text.Substring(JIBPOCPPKKH.Length);
		}
		return text;
	}

	public static string PDKHFIIBMCA(int CIAMDKNHGMA)
	{
		return $"{OLNKPMPKMDJ}{CIAMDKNHGMA}.anim";
	}

	public static bool AOFOPHLABGE(string FBIHLBMACFJ)
	{
		bool flag = LLHNIGCPLPH(FBIHLBMACFJ);
		string directoryName = Path.GetDirectoryName(FBIHLBMACFJ);
		if (flag)
		{
			if (!FBIHLBMACFJ.Contains("SR01") || FBIHLBMACFJ.Contains("Lobby") || FBIHLBMACFJ.Contains("Dorm"))
			{
				return true;
			}
			if (directoryName != null && directoryName.EndsWith(KFPMNCJDBGB.OINHJLKJBGJ))
			{
				return true;
			}
		}
		return false;
	}

	public static string CIJEMNIJFOH(string LJOKKHADJFE)
	{
		return Path.GetDirectoryName(LJOKKHADJFE)?.Replace('\\', '/');
	}

	public static bool FCEJOFMOAKO(string FBIHLBMACFJ)
	{
		if (string.IsNullOrEmpty(FBIHLBMACFJ))
		{
			return false;
		}
		return FBIHLBMACFJ.Contains("MNgame_tpsshoot");
	}

	public static string DBPOKIIAOEK(string KHEMPGKIBFP)
	{
		string text = KHEMPGKIBFP.Replace('\\', '/');
		int startIndex = text.IndexOf("Assets/", StringComparison.Ordinal);
		return text.Substring(startIndex);
	}

	public static bool HJPNLKCADPN(string LJOKKHADJFE, out string AIAFJJENNMK)
	{
		AIAFJJENNMK = null;
		string text = LJOKKHADJFE.Replace('\\', '/');
		int num = text.IndexOf("Assets/", StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		AIAFJJENNMK = text.Substring(num);
		return true;
	}

	public static string LHMNKPHLNGI(string FBIHLBMACFJ)
	{
		return Directory.GetParent(FBIHLBMACFJ)?.Parent?.Name;
	}

	private static bool LLHNIGCPLPH(string FBIHLBMACFJ)
	{
		if (string.IsNullOrEmpty(FBIHLBMACFJ))
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < FBIHLBMACFJ.Length; i++)
		{
			if (FBIHLBMACFJ.get_Chars(i) == '/' || FBIHLBMACFJ.get_Chars(i) == '\\')
			{
				if (i - num == 6 && string.Compare(FBIHLBMACFJ, num, "player", 0, 6, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
				num = i + 1;
			}
		}
		return false;
	}
}
