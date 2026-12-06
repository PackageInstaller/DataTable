using System;
using UnityEngine.SceneManagement;

public static class ACEIBCFJFLL
{
	private static readonly string[] IDOCOEBPJAF = new string[3] { "_EDIT", "_GFPC", "_GFMB" };

	public static bool LENGCPCPBBI(Scene NKLOIHCAJOG, out string OAMIGAHCEPF, out string PGJKIKKCAPJ)
	{
		OAMIGAHCEPF = string.Empty;
		PGJKIKKCAPJ = string.Empty;
		if (!NKLOIHCAJOG.IsValid() || !NKLOIHCAJOG.isLoaded)
		{
			PGJKIKKCAPJ = "Scene is not loaded.";
			return false;
		}
		string text = (NKLOIHCAJOG.path ?? string.Empty).Replace('\\', '/');
		int num = text.IndexOf("/Scene/ES/", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = num + "/Scene/ES/".Length;
			int num3 = text.IndexOf('/', num2);
			if (num3 > num2)
			{
				OAMIGAHCEPF = text.Substring(num2, num3 - num2);
				return BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ);
			}
		}
		OAMIGAHCEPF = NKLOIHCAJOG.name ?? string.Empty;
		for (int i = 0; i < IDOCOEBPJAF.Length; i++)
		{
			if (OAMIGAHCEPF.EndsWith(IDOCOEBPJAF[i], StringComparison.OrdinalIgnoreCase))
			{
				OAMIGAHCEPF = OAMIGAHCEPF.Substring(0, OAMIGAHCEPF.Length - IDOCOEBPJAF[i].Length);
				break;
			}
		}
		if (OAMIGAHCEPF.EndsWith("_Running", StringComparison.OrdinalIgnoreCase))
		{
			OAMIGAHCEPF = OAMIGAHCEPF.Substring(0, OAMIGAHCEPF.Length - "_Running".Length);
		}
		return BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ);
	}

	public static bool BBANAEOCGGG(string OAMIGAHCEPF, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(OAMIGAHCEPF) || !string.Equals(OAMIGAHCEPF, OAMIGAHCEPF.Trim(), StringComparison.Ordinal) || OAMIGAHCEPF.EndsWith(".", StringComparison.Ordinal) || OAMIGAHCEPF.Contains(".."))
		{
			PGJKIKKCAPJ = "Scene key is empty or contains invalid whitespace/dot segments.";
			return false;
		}
		for (int i = 0; i < OAMIGAHCEPF.Length; i++)
		{
			if (char.IsControl(OAMIGAHCEPF.get_Chars(i)) || "<>:\"/\\|?*".IndexOf(OAMIGAHCEPF.get_Chars(i)) >= 0)
			{
				PGJKIKKCAPJ = "Scene key contains invalid filename characters.";
				return false;
			}
		}
		string text = OAMIGAHCEPF.Split('.')[0].ToUpperInvariant();
		switch (text)
		{
		default:
			if (text.Length != 4 || (!text.StartsWith("COM", StringComparison.Ordinal) && !text.StartsWith("LPT", StringComparison.Ordinal)) || text.get_Chars(3) < '1' || text.get_Chars(3) > '9')
			{
				break;
			}
			goto case "CON";
		case "CON":
		case "PRN":
		case "AUX":
		case "NUL":
			PGJKIKKCAPJ = "Scene key is a reserved filename.";
			return false;
		}
		return true;
	}
}
