using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANGBEEHODEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NMLCGELCKDK
	{
		public uint OMPKIALFHKL;

		public int DMPHBCMIKDG;

		public NDHMMAOAIGH AMOIIDJFOIF;

		public NMLCGELCKDK()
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

	[CompilerGenerated]
	private sealed class ODNDEGBGGOJ
	{
		public FKLGDKPLALF slotChip;

		internal bool HFPAGCDFOHK(FKLGDKPLALF c)
		{
			return c.EJNJEKKMDMC == slotChip.EJNJEKKMDMC;
		}

		public ODNDEGBGGOJ()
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

	[CompilerGenerated]
	private sealed class LJGDOODILOH
	{
		public Action action;

		public LJGDOODILOH()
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

		internal void HMKEJLAHEPE()
		{
			action?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class CNFKPOJMKNE
	{
		public ANGBEEHODEE _003C_003E4__this;

		public MJHJCPICCOD item;

		public FKLGDKPLALF remouldChip;

		public int index;

		public CNFKPOJMKNE()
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

		internal void EPPPDHJEPAM()
		{
			_003C_003E4__this.JKINAFGDIDC(item, remouldChip.EJNJEKKMDMC, index);
		}
	}

	[CompilerGenerated]
	private sealed class IMIEEEIJNCC
	{
		public SortedDictionary<uint, uint> coreRealFeatureDict;

		public ANGBEEHODEE _003C_003E4__this;

		internal int DCLAAFLHAFE(uint x, uint y)
		{
			coreRealFeatureDict.TryGetValue(x, out var value);
			_003C_003E4__this.EMKJCCBCKFJ.TryGetValue(x, out var value2);
			coreRealFeatureDict.TryGetValue(y, out var value3);
			_003C_003E4__this.EMKJCCBCKFJ.TryGetValue(y, out var value4);
			uint value5 = value2 - value;
			uint num = value4 - value3;
			uint num2 = Singleton<LIKELBFEHGG>.Instance.MKKCPCPKAOF(x);
			uint num3 = Singleton<LIKELBFEHGG>.Instance.MKKCPCPKAOF(y);
			value = ((value > num2) ? num2 : value);
			value3 = ((value3 > num3) ? num2 : value3);
			value2 = ((value2 > num2) ? num2 : value2);
			value4 = ((value4 > num3) ? num2 : value4);
			int num4 = ((value == 0 && value2 != 0) ? 16 : 0);
			int num5 = ((value3 == 0 && value4 != 0) ? 16 : 0);
			int num6 = ((value2 == 0 && value != 0) ? 2 : 0);
			int num7 = ((value4 == 0 && value3 != 0) ? 2 : 0);
			int num8 = ((value < value2 && value != 0) ? 8 : 0);
			int num9 = ((value3 < value4 && value3 != 0) ? 8 : 0);
			int num10 = ((value > value2 && value2 != 0) ? 4 : 0);
			int num11 = ((value3 > value4 && value4 != 0) ? 4 : 0);
			return (num5 + num9 + num11 + num7).CompareTo(num4 + num8 + num10 + num6) * 2 + num.CompareTo(value5);
		}

		public IMIEEEIJNCC()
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

	[CompilerGenerated]
	private sealed class FPLMOFJICPJ
	{
		public bool isOn;

		public ANGBEEHODEE _003C_003E4__this;

		internal void MHKNJECAGIA(int o)
		{
			PDOCNHDPILG.DBMKKEFBMDF(isOn ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
			_003C_003E4__this.ALLNLEHBKFJ.SetIsOnWithoutNotify(isOn);
			for (int i = 0; i < _003C_003E4__this.CMKAMEELKEH.Count; i++)
			{
				if (_003C_003E4__this.CMKAMEELKEH.get_Item(i).EJNJEKKMDMC == _003C_003E4__this.BDHOBJKENEE.EJNJEKKMDMC)
				{
					_003C_003E4__this.ODBCCIGFLMH.GKHIABNLNHG(i);
				}
			}
		}

		public FPLMOFJICPJ()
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

	private NMLCGELCKDK IJEOHMPLPHK;

	private uint AJOLKBDEEKI;

	private int FBOMHPBLHKI;

	private DKNLBJLDEBP CJILPEAEDHP;

	[CompilerGenerated]
	private FKLGDKPLALF APJIPLHDAIE__BackingField;

	private DKNLBJLDEBP.OFEODGPIGGO HDGAMMEFPHN;

	private bool NFPEGJCGIIF = true;

	private readonly List<ANMAIAHMLEO> CMOIGGMNAON = new List<ANMAIAHMLEO>();

	private List<FKLGDKPLALF> CMKAMEELKEH = new List<FKLGDKPLALF>();

	private ComScreenItemV2 DEHEFBAMMLN;

	private HBOKDKMIKMM LKOPIOMDEEF;

	private HBOKDKMIKMM FHCMNFCKHLM;

	private ANMAIAHMLEO ECHIEBEEJNA;

	private CFGFPEDFLMB ALFCODCLLBB;

	private static readonly int IDHNKHMOEHN = Animator.StringToHash("Unlock");

	private Dictionary<MFIBNDNAIKP, uint> LFIILIEABIJ = new Dictionary<MFIBNDNAIKP, uint>();

	private static readonly int GMAAODLDPNI = Animator.StringToHash("Lock");

	private MJHJCPICCOD OHKCIDEALPH;

	private SortedDictionary<uint, uint> EMKJCCBCKFJ;

	private List<uint> DNAJFGAADML;

	private readonly List<CFGFPEDFLMB> LAIOHMFAMHP = new List<CFGFPEDFLMB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text GHKFPDKJFFK;

	private Text KOLGCLAAODI;

	private GFButton BIMNIPDAFBH;

	private GFToggle ALLNLEHBKFJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button FCECPNLLAIL;

	private Button AFBIAOOLFAA;

	private Button NKPGAOFJGDP;

	private RectTransform JODMKEBBKFA;

	private ScrollListChild MPMDAIADMLC;

	private ScrollListChild HMDFLDPPCDJ;

	private ScrollListChild DBCLPHPIPFA;

	private ScrollListChild OIJNJBIANHL;

	private ScrollListChild KOJNJGKDAMI;

	private ScrollListChild LCECGLGHPLA;

	private ScrollListChild OHGPENDIECF;

	private ScrollListChild MFBCOFNIJLI;

	private ScrollListChild EOKHLPHCPPP;

	private ScrollListChild CEPPMEBFJKI;

	private ScrollListChild BPKGLLCEHPA;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild MJPIALAJMAN;

	private ScrollListChild EANKKAFEAMA;

	private ScrollListChild IOHIHFBFPAF;

	private VirtualListEx ODBCCIGFLMH;

	private Image GIJIINIFICM;

	private Image KBGJNDJIPAD;

	private SuperGridScrollerController KOOKPGNBLAI;

	private RectTransform CIKIPLMPJHJ;

	private RectTransform LHEFOPPKDOG;

	private RectTransform HHNHMOMKONE;

	private Text FENCDNHLHJA;

	private RectTransform KKGAMFDDGIL;

	private RectTransform PIHDOMGIGDH;

	private RectTransform EGBFLDBIPFG;

	private RectTransform IFFKPHHMPPN;

	private bool CEKAFPAFLKP;

	private int IIONGCCJEPD => (int)IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP;

	private NDHMMAOAIGH GHCHBAONKHD => IJEOHMPLPHK.AMOIIDJFOIF;

	private FKLGDKPLALF BDHOBJKENEE
	{
		[CompilerGenerated]
		get
		{
			return APJIPLHDAIE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			APJIPLHDAIE__BackingField = value;
		}
	}

	private bool NCGCJAHKPCN => IJEOHMPLPHK.AMOIIDJFOIF != null;

	private void CPOPOICFLFE(bool NMBFAHLNFFF, Action EKKHGACDHMG)
	{
		LJGDOODILOH CS_0024_003C_003E8__locals2 = new LJGDOODILOH();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		if (NMBFAHLNFFF)
		{
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
			KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
			{
				CS_0024_003C_003E8__locals2.action?.Invoke();
			});
		}
		else
		{
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, NLHEFBAELJH);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		KOLGCLAAODI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChipName");
		BIMNIPDAFBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FoldState");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FCECPNLLAIL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEquip");
		AFBIAOOLFAA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnUnload");
		NKPGAOFJGDP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRepalce");
		MPMDAIADMLC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProfessionalNum");
		HMDFLDPPCDJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChipFeatureEntry");
		DBCLPHPIPFA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PointChange");
		OIJNJBIANHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_MasterEntry");
		KOJNJGKDAMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Chip");
		LCECGLGHPLA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet1");
		OHGPENDIECF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet2");
		MFBCOFNIJLI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet3");
		EOKHLPHCPPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet4");
		CEPPMEBFJKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet5");
		BPKGLLCEHPA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSet6");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		MJPIALAJMAN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChipAttributeDetail");
		EANKKAFEAMA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CoreFeatureDetail");
		IOHIHFBFPAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CoreAttributeDetail");
		ODBCCIGFLMH = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualList_Chip");
		GIJIINIFICM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GunIcon");
		KBGJNDJIPAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyIcon");
		ALLNLEHBKFJ = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Lock");
		KOOKPGNBLAI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollerFeatureGridController");
		CIKIPLMPJHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChipDetail");
		JODMKEBBKFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_CloseDetail");
		LHEFOPPKDOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Non");
		HHNHMOMKONE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTans_Detail");
		FENCDNHLHJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PresetTeamId");
		KKGAMFDDGIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PresetTeam");
		PIHDOMGIGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Prepare");
		EGBFLDBIPFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FeatureNon");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
	}

	private void HLEIPPIONKJ(bool EIBPAEHLIDB = false)
	{
		if (LAIOHMFAMHP.Count == 0)
		{
			OIJNJBIANHL.PNIJEOPHBEE();
		}
		List<uint> list = CJILPEAEDHP.FODADNJLKHO();
		for (int i = 0; i < list.Count; i++)
		{
			uint kCNFEPHPKNN = list.get_Item(i);
			CFGFPEDFLMB cFGFPEDFLMB = null;
			if (LAIOHMFAMHP.Count < list.Count)
			{
				cFGFPEDFLMB = new CFGFPEDFLMB(OIJNJBIANHL.JBJILGPFMHJ());
				LAIOHMFAMHP.Add(cFGFPEDFLMB);
			}
			else
			{
				cFGFPEDFLMB = LAIOHMFAMHP.get_Item(i);
			}
			ALPIPCJHNHH dCNCKLOKFJM = HDGAMMEFPHN.GPJFCFAMFEE(kCNFEPHPKNN);
			cFGFPEDFLMB.NHMPLNAGCBG(HDGAMMEFPHN.FLJCHOMOIJD, kCNFEPHPKNN, dCNCKLOKFJM, OIFDBFJFJEJ, EIBPAEHLIDB);
		}
		OIJNJBIANHL.GetComponent<GridLayoutGroup>().enabled = true;
	}

	private void OELKHCLLPOM()
	{
		HMDFLDPPCDJ.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			new HBOKDKMIKMM(HMDFLDPPCDJ.JBJILGPFMHJ()).FLALNIJDPHE(item.Key, item.Value, DGHMECMGPPD);
		}
		HMDFLDPPCDJ.GetComponent<GridLayoutGroup>().enabled = true;
	}

	private unsafe void HBOMMGHOHMH(LoopGridViewItem FDMMKGKDJHI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((short[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/];
		/*Error near IL_000a: Invalid branch target*/;
	}

	private void BECAFLGBOOC(bool JNFINIOCLBP)
	{
		FPLMOFJICPJ CS_0024_003C_003E8__locals9 = new FPLMOFJICPJ();
		CS_0024_003C_003E8__locals9.isOn = JNFINIOCLBP;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		Singleton<LIKELBFEHGG>.Instance.BCLCLBGGLNM(BDHOBJKENEE.EJNJEKKMDMC, (int o) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals9.isOn ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
			CS_0024_003C_003E8__locals9._003C_003E4__this.ALLNLEHBKFJ.SetIsOnWithoutNotify(CS_0024_003C_003E8__locals9.isOn);
			for (int i = 0; i < CS_0024_003C_003E8__locals9._003C_003E4__this.CMKAMEELKEH.Count; i++)
			{
				if (CS_0024_003C_003E8__locals9._003C_003E4__this.CMKAMEELKEH.get_Item(i).EJNJEKKMDMC == CS_0024_003C_003E8__locals9._003C_003E4__this.BDHOBJKENEE.EJNJEKKMDMC)
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.ODBCCIGFLMH.GKHIABNLNHG(i);
				}
			}
		});
	}

	private void MENDDGJDOHE(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		CNFKPOJMKNE CS_0024_003C_003E8__locals29 = new CNFKPOJMKNE();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals29.index < 0 || CS_0024_003C_003E8__locals29.index >= CMKAMEELKEH.Count)
		{
			return;
		}
		CS_0024_003C_003E8__locals29.item = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
		CS_0024_003C_003E8__locals29.remouldChip = CMKAMEELKEH.get_Item(CS_0024_003C_003E8__locals29.index);
		if (CS_0024_003C_003E8__locals29.item != null)
		{
			FKLGDKPLALF fKLGDKPLALF = CJILPEAEDHP.ALFNMINFOGN(FBOMHPBLHKI);
			if (BDHOBJKENEE != null && CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC == BDHOBJKENEE.EJNJEKKMDMC)
			{
				OHKCIDEALPH = CS_0024_003C_003E8__locals29.item;
				CS_0024_003C_003E8__locals29.remouldChip.FBFCHIFCLBO();
				OHKCIDEALPH.IBLKJPFNKJE.interactable = false;
			}
			CS_0024_003C_003E8__locals29.item.ANNIBBKJHLA(CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC, CS_0024_003C_003E8__locals29.remouldChip.EEIHHPDOLBF, CS_0024_003C_003E8__locals29.remouldChip.NLCEOGLCJCH, CS_0024_003C_003E8__locals29.remouldChip.AAFADPIBLFO, CS_0024_003C_003E8__locals29.remouldChip.CJDBGAAANPA, () =>
			{
				CS_0024_003C_003E8__locals29._003C_003E4__this.JKINAFGDIDC(CS_0024_003C_003E8__locals29.item, CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC, CS_0024_003C_003E8__locals29.index);
			}, IEIJKAKKJDO: false, EOIFINEGPDO: true);
			CS_0024_003C_003E8__locals29.item.NKKEJDKGIKJ(fKLGDKPLALF != null && CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC == fKLGDKPLALF.EJNJEKKMDMC);
			CS_0024_003C_003E8__locals29.item.KAEKFEPMOGF(BDHOBJKENEE != null && CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC == BDHOBJKENEE.EJNJEKKMDMC);
			CS_0024_003C_003E8__locals29.item.OJGJCLENOBA(fKLGDKPLALF != null && CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC == fKLGDKPLALF.EJNJEKKMDMC);
			CS_0024_003C_003E8__locals29.item.IBLKJPFNKJE.interactable = BDHOBJKENEE != null && CS_0024_003C_003E8__locals29.remouldChip.EJNJEKKMDMC != BDHOBJKENEE.EJNJEKKMDMC;
		}
	}

	private void PNBFBJNNDNA()
	{
		HDGAMMEFPHN = CJILPEAEDHP.EMGIHFPEFHO();
		GBMGAFPGJCP();
		BOJHJCJMECM();
		ODBCCIGFLMH.OOBMAFNFHCM();
		LODNKPAEEKB();
	}

	[CompilerGenerated]
	private void JCGFCNLFCCI()
	{
		if (NCGCJAHKPCN)
		{
			FDFEMDNNDJK();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<LIKELBFEHGG>.Instance.FAEFKAOPHHO(AJOLKBDEEKI, (uint)(FBOMHPBLHKI + 1), BDHOBJKENEE.EJNJEKKMDMC, (int BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398028));
			PNBFBJNNDNA();
		});
	}

	private void FDFEMDNNDJK()
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(BDHOBJKENEE.AAFADPIBLFO, GHCHBAONKHD);
		dKNLBJLDEBP?.MFIMIJGAMGD(BDHOBJKENEE.EJNJEKKMDMC);
		dKNLBJLDEBP?.COPECCIGOLL();
		ulong gNJBJFIDANB = CJILPEAEDHP.CGNPHDNDJIN(FBOMHPBLHKI);
		CJILPEAEDHP.MFIMIJGAMGD(gNJBJFIDANB);
		CJILPEAEDHP.NFKGNICIGFP(FBOMHPBLHKI, BDHOBJKENEE.EJNJEKKMDMC);
		CJILPEAEDHP.COPECCIGOLL();
		PNBFBJNNDNA();
	}

	[CompilerGenerated]
	private void GCDBJHFHGHI(int BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398030));
		PNBFBJNNDNA();
	}

	private void CGPJLKMOOOI(Action JJKNCOLEFOO)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(BDHOBJKENEE.AAFADPIBLFO);
		string jMMAOFKJOIM = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398050), eOICOPLMKAL.KHPNDKKKENF.MOLMKCBPIAH.EFBNCCHMFCE);
		GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), jMMAOFKJOIM, "", HBFIOEDMGFI: true, GNNJPGNLDAG.HFFBJIEBOAO.RemouldChip, BDHOBJKENEE, JJKNCOLEFOO);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
	}

	private void OCCDHCIDPEH()
	{
		Animator component = BIMNIPDAFBH.GetComponent<Animator>();
		NFPEGJCGIIF = !NFPEGJCGIIF;
		HHNHMOMKONE.KJKHOEOBEPE(!NFPEGJCGIIF);
		component.SetBool(IDHNKHMOEHN, !NFPEGJCGIIF);
		DDIHOMFLNBL();
		HLEIPPIONKJ();
	}

	private void NLJNPJKCION()
	{
		if (DEHEFBAMMLN != null && DEHEFBAMMLN.FNOOFEDENDP() is List<FKLGDKPLALF> cMKAMEELKEH)
		{
			DEHEFBAMMLN.LGCNDICBEGJ();
			CMKAMEELKEH = cMKAMEELKEH;
		}
		BDHOBJKENEE = CJILPEAEDHP.ALFNMINFOGN(FBOMHPBLHKI);
		if (DEHEFBAMMLN != null)
		{
			BOJHJCJMECM();
		}
		IFFKPHHMPPN.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!CMKAMEELKEH.Contains(BDHOBJKENEE))
		{
			if (CMKAMEELKEH.Count > 0)
			{
				BDHOBJKENEE = CMKAMEELKEH.First();
				OKEBAAANNMO(EIBPAEHLIDB: true);
			}
			else
			{
				BDHOBJKENEE = null;
				IFFKPHHMPPN.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (BDHOBJKENEE != null && BDHOBJKENEE.AAFADPIBLFO != AJOLKBDEEKI)
		{
			HDGAMMEFPHN.IHEHPJNPPGK(FBOMHPBLHKI, BDHOBJKENEE.EJNJEKKMDMC);
		}
		ODBCCIGFLMH.NDHGHLJMJKB = CMKAMEELKEH.Count;
		ODBCCIGFLMH.OOBMAFNFHCM();
		LHEFOPPKDOG.KJKHOEOBEPE(CMKAMEELKEH.Count == 0);
		LODNKPAEEKB();
	}

	[CompilerGenerated]
	private void EOOJONGNCMH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void DFFCDIEOOBO()
	{
		CIKIPLMPJHJ.KJKHOEOBEPE(BDHOBJKENEE != null);
		if (BDHOBJKENEE != null)
		{
			KOLGCLAAODI.text = BDHOBJKENEE.MOLMKCBPIAH;
			ALLNLEHBKFJ.SetIsOnWithoutNotify(BDHOBJKENEE.CJDBGAAANPA);
			ALLNLEHBKFJ.GetComponent<Animator>().SetBool(GMAAODLDPNI, BDHOBJKENEE.CJDBGAAANPA);
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(BDHOBJKENEE.NLCEOGLCJCH);
			KBGJNDJIPAD.NOKAKOLECDM(APCFNMEIDEM.LHADNHFKEGP(dataById.HJANMMINPGN + "_W"));
			KAPNJKHBDNH();
			OELKHCLLPOM();
		}
	}

	private void INBOLECCFDC(uint NLICOIEBJDC)
	{
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.KPCHJBOAKPH(EIOLKJPFNDD.gameObject, CMKAMEELKEH, NLJNPJKCION, NLICOIEBJDC);
		DEHEFBAMMLN.MJDAJBNFPFI(() =>
		{
			CPOPOICFLFE(NMBFAHLNFFF: true, () =>
			{
				DEHEFBAMMLN.OFBLAKBJHLF();
			});
		});
		DEHEFBAMMLN.PMCDMBHKPJN(() =>
		{
			CPOPOICFLFE(NMBFAHLNFFF: false, null);
		});
		DEHEFBAMMLN.JGOOHIABBHB(1);
		DEHEFBAMMLN.HJGEEPHJFBJ();
		NLJNPJKCION();
	}

	private void AKDFLFJPPDF()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		CEKAFPAFLKP = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
		});
		if (BDHOBJKENEE.AAFADPIBLFO != 0)
		{
			CGPJLKMOOOI(() =>
			{
				if (NCGCJAHKPCN)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398030));
					FDFEMDNNDJK();
				}
				else
				{
					DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<LIKELBFEHGG>.Instance.FAEFKAOPHHO(AJOLKBDEEKI, (uint)(FBOMHPBLHKI + 1), BDHOBJKENEE.EJNJEKKMDMC, (int BPHHALPPCME) =>
					{
						DLODMMBEMDK(NGADOECMJMP: true);
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398030));
						PNBFBJNNDNA();
					});
				}
			});
		}
		else
		{
			MDIEHGNBBDB();
		}
	}

	private void NPFFOAINPLL(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE < DNAJFGAADML.Count)
		{
			uint num = DNAJFGAADML.get_Item(JFDBEBMJNEE);
			if (FDMMKGKDJHI.DMLAAAJAFLL is HBOKDKMIKMM hBOKDKMIKMM)
			{
				CJILPEAEDHP.AFFKDCPJKPC().TryGetValue(num, out var value);
				hBOKDKMIKMM.KFOHAHEDAOP(num, value, EMKJCCBCKFJ.get_Item(num), KCGCGGJHPBI);
			}
		}
	}

	private void EIHCIPDHKAJ(uint DONIJOKCEHD, uint JJDBINEHHEK, int IKGONJPBOPE)
	{
		EANKKAFEAMA.PNIJEOPHBEE();
		LuaBindingNew component = EANKKAFEAMA.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		Transform transform = component.GMBACJEEACH<Transform>("mTrans_GrpAttribute");
		transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform parent = transform.parent;
		parent.IDHJKFFKNME(JLDANEKNAAH: false);
		Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mTrans_Sign");
		Text text = component.GMBACJEEACH<Text>("mText_Sign");
		aAKDAINNPBB.KJKHOEOBEPE(IKGONJPBOPE > 0);
		text.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398078), IKGONJPBOPE);
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		int num = 0;
		foreach (KeyValuePair<uint, NKIPIDONODB> item in kNILHBPDLDO.DIMJNKMKLIN)
		{
			LuaBindingNew component2 = ((parent.childCount <= num) ? UnityEngine.Object.Instantiate(transform, parent) : parent.GetChild(num)).GetComponent<LuaBindingNew>();
			component2.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool jLDANEKNAAH = item.Key == JJDBINEHHEK;
			component2.GMBACJEEACH<Transform>("mTrans_ImgNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<Transform>("mTrans_GrpNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<UIRichText>("mText_Describe").text = item.Value.BFMLOLHOLPC.EFBNCCHMFCE;
			string text2 = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			component2.GMBACJEEACH<Text>("mText_Level").text = text2 + item.Key;
			num++;
		}
		transform.GetComponentInParent<ScrollRect>().JICNEMENKGI((int)(JJDBINEHHEK - 1));
	}

	private void LIEBGENOCIH()
	{
		LCECGLGHPLA.PNIJEOPHBEE();
		OHGPENDIECF.PNIJEOPHBEE();
		MFBCOFNIJLI.PNIJEOPHBEE();
		EOKHLPHCPPP.PNIJEOPHBEE();
		CEPPMEBFJKI.PNIJEOPHBEE();
		BPKGLLCEHPA.PNIJEOPHBEE();
		CMOIGGMNAON.Add(new ANMAIAHMLEO(LCECGLGHPLA.JBJILGPFMHJ()));
		CMOIGGMNAON.Add(new ANMAIAHMLEO(OHGPENDIECF.JBJILGPFMHJ()));
		CMOIGGMNAON.Add(new ANMAIAHMLEO(MFBCOFNIJLI.JBJILGPFMHJ()));
		CMOIGGMNAON.Add(new ANMAIAHMLEO(EOKHLPHCPPP.JBJILGPFMHJ()));
		CMOIGGMNAON.Add(new ANMAIAHMLEO(CEPPMEBFJKI.JBJILGPFMHJ()));
		CMOIGGMNAON.Add(new ANMAIAHMLEO(BPKGLLCEHPA.JBJILGPFMHJ()));
	}

	private void JKINAFGDIDC(MJHJCPICCOD OIAPNLFMIFI, ulong GNJBJFIDANB, int JFDBEBMJNEE)
	{
		FKLGDKPLALF fKLGDKPLALF = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(GNJBJFIDANB, GHCHBAONKHD);
		fKLGDKPLALF.FBFCHIFCLBO();
		BDHOBJKENEE = fKLGDKPLALF;
		OHKCIDEALPH?.KAEKFEPMOGF(JMIBAFKJDJF: false);
		if (OHKCIDEALPH != null)
		{
			OHKCIDEALPH.IBLKJPFNKJE.interactable = true;
		}
		OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: true);
		OIAPNLFMIFI.IBLKJPFNKJE.interactable = false;
		OHKCIDEALPH = OIAPNLFMIFI;
		ODBCCIGFLMH.GKHIABNLNHG(JFDBEBMJNEE);
		OKEBAAANNMO(EIBPAEHLIDB: true);
	}

	private OONLPLPJHMF AIEMNIDGFAB()
	{
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOJNJGKDAMI.GHHMGPGKEBD());
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = mJHJCPICCOD.IGPGPFPFPKL().gameObject,
			DMLAAAJAFLL = mJHJCPICCOD
		};
	}

	private void MPCNKJNKGOL()
	{
		IJEOHMPLPHK = (NMLCGELCKDK)MMCIMBBDCPD.CEGOMBCLFEM;
		AJOLKBDEEKI = IJEOHMPLPHK.OMPKIALFHKL;
		FBOMHPBLHKI = IJEOHMPLPHK.DMPHBCMIKDG;
		CJILPEAEDHP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(AJOLKBDEEKI, IJEOHMPLPHK.AMOIIDJFOIF);
		HDGAMMEFPHN = CJILPEAEDHP.EMGIHFPEFHO();
	}

	private void DGHMECMGPPD(HBOKDKMIKMM LFGDGLGCHOD)
	{
		if (FHCMNFCKHLM == LFGDGLGCHOD)
		{
			LFNNOGAENPN(LFGDGLGCHOD.IIOABMACGMK.gameObject);
			return;
		}
		JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		FHCMNFCKHLM?.DLJNLGFJHMH(GFDABLKFBKG: false);
		FHCMNFCKHLM = LFGDGLGCHOD;
		LFGDGLGCHOD.DLJNLGFJHMH(GFDABLKFBKG: true);
		MJPIALAJMAN.KJKHOEOBEPE(JLDANEKNAAH: true);
		DDBEPIHMNAB(LFGDGLGCHOD.NIGNAOPNOIE, LFGDGLGCHOD.CBLHHMLLKCE, LFGDGLGCHOD.DOECKGKCLHN);
	}

	private void OIFDBFJFJEJ(CFGFPEDFLMB DJDDPBGLEGP)
	{
		if (ALFCODCLLBB == DJDDPBGLEGP)
		{
			LFNNOGAENPN(DJDDPBGLEGP.IIOABMACGMK.gameObject);
			return;
		}
		JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALFCODCLLBB?.DLJNLGFJHMH(GFDABLKFBKG: false);
		ALFCODCLLBB = DJDDPBGLEGP;
		DJDDPBGLEGP.DLJNLGFJHMH(GFDABLKFBKG: true);
		IOHIHFBFPAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		BKFICKHLHLC(DJDDPBGLEGP.LPALHNGBKAF);
	}

	private void HBACGGGLJHI()
	{
		BIMNIPDAFBH.ABKMCKCGHPF(OCCDHCIDPEH);
		FCECPNLLAIL.ABKMCKCGHPF(AKDFLFJPPDF);
		NKPGAOFJGDP.ABKMCKCGHPF(DAGFDCCEGJD);
		AFBIAOOLFAA.ABKMCKCGHPF(ACJMFFFOKJP);
		ALLNLEHBKFJ.LIBEDOBEFKF();
		ALLNLEHBKFJ.onValueChanged.AddListener(BECAFLGBOOC);
		EventTriggerListener.GMBACJEEACH(JODMKEBBKFA.gameObject).onClick = LFNNOGAENPN;
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		AFBIAOOLFAA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		NKPGAOFJGDP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCECPNLLAIL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		MKFMPMFFOLA.transform.parent.KJKHOEOBEPE(!NCGCJAHKPCN && LLODOHKONNJ.NHKPCEKHMKG == 30029);
		HKOJPDINBFE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALLNLEHBKFJ.KJKHOEOBEPE(!NCGCJAHKPCN);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	private void DDIHOMFLNBL()
	{
		IMIEEEIJNCC CS_0024_003C_003E8__locals7 = new IMIEEEIJNCC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		EMKJCCBCKFJ = HDGAMMEFPHN.AKMCEIMJLAD;
		CS_0024_003C_003E8__locals7.coreRealFeatureDict = CJILPEAEDHP.AFFKDCPJKPC();
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals7.coreRealFeatureDict)
		{
			if (!EMKJCCBCKFJ.ContainsKey(item.Key))
			{
				EMKJCCBCKFJ.Add(item.Key, 0u);
			}
		}
		DNAJFGAADML = EMKJCCBCKFJ.Keys.ToList();
		DNAJFGAADML.Sort((uint x, uint y) =>
		{
			CS_0024_003C_003E8__locals7.coreRealFeatureDict.TryGetValue(x, out var value);
			CS_0024_003C_003E8__locals7._003C_003E4__this.EMKJCCBCKFJ.TryGetValue(x, out var value2);
			CS_0024_003C_003E8__locals7.coreRealFeatureDict.TryGetValue(y, out var value3);
			CS_0024_003C_003E8__locals7._003C_003E4__this.EMKJCCBCKFJ.TryGetValue(y, out var value4);
			uint value5 = value2 - value;
			uint num = value4 - value3;
			uint num2 = Singleton<LIKELBFEHGG>.Instance.MKKCPCPKAOF(x);
			uint num3 = Singleton<LIKELBFEHGG>.Instance.MKKCPCPKAOF(y);
			value = ((value > num2) ? num2 : value);
			value3 = ((value3 > num3) ? num2 : value3);
			value2 = ((value2 > num2) ? num2 : value2);
			value4 = ((value4 > num3) ? num2 : value4);
			int num4 = ((value == 0 && value2 != 0) ? 16 : 0);
			int num5 = ((value3 == 0 && value4 != 0) ? 16 : 0);
			int num6 = ((value2 == 0 && value != 0) ? 2 : 0);
			int num7 = ((value4 == 0 && value3 != 0) ? 2 : 0);
			int num8 = ((value < value2 && value != 0) ? 8 : 0);
			int num9 = ((value3 < value4 && value3 != 0) ? 8 : 0);
			int num10 = ((value > value2 && value2 != 0) ? 4 : 0);
			int num11 = ((value3 > value4 && value4 != 0) ? 4 : 0);
			return (num5 + num9 + num11 + num7).CompareTo(num4 + num8 + num10 + num6) * 2 + num.CompareTo(value5);
		});
		EGBFLDBIPFG.KJKHOEOBEPE(DNAJFGAADML.Count == 0);
		KOOKPGNBLAI.FHFAPLPACHG(DNAJFGAADML.Count);
		KOOKPGNBLAI.OOBMAFNFHCM();
	}

	private void AKGOGLJIFOE()
	{
		CJILPEAEDHP.MFIMIJGAMGD(BDHOBJKENEE.EJNJEKKMDMC);
		CJILPEAEDHP.COPECCIGOLL();
		PNBFBJNNDNA();
	}

	[CompilerGenerated]
	private void ACFILGCPOFE()
	{
		DEHEFBAMMLN.OFBLAKBJHLF();
	}

	private void LODNKPAEEKB()
	{
		FKLGDKPLALF fKLGDKPLALF = CJILPEAEDHP.ALFNMINFOGN(FBOMHPBLHKI);
		AFBIAOOLFAA.transform.parent.KJKHOEOBEPE(BDHOBJKENEE != null && fKLGDKPLALF != null && fKLGDKPLALF.EJNJEKKMDMC == BDHOBJKENEE.EJNJEKKMDMC);
		NKPGAOFJGDP.transform.parent.KJKHOEOBEPE(BDHOBJKENEE != null && fKLGDKPLALF != null && fKLGDKPLALF.EJNJEKKMDMC != BDHOBJKENEE.EJNJEKKMDMC);
		FCECPNLLAIL.transform.parent.KJKHOEOBEPE(fKLGDKPLALF == null && BDHOBJKENEE != null);
	}

	private void ACJMFFFOKJP()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		CEKAFPAFLKP = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
		});
		if (NCGCJAHKPCN)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398026));
			AKGOGLJIFOE();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<LIKELBFEHGG>.Instance.NLAELPBPNIG(AJOLKBDEEKI, (uint)(FBOMHPBLHKI + 1), (int BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398026));
			PNBFBJNNDNA();
		});
	}

	private void KAPNJKHBDNH()
	{
		MPMDAIADMLC.PNIJEOPHBEE();
		LFIILIEABIJ.Clear();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			MFIBNDNAIKP nLCEOGLCJCH = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key).NLCEOGLCJCH;
			LFIILIEABIJ.TryGetValue(nLCEOGLCJCH, out var value);
			value += item.Value;
			LFIILIEABIJ.set_Item(nLCEOGLCJCH, value);
		}
		foreach (MFIBNDNAIKP value3 in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			if (LFIILIEABIJ.TryGetValue(value3, out var value2))
			{
				ONMLNDAMDLL.PFIIFNHHGAE(value3, value2.ToString(), MPMDAIADMLC, Color.white);
			}
		}
	}

	[CompilerGenerated]
	private void HINLLOPPDAP()
	{
		CPOPOICFLFE(NMBFAHLNFFF: false, null);
	}

	[CompilerGenerated]
	private void KHBLDAODIFG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void BLBALOHAHPJ(object BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
	}

	private void DDBEPIHMNAB(uint DONIJOKCEHD, uint JJDBINEHHEK, int IKGONJPBOPE)
	{
		MJPIALAJMAN.PNIJEOPHBEE();
		LuaBindingNew component = MJPIALAJMAN.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		Transform transform = component.GMBACJEEACH<Transform>("mTrans_GrpAttribute");
		Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mTrans_Sign");
		Text text = component.GMBACJEEACH<Text>("mText_Sign");
		transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform parent = transform.parent;
		parent.IDHJKFFKNME(JLDANEKNAAH: false);
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		aAKDAINNPBB.KJKHOEOBEPE(IKGONJPBOPE > 0);
		text.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398078), IKGONJPBOPE);
		int num = 0;
		foreach (KeyValuePair<uint, NKIPIDONODB> item in kNILHBPDLDO.DIMJNKMKLIN)
		{
			LuaBindingNew component2 = ((parent.childCount <= num) ? UnityEngine.Object.Instantiate(transform, parent) : parent.GetChild(num)).GetComponent<LuaBindingNew>();
			component2.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool jLDANEKNAAH = item.Key == JJDBINEHHEK;
			component2.GMBACJEEACH<Transform>("mTrans_ImgNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<Transform>("mTrans_GrpNow").KJKHOEOBEPE(jLDANEKNAAH);
			component2.GMBACJEEACH<UIRichText>("mText_Describe").text = item.Value.BFMLOLHOLPC.EFBNCCHMFCE;
			string text2 = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			component2.GMBACJEEACH<Text>("mText_Level").text = text2 + item.Key;
			num++;
		}
		transform.GetComponentInParent<ScrollRect>().JICNEMENKGI((int)(JJDBINEHHEK - 1));
	}

	private void PCIDCMNPMGG(ANMAIAHMLEO DHJABNOCKAK = null)
	{
		if (DHJABNOCKAK == null)
		{
			DHJABNOCKAK = CMOIGGMNAON.get_Item(FBOMHPBLHKI);
		}
		ODBCCIGFLMH.CHMBEHKCGJE(0);
		ECHIEBEEJNA?.DLJNLGFJHMH(GFDABLKFBKG: false);
		ECHIEBEEJNA = DHJABNOCKAK;
		DHJABNOCKAK.DLJNLGFJHMH(GFDABLKFBKG: true);
		ODBCCIGFLMH.content.PLEEIGGKEIJ<MonoScrollerFadeManager>().DHDDIAKBKOB();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(CJILPEAEDHP.FMKFMEAFALO).LIIAEDJDEMG;
		bool lBDEPFBJPOI = repeatedField[FBOMHPBLHKI] == repeatedField[DHJABNOCKAK.DMPHBCMIKDG];
		FBOMHPBLHKI = DHJABNOCKAK.DMPHBCMIKDG;
		DMFMBHMHLBO(lBDEPFBJPOI);
		OKEBAAANNMO(EIBPAEHLIDB: true);
	}

	public ANGBEEHODEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private void GOELJJPADHF(int BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398026));
		PNBFBJNNDNA();
	}

	private void DAGFDCCEGJD()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		CEKAFPAFLKP = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
		});
		if (BDHOBJKENEE.AAFADPIBLFO != 0)
		{
			CGPJLKMOOOI(() =>
			{
				if (NCGCJAHKPCN)
				{
					FDFEMDNNDJK();
				}
				else
				{
					DLODMMBEMDK(NGADOECMJMP: false);
					Singleton<LIKELBFEHGG>.Instance.FAEFKAOPHHO(AJOLKBDEEKI, (uint)(FBOMHPBLHKI + 1), BDHOBJKENEE.EJNJEKKMDMC, (int BPHHALPPCME) =>
					{
						DLODMMBEMDK(NGADOECMJMP: true);
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398028));
						PNBFBJNNDNA();
					});
				}
			});
		}
		else
		{
			JCGFCNLFCCI();
		}
	}

	private void DMFMBHMHLBO(bool LBDEPFBJPOI)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(CJILPEAEDHP.FMKFMEAFALO).LIIAEDJDEMG;
		HDGAMMEFPHN = CJILPEAEDHP.EMGIHFPEFHO();
		MFIBNDNAIKP mFIBNDNAIKP = MFIBNDNAIKP.Power;
		if (repeatedField.Count > FBOMHPBLHKI)
		{
			mFIBNDNAIKP = (MFIBNDNAIKP)repeatedField[FBOMHPBLHKI];
		}
		if (LBDEPFBJPOI && DEHEFBAMMLN != null)
		{
			CMKAMEELKEH = Singleton<LIKELBFEHGG>.Instance.AFJCHNKHCBP(mFIBNDNAIKP, GHCHBAONKHD);
			DEHEFBAMMLN.ELJBEGGFCNM(CMKAMEELKEH);
			DEHEFBAMMLN.LGCNDICBEGJ();
			DEHEFBAMMLN.HJGEEPHJFBJ();
			return;
		}
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		CMKAMEELKEH = Singleton<LIKELBFEHGG>.Instance.AFJCHNKHCBP(mFIBNDNAIKP, GHCHBAONKHD);
		INBOLECCFDC((uint)mFIBNDNAIKP);
	}

	private void CBMNLIOPMFE()
	{
		DBCLPHPIPFA.PNIJEOPHBEE();
		Dictionary<MFIBNDNAIKP, uint> fLJCHOMOIJD = HDGAMMEFPHN.FLJCHOMOIJD;
		int num = 1;
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item in fLJCHOMOIJD)
		{
			bool nINBDFJJMNM = num < fLJCHOMOIJD.Count;
			KONOFECHPFL kONOFECHPFL = new KONOFECHPFL(DBCLPHPIPFA.JBJILGPFMHJ());
			HDGAMMEFPHN.KKDLMIFNMFH.TryGetValue(item.Key, out var value);
			kONOFECHPFL.HLHNPGAEOJD(item.Key, item.Value, value, nINBDFJJMNM);
			num++;
		}
	}

	[CompilerGenerated]
	private void CNOPIPJMOPK(int BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398028));
		PNBFBJNNDNA();
	}

	private void PGAEGLKFIAL()
	{
		if (NCGCJAHKPCN)
		{
			FENCDNHLHJA.text = IIONGCCJEPD.ToString();
		}
		KKGAMFDDGIL.KJKHOEOBEPE(NCGCJAHKPCN && IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP != 0);
		PIHDOMGIGDH.KJKHOEOBEPE(NCGCJAHKPCN && IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP == 0);
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AJOLKBDEEKI);
		GHKFPDKJFFK.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		APCFNMEIDEM.PLDEMHHKIGI(GIJIINIFICM, "Avatar", AJOLKBDEEKI);
		HHNHMOMKONE.KJKHOEOBEPE(!NFPEGJCGIIF);
	}

	private void OKEBAAANNMO(bool EIBPAEHLIDB = false)
	{
		if (BDHOBJKENEE != null)
		{
			HDGAMMEFPHN = CJILPEAEDHP.EMGIHFPEFHO();
			HDGAMMEFPHN.IHEHPJNPPGK(FBOMHPBLHKI, BDHOBJKENEE.EJNJEKKMDMC);
		}
		DFFCDIEOOBO();
		GBMGAFPGJCP();
		DDIHOMFLNBL();
		HLEIPPIONKJ(EIBPAEHLIDB);
		CBMNLIOPMFE();
		LODNKPAEEKB();
	}

	[CompilerGenerated]
	private void MDIEHGNBBDB()
	{
		if (NCGCJAHKPCN)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398030));
			FDFEMDNNDJK();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<LIKELBFEHGG>.Instance.FAEFKAOPHHO(AJOLKBDEEKI, (uint)(FBOMHPBLHKI + 1), BDHOBJKENEE.EJNJEKKMDMC, (int BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(398030));
			PNBFBJNNDNA();
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		LFNNOGAENPN(null);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
		LAIOHMFAMHP.Clear();
	}

	private void LFNNOGAENPN(GameObject PJIBLJBPEAO)
	{
		JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		LKOPIOMDEEF?.DLJNLGFJHMH(GFDABLKFBKG: false);
		ALFCODCLLBB?.DLJNLGFJHMH(GFDABLKFBKG: false);
		FHCMNFCKHLM?.DLJNLGFJHMH(GFDABLKFBKG: false);
		LKOPIOMDEEF = null;
		ALFCODCLLBB = null;
		FHCMNFCKHLM = null;
		IOHIHFBFPAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		EANKKAFEAMA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MJPIALAJMAN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void ACNJLBOFJJG(object BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
	}

	[CompilerGenerated]
	private void ODHNLMEMINM()
	{
		CPOPOICFLFE(NMBFAHLNFFF: true, () =>
		{
			DEHEFBAMMLN.OFBLAKBJHLF();
		});
	}

	private void KCGCGGJHPBI(HBOKDKMIKMM LFGDGLGCHOD)
	{
		if (LKOPIOMDEEF == LFGDGLGCHOD)
		{
			LFNNOGAENPN(LFGDGLGCHOD.IIOABMACGMK.gameObject);
			return;
		}
		JODMKEBBKFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		LKOPIOMDEEF?.DLJNLGFJHMH(GFDABLKFBKG: false);
		LKOPIOMDEEF = LFGDGLGCHOD;
		LFGDGLGCHOD.DLJNLGFJHMH(GFDABLKFBKG: true);
		EANKKAFEAMA.KJKHOEOBEPE(JLDANEKNAAH: true);
		EIHCIPDHKAJ(LFGDGLGCHOD.NIGNAOPNOIE, LFGDGLGCHOD.CBLHHMLLKCE, LFGDGLGCHOD.DOECKGKCLHN);
	}

	private void BOJHJCJMECM()
	{
		ODNDEGBGGOJ CS_0024_003C_003E8__locals3 = new ODNDEGBGGOJ();
		CS_0024_003C_003E8__locals3.slotChip = CJILPEAEDHP.ALFNMINFOGN(FBOMHPBLHKI);
		if (CS_0024_003C_003E8__locals3.slotChip != null)
		{
			FKLGDKPLALF fKLGDKPLALF = CMKAMEELKEH.FirstOrDefault((FKLGDKPLALF c) => c.EJNJEKKMDMC == CS_0024_003C_003E8__locals3.slotChip.EJNJEKKMDMC);
			if (fKLGDKPLALF != null)
			{
				CMKAMEELKEH.Remove(fKLGDKPLALF);
				CMKAMEELKEH.Insert(0, fKLGDKPLALF);
			}
		}
	}

	private void CMKJCLCMDHG()
	{
		ODBCCIGFLMH.ABEOKLHACPO = AIEMNIDGFAB;
		ODBCCIGFLMH.PLPAJEHLGFB = MENDDGJDOHE;
	}

	private void BKFICKHLHLC(uint KCNFEPHPKNN)
	{
		IOHIHFBFPAF.PNIJEOPHBEE();
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		LuaBindingNew component = IOHIHFBFPAF.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		UIRichText uIRichText = component.GMBACJEEACH<UIRichText>("mText_MasterEntryDetail");
		component.GMBACJEEACH<Text>("mText_Name").text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		uIRichText.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
	}

	private void MEPFPAJIHML()
	{
		KOOKPGNBLAI.FNDPOPNPFMI = HBOMMGHOHMH;
		KOOKPGNBLAI.PLPAJEHLGFB = NPFFOAINPLL;
	}

	[CompilerGenerated]
	private void PGDLEJOMCIJ(object BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
	}

	private void GBMGAFPGJCP()
	{
		for (int i = 0; i < CMOIGGMNAON.Count; i++)
		{
			FKLGDKPLALF dCGFHPJOBND = CJILPEAEDHP.ALFNMINFOGN(i);
			CMOIGGMNAON.get_Item(i).CGGIPPAKLGL(CJILPEAEDHP.FMKFMEAFALO, dCGFHPJOBND, i, PCIDCMNPMGG);
			CMOIGGMNAON.get_Item(i).DLJNLGFJHMH(i == FBOMHPBLHKI);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MPCNKJNKGOL();
		CABFAEFNFJI();
		HBACGGGLJHI();
		LIEBGENOCIH();
		PGAEGLKFIAL();
		MEPFPAJIHML();
		CMKJCLCMDHG();
		GBMGAFPGJCP();
		PCIDCMNPMGG();
	}
}
