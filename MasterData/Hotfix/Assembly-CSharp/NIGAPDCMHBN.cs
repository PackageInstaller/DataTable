using System.Collections.Generic;
using UnityEngine;

public static class NIGAPDCMHBN
{
	private const string CMKDKMCACBA = "DarKovGm.Compact";

	private const string CKJJBFBLEBH = "DarKovGm.RecentItems";

	private const string DKNJHAPILDC = "DarKovGm.RecentInstructions";

	private const string EFPPNHGFNDB = "DarKovGm.AttrRange";

	private const string EFANNJJDKEO = "DarKovGm.AttrFilter";

	public const int BBIADPGDBFC = 12;

	public const int KDOHAGOOILJ = 20;

	private static readonly Vector2 MLPMEPLNAIN = new Vector2(320f, 56f);

	private static readonly Vector2 FNKKBABJHGE = new Vector2(260f, 46f);

	private static readonly Vector2 AAIEOPEDKBA = new Vector2(420f, 64f);

	private static readonly Vector2 CBAKPGKILHL = new Vector2(340f, 52f);

	public static bool IBMNCOLFALP
	{
		get
		{
			return PlayerPrefs.GetInt("DarKovGm.Compact", 0) != 0;
		}
		set
		{
			PlayerPrefs.SetInt("DarKovGm.Compact", value ? 1 : 0);
		}
	}

	public static Vector2 KDGBANBICHD
	{
		get
		{
			if (!IBMNCOLFALP)
			{
				return MLPMEPLNAIN;
			}
			return FNKKBABJHGE;
		}
	}

	public static Vector2 NDFNBFGNHFF
	{
		get
		{
			if (!IBMNCOLFALP)
			{
				return AAIEOPEDKBA;
			}
			return CBAKPGKILHL;
		}
	}

	public static int ICHDPLKEGLP
	{
		get
		{
			return PlayerPrefs.GetInt("DarKovGm.AttrRange", 1);
		}
		set
		{
			PlayerPrefs.SetInt("DarKovGm.AttrRange", value);
		}
	}

	public static int CJADMCALCIA
	{
		get
		{
			return PlayerPrefs.GetInt("DarKovGm.AttrFilter", 0);
		}
		set
		{
			PlayerPrefs.SetInt("DarKovGm.AttrFilter", value);
		}
	}

	public static List<string> GFHGJMJPGJL()
	{
		List<string> list = new List<string>();
		string[] array = PlayerPrefs.GetString("DarKovGm.RecentInstructions", string.Empty).Split('\n');
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static void EFDOMADBLFO(uint IHCHOJFOAAJ)
	{
		List<uint> list = CJAMHDDPDFB();
		list.Remove(IHCHOJFOAAJ);
		list.Insert(0, IHCHOJFOAAJ);
		if (list.Count > 12)
		{
			list.RemoveRange(12, list.Count - 12);
		}
		PlayerPrefs.SetString("DarKovGm.RecentItems", string.Join(",", list));
	}

	public static void CIKOOPJAGOH(string AJMIBANPAAJ)
	{
		if (!string.IsNullOrWhiteSpace(AJMIBANPAAJ))
		{
			List<string> list = GFHGJMJPGJL();
			list.Remove(AJMIBANPAAJ);
			list.Insert(0, AJMIBANPAAJ);
			if (list.Count > 20)
			{
				list.RemoveRange(20, list.Count - 20);
			}
			PlayerPrefs.SetString("DarKovGm.RecentInstructions", string.Join("\n", list));
		}
	}

	public static List<uint> CJAMHDDPDFB()
	{
		List<uint> list = new List<uint>();
		string[] array = PlayerPrefs.GetString("DarKovGm.RecentItems", string.Empty).Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		return list;
	}
}
