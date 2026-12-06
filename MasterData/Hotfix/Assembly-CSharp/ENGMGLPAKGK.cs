using UnityEngine;

public static class ENGMGLPAKGK
{
	public static string BKOACINNPKC(string LJOKKHADJFE)
	{
		if (LJOKKHADJFE == null)
		{
			return null;
		}
		int num = LJOKKHADJFE.LastIndexOf('.');
		if (num != -1)
		{
			return LJOKKHADJFE.Substring(0, num);
		}
		return LJOKKHADJFE;
	}

	public static string EJMKMHFIGDP(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return string.Empty;
		}
		if (!AIAFJJENNMK.StartsWith("Assets"))
		{
			return string.Empty;
		}
		return Application.dataPath + AIAFJJENNMK.Substring(AIAFJJENNMK.IndexOf("Assets") + 6);
	}

	public static string LFABLBHJIIM(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return string.Empty;
		}
		Transform transform = BPNAMLNEDMJ.transform;
		string text = transform.name;
		while (transform.parent != null)
		{
			transform = transform.parent;
			text = transform.name + "/" + text;
		}
		return text;
	}

	public static string CKEJGMIPCCB(GameObject NMMILDIJDLE, GameObject IIFNEBFEMAN)
	{
		string text = LFABLBHJIIM(IIFNEBFEMAN);
		if (NMMILDIJDLE != null)
		{
			string text2 = LFABLBHJIIM(NMMILDIJDLE);
			if (!string.IsNullOrEmpty(text2))
			{
				text = text.Replace(text2 + "/", "");
			}
		}
		return text;
	}

	public static string GFMPAEPKBFO(string LAIGGDHAOMK)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			return null;
		}
		string value = "Assets";
		int num = LAIGGDHAOMK.LastIndexOf(value);
		if (num == -1)
		{
			return null;
		}
		return CACECLIBKJB(LAIGGDHAOMK.Substring(num));
	}

	public static string CACECLIBKJB(string ILNNHDBMNMF)
	{
		if (string.IsNullOrEmpty(ILNNHDBMNMF))
		{
			return null;
		}
		return ILNNHDBMNMF.Replace("\\", "/");
	}

	public static string GBPGDBPALLJ(string LAIGGDHAOMK)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			return null;
		}
		string text = "Resources";
		int num = LAIGGDHAOMK.LastIndexOf(text);
		if (num == -1)
		{
			return null;
		}
		return CACECLIBKJB(LAIGGDHAOMK.Substring(num + text.Length + 1));
	}
}
