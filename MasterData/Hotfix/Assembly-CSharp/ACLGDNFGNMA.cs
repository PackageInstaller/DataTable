using System;

public static class ACLGDNFGNMA
{
	public const string NKCJNOOAOCK = "SetNarrationAvatar";

	public const string HEAKDELLBPK = "旁白头像";

	public const string PIMAPDJIKJA = "Assets/_UI/UIRes/Atlas/Icon/Avatar";

	public const string HPIBGADOGEN = "Avatar_Head_CHA_FacilitatorC";

	public const string JNICMGMMFME = "指挥官";

	public const string CINBJALENGH = "Avatar_Head_Player_Male";

	public const string JFEELGFGBIC = "Avatar_Head_Player_Female";

	public static bool CNMIGNIMOPM(string IMBDBDFDNLH)
	{
		return (IMBDBDFDNLH?.Trim() ?? string.Empty).StartsWith("指挥官", StringComparison.Ordinal);
	}

	public static bool GIIDFEOGNCH(string IMBDBDFDNLH, out string CFOPFKOPMFK, out string JCHANPGFEKL, out string MDGEODBMEPN, out string NDNJKGAJGOG, out string PGJKIKKCAPJ)
	{
		CFOPFKOPMFK = string.Empty;
		JCHANPGFEKL = string.Empty;
		MDGEODBMEPN = string.Empty;
		NDNJKGAJGOG = string.Empty;
		PGJKIKKCAPJ = string.Empty;
		string text = IMBDBDFDNLH?.Trim() ?? string.Empty;
		if (!CNMIGNIMOPM(text))
		{
			PGJKIKKCAPJ = "不是指挥官性别差分配置，实际值=" + IMBDBDFDNLH;
			return false;
		}
		if (text.IndexOf('/') >= 0 || text.IndexOf('\\') >= 0)
		{
			PGJKIKKCAPJ = "旁白头像参数不能包含目录，实际值=" + IMBDBDFDNLH;
			return false;
		}
		if (text.IndexOf('.') >= 0)
		{
			PGJKIKKCAPJ = "旁白头像参数不能包含文件后缀，请填写不带 .png 的配置值，实际值=" + IMBDBDFDNLH;
			return false;
		}
		string text2 = text.Substring("指挥官".Length);
		CFOPFKOPMFK = "Avatar_Head_Player_Male" + text2;
		MDGEODBMEPN = "Avatar_Head_Player_Female" + text2;
		JCHANPGFEKL = COOOKOOMFCG(CFOPFKOPMFK);
		NDNJKGAJGOG = COOOKOOMFCG(MDGEODBMEPN);
		return true;
	}

	public static bool BLENEJLLNKJ(string IMBDBDFDNLH, bool NDIHHOANPCB, out string NOMCGIHAALC, out string AIAFJJENNMK, out string PGJKIKKCAPJ)
	{
		if (!CNMIGNIMOPM(IMBDBDFDNLH))
		{
			return LJOPGANNILO(IMBDBDFDNLH, out NOMCGIHAALC, out AIAFJJENNMK, out PGJKIKKCAPJ);
		}
		if (!GIIDFEOGNCH(IMBDBDFDNLH, out var CFOPFKOPMFK, out var JCHANPGFEKL, out var MDGEODBMEPN, out var NDNJKGAJGOG, out PGJKIKKCAPJ))
		{
			NOMCGIHAALC = string.Empty;
			AIAFJJENNMK = string.Empty;
			return false;
		}
		NOMCGIHAALC = (NDIHHOANPCB ? MDGEODBMEPN : CFOPFKOPMFK);
		AIAFJJENNMK = (NDIHHOANPCB ? NDNJKGAJGOG : JCHANPGFEKL);
		return true;
	}

	private static string COOOKOOMFCG(string NOMCGIHAALC)
	{
		return "Assets/_UI/UIRes/Atlas/Icon/Avatar/" + NOMCGIHAALC + ".png";
	}

	public static bool LJOPGANNILO(string IMBDBDFDNLH, out string NOMCGIHAALC, out string AIAFJJENNMK, out string PGJKIKKCAPJ)
	{
		NOMCGIHAALC = IMBDBDFDNLH?.Trim() ?? string.Empty;
		AIAFJJENNMK = string.Empty;
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrEmpty(NOMCGIHAALC))
		{
			NOMCGIHAALC = "Avatar_Head_CHA_FacilitatorC";
		}
		if (NOMCGIHAALC.IndexOf('/') >= 0 || NOMCGIHAALC.IndexOf('\\') >= 0)
		{
			PGJKIKKCAPJ = "旁白头像参数不能包含目录，实际值=" + IMBDBDFDNLH;
			return false;
		}
		if (NOMCGIHAALC.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || NOMCGIHAALC.IndexOf('.') >= 0)
		{
			PGJKIKKCAPJ = "旁白头像参数不能包含文件后缀，请填写不带 .png 的资源名，实际值=" + IMBDBDFDNLH;
			return false;
		}
		AIAFJJENNMK = COOOKOOMFCG(NOMCGIHAALC);
		return true;
	}
}
