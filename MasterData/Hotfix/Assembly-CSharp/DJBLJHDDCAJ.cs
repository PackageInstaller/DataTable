using System.Collections.Generic;

public class DJBLJHDDCAJ
{
	private static Dictionary<string, DBIANFOEHMN> FCFHDJGFBKN;

	static DJBLJHDDCAJ()
	{
		FCFHDJGFBKN = new Dictionary<string, DBIANFOEHMN>();
		FCFHDJGFBKN.Add("Default", new BEIKHPAGPHK());
	}

	public static List<string> NOEJPNBDNEN()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, DBIANFOEHMN> item in FCFHDJGFBKN)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static DBIANFOEHMN GMBACJEEACH(string LOFOELMBDBM)
	{
		DBIANFOEHMN value = null;
		if (FCFHDJGFBKN.TryGetValue(LOFOELMBDBM, out value))
		{
			return value;
		}
		return null;
	}

	public static void LDLOOKIHCMO(string LOFOELMBDBM, DBIANFOEHMN PPGEHHOFAEI)
	{
		FCFHDJGFBKN.Add(LOFOELMBDBM, PPGEHHOFAEI);
	}

	public DJBLJHDDCAJ()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool BPHECINOEEH(string LOFOELMBDBM)
	{
		return FCFHDJGFBKN.Remove(LOFOELMBDBM);
	}
}
