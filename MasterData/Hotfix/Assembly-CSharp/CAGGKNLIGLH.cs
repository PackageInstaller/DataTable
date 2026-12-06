using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public static class CAGGKNLIGLH
{
	public class BCFELOELILP
	{
		public uint NIGNAOPNOIE;

		public string GOLAOIABNFD;

		public List<EGEBICHCFIF> EGIMHLPJPGG = new List<EGEBICHCFIF>();
	}

	[CompilerGenerated]
	private sealed class IPPLFFOKGCA
	{
		public EGEBICHCFIF data;

		public IPPLFFOKGCA()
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

		internal void IAPIEINCHLL(float r)
		{
			MOLJFGOOGKM.LJKAJFINOGB(data, r);
		}
	}

	public static MIPGMOJKKFA.GJLHJGOCJNJ NDEHLOFMOHG(EGEBICHCFIF DMLAAAJAFLL)
	{
		IPPLFFOKGCA CS_0024_003C_003E8__locals11 = new IPPLFFOKGCA();
		CS_0024_003C_003E8__locals11.data = DMLAAAJAFLL;
		MIPGMOJKKFA.GJLHJGOCJNJ gJLHJGOCJNJ = new MIPGMOJKKFA.GJLHJGOCJNJ
		{
			IHCHOJFOAAJ = (int)CS_0024_003C_003E8__locals11.data.IHCHOJFOAAJ,
			LOFOELMBDBM = CS_0024_003C_003E8__locals11.data.LOFOELMBDBM.EFBNCCHMFCE,
			PAPJDGEPNMB = (int)((CS_0024_003C_003E8__locals11.data.DFALODJPFCH == 3) ? 5 : CS_0024_003C_003E8__locals11.data.DFALODJPFCH),
			IMBDBDFDNLH = MOLJFGOOGKM.GBEKPNAIODO(CS_0024_003C_003E8__locals11.data),
			FGNENDIPBHM = (float r) =>
			{
				MOLJFGOOGKM.LJKAJFINOGB(CS_0024_003C_003E8__locals11.data, r);
			}
		};
		switch (gJLHJGOCJNJ.PAPJDGEPNMB)
		{
		case 1:
			gJLHJGOCJNJ.EAJIPJILKPG = true;
			gJLHJGOCJNJ.OOCLKNAEDCK = (float)CS_0024_003C_003E8__locals11.data.LFCJNICELOF;
			gJLHJGOCJNJ.ILDEBEKHMED = (float)CS_0024_003C_003E8__locals11.data.LAHLKNPGAEJ;
			break;
		case 2:
			gJLHJGOCJNJ.JPFCMHEDDEJ = new List<string>(5);
			LHOCMJHKCMN(gJLHJGOCJNJ.JPFCMHEDDEJ, CS_0024_003C_003E8__locals11.data);
			break;
		case 5:
			gJLHJGOCJNJ.JPFCMHEDDEJ = new List<string>(5);
			LHOCMJHKCMN(gJLHJGOCJNJ.JPFCMHEDDEJ, CS_0024_003C_003E8__locals11.data);
			break;
		}
		return gJLHJGOCJNJ;
	}

	public static List<BCFELOELILP> FOLNLNJKBCA(uint DLLNHEHNJLO)
	{
		List<BCFELOELILP> list = new List<BCFELOELILP>();
		IIBPPJJNLNI dataById = LKPKEOCIFAI.PJKALEMCMMC.GetDataById(DLLNHEHNJLO);
		if (dataById == null)
		{
			return list;
		}
		List<EGEBICHCFIF> list2 = new List<EGEBICHCFIF>(dataById.BJHIGAPDGBP.Count);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			EGEBICHCFIF dataById2 = LKPKEOCIFAI.BLPJNIFDJOE.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && dataById2.KGLHBNLBMMA && GCLKILDCPMG(dataById2) && MOLJFGOOGKM.BKMHMDGCDIF(dataById2))
			{
				list2.Add(dataById2);
			}
		}
		list2.Sort((EGEBICHCFIF a, EGEBICHCFIF b) =>
		{
			if (a.DONIJOKCEHD != b.DONIJOKCEHD)
			{
				return (int)(a.DONIJOKCEHD - b.DONIJOKCEHD);
			}
			return (int)((a.CJNEODFGAGP == b.CJNEODFGAGP) ? 1 : (a.CJNEODFGAGP - b.CJNEODFGAGP));
		});
		for (int num = 0; num < list2.Count; num++)
		{
			EGEBICHCFIF eGEBICHCFIF = list2.get_Item(num);
			if (list.Count == 0 || list.get_Item(list.Count - 1).NIGNAOPNOIE != eGEBICHCFIF.DONIJOKCEHD)
			{
				list.Add(new BCFELOELILP
				{
					NIGNAOPNOIE = eGEBICHCFIF.DONIJOKCEHD,
					GOLAOIABNFD = eGEBICHCFIF.MHCLLDKNEPE.EFBNCCHMFCE
				});
			}
			list.get_Item(list.Count - 1).EGIMHLPJPGG.Add(eGEBICHCFIF);
		}
		return list;
	}

	private static int JMFLIMBJEOD(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD == 0)
		{
			return -1;
		}
		int num = -1;
		for (int i = 0; i < PIDKCNDGKEF.Count; i++)
		{
			if (PIDKCNDGKEF.get_Item(i).HPJHGCMDJAB == CDLBIKAAHKP.Title && PIDKCNDGKEF.get_Item(i).PMFIIBECCNN == DONIJOKCEHD)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return -1;
		}
		for (int j = num + 1; j < PIDKCNDGKEF.Count; j++)
		{
			if (PIDKCNDGKEF.get_Item(j).HPJHGCMDJAB == CDLBIKAAHKP.Title)
			{
				return j;
			}
		}
		return PIDKCNDGKEF.Count;
	}

	public static bool GCLKILDCPMG(EGEBICHCFIF DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.FOMFAONJJPG == null || DMLAAAJAFLL.FOMFAONJJPG.Count <= 0)
		{
			return true;
		}
		return DMLAAAJAFLL.FOMFAONJJPG.Contains((uint)JNPNBDMGFKB.MJHMIHKLABF);
	}

	public static void LHOCMJHKCMN(List<string> CNKAFJDLEDC, EGEBICHCFIF AEIHLNILLBN)
	{
		if (AEIHLNILLBN.ABFKGPHCJNC == null || string.IsNullOrEmpty(AEIHLNILLBN.ABFKGPHCJNC.EFBNCCHMFCE))
		{
			return;
		}
		CNKAFJDLEDC.Add(AEIHLNILLBN.ABFKGPHCJNC.EFBNCCHMFCE);
		if (AEIHLNILLBN.LIHFBCJFLGA == null || string.IsNullOrEmpty(AEIHLNILLBN.LIHFBCJFLGA.EFBNCCHMFCE))
		{
			return;
		}
		CNKAFJDLEDC.Add(AEIHLNILLBN.LIHFBCJFLGA.EFBNCCHMFCE);
		if (AEIHLNILLBN.KHNBJBPGOPM == null || string.IsNullOrEmpty(AEIHLNILLBN.KHNBJBPGOPM.EFBNCCHMFCE))
		{
			return;
		}
		CNKAFJDLEDC.Add(AEIHLNILLBN.KHNBJBPGOPM.EFBNCCHMFCE);
		if (AEIHLNILLBN.FCHDBBGJHGC != null && !string.IsNullOrEmpty(AEIHLNILLBN.FCHDBBGJHGC.EFBNCCHMFCE))
		{
			CNKAFJDLEDC.Add(AEIHLNILLBN.FCHDBBGJHGC.EFBNCCHMFCE);
			if (AEIHLNILLBN.JPOPPBIBNMC != null && !string.IsNullOrEmpty(AEIHLNILLBN.JPOPPBIBNMC.EFBNCCHMFCE))
			{
				CNKAFJDLEDC.Add(AEIHLNILLBN.JPOPPBIBNMC.EFBNCCHMFCE);
			}
		}
	}

	public static void GHKMKEMEILM(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DLLNHEHNJLO, Action<MIPGMOJKKFA.GJLHJGOCJNJ, uint> JKJAFMPCEML = null)
	{
		List<BCFELOELILP> list = FOLNLNJKBCA(DLLNHEHNJLO);
		for (int i = 0; i < list.Count; i++)
		{
			BCFELOELILP bCFELOELILP = list.get_Item(i);
			int num = JMFLIMBJEOD(PIDKCNDGKEF, bCFELOELILP.NIGNAOPNOIE);
			if (num < 0)
			{
				PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(bCFELOELILP.GOLAOIABNFD, bCFELOELILP.NIGNAOPNOIE));
				num = PIDKCNDGKEF.Count;
			}
			for (int j = 0; j < bCFELOELILP.EGIMHLPJPGG.Count; j++)
			{
				MIPGMOJKKFA.GJLHJGOCJNJ gJLHJGOCJNJ = NDEHLOFMOHG(bCFELOELILP.EGIMHLPJPGG.get_Item(j));
				PIDKCNDGKEF.Insert(num++, AMNFKBNDFOA.CMBOBBAAMAE(gJLHJGOCJNJ));
				JKJAFMPCEML?.Invoke(gJLHJGOCJNJ, bCFELOELILP.NIGNAOPNOIE);
			}
		}
	}
}
