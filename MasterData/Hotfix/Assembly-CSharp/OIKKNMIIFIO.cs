using System.Collections.Generic;

public static class OIKKNMIIFIO
{
	private static readonly List<DCELPPJBMDK> OPFMBMAJEPE = new List<DCELPPJBMDK>();

	private static readonly Dictionary<uint, List<DCELPPJBMDK>> NODEACMAKLL = new Dictionary<uint, List<DCELPPJBMDK>>();

	private static readonly List<DCELPPJBMDK> HKCINKDPABJ = new List<DCELPPJBMDK>();

	private static readonly Dictionary<uint, DCELPPJBMDK> HAPMONKACBE = new Dictionary<uint, DCELPPJBMDK>();

	private static readonly List<DCELPPJBMDK> HCMEPABCCHB = new List<DCELPPJBMDK>();

	private static readonly List<int> BLIBOEILLPE = new List<int>();

	private static bool BJANOHGBNGC;

	private static uint OEMBELPBCKD(DCELPPJBMDK OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 13 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private static void BMPIBJFEOFO()
	{
		HCMEPABCCHB.Clear();
		foreach (DCELPPJBMDK item in OPFMBMAJEPE)
		{
			if (NODEACMAKLL.TryGetValue(item.BJHIGAPDGBP, out var value))
			{
				HCMEPABCCHB.AddRange(value);
			}
		}
	}

	private static string KPOALOHHKPA(DCELPPJBMDK OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public static bool IHHGPNKIAGO(uint IHCHOJFOAAJ, out DCELPPJBMDK OIAPNLFMIFI)
	{
		NMIOIHNAHIA();
		return HAPMONKACBE.TryGetValue(IHCHOJFOAAJ, out OIAPNLFMIFI);
	}

	private static void HCNACLAIJAB()
	{
		LKPKEOCIFAI.KLPCFEOOLAF.ForcePreLoadAll();
		LKPKEOCIFAI.AAADHKPKHFM.ForcePreLoadAll();
		foreach (CMEANPILAEG item in LKPKEOCIFAI.AAADHKPKHFM.GetList())
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.IHCHOJFOAAJ, ignoreEmpty: true);
			if (dataById == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DarKovGm] es_item {item.IHCHOJFOAAJ} has no item row, skipped");
				continue;
			}
			uint num = (uint)dataById.PAPJDGEPNMB;
			if (!NODEACMAKLL.TryGetValue(num, out var value))
			{
				value = new List<DCELPPJBMDK>();
				NODEACMAKLL.Add(num, value);
				OPFMBMAJEPE.Add(new DCELPPJBMDK(num, GNNDNPBLGKN(num)));
			}
			DCELPPJBMDK dCELPPJBMDK = new DCELPPJBMDK(item.IHCHOJFOAAJ, $"{item.IHCHOJFOAAJ}-{dataById.LOFOELMBDBM.EFBNCCHMFCE}");
			value.Add(dCELPPJBMDK);
			HAPMONKACBE.set_Item(item.IHCHOJFOAAJ, dCELPPJBMDK);
		}
		OPFMBMAJEPE.Sort((DCELPPJBMDK l, DCELPPJBMDK r) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: stloc 0 (out-of-bounds)*/;
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000a: ldloc 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error near IL_000e: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0012: Read out of bounds.*/;
		});
		foreach (List<DCELPPJBMDK> value2 in NODEACMAKLL.Values)
		{
			value2.Sort((DCELPPJBMDK l, DCELPPJBMDK r) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: stloc 0 (out-of-bounds)*/;
				if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000a: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error near IL_000e: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Read out of bounds.*/;
			});
		}
	}

	public static List<DCELPPJBMDK> GLDHGAINPAK(string KPCLALOPPDC, int ADMFKLMEHJJ, out int KJINGCOFNIN)
	{
		NMIOIHNAHIA();
		BMPIBJFEOFO();
		List<DCELPPJBMDK> list = new List<DCELPPJBMDK>();
		BLIBOEILLPE.Clear();
		OHPKHDJMEGA.ALODDBLOHII(HCMEPABCCHB, KPCLALOPPDC, ADMFKLMEHJJ, OEMBELPBCKD, KPOALOHHKPA, BLIBOEILLPE, out KJINGCOFNIN);
		foreach (int item in BLIBOEILLPE)
		{
			list.Add(HCMEPABCCHB.get_Item(item));
		}
		return list;
	}

	public static IReadOnlyList<DCELPPJBMDK> BIPMHGJHNMN()
	{
		NMIOIHNAHIA();
		return OPFMBMAJEPE;
	}

	private static void NMIOIHNAHIA()
	{
		if (!BJANOHGBNGC)
		{
			HCNACLAIJAB();
			BJANOHGBNGC = true;
		}
	}

	private static string GNNDNPBLGKN(uint DICKHFECHOP)
	{
		GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(DICKHFECHOP, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[DarKovGm] item_type_desc has no row for type {DICKHFECHOP}");
			return $"分类 {DICKHFECHOP}";
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public static IReadOnlyList<DCELPPJBMDK> GCLMOCACKOK(uint DICKHFECHOP)
	{
		NMIOIHNAHIA();
		if (!NODEACMAKLL.TryGetValue(DICKHFECHOP, out var value))
		{
			return HKCINKDPABJ;
		}
		return value;
	}
}
