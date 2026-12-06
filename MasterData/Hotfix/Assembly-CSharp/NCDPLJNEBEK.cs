using System.Collections.Generic;
using CommonFrameWork;

public static class NCDPLJNEBEK
{
	public const uint DHLBFPNGJNO = 0u;

	private static readonly GDFEHAAFFIP.OALJIMKFGNN[] PAPLIGENPEH = new GDFEHAAFFIP.OALJIMKFGNN[5]
	{
		GDFEHAAFFIP.OALJIMKFGNN.Acceptable,
		GDFEHAAFFIP.OALJIMKFGNN.InProgress,
		GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit,
		GDFEHAAFFIP.OALJIMKFGNN.Completed,
		GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable
	};

	public static int PAOIEOCAOPC(uint DICKHFECHOP)
	{
		List<GDFEHAAFFIP> list = FOGGPDJOKBP();
		if (list == null)
		{
			return 0;
		}
		if (DICKHFECHOP == 0)
		{
			return list.Count;
		}
		int num = 0;
		foreach (GDFEHAAFFIP item in list)
		{
			if (item != null && item.BFNMHCFDELN == (GDFEHAAFFIP.OALJIMKFGNN)DICKHFECHOP)
			{
				num++;
			}
		}
		return num;
	}

	public static string HEAKDELLBPK(GDFEHAAFFIP JBMFNALODFH)
	{
		string text = ((JBMFNALODFH.HNOBDDMAMNP != null && JBMFNALODFH.HNOBDDMAMNP.LOFOELMBDBM != null) ? JBMFNALODFH.HNOBDDMAMNP.LOFOELMBDBM.EFBNCCHMFCE : null);
		if (!string.IsNullOrEmpty(text))
		{
			return $"{JBMFNALODFH.BJJDGJBHGNC}-{text}";
		}
		return $"{JBMFNALODFH.BJJDGJBHGNC}-（无配置）";
	}

	public static void BIPMHGJHNMN(List<DCELPPJBMDK> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		PLDNADKNAIA.Add(new DCELPPJBMDK(0u, "全部"));
		GDFEHAAFFIP.OALJIMKFGNN[] pAPLIGENPEH = PAPLIGENPEH;
		foreach (GDFEHAAFFIP.OALJIMKFGNN oALJIMKFGNN in pAPLIGENPEH)
		{
			PLDNADKNAIA.Add(new DCELPPJBMDK((uint)oALJIMKFGNN, ICBKIPKPJBP(oALJIMKFGNN)));
		}
	}

	public static void GMGOGANGONB(uint DICKHFECHOP, List<DCELPPJBMDK> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		List<GDFEHAAFFIP> list = FOGGPDJOKBP();
		if (list == null)
		{
			return;
		}
		foreach (GDFEHAAFFIP item in list)
		{
			if (item != null && (DICKHFECHOP == 0 || item.BFNMHCFDELN == (GDFEHAAFFIP.OALJIMKFGNN)DICKHFECHOP))
			{
				PLDNADKNAIA.Add(new DCELPPJBMDK(item.BJJDGJBHGNC, HEAKDELLBPK(item)));
			}
		}
	}

	public unsafe static string ICBKIPKPJBP(GDFEHAAFFIP.OALJIMKFGNN DCNCKLOKFJM)
	{
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((double)/*Error near IL_0009: Stack underflow*/ > (double)(ulong)(long)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
				{
					if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
					{
						if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0011: Invalid branch target*/;
					}
					_ = *(short*)(nint)/*Error near IL_0041: Stack underflow*/;
					_ = 5;
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_003d: Unknown opcode: 0xAC*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ != /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ < /*Error near IL_002f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0035: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003b: Stack underflow*/ >= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0041: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private static List<GDFEHAAFFIP> FOGGPDJOKBP()
	{
		if (Singleton<FOPPEEBGHKL>.Instance == null)
		{
			return null;
		}
		List<GDFEHAAFFIP> list = new List<GDFEHAAFFIP>();
		LKPKEOCIFAI.KJPEADEJLAH.ForcePreLoadAll();
		foreach (HADMJIALLOH item2 in LKPKEOCIFAI.KJPEADEJLAH.GetList())
		{
			if (item2.PAPJDGEPNMB == 1 || item2.PAPJDGEPNMB == 2 || item2.PAPJDGEPNMB == 3)
			{
				GDFEHAAFFIP item = new GDFEHAAFFIP(item2.IHCHOJFOAAJ);
				list.Add(item);
			}
		}
		return list;
	}

	public static bool ACICCCDGLIF()
	{
		List<GDFEHAAFFIP> list = FOGGPDJOKBP();
		if (list != null)
		{
			return list.Count == 0;
		}
		return true;
	}

	public static bool IHJJNKCGHEL(uint JIIPEPEMJPO, out GDFEHAAFFIP JBMFNALODFH)
	{
		JBMFNALODFH = null;
		List<GDFEHAAFFIP> list = FOGGPDJOKBP();
		if (list == null)
		{
			return false;
		}
		foreach (GDFEHAAFFIP item in list)
		{
			if (item != null && item.BJJDGJBHGNC == JIIPEPEMJPO)
			{
				JBMFNALODFH = item;
				return true;
			}
		}
		return false;
	}
}
