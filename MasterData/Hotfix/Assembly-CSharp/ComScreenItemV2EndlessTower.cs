using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2EndlessTower : ComScreenItemV2
{
	public class BKKKEDAOCII
	{
		public List<EOICOPLMKAL> JGADINCEKHB;

		public uint HADLJHNHFNC;

		public BKKKEDAOCII()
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
	}

	public enum CNIDNGMDDDB
	{
		Level = 101001,
		Rank = 101002,
		FightingCapacity = 101007,
		UpTime = 597063
	}

	public struct INOPOIAKDHD
	{
		public int DGHHDPMHDAG;

		public Func<EOICOPLMKAL, EOICOPLMKAL, int> JAHOHNFALBH;
	}

	public class HDEJDAIOCBB : CELIGHEOLLK
	{
		private CNIDNGMDDDB BDCJAKMAIIC;

		public CNIDNGMDDDB IDFOMEDOOAE
		{
			get
			{
				return BDCJAKMAIIC;
			}
			set
			{
				BDCJAKMAIIC = value;
				BJHIGAPDGBP = (int)value;
			}
		}

		public HDEJDAIOCBB()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}
	}

	[CompilerGenerated]
	private sealed class FNNANPLMIFN
	{
		public ComScreenItemV2EndlessTower _003C_003E4__this;

		public HashSet<uint> spGunList;

		public List<INOPOIAKDHD> SortIdsPriority;

		public int rSign;

		public FNNANPLMIFN()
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

		internal int NOAGNMKDFGI(EOICOPLMKAL a, EOICOPLMKAL b)
		{
			int value = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)a.ABJMLBBDLJF, _003C_003E4__this.activityId);
			return Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)b.ABJMLBBDLJF, _003C_003E4__this.activityId).CompareTo(value);
		}

		internal int MBEKCPOKIHE(EOICOPLMKAL a, EOICOPLMKAL b)
		{
			bool value = spGunList.Contains((uint)a.ABJMLBBDLJF);
			int num = spGunList.Contains((uint)b.ABJMLBBDLJF).CompareTo(value);
			if (num != 0)
			{
				return num;
			}
			int num2 = 0;
			foreach (INOPOIAKDHD item in SortIdsPriority)
			{
				if (item.DGHHDPMHDAG == _003C_003E4__this.SortId && item.JAHOHNFALBH != null)
				{
					num2 = rSign * item.JAHOHNFALBH(a, b);
					if (num2 != 0)
					{
						return num2;
					}
				}
			}
			foreach (INOPOIAKDHD item2 in SortIdsPriority)
			{
				if (item2.DGHHDPMHDAG != _003C_003E4__this.SortId && item2.JAHOHNFALBH != null)
				{
					num2 = rSign * item2.JAHOHNFALBH(a, b);
					if (num2 != 0)
					{
						return num2;
					}
				}
			}
			return rSign * a.ABJMLBBDLJF.CompareTo(b.ABJMLBBDLJF);
		}
	}

	public uint activityId;

	private List<EOICOPLMKAL> HPGJEDJCMNM;

	private List<EOICOPLMKAL> JMLFCJGOOJN;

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

	protected List<HDEJDAIOCBB> IJFDDIHHJAI = new List<HDEJDAIOCBB>();

	public static List<uint> sortIds = new List<uint> { 597063u, 101007u, 101001u, 101002u };

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override string APPKJGCOPBM => "EndlessTowerSortType";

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

	public override object FNOOFEDENDP()
	{
		return JMLFCJGOOJN;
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ is BKKKEDAOCII bKKKEDAOCII)
		{
			HPGJEDJCMNM = new List<EOICOPLMKAL>(bKKKEDAOCII.JGADINCEKHB);
			JMLFCJGOOJN = new List<EOICOPLMKAL>(HPGJEDJCMNM);
			activityId = bKKKEDAOCII.HADLJHNHFNC;
		}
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

	public override void AKHPANHMLIF()
	{
		HDEJDAIOCBB oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (HDEJDAIOCBB item in IJFDDIHHJAI)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		base.AKHPANHMLIF();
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

	public override void LGCNDICBEGJ()
	{
		FNNANPLMIFN CS_0024_003C_003E8__locals16 = new FNNANPLMIFN();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.SortIdsPriority = new List<INOPOIAKDHD>
		{
			new INOPOIAKDHD
			{
				DGHHDPMHDAG = 597063,
				JAHOHNFALBH = (EOICOPLMKAL a, EOICOPLMKAL b) =>
				{
					int value = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)a.ABJMLBBDLJF, CS_0024_003C_003E8__locals16._003C_003E4__this.activityId);
					return Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)b.ABJMLBBDLJF, CS_0024_003C_003E8__locals16._003C_003E4__this.activityId).CompareTo(value);
				}
			},
			new INOPOIAKDHD
			{
				DGHHDPMHDAG = 101007,
				JAHOHNFALBH = (EOICOPLMKAL a, EOICOPLMKAL b) => b.IHEAEIAIEAK.CompareTo(a.IHEAEIAIEAK)
			},
			new INOPOIAKDHD
			{
				DGHHDPMHDAG = 101001,
				JAHOHNFALBH = (EOICOPLMKAL a, EOICOPLMKAL b) => b.JJDBINEHHEK.CompareTo(a.JJDBINEHHEK)
			},
			new INOPOIAKDHD
			{
				DGHHDPMHDAG = 101002,
				JAHOHNFALBH = (EOICOPLMKAL a, EOICOPLMKAL b) => b.LLHOLOLDGHL.CompareTo(a.GOPBIHCCKAD.LLHOLOLDGHL)
			}
		};
		if (JMLFCJGOOJN == null || JMLFCJGOOJN.Count == 0)
		{
			return;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(activityId);
		PPJAGEJCPIF dataById2 = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(dataById?.BIHHIMKLKGC.KBPCOLMMOPB() ?? 0);
		CS_0024_003C_003E8__locals16.spGunList = new HashSet<uint>();
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.OPCODGCHFKO)
			{
				CS_0024_003C_003E8__locals16.spGunList.Add(item);
			}
		}
		CS_0024_003C_003E8__locals16.rSign = ((!IsReverse) ? 1 : (-1));
		JMLFCJGOOJN.Sort((EOICOPLMKAL a, EOICOPLMKAL b) =>
		{
			bool value = CS_0024_003C_003E8__locals16.spGunList.Contains((uint)a.ABJMLBBDLJF);
			int num = CS_0024_003C_003E8__locals16.spGunList.Contains((uint)b.ABJMLBBDLJF).CompareTo(value);
			if (num != 0)
			{
				return num;
			}
			int num2 = 0;
			foreach (INOPOIAKDHD item2 in CS_0024_003C_003E8__locals16.SortIdsPriority)
			{
				if (item2.DGHHDPMHDAG == CS_0024_003C_003E8__locals16._003C_003E4__this.SortId && item2.JAHOHNFALBH != null)
				{
					num2 = CS_0024_003C_003E8__locals16.rSign * item2.JAHOHNFALBH(a, b);
					if (num2 != 0)
					{
						return num2;
					}
				}
			}
			foreach (INOPOIAKDHD item3 in CS_0024_003C_003E8__locals16.SortIdsPriority)
			{
				if (item3.DGHHDPMHDAG != CS_0024_003C_003E8__locals16._003C_003E4__this.SortId && item3.JAHOHNFALBH != null)
				{
					num2 = CS_0024_003C_003E8__locals16.rSign * item3.JAHOHNFALBH(a, b);
					if (num2 != 0)
					{
						return num2;
					}
				}
			}
			return CS_0024_003C_003E8__locals16.rSign * a.ABJMLBBDLJF.CompareTo(b.ABJMLBBDLJF);
		});
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (HDEJDAIOCBB item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
		}
	}

	protected void DPIHNDLKBBM()
	{
		foreach (uint sortId in sortIds)
		{
			IJFDDIHHJAI.Add(new HDEJDAIOCBB
			{
				IDFOMEDOOAE = (CNIDNGMDDDB)sortId,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)sortId)
			});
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

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 597063);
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

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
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

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		JMLFCJGOOJN = HPGJEDJCMNM;
	}
}
