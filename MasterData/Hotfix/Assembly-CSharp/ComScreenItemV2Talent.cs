using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;

public class ComScreenItemV2Talent : ComScreenItemV2
{
	public enum CELHBJLGKFN
	{
		Rank = 54
	}

	[CompilerGenerated]
	private sealed class AOCMPIEDGEJ
	{
		public ComScreenItemV2Talent _003C_003E4__this;

		public int maxSelection;

		internal int CGIEFOCBNNJ(PBABGDFGAPJ a, PBABGDFGAPJ b)
		{
			int num = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(a.HMGLJLNFOOC, a.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int value = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(b.HMGLJLNFOOC, b.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (_003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in _003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item.Key;
					int num7 = item.Value.HJOFBGLFPBO();
					int num8 = maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num5.CompareTo(num6);
				}
				if (num3 != num4)
				{
					return num3.CompareTo(num4);
				}
			}
			bool flag = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA);
			int num9 = flag.CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL;
			int num11 = num10.CompareTo(value3);
			if (num11 != 0)
			{
				return num11;
			}
			bool flag2 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC);
			int num12 = flag2.CompareTo(value4);
			if (num12 != 0)
			{
				return num12;
			}
			int num13 = a.KOKKEMABOMA.CompareTo(b.KOKKEMABOMA);
			if (num13 != 0)
			{
				return num13;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				int num14 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC).CompareTo(value5);
				if (num14 != 0)
				{
					return num14;
				}
			}
			return a.HMGLJLNFOOC.CompareTo(b.HMGLJLNFOOC);
		}

		public AOCMPIEDGEJ()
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

		internal int KBOJHCPEILO(PBABGDFGAPJ a, PBABGDFGAPJ b)
		{
			int num = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(a.HMGLJLNFOOC, a.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int value = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(b.HMGLJLNFOOC, b.KOKKEMABOMA, _003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (_003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in _003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item.Key;
					int num7 = item.Value.HJOFBGLFPBO();
					int num8 = maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num6.CompareTo(num5);
				}
				if (num3 != num4)
				{
					return num4.CompareTo(num3);
				}
			}
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			int num9 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(_003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA).CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL.CompareTo(value3);
			if (num10 != 0)
			{
				return num10;
			}
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			int num11 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC).CompareTo(value4);
			if (num11 != 0)
			{
				return num11;
			}
			int num12 = b.KOKKEMABOMA.CompareTo(a.KOKKEMABOMA);
			if (num12 != 0)
			{
				return num12;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool flag = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC);
				int num13 = flag.CompareTo(value5);
				if (num13 != 0)
				{
					return num13;
				}
			}
			return b.HMGLJLNFOOC.CompareTo(a.HMGLJLNFOOC);
		}
	}

	[CompilerGenerated]
	private sealed class JODCFNIGABK
	{
		public uint gunId;

		public JODCFNIGABK()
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

		internal bool NOAGNMKDFGI(PBABGDFGAPJ d)
		{
			return Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(gunId, d.KOKKEMABOMA);
		}

		internal int MBEKCPOKIHE(PBABGDFGAPJ d)
		{
			return Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(d.HMGLJLNFOOC, d.KOKKEMABOMA, gunId);
		}
	}

	private List<PBABGDFGAPJ> ELMHJAFHNBO;

	protected List<PBABGDFGAPJ> KKBPEHGNKJM;

	private List<CELIGHEOLLK> MBJBPDKDICI;

	private List<CELIGHEOLLK> JGHIIGNJIED;

	protected uint AJOLKBDEEKI;

	protected bool IBLICCPGFPI;

	protected List<PBABGDFGAPJ> MNMNCPBAPGI = new List<PBABGDFGAPJ>();

	private const int GKALGIIDBME = 80044;

	private const int BCNNPEBIALC = 0;

	private const int FCGJHCMPIIH = 1;

	protected const int LFGGLFMBJCK = 2;

	private const int MIAIODDNABB = 3;

	private const int ODPHCPOAINF = 4;

	public static List<int> TypeFilterIds;

	public static List<int> RankFilterIds;

	public static List<int> EquipFilterIds;

	public static List<int> DevelopFilterIds;

	public static List<int> PropFilterIds;

	private int HPFLAMIFKLA;

	private int HGPPPOMEIPE;

	private int PNNFCHOBOKK;

	private int PHMJOOOAGMJ;

	protected int EFLFLEFCDOH;

	private List<DMCIOPEEOME> ABEDBKGMIFG;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> JPDPJHBPIIF;

	private List<DMCIOPEEOME> ENFKFENLMKG;

	private List<DMCIOPEEOME> BIDDLBJEIKJ;

	public bool ForbidFilter;

	private Action FMMMALLEKMB;

	public bool ForbidSort;

	protected Dictionary<DevelopProperty, IDLLBLBKAIL> NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> KPINCEIOENO = new List<DevelopProperty>();

	private Dictionary<DevelopProperty, IDLLBLBKAIL> CEGLONAFACK = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> FAECOCFPCNL = new List<DevelopProperty>();

	private PDHNMMKJDLN JOAOPHOBHPD;

	public override string APPKJGCOPBM => "TalentSkillItemSortType";

	protected override object EJJBANCKJDH => JGHIIGNJIED;

	public static List<PBABGDFGAPJ> LGCNDICBEGJ(List<PBABGDFGAPJ> JPFCMHEDDEJ, uint GLMHFKJLMDP)
	{
		JODCFNIGABK CS_0024_003C_003E8__locals3 = new JODCFNIGABK();
		CS_0024_003C_003E8__locals3.gunId = GLMHFKJLMDP;
		return (from d in JPFCMHEDDEJ
			orderby Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(d.HMGLJLNFOOC, d.KOKKEMABOMA, CS_0024_003C_003E8__locals3.gunId), Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals3.gunId, d.KOKKEMABOMA) descending, LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL descending, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC) descending, d.KOKKEMABOMA descending, d.HMGLJLNFOOC descending
			select d).ToList();
	}

	private void BPNEOOGLIHB()
	{
		EquipFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 2; i++)
		{
			int num = 1 + i;
			EquipFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592022 + i));
		}
		EquipFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592021);
		JPDPJHBPIIF = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		JPDPJHBPIIF.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int equipFilterId in EquipFilterIds)
		{
			JPDPJHBPIIF.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(equipFilterId), equipFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, JPDPJHBPIIF, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in JGHIIGNJIED)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
			if (SortId == item.BJHIGAPDGBP)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	protected virtual bool ODCEMCLPKKG(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		int iMBDBDFDNLH = ((DMLAAAJAFLL.EINHMLNLKGM != 0) ? 1 : 2);
		return CEONKPCCCBO.ENAIADAGBCM(2, iMBDBDFDNLH);
	}

	public virtual void DBPNAMHGCBM()
	{
		MNMNCPBAPGI.Clear();
		if (!IBLICCPGFPI)
		{
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AJOLKBDEEKI);
		if (eOICOPLMKAL?.DHANAGEHHOM?.FIBMEDLEBAH == null)
		{
			return;
		}
		foreach (ulong item in eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO)
		{
			int i = 0;
			int count;
			for (count = KKBPEHGNKJM.Count; i < count && KKBPEHGNKJM.get_Item(i).HMGLJLNFOOC != item; i++)
			{
			}
			if (i < count)
			{
				KKBPEHGNKJM.RemoveAt(i);
			}
			PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(item);
			if (pBABGDFGAPJ != null && pBABGDFGAPJ.GBPEAPADEMG?.KJIHEGPIOPH == 2)
			{
				MNMNCPBAPGI.Add(pBABGDFGAPJ);
			}
		}
	}

	public override void FHOBNHJEANN()
	{
		FMMMALLEKMB?.Invoke();
		IsReverse = !IsReverse;
		GEJNFGFOPHG();
		DBPNAMHGCBM();
		FIJIBCGDPBJ();
	}

	private void PEBHLDMNGKD()
	{
		PropFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (DevelopProperty item in new List<DevelopProperty>
		{
			DevelopProperty.Crit,
			DevelopProperty.CritMult,
			DevelopProperty.PowPercent,
			DevelopProperty.MaxHpPercent,
			DevelopProperty.ShieldArmorPercent
		})
		{
			PropFilterIds.Add((int)item);
			dictionary.set_Item((int)item, HOMJKCMHFCE.JPIJOIMLAHE(item.ToString())?.JNBNDPLPCHO?.EFBNCCHMFCE ?? "");
		}
		PropFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592027);
		BIDDLBJEIKJ = new List<DMCIOPEEOME>();
		int num = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BIDDLBJEIKJ.Add(new DMCIOPEEOME(num++, bKEKLECCHAF, 0, GetInstanceID()));
		foreach (int propFilterId in PropFilterIds)
		{
			BIDDLBJEIKJ.Add(new DMCIOPEEOME(num++, dictionary.get_Item(propFilterId), propFilterId, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(4, BIDDLBJEIKJ, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(4, 0);
	}

	private bool MHCIMHLCIJK(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (EFLFLEFCDOH == 0)
		{
			return true;
		}
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in DMLAAAJAFLL.KFPPJIJGNHI)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(4, (int)item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void EAIHMMGHLEM(List<PBABGDFGAPJ> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			KKBPEHGNKJM = new List<PBABGDFGAPJ>();
		}
		else
		{
			KKBPEHGNKJM = new List<PBABGDFGAPJ>(JPFCMHEDDEJ.ToArray());
		}
		DBPNAMHGCBM();
	}

	public override void EAIBEJKLNHH()
	{
		GODDFBEKPJJ();
		OEFFAEDMLNH();
		BPNEOOGLIHB();
		KFFFJCMCMDK();
		PEBHLDMNGKD();
	}

	private void KFFFJCMCMDK()
	{
		DevelopFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 2; i++)
		{
			int num = 1 + i;
			DevelopFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592025 + i));
		}
		DevelopFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592024);
		ENFKFENLMKG = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		ENFKFENLMKG.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int developFilterId in DevelopFilterIds)
		{
			ENFKFENLMKG.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(developFilterId), developFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(3, ENFKFENLMKG, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(3, 0);
	}

	private void GODDFBEKPJJ()
	{
		TypeFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 2; i++)
		{
			int num = 1 + i;
			TypeFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592015 + i));
		}
		TypeFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592013);
		ABEDBKGMIFG = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		ABEDBKGMIFG.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int typeFilterId in TypeFilterIds)
		{
			ABEDBKGMIFG.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(typeFilterId), typeFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, ABEDBKGMIFG, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	private bool AKIEGPJOAOL(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		return CEONKPCCCBO.ENAIADAGBCM(1, dataById.LLHOLOLDGHL);
	}

	private void OHMLCKEBCLL()
	{
		Dictionary<DevelopProperty, IDLLBLBKAIL> cEGLONAFACK = CEGLONAFACK;
		if (cEGLONAFACK != null && cEGLONAFACK.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in CEGLONAFACK)
		{
			DevelopProperty key = item.Key;
			int num = FAECOCFPCNL.IndexOf(key);
			if (num != -1)
			{
				item.Value.JFKOOCMNOJE(num + 1);
			}
		}
		NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>(CEGLONAFACK);
		KPINCEIOENO = new List<DevelopProperty>(FAECOCFPCNL);
	}

	public void FFOAIPMKOKF()
	{
		HPFLAMIFKLA = CEONKPCCCBO.NEIGHNDNDKE(0);
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(1);
		PNNFCHOBOKK = CEONKPCCCBO.NEIGHNDNDKE(2);
		PHMJOOOAGMJ = CEONKPCCCBO.NEIGHNDNDKE(3);
		EFLFLEFCDOH = CEONKPCCCBO.NEIGHNDNDKE(4);
		bool flag = (HPFLAMIFKLA | HGPPPOMEIPE | PNNFCHOBOKK | PHMJOOOAGMJ | EFLFLEFCDOH) == 0;
		flag |= ForbidFilter;
		if (flag)
		{
			EAIHMMGHLEM(ELMHJAFHNBO);
		}
		else
		{
			List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
			foreach (PBABGDFGAPJ item in ELMHJAFHNBO)
			{
				if (EFCEDBFIHAJ(item) && AKIEGPJOAOL(item) && KHIBKCBKGIM(item) && ODCEMCLPKKG(item) && MHCIMHLCIJK(item))
				{
					list.Add(item);
				}
			}
			EAIHMMGHLEM(list);
		}
		bool dOPNDNCHIAB = !flag;
		FilterId = ((!flag) ? 1 : 0);
		IJHGKFFMLLP(dOPNDNCHIAB, "", DEBDEHJEODA: false);
	}

	public override void CJEKKEPDMHJ()
	{
		CELIGHEOLLK cELIGHEOLLK = JGHIIGNJIED.get_Item(0);
		SortId = cELIGHEOLLK.BJHIGAPDGBP;
		OIBPFMIJDFM(cELIGHEOLLK);
		LGCNDICBEGJ();
	}

	protected override PDHNMMKJDLN HFAGKGFLKFJ()
	{
		if (JGHIIGNJIED == null)
		{
			return null;
		}
		return JOAOPHOBHPD;
	}

	public void GEJNFGFOPHG()
	{
		bool forbidSort = ForbidSort;
		ForbidSort = false;
		LGCNDICBEGJ();
		ForbidSort = forbidSort;
	}

	public List<PBABGDFGAPJ> JBADOKAIDGJ()
	{
		return MNMNCPBAPGI;
	}

	private bool KHIBKCBKGIM(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		int iMBDBDFDNLH = (Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(DMLAAAJAFLL.HMGLJLNFOOC) ? 1 : 2);
		return CEONKPCCCBO.ENAIADAGBCM(3, iMBDBDFDNLH);
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if ((ulong)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	private void OEFFAEDMLNH()
	{
		RankFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < 3; i++)
		{
			int num = 3 + i;
			RankFilterIds.Add(num);
			dictionary.set_Item(num, HOMJKCMHFCE.OEFJKLGKDEC(592018 + i));
		}
		RankFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(592017);
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int rankFilterId in RankFilterIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(rankFilterId), rankFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, BOMKOOIKIEL, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public void KFIGJMOKPJI(Action JJKNCOLEFOO)
	{
		FMMMALLEKMB = JJKNCOLEFOO;
	}

	public override void LGCNDICBEGJ()
	{
		if (!ForbidSort)
		{
			base.LGCNDICBEGJ();
			if (SortId != 0 && KKBPEHGNKJM != null && MNMNCPBAPGI != null)
			{
				KMOOBPALLEA(ref KKBPEHGNKJM);
			}
		}
	}

	public void OGBKOJPOGFO()
	{
		CEONKPCCCBO?.FALCDMCOLAO();
	}

	public List<PBABGDFGAPJ> KBBGAIFLCLP()
	{
		return ELMHJAFHNBO;
	}

	public override void AKHPANHMLIF()
	{
		CELIGHEOLLK oIAPNLFMIFI = JGHIIGNJIED.get_Item(0);
		foreach (CELIGHEOLLK item in JGHIIGNJIED)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
		base.AKHPANHMLIF();
	}

	private bool EFCEDBFIHAJ(PBABGDFGAPJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		return CEONKPCCCBO.ENAIADAGBCM(0, (int)dataById.OONPJKNBDIN);
	}

	private void KOLJFDFKABL()
	{
		Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP = NHHHPGAJJLP;
		if (nHHHPGAJJLP == null || nHHHPGAJJLP.Count > 0)
		{
			CEONKPCCCBO.AFEFMOJEIME(4, EFLFLEFCDOH, BILGEJJNEOO: true);
			NHHHPGAJJLP = new Dictionary<DevelopProperty, IDLLBLBKAIL>(CEGLONAFACK);
			KPINCEIOENO = new List<DevelopProperty>(FAECOCFPCNL);
		}
	}

	public override object FNOOFEDENDP()
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		list.AddRange(MNMNCPBAPGI);
		list.AddRange(KKBPEHGNKJM);
		return list;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsDown = false;
		JGHIIGNJIED = new List<CELIGHEOLLK>();
		foreach (CELHBJLGKFN value in Enum.GetValues(typeof(CELHBJLGKFN)))
		{
			JGHIIGNJIED.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = (int)value,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)value)
			});
		}
		OBIBHNGNHKN();
		AENOHOOAJKC();
		Singleton<MessageSystemEx>.Instance.AddListener(36002u, APABDEMLONP);
	}

	protected virtual void KMOOBPALLEA(ref List<PBABGDFGAPJ> JPFCMHEDDEJ)
	{
		AOCMPIEDGEJ CS_0024_003C_003E8__locals16 = new AOCMPIEDGEJ();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.maxSelection = (int)Singleton<IPOOJMGOLIE>.Instance.NDNACCHCJHJ();
		CELHBJLGKFN sortId;
		if (IsReverse)
		{
			sortId = (CELHBJLGKFN)SortId;
			if (sortId != CELHBJLGKFN.Rank)
			{
				return;
			}
			JPFCMHEDDEJ.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
			{
				int num = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(a.HMGLJLNFOOC, a.KOKKEMABOMA, CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI);
				int value = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(b.HMGLJLNFOOC, b.KOKKEMABOMA, CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI);
				int num2 = num.CompareTo(value);
				if (num2 != 0)
				{
					return num2;
				}
				if (CS_0024_003C_003E8__locals16._003C_003E4__this.EFLFLEFCDOH > 0)
				{
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in CS_0024_003C_003E8__locals16._003C_003E4__this.NHHHPGAJJLP)
					{
						uint key = (uint)item.Key;
						int num7 = item.Value.HJOFBGLFPBO();
						int num8 = CS_0024_003C_003E8__locals16.maxSelection - num7;
						if (a.ABJOPOGLIHG.ContainsKey(key))
						{
							num3 |= 1 << num8;
							num5++;
						}
						if (b.ABJOPOGLIHG.ContainsKey(key))
						{
							num4 |= 1 << num8;
							num6++;
						}
					}
					if (num5 != num6)
					{
						return num5.CompareTo(num6);
					}
					if (num3 != num4)
					{
						return num3.CompareTo(num4);
					}
				}
				bool flag = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
				bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA);
				int num9 = flag.CompareTo(value2);
				if (num9 != 0)
				{
					return num9;
				}
				int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
				int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL;
				int num11 = num10.CompareTo(value3);
				if (num11 != 0)
				{
					return num11;
				}
				bool flag2 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
				bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC);
				int num12 = flag2.CompareTo(value4);
				if (num12 != 0)
				{
					return num12;
				}
				int num13 = a.KOKKEMABOMA.CompareTo(b.KOKKEMABOMA);
				if (num13 != 0)
				{
					return num13;
				}
				if (IPOOJMGOLIE.DGNFHLBIGKF())
				{
					bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
					int num14 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC).CompareTo(value5);
					if (num14 != 0)
					{
						return num14;
					}
				}
				return a.HMGLJLNFOOC.CompareTo(b.HMGLJLNFOOC);
			});
			return;
		}
		sortId = (CELHBJLGKFN)SortId;
		if (sortId != CELHBJLGKFN.Rank)
		{
			return;
		}
		JPFCMHEDDEJ.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			int num = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(a.HMGLJLNFOOC, a.KOKKEMABOMA, CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI);
			int value = Singleton<IPOOJMGOLIE>.Instance.PDGOJGBGJKO(b.HMGLJLNFOOC, b.KOKKEMABOMA, CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI);
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.EFLFLEFCDOH > 0)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item2 in CS_0024_003C_003E8__locals16._003C_003E4__this.NHHHPGAJJLP)
				{
					uint key = (uint)item2.Key;
					int num7 = item2.Value.HJOFBGLFPBO();
					int num8 = CS_0024_003C_003E8__locals16.maxSelection - num7;
					if (a.ABJOPOGLIHG.ContainsKey(key))
					{
						num3 |= 1 << num8;
						num5++;
					}
					if (b.ABJOPOGLIHG.ContainsKey(key))
					{
						num4 |= 1 << num8;
						num6++;
					}
				}
				if (num5 != num6)
				{
					return num6.CompareTo(num5);
				}
				if (num3 != num4)
				{
					return num4.CompareTo(num3);
				}
			}
			bool value2 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI, a.KOKKEMABOMA);
			int num9 = Singleton<IPOOJMGOLIE>.Instance.KNGNKOBDJAK(CS_0024_003C_003E8__locals16._003C_003E4__this.AJOLKBDEEKI, b.KOKKEMABOMA).CompareTo(value2);
			if (num9 != 0)
			{
				return num9;
			}
			int value3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA).LLHOLOLDGHL;
			int num10 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA).LLHOLOLDGHL.CompareTo(value3);
			if (num10 != 0)
			{
				return num10;
			}
			bool value4 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(a.HMGLJLNFOOC);
			int num11 = Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(b.HMGLJLNFOOC).CompareTo(value4);
			if (num11 != 0)
			{
				return num11;
			}
			int num12 = b.KOKKEMABOMA.CompareTo(a.KOKKEMABOMA);
			if (num12 != 0)
			{
				return num12;
			}
			if (IPOOJMGOLIE.DGNFHLBIGKF())
			{
				bool flag = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(a.HMGLJLNFOOC);
				bool value5 = Singleton<IPOOJMGOLIE>.Instance.EEBALJBFGDE(b.HMGLJLNFOOC);
				int num13 = flag.CompareTo(value5);
				if (num13 != 0)
				{
					return num13;
				}
			}
			return b.HMGLJLNFOOC.CompareTo(a.HMGLJLNFOOC);
		});
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		Singleton<MessageSystemEx>.Instance.SendMessage(211004u, null);
		EAIHMMGHLEM(ELMHJAFHNBO);
	}

	public void EOGJCKMBCNF(uint GLMHFKJLMDP, bool EDOBIOLCODL = false)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		IBLICCPGFPI = EDOBIOLCODL;
	}

	public List<PBABGDFGAPJ> EPIJJFKPEFF()
	{
		return KKBPEHGNKJM;
	}

	public bool CCDPNAIOCOO()
	{
		return CEONKPCCCBO?.MLLNNPOCEDM?.activeSelf ?? false;
	}

	public override void MHEEICBDOEE()
	{
		MNMNCPBAPGI.Clear();
		base.MHEEICBDOEE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(36002u, APABDEMLONP);
	}

	public override void BOGAIOIAONA()
	{
		base.BOGAIOIAONA();
		KOLJFDFKABL();
		OHMLCKEBCLL();
	}

	private void APABDEMLONP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is IDLLBLBKAIL iDLLBLBKAIL) || iDLLBLBKAIL.MCHAMAGIGPF.PMPBEJJIHAC != GetInstanceID() || iDLLBLBKAIL.EFKMDBBEEEG != 4)
		{
			return;
		}
		int dNKINNAGKKE = iDLLBLBKAIL.MCHAMAGIGPF.DNKINNAGKKE;
		if (dNKINNAGKKE == 0)
		{
			KPINCEIOENO.Clear();
			foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in NHHHPGAJJLP)
			{
				item.Value.JFKOOCMNOJE(0);
			}
			NHHHPGAJJLP.Clear();
			return;
		}
		DevelopProperty developProperty = (DevelopProperty)dNKINNAGKKE;
		uint num = Singleton<IPOOJMGOLIE>.Instance.NDNACCHCJHJ();
		if (NHHHPGAJJLP.Count >= num && iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			iDLLBLBKAIL.NOADDMHAKMA.isOn = false;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592033), num));
			return;
		}
		if (iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			NHHHPGAJJLP.Add(developProperty, iDLLBLBKAIL);
			KPINCEIOENO.Add(developProperty);
			iDLLBLBKAIL.JFKOOCMNOJE(KPINCEIOENO.Count);
			return;
		}
		int num2 = KPINCEIOENO.IndexOf(developProperty);
		if (num2 != -1)
		{
			KPINCEIOENO.Remove(developProperty);
			NHHHPGAJJLP.get_Item(developProperty).JFKOOCMNOJE(0);
			NHHHPGAJJLP.Remove(developProperty);
			for (int i = num2; i < KPINCEIOENO.Count; i++)
			{
				DevelopProperty key = KPINCEIOENO.get_Item(i);
				int num3 = NHHHPGAJJLP.get_Item(key).HJOFBGLFPBO();
				NHHHPGAJJLP.get_Item(key).JFKOOCMNOJE(num3 - 1);
			}
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		ELMHJAFHNBO = (List<PBABGDFGAPJ>)JPFCMHEDDEJ;
		EAIHMMGHLEM(ELMHJAFHNBO);
		LGCNDICBEGJ();
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HPFLAMIFKLA);
		CEONKPCCCBO.AFEFMOJEIME(1, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(2, PNNFCHOBOKK);
		CEONKPCCCBO.AFEFMOJEIME(3, PHMJOOOAGMJ);
		CEONKPCCCBO.AFEFMOJEIME(4, EFLFLEFCDOH);
	}

	public override void HJGEEPHJFBJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/> 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xF2*/;
	}

	private void CAJEEGNEHAB()
	{
		bool flag = false;
		Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP = NHHHPGAJJLP;
		if (nHHHPGAJJLP != null && nHHHPGAJJLP.Count <= 0 && EFLFLEFCDOH == 0)
		{
			flag = true;
		}
		else
		{
			Dictionary<DevelopProperty, IDLLBLBKAIL> nHHHPGAJJLP2 = NHHHPGAJJLP;
			if (nHHHPGAJJLP2 != null && nHHHPGAJJLP2.Count > 0 && EFLFLEFCDOH != 0)
			{
				int num = 0;
				foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in NHHHPGAJJLP)
				{
					num |= 1 << item.Value.MCHAMAGIGPF.JGHOMMNALCB;
				}
				flag = EFLFLEFCDOH == num;
			}
		}
		if (flag)
		{
			FAECOCFPCNL = new List<DevelopProperty>(KPINCEIOENO);
			CEGLONAFACK = new Dictionary<DevelopProperty, IDLLBLBKAIL>(NHHHPGAJJLP);
		}
	}

	public override void HEFKDEGEPCJ()
	{
		FFOAIPMKOKF();
		GEJNFGFOPHG();
		FIJIBCGDPBJ();
		CAJEEGNEHAB();
	}
}
