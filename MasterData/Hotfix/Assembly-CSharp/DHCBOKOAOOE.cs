using GF2.Data;

public class DHCBOKOAOOE
{
	public static string LOIBFBBNMEA(uint IHCHOJFOAAJ)
	{
		PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return null;
		}
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			if (dataById.NDJKIMIILAN(developProperty) != 0)
			{
				return developProperty.HOLCJGMMEEL();
			}
		}
		return null;
	}

	public static DevelopProperty ONEGOLPDFIB(DevelopProperty PAPJDGEPNMB)
	{
		if (HOMJKCMHFCE.FFGJHANDLLH(PAPJDGEPNMB))
		{
			return PAPJDGEPNMB;
		}
		return HOMJKCMHFCE.NJFDELLOGCM(PAPJDGEPNMB.ToString());
	}

	private static bool EILOCHMOIPE(int IMBDBDFDNLH)
	{
		return IMBDBDFDNLH > 0;
	}

	public static int DBCGCFFKLEO(uint IHCHOJFOAAJ, DevelopProperty PAPJDGEPNMB)
	{
		AMHKIFAAGPI dataById = LKPKEOCIFAI.PNGKCOBGMKC.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null && dataById.BBPGBLCHMHN.ContainsKey((uint)PAPJDGEPNMB))
		{
			return dataById.BBPGBLCHMHN[(uint)PAPJDGEPNMB];
		}
		return LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true)?.NDJKIMIILAN(PAPJDGEPNMB) ?? 0;
	}

	public DHCBOKOAOOE()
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

	public static int ILBMMLIJCGI(uint IHCHOJFOAAJ, string PAPJDGEPNMB)
	{
		DevelopProperty developProperty = PAPJDGEPNMB.FGGNFGFHFCG();
		if (developProperty == DevelopProperty.None)
		{
			return 0;
		}
		AMHKIFAAGPI dataById = LKPKEOCIFAI.PNGKCOBGMKC.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null && dataById.BBPGBLCHMHN.ContainsKey((uint)developProperty))
		{
			return dataById.BBPGBLCHMHN[(uint)developProperty];
		}
		return LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(IHCHOJFOAAJ)?.NDJKIMIILAN(developProperty) ?? 0;
	}

	public static int PNJKHELEABK(uint IHCHOJFOAAJ)
	{
		PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return 0;
		}
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty pDEEOEDOEGA in array)
		{
			int num = dataById.NDJKIMIILAN(pDEEOEDOEGA);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	public static float GLGLPCFINIF(int JKCMKMGAMJE)
	{
		return (float)JKCMKMGAMJE / 100f;
	}

	public static DevelopProperty ONEGOLPDFIB(string PAPJDGEPNMB)
	{
		return HOMJKCMHFCE.NJFDELLOGCM(PAPJDGEPNMB);
	}
}
