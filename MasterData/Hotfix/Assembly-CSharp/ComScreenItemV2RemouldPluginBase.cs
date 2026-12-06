using System.Collections.Generic;
using CommonFrameWork;

public class ComScreenItemV2RemouldPluginBase : ComScreenItemV2
{
	public enum PDGNMICPMDD
	{
		RankListIndex,
		GunTypeListIndex,
		SubTypeListIndex,
		RankQuickListIndex,
		MainEntryIndex,
		SubEntryLevelIndex
	}

	public enum GGDFCPEDKEG
	{
		Rank = 250048,
		GetTime = 56,
		Rank3 = 398062,
		Rank4 = 398063,
		Rank5 = 398064
	}

	public class DMPCOMJENIO : CELIGHEOLLK
	{
		private GGDFCPEDKEG BDCJAKMAIIC;

		public GGDFCPEDKEG IDFOMEDOOAE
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

		public DMPCOMJENIO()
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

	protected List<int> OODBNECIIDD;

	protected List<int> DCNEJNHAKOL;

	protected List<int> NENJCGIDDEP;

	protected List<int> EGKLCIHHIAN = new List<int> { 3, 2, 1 };

	protected int HGPPPOMEIPE;

	protected int LPCBLKILEMB;

	protected int DNLEAAJELLK;

	protected int DBACAKNMODN;

	protected int JLCGGMBJAHH;

	protected List<DMPCOMJENIO> IJFDDIHHJAI = new List<DMPCOMJENIO>(4);

	protected List<FKLGDKPLALF> BFPFFDAJJBF = new List<FKLGDKPLALF>();

	protected List<FKLGDKPLALF> CGJMMCMDOEJ = new List<FKLGDKPLALF>();

	private uint NLICOIEBJDC;

	public override string APPKJGCOPBM => "RemouldPluginSortType";

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void OBIBHNGNHKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	protected void JJJFAEODEFI()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(398073);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<KNILHBPDLDO> list2 = Singleton<LIKELBFEHGG>.Instance.CMCPECCJPLP(DIAIGAPGEKG: true, NLICOIEBJDC);
		for (int i = 0; i < list2.Count; i++)
		{
			KNILHBPDLDO kNILHBPDLDO = list2.get_Item(i);
			string iOAPGLKFCIM = kNILHBPDLDO.IOAPGLKFCIM;
			list.Add(new DMCIOPEEOME(i + 1, iOAPGLKFCIM, (int)kNILHBPDLDO.NIGNAOPNOIE, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(4, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(4, 0);
		CEONKPCCCBO.PHCPHAKNIEO.TryGetValue(4, out var value);
		value?.EEICGDNBCHC.SetSiblingIndex(1);
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, LPCBLKILEMB);
		CEONKPCCCBO.AFEFMOJEIME(4, JLCGGMBJAHH);
		CEONKPCCCBO.AFEFMOJEIME(2, DNLEAAJELLK);
		CEONKPCCCBO.AFEFMOJEIME(5, DBACAKNMODN);
	}

	public void MOKJDJEMCMH(uint NLICOIEBJDC)
	{
		this.NLICOIEBJDC = NLICOIEBJDC;
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
	}

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		GOJDAGMPKNB();
		PCDNNKCNNGH();
	}

	public override void HJGEEPHJFBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void AKHPANHMLIF()
	{
		DMPCOMJENIO oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (DMPCOMJENIO item in IJFDDIHHJAI)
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

	public override void LGCNDICBEGJ()
	{
		if (SortId != 0)
		{
			GGDFCPEDKEG sortId = (GGDFCPEDKEG)SortId;
			if (sortId == GGDFCPEDKEG.GetTime)
			{
				CGJMMCMDOEJ.Sort((FKLGDKPLALF a, FKLGDKPLALF b) => b.EJNJEKKMDMC.CompareTo(a.EJNJEKKMDMC));
			}
			else
			{
				CGJMMCMDOEJ.Sort((FKLGDKPLALF a, FKLGDKPLALF b) => b.IILPPJKCLIO.CompareTo(a.IILPPJKCLIO) * 4 + a.EEIHHPDOLBF.CompareTo(b.EEIHHPDOLBF) * 2 + b.EJNJEKKMDMC.CompareTo(a.EJNJEKKMDMC));
			}
		}
		else
		{
			CGJMMCMDOEJ.Sort((FKLGDKPLALF a, FKLGDKPLALF b) => b.IILPPJKCLIO.CompareTo(a.IILPPJKCLIO) * 2 + a.EEIHHPDOLBF.CompareTo(b.EEIHHPDOLBF));
		}
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	public override void FIJIBCGDPBJ()
	{
		LGCNDICBEGJ();
		base.FIJIBCGDPBJ();
	}

	protected void CKDBKBCFCPB()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(250048);
		OODBNECIIDD = new List<int>();
		foreach (DJOBJEPIONA item in LKPKEOCIFAI.CMCNJMOHNEO.GetList())
		{
			if (item.IHCHOJFOAAJ != 2)
			{
				OODBNECIIDD.Add((int)item.IHCHOJFOAAJ);
			}
		}
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < OODBNECIIDD.Count; i++)
		{
			int num = OODBNECIIDD.get_Item(i);
			string bKEKLECCHAF2 = HOMJKCMHFCE.OEFJKLGKDEC(250042 + num);
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	protected virtual bool DMJFKAFGGKF(FKLGDKPLALF OIAPNLFMIFI)
	{
		if (CEONKPCCCBO.ENAIADAGBCM(0, (int)OIAPNLFMIFI.IILPPJKCLIO) && CEONKPCCCBO.ENAIADAGBCM(1, (int)OIAPNLFMIFI.NLCEOGLCJCH) && CEONKPCCCBO.ENAIADAGBCM(2, (int)OIAPNLFMIFI.OKFIDNJMIKI) && CEONKPCCCBO.ENAIADAGBCM(4, (int)OIAPNLFMIFI.HMCLILKCIGG()))
		{
			return CEONKPCCCBO.ENAIADAGBCM(5, (int)OIAPNLFMIFI.LPPJPHEEGCC());
		}
		return false;
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (DMPCOMJENIO item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		BFPFFDAJJBF = new List<FKLGDKPLALF>(JPFCMHEDDEJ as List<FKLGDKPLALF>);
		CGJMMCMDOEJ = new List<FKLGDKPLALF>(BFPFFDAJJBF);
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		LPCBLKILEMB = CEONKPCCCBO.NEIGHNDNDKE(1);
		JLCGGMBJAHH = CEONKPCCCBO.NEIGHNDNDKE(4);
		DNLEAAJELLK = CEONKPCCCBO.NEIGHNDNDKE(2);
		DBACAKNMODN = CEONKPCCCBO.NEIGHNDNDKE(5);
		ONNDFDHEBOP();
		bool flag = HGPPPOMEIPE != 0 || LPCBLKILEMB != 0 || JLCGGMBJAHH != 0 || DNLEAAJELLK != 0 || DBACAKNMODN != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	protected void ONNDFDHEBOP()
	{
		if (HGPPPOMEIPE == 0 && LPCBLKILEMB == 0 && DNLEAAJELLK == 0 && JLCGGMBJAHH == 0 && DBACAKNMODN == 0)
		{
			CGJMMCMDOEJ = new List<FKLGDKPLALF>(BFPFFDAJJBF);
			return;
		}
		CGJMMCMDOEJ.Clear();
		foreach (FKLGDKPLALF item in BFPFFDAJJBF)
		{
			if (DMJFKAFGGKF(item))
			{
				CGJMMCMDOEJ.Add(item);
			}
		}
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	protected void GOJDAGMPKNB()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(398053);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		DCNEJNHAKOL = new List<int>();
		foreach (NJEACMNLNFB item in LKPKEOCIFAI.POFLOCECNIK.GetList())
		{
			DCNEJNHAKOL.Add((int)item.IHCHOJFOAAJ);
		}
		for (int i = 0; i < DCNEJNHAKOL.Count; i++)
		{
			int num = DCNEJNHAKOL.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(num).MOLMKCBPIAH.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	protected virtual void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new DMPCOMJENIO
		{
			IDFOMEDOOAE = GGDFCPEDKEG.Rank,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(250048)
		});
		IJFDDIHHJAI.Add(new DMPCOMJENIO
		{
			IDFOMEDOOAE = GGDFCPEDKEG.GetTime,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(56)
		});
	}

	protected void CMMLNICOHGO()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(398074);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < EGKLCIHHIAN.Count; i++)
		{
			int kEOKLJNKNIP = EGKLCIHHIAN.get_Item(i);
			string bKEKLECCHAF2 = HOMJKCMHFCE.OEFJKLGKDEC(398075 + i);
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, kEOKLJNKNIP, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(5, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(5, 0);
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
	}

	protected void PCDNNKCNNGH()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(398054);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		NENJCGIDDEP = new List<int>();
		foreach (NJEACMNLNFB item in LKPKEOCIFAI.POFLOCECNIK.GetList())
		{
			NENJCGIDDEP.Add((int)item.IHCHOJFOAAJ);
		}
		for (int i = 0; i < NENJCGIDDEP.Count; i++)
		{
			int num = NENJCGIDDEP.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(num).MOLMKCBPIAH.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}
}
