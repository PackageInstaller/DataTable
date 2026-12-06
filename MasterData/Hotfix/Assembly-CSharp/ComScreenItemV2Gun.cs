using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2Gun : ComScreenItemV2
{
	protected List<EOICOPLMKAL> HPGJEDJCMNM;

	private new HIDInputBindPage JJGLLFPJOEI;

	protected List<EOICOPLMKAL> JMLFCJGOOJN;

	protected List<ICGBLNBJGFO> FMHJHADBLOG;

	protected List<GDHFFAEIJEA> DDBAJHNHHDC;

	private PDHNMMKJDLN JOAOPHOBHPD;

	private bool NLIMKBFEJDL;

	public static List<int> RankListIds;

	public static List<int> DutyListIds;

	public static List<int> WeaponTypeIds;

	public static List<int> ElementTypeIds;

	private int HGPPPOMEIPE;

	private int DEINJCMPCAD;

	private int OFPNDGNLKMB;

	private int ICDJKGOLBPL;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> BKNIIAIGNCE;

	private List<DMCIOPEEOME> CLDCJCPNNAM;

	private List<DMCIOPEEOME> PILPKNAAMCK;

	public override string APPKJGCOPBM
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected override object EJJBANCKJDH => DDBAJHNHHDC;

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public void PCJIANKAIEE()
	{
		base.AMKMDIKFMGE(NLIMKBFEJDL);
		if (NLIMKBFEJDL)
		{
			OCHKEFGCGHC(Singleton<JPNCPBHPNLA>.Instance.DINKAODNNCM());
		}
		else
		{
			OCHKEFGCGHC(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		}
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		foreach (ICGBLNBJGFO item in FMHJHADBLOG)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			string text = item.GPCAEFFCAME;
			if (IsWhite)
			{
				text += "_W";
			}
			pDHNMMKJDLN.HACMGHNIMIE(APCFNMEIDEM.EHPGOAAHIPF(text));
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
			if (FilterId == item.BJHIGAPDGBP)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	protected bool OGPDIFKIJJG(int LJIIFBFGGDJ)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				if ((int)/*Error near IL_0007: Stack underflow*/ >= 5)
				{
					/*Error near IL_0007: Unknown opcode: 0xBC*/;
				}
				if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0027: Unknown opcode: 0xED*/;
			}
			if ((int)/*Error near IL_0038: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0039: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_0040: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0042: Unknown opcode: 0xED*/;
		}
		return (byte)/*Error near IL_001d: Stack underflow*/ != 0;
	}

	private void MMAJNFIBBJK()
	{
		WeaponTypeIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(82510).NHIJNFCHPLL;
		CLDCJCPNNAM = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		CLDCJCPNNAM.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		for (int i = 1; i <= 5; i++)
		{
			string bKEKLECCHAF2 = LKPKEOCIFAI.FJHELPGOLFH(82510 + i).NHIJNFCHPLL.EFBNCCHMFCE;
			WeaponTypeIds.Add(i);
			int kEOKLJNKNIP = 1 << i;
			CLDCJCPNNAM.Add(new DMCIOPEEOME(i, bKEKLECCHAF2, kEOKLJNKNIP));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, CLDCJCPNNAM, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		bool flag = (bool)LCHDHKPOFMB;
		if (!NLIMKBFEJDL.Equals(flag))
		{
			NLIMKBFEJDL = flag;
			MPCNKJNKGOL();
			AIKOOBOIANL();
			if (flag)
			{
				ELJBEGGFCNM(Singleton<JPNCPBHPNLA>.Instance.DINKAODNNCM());
			}
			else
			{
				ELJBEGGFCNM(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
			}
			if (CEONKPCCCBO != null)
			{
				HEFKDEGEPCJ();
			}
		}
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, DEINJCMPCAD);
		CEONKPCCCBO.AFEFMOJEIME(2, OFPNDGNLKMB);
		CEONKPCCCBO.AFEFMOJEIME(3, ICDJKGOLBPL);
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		FilterId = 0;
		SortId = 0;
		IsReverse = Singleton<JPNCPBHPNLA>.Instance.DMKKLACAHMA();
		FMHJHADBLOG = new List<ICGBLNBJGFO>();
		FMHJHADBLOG.Add(new ICGBLNBJGFO
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101006).EIMFKKINHMG.EFBNCCHMFCE,
			GPCAEFFCAME = "Icon_Professional_ALL"
		});
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			FMHJHADBLOG.Add(new ICGBLNBJGFO
			{
				BJHIGAPDGBP = (int)nJEACMNLNFB.BJHIGAPDGBP,
				MOLMKCBPIAH = nJEACMNLNFB.MOLMKCBPIAH.EFBNCCHMFCE,
				GPCAEFFCAME = nJEACMNLNFB.HJANMMINPGN
			});
		}
		DDBAJHNHHDC = new List<GDHFFAEIJEA>();
		foreach (ECELNMCINFH item in PKCGEJBPGGN())
		{
			if (ADHEHCKPEKD(item) && (!NLIMKBFEJDL || item != ECELNMCINFH.Level) && (!NLIMKBFEJDL || item != ECELNMCINFH.FightingCapacity) && (NLIMKBFEJDL || item != ECELNMCINFH.CoreNum) && item != ECELNMCINFH.Favorability && item != ECELNMCINFH.EndLessTowerPower && item != ECELNMCINFH.GachaDefault && item != ECELNMCINFH.GachaUpgrade)
			{
				DDBAJHNHHDC.Add(new GDHFFAEIJEA
				{
					ECELNMCINFH = item,
					MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)item).EIMFKKINHMG.EFBNCCHMFCE
				});
			}
		}
		OBIBHNGNHKN();
		AKHPANHMLIF();
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		if (IsMultipleChoice)
		{
			if (CEONKPCCCBO != null)
			{
				HEFKDEGEPCJ();
			}
			else
			{
				FIJIBCGDPBJ();
			}
			return;
		}
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		if (FilterId.Equals(0))
		{
			list = HPGJEDJCMNM;
		}
		else
		{
			foreach (EOICOPLMKAL item in HPGJEDJCMNM)
			{
				if (item.GOPBIHCCKAD.LPONIGMCBGN.Equals(FilterId))
				{
					list.Add(item);
				}
			}
		}
		JMLFCJGOOJN = list;
	}

	public override void EAIBEJKLNHH()
	{
		MOBHMFCNPEO();
		NBJIJGHHGIO();
		MMAJNFIBBJK();
		IJFDFEPDGIE();
	}

	public ComScreenItemV2Gun()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}

	private void IJFDFEPDGIE()
	{
		ElementTypeIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(82500).NHIJNFCHPLL;
		PILPKNAAMCK = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		PILPKNAAMCK.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		List<int> list = new List<int> { 82506, 82501, 82504, 82503, 82505, 82502 };
		for (int i = 1; i <= 6; i++)
		{
			string bKEKLECCHAF2 = LKPKEOCIFAI.FJHELPGOLFH(list.get_Item(i - 1)).NHIJNFCHPLL.EFBNCCHMFCE;
			ElementTypeIds.Add(i);
			PILPKNAAMCK.Add(new DMCIOPEEOME(i, bKEKLECCHAF2, i));
		}
		CEONKPCCCBO.KJMNDLGGJFB(3, PILPKNAAMCK, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(3, 0);
	}

	protected override PDHNMMKJDLN HFAGKGFLKFJ()
	{
		if (DDBAJHNHHDC == null)
		{
			return null;
		}
		return JOAOPHOBHPD;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (GDHFFAEIJEA item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.ECELNMCINFH);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.ECELNMCINFH);
			if (SortId == (int)item.ECELNMCINFH)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	[CompilerGenerated]
	private void EIOHIBDFBHD(ref List<EOICOPLMKAL> CKHAMDKIJLB)
	{
		if (SortId != 0)
		{
			ECELNMCINFH sortId = (ECELNMCINFH)SortId;
			CKHAMDKIJLB = DFJFGFDDBOG(sortId, CKHAMDKIJLB);
			CKHAMDKIJLB = CKHAMDKIJLB.OrderByDescending((EOICOPLMKAL o) => Singleton<JPNCPBHPNLA>.Instance.NCPGCCEENEM(o.OMPKIALFHKL) ? 1 : 0).ToList();
		}
	}

	private void MOBHMFCNPEO()
	{
		RankListIds = new List<int> { 4, 5 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(80041).NHIJNFCHPLL;
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		BOMKOOIKIEL.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		int num = 1;
		foreach (int rankListId in RankListIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num++, LKPKEOCIFAI.FJHELPGOLFH(80042 + rankListId).NHIJNFCHPLL.EFBNCCHMFCE, rankListId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, BOMKOOIKIEL, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		EIOHIBDFBHD(ref JMLFCJGOOJN);
		if (HPGJEDJCMNM != null && JMLFCJGOOJN != null)
		{
			if (HPGJEDJCMNM.Count == JMLFCJGOOJN.Count)
			{
				HPGJEDJCMNM = JMLFCJGOOJN;
			}
			else
			{
				EIOHIBDFBHD(ref HPGJEDJCMNM);
			}
		}
	}

	private void NBJIJGHHGIO()
	{
		DutyListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(80042).NHIJNFCHPLL;
		BKNIIAIGNCE = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		BKNIIAIGNCE.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			int num = (int)nJEACMNLNFB.IHCHOJFOAAJ;
			DutyListIds.Add(num);
			BKNIIAIGNCE.Add(new DMCIOPEEOME(DutyListIds.Count, nJEACMNLNFB.LOFOELMBDBM.EFBNCCHMFCE, num));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, BKNIIAIGNCE, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override object FNOOFEDENDP()
	{
		return JMLFCJGOOJN;
	}

	protected unsafe bool DBLJBCCAKIG(EOICOPLMKAL HFFBNOLPGEK)
	{
		//Discarded unreachable code: IL_0043, IL_004e, IL_004f, IL_0053, IL_005e, IL_0063, IL_006b
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and F8
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got I4
		//IL_0071->IL0071: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if ((int)/*Error near IL_000a: Stack underflow*/ == 8)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_006b*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
					{
						/*Error: Could not find block for branch target IL_004e*/;
					}
					if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
					{
						/*Error: Could not find block for branch target IL_0053*/;
					}
					if ((int)/*Error near IL_0019: Stack underflow*/ == 0)
					{
						/*Error: Could not find block for branch target IL_004f*/;
					}
					/*Error near IL_0019: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				_003F val = /*Error near IL_003a: Stack underflow*/^ /*Error near IL_003a: Stack underflow*/;
				if (/*Error near IL_003d: Stack underflow*/ > val)
				{
					*(_003F*)(nint)/*Error near IL_003e: Stack underflow*/ = /*Error near IL_003e: Stack underflow*/;
					/*Error near IL_003e: Unknown opcode: 0xAC*/;
				}
				/*Error near IL_007b: Stack underflow*/;
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}
			if ((int)/*Error near IL_002a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ < /*Error near IL_002c: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_005e*/;
			}
			*(_003F*)(nint)/*Error near IL_002d: Stack underflow*/ = /*Error near IL_002d: Stack underflow*/;
			if (/*Error near IL_002f: Stack underflow*/ > /*Error near IL_002f: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_005e*/;
			}
			if (/*Error near IL_0031: Stack underflow*/ >= /*Error near IL_0031: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_0063*/;
			}
			_ = /*Error near IL_0032: Stack underflow*// /*Error near IL_0032: Stack underflow*/;
			_ = /*Error near IL_0034: Stack underflow*/& /*Error near IL_0034: Stack underflow*/;
			_ = -1;
			/*Error near IL_0035: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (/*Error near IL_0020: Stack underflow*/ >= /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_005e*/;
		}
		/*Error near IL_0020: Invalid branch target*/;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<EOICOPLMKAL> list = (List<EOICOPLMKAL>)JPFCMHEDDEJ;
		if (HPGJEDJCMNM == null || !HPGJEDJCMNM.SequenceEqual(list))
		{
			HPGJEDJCMNM = list.ToList();
		}
		if (JMLFCJGOOJN == null || !JMLFCJGOOJN.SequenceEqual(HPGJEDJCMNM))
		{
			JMLFCJGOOJN = HPGJEDJCMNM;
		}
		LGCNDICBEGJ();
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		JMLFCJGOOJN = HPGJEDJCMNM;
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 101007;
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.get_Item(DDBAJHNHHDC.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	public override void FHOBNHJEANN()
	{
		JMLFCJGOOJN.Reverse();
		base.FHOBNHJEANN();
		GameSettingConfig.SetInt("ReverseGunKey", IsReverse ? 1 : 0);
		Singleton<JPNCPBHPNLA>.Instance.CMBKNOLGCEP();
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		DEINJCMPCAD = CEONKPCCCBO.NEIGHNDNDKE(1);
		OFPNDGNLKMB = CEONKPCCCBO.NEIGHNDNDKE(2);
		ICDJKGOLBPL = CEONKPCCCBO.NEIGHNDNDKE(3);
		if (DEINJCMPCAD == 0 && HGPPPOMEIPE == 0 && OFPNDGNLKMB == 0 && ICDJKGOLBPL == 0)
		{
			JMLFCJGOOJN = HPGJEDJCMNM;
		}
		else
		{
			List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
			foreach (EOICOPLMKAL item in HPGJEDJCMNM)
			{
				if (CEONKPCCCBO.ENAIADAGBCM(0, item.GOPBIHCCKAD.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, item.GOPBIHCCKAD.LPONIGMCBGN) && OGPDIFKIJJG(item.GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM) && DBLJBCCAKIG(item))
				{
					list.Add(item);
				}
			}
			JMLFCJGOOJN = list;
		}
		bool flag = HGPPPOMEIPE != 0 || DEINJCMPCAD != 0 || OFPNDGNLKMB != 0 || ICDJKGOLBPL != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	protected virtual List<EOICOPLMKAL> DFJFGFDDBOG(ECELNMCINFH HOIDOONBHGG, List<EOICOPLMKAL> CKHAMDKIJLB)
	{
		switch (HOIDOONBHGG)
		{
		case ECELNMCINFH.Level:
			return Singleton<JPNCPBHPNLA>.Instance.PADMHGNLNPJ(CKHAMDKIJLB);
		case ECELNMCINFH.Rank:
			if (CKHAMDKIJLB.Count > 0 && NLIMKBFEJDL)
			{
				return Singleton<JPNCPBHPNLA>.Instance.GIBMHGBHKHB(CKHAMDKIJLB);
			}
			return Singleton<JPNCPBHPNLA>.Instance.HBCGIMJIOMM(CKHAMDKIJLB);
		case ECELNMCINFH.FightingCapacity:
			return Singleton<JPNCPBHPNLA>.Instance.IICOPMIKIGI(CKHAMDKIJLB);
		case ECELNMCINFH.CoreNum:
			return Singleton<JPNCPBHPNLA>.Instance.KIHGAPPFHMA(CKHAMDKIJLB);
		default:
			return Singleton<JPNCPBHPNLA>.Instance.IICOPMIKIGI(CKHAMDKIJLB);
		}
	}

	protected virtual IEnumerable<ECELNMCINFH> PKCGEJBPGGN()
	{
		return Enum.GetValues(typeof(ECELNMCINFH)).Cast<ECELNMCINFH>();
	}

	private void OCHKEFGCGHC(object JPFCMHEDDEJ)
	{
		List<EOICOPLMKAL> list = (List<EOICOPLMKAL>)JPFCMHEDDEJ;
		if (HPGJEDJCMNM == null || !HPGJEDJCMNM.SequenceEqual(list))
		{
			HPGJEDJCMNM = list.ToList();
		}
		if (JMLFCJGOOJN == null || !JMLFCJGOOJN.SequenceEqual(HPGJEDJCMNM))
		{
			Dictionary<uint, EOICOPLMKAL> dictionary = HPGJEDJCMNM.ToDictionary((EOICOPLMKAL g) => g.OMPKIALFHKL);
			for (int num = 0; num < JMLFCJGOOJN.Count; num++)
			{
				uint key = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(JMLFCJGOOJN.get_Item(num).OMPKIALFHKL);
				if (dictionary.ContainsKey(key))
				{
					JMLFCJGOOJN.set_Item(num, dictionary.get_Item(key));
				}
			}
		}
		LGCNDICBEGJ();
	}

	protected virtual bool ADHEHCKPEKD(ECELNMCINFH HOIDOONBHGG)
	{
		if (HOIDOONBHGG != ECELNMCINFH.ExpertLevel)
		{
			return HOIDOONBHGG != ECELNMCINFH.EsDefault;
		}
		return false;
	}

	public override void AKHPANHMLIF()
	{
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		if (NLIMKBFEJDL)
		{
			SortId = 101002;
		}
		else
		{
			OBIBHNGNHKN();
		}
		foreach (GDHFFAEIJEA item in DDBAJHNHHDC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (HPGJEDJCMNM != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}
}
