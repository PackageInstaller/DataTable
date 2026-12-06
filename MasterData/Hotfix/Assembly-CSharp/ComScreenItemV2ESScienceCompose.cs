using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2ESScienceCompose : ComScreenItemV2
{
	private const int CIKFJGBFDBI = 0;

	private const int GHEPEBOLNNH = 1;

	private List<uint> BFPFFDAJJBF = new List<uint>();

	private List<uint> CGJMMCMDOEJ = new List<uint>();

	private List<DINLHJBIKNM> IJFDDIHHJAI;

	private int HGPPPOMEIPE;

	private int OPFHLCDHEEJ;

	public override string APPKJGCOPBM => "ESScienceComposeSortType";

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IJFDDIHHJAI = new List<DINLHJBIKNM>
		{
			new DINLHJBIKNM
			{
				DDEIKODOIEO = EGOGEGJCPFB.CanCompose,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(2005072)
			},
			new DINLHJBIKNM
			{
				DDEIKODOIEO = EGOGEGJCPFB.Rank,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(54)
			}
		};
		OBIBHNGNHKN();
	}

	private static int MAGNNJPNIAJ(uint LKBJOPAPBEP, uint CGCBABGIPFM)
	{
		int num = EJAEONHDEKM(LKBJOPAPBEP);
		int num2 = EJAEONHDEKM(CGCBABGIPFM);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return CGCBABGIPFM.CompareTo(LKBJOPAPBEP);
	}

	public override void AKHPANHMLIF()
	{
		if (IJFDDIHHJAI == null || IJFDDIHHJAI.Count <= 0)
		{
			return;
		}
		DINLHJBIKNM oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			if (IJFDDIHHJAI.get_Item(i).BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = IJFDDIHHJAI.get_Item(i);
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		base.AKHPANHMLIF();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 2005072);
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		CGJMMCMDOEJ.Sort(MLNJADIPGJI);
	}

	public override void EAIBEJKLNHH()
	{
		OPBECJKLBHI();
	}

	private static int EJAEONHDEKM(uint MAHPLAAOBNC)
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById == null || dataById.CICBJAGANKJ == 0)
		{
			return 0;
		}
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ, ignoreEmpty: true)?.LLHOLOLDGHL ?? 0;
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		OPFHLCDHEEJ = CEONKPCCCBO.NEIGHNDNDKE(1);
		bool flag = HGPPPOMEIPE != 0 || OPFHLCDHEEJ != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		FMPEJCOHFLD();
		FIJIBCGDPBJ();
	}

	private static int NAEIHIEEEBG(uint LKBJOPAPBEP, uint CGCBABGIPFM)
	{
		int num = OELIPLDOHDD(LKBJOPAPBEP, CGCBABGIPFM);
		if (num != 0)
		{
			return num;
		}
		return MAGNNJPNIAJ(LKBJOPAPBEP, CGCBABGIPFM);
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		HGPPPOMEIPE = 0;
		OPFHLCDHEEJ = 0;
		FilterId = 0;
		FMPEJCOHFLD();
	}

	private static int OELIPLDOHDD(uint LKBJOPAPBEP, uint CGCBABGIPFM)
	{
		bool flag = EAJPDBMMBHJ(LKBJOPAPBEP);
		bool flag2 = EAJPDBMMBHJ(CGCBABGIPFM);
		if (flag == flag2)
		{
			return 0;
		}
		if (!flag)
		{
			return 1;
		}
		return -1;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BFPFFDAJJBF = (JPFCMHEDDEJ as List<uint>) ?? new List<uint>();
		if (CEONKPCCCBO == null)
		{
			if (BFPFFDAJJBF.Count > 0)
			{
				AENOHOOAJKC();
			}
		}
		else
		{
			OPBECJKLBHI();
		}
		FMPEJCOHFLD();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		for (int i = 0; i < IJFDDIHHJAI.Count; i++)
		{
			DINLHJBIKNM dINLHJBIKNM = IJFDDIHHJAI.get_Item(i);
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)dINLHJBIKNM.DDEIKODOIEO);
			pDHNMMKJDLN.MHCBHMHCEJC(dINLHJBIKNM.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)dINLHJBIKNM.DDEIKODOIEO);
		}
	}

	private List<int> NEGDHEGOPMO()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < BFPFFDAJJBF.Count; i++)
		{
			int num = EJAEONHDEKM(BFPFFDAJJBF.get_Item(i));
			if (num > 0 && !list.Contains(num))
			{
				list.Add(num);
			}
		}
		list.Sort();
		return list;
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	private List<uint> BNOPLNKIJAN()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < BFPFFDAJJBF.Count; i++)
		{
			uint num = IPDKJPOMMGP(BFPFFDAJJBF.get_Item(i));
			if (num != 0 && !list.Contains(num) && LKPKEOCIFAI.CFFEGFLKNDD.GetDataById(num, ignoreEmpty: true) != null)
			{
				list.Add(num);
			}
		}
		list.Sort();
		return list;
	}

	private void FMPEJCOHFLD()
	{
		CGJMMCMDOEJ = new List<uint>();
		bool flag = CEONKPCCCBO != null && HGPPPOMEIPE != 0;
		bool flag2 = CEONKPCCCBO != null && OPFHLCDHEEJ != 0;
		for (int i = 0; i < BFPFFDAJJBF.Count; i++)
		{
			uint num = BFPFFDAJJBF.get_Item(i);
			if ((!flag || CEONKPCCCBO.ENAIADAGBCM(0, EJAEONHDEKM(num))) && (!flag2 || CEONKPCCCBO.ENAIADAGBCM(1, (int)IPDKJPOMMGP(num))))
			{
				CGJMMCMDOEJ.Add(num);
			}
		}
		LGCNDICBEGJ();
	}

	private void OFJKHGJDKFP(int NBCFIFBPFAE, List<DMCIOPEEOME> AEHOBKJIEPP, string FGEANDDHBBM)
	{
		CEONKPCCCBO.KJMNDLGGJFB(NBCFIFBPFAE, AEHOBKJIEPP, FGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(NBCFIFBPFAE, 0);
	}

	private static int LJOKFGAAALB(uint LKBJOPAPBEP, uint CGCBABGIPFM)
	{
		int num = EJAEONHDEKM(LKBJOPAPBEP);
		int num2 = EJAEONHDEKM(CGCBABGIPFM);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		int num3 = OELIPLDOHDD(LKBJOPAPBEP, CGCBABGIPFM);
		if (num3 != 0)
		{
			return num3;
		}
		return CGCBABGIPFM.CompareTo(LKBJOPAPBEP);
	}

	private static uint IPDKJPOMMGP(uint MAHPLAAOBNC)
	{
		return LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true)?.GOKKOCDHCGC ?? 0;
	}

	private void OPBECJKLBHI()
	{
		if (CEONKPCCCBO == null)
		{
			return;
		}
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(54);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>
		{
			new DMCIOPEEOME(0, bKEKLECCHAF, 0)
		};
		List<int> list2 = NEGDHEGOPMO();
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2.get_Item(i);
			list.Add(new DMCIOPEEOME(i + 1, PDJCJKCBEOC.BJBBHIKLFPK(num), num));
		}
		OFJKHGJDKFP(0, list, fGEANDDHBBM);
		string fGEANDDHBBM2 = HOMJKCMHFCE.OEFJKLGKDEC(2018068);
		List<DMCIOPEEOME> list3 = new List<DMCIOPEEOME>
		{
			new DMCIOPEEOME(0, bKEKLECCHAF, 0)
		};
		List<uint> list4 = BNOPLNKIJAN();
		for (int j = 0; j < list4.Count; j++)
		{
			uint num2 = list4.get_Item(j);
			BMDHDMBEALE dataById = LKPKEOCIFAI.CFFEGFLKNDD.GetDataById(num2, ignoreEmpty: true);
			string text = ((dataById?.BDIIAODMIIM != null) ? dataById.BDIIAODMIIM.EFBNCCHMFCE : string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				list3.Add(new DMCIOPEEOME(list3.Count, text, (int)num2));
			}
		}
		OFJKHGJDKFP(1, list3, fGEANDDHBBM2);
		HGPPPOMEIPE = 0;
		OPFHLCDHEEJ = 0;
		FilterId = 0;
		CEONKPCCCBO.OCGBNEPLMLC();
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
		IJHGKFFMLLP(DOPNDNCHIAB: false, "", DEBDEHJEODA: false);
	}

	private static bool EAJPDBMMBHJ(uint MAHPLAAOBNC)
	{
		return Singleton<MHJIIPMGNOD>.Instance.ONHPBKPIILK(MAHPLAAOBNC) >= 1;
	}

	private int MLNJADIPGJI(uint LKBJOPAPBEP, uint CGCBABGIPFM)
	{
		int num = ((SortId == 54) ? LJOKFGAAALB(LKBJOPAPBEP, CGCBABGIPFM) : NAEIHIEEEBG(LKBJOPAPBEP, CGCBABGIPFM));
		if (!IsReverse)
		{
			return num;
		}
		return -num;
	}
}
