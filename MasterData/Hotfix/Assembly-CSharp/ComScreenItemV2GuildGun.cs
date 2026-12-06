using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2GuildGun : ComScreenItemV2
{
	private List<EOICOPLMKAL> HPGJEDJCMNM;

	private List<EOICOPLMKAL> JMLFCJGOOJN;

	private List<IOPHGNLFLGB> FMHJHADBLOG;

	private List<ANEIIGMHHIL> DDBAJHNHHDC;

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

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		LIANPHCJMJL(ref JMLFCJGOOJN);
		if (HPGJEDJCMNM != null && JMLFCJGOOJN != null)
		{
			if (HPGJEDJCMNM.Count == JMLFCJGOOJN.Count)
			{
				HPGJEDJCMNM = JMLFCJGOOJN;
			}
			else
			{
				LIANPHCJMJL(ref HPGJEDJCMNM);
			}
		}
	}

	public override void AKHPANHMLIF()
	{
		ANEIIGMHHIL oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		if (NLIMKBFEJDL)
		{
			SortId = 101002;
		}
		else
		{
			OBIBHNGNHKN();
		}
		foreach (ANEIIGMHHIL item in DDBAJHNHHDC)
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

	private bool OGPDIFKIJJG(int LJIIFBFGGDJ)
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

	public ComScreenItemV2GuildGun()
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (ANEIIGMHHIL item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.POPLFBOMEOP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.POPLFBOMEOP);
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

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, DEINJCMPCAD);
		CEONKPCCCBO.AFEFMOJEIME(2, OFPNDGNLKMB);
		CEONKPCCCBO.AFEFMOJEIME(3, ICDJKGOLBPL);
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

	public override void CJEKKEPDMHJ()
	{
		SortId = 101007;
		ANEIIGMHHIL oIAPNLFMIFI = DDBAJHNHHDC.get_Item(DDBAJHNHHDC.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	public override object FNOOFEDENDP()
	{
		return JMLFCJGOOJN;
	}

	[CompilerGenerated]
	private void LIANPHCJMJL(ref List<EOICOPLMKAL> CKHAMDKIJLB)
	{
		if (SortId != 0)
		{
			switch ((POPLFBOMEOP)SortId)
			{
			case POPLFBOMEOP.Level:
				CKHAMDKIJLB = Singleton<BGOLELMCJCK>.Instance.OFLFEDHHMJO(CKHAMDKIJLB);
				break;
			case POPLFBOMEOP.Rank:
				CKHAMDKIJLB = Singleton<BGOLELMCJCK>.Instance.FBNBLKOOGPJ(CKHAMDKIJLB);
				break;
			case POPLFBOMEOP.FightingCapacity:
				CKHAMDKIJLB = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(CKHAMDKIJLB);
				break;
			default:
				CKHAMDKIJLB = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(CKHAMDKIJLB);
				break;
			}
		}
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

	private unsafe bool DBLJBCCAKIG(EOICOPLMKAL HFFBNOLPGEK)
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

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		foreach (IOPHGNLFLGB item in FMHJHADBLOG)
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
		}
	}

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		FilterId = 0;
		SortId = 0;
		IsReverse = Singleton<BGOLELMCJCK>.Instance.DMKKLACAHMA();
		FMHJHADBLOG = new List<IOPHGNLFLGB>();
		FMHJHADBLOG.Add(new IOPHGNLFLGB
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101006).EIMFKKINHMG.EFBNCCHMFCE,
			GPCAEFFCAME = "Icon_Professional_ALL"
		});
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			FMHJHADBLOG.Add(new IOPHGNLFLGB
			{
				BJHIGAPDGBP = (int)nJEACMNLNFB.BJHIGAPDGBP,
				MOLMKCBPIAH = nJEACMNLNFB.MOLMKCBPIAH.EFBNCCHMFCE,
				GPCAEFFCAME = nJEACMNLNFB.HJANMMINPGN
			});
		}
		DDBAJHNHHDC = new List<ANEIIGMHHIL>();
		foreach (POPLFBOMEOP value in Enum.GetValues(typeof(POPLFBOMEOP)))
		{
			if ((!NLIMKBFEJDL || value != POPLFBOMEOP.Level) && (!NLIMKBFEJDL || value != POPLFBOMEOP.FightingCapacity) && (NLIMKBFEJDL || value != POPLFBOMEOP.CoreNum))
			{
				DDBAJHNHHDC.Add(new ANEIIGMHHIL
				{
					POPLFBOMEOP = value,
					MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
				});
			}
		}
		OBIBHNGNHKN();
		AKHPANHMLIF();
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

	public override void FHOBNHJEANN()
	{
		JMLFCJGOOJN.Reverse();
		base.FHOBNHJEANN();
		GameSettingConfig.SetInt("GuildReverseGunKey", IsReverse ? 1 : 0);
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

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		JMLFCJGOOJN = HPGJEDJCMNM;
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
		}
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
}
