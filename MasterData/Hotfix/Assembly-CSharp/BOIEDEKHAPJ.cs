using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOIEDEKHAPJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum DEFGCAFMGBI
	{
		NotOwned,
		Used
	}

	public class JHKEPIJKCDB
	{
		[CompilerGenerated]
		private Action PACOCHEAKBG__BackingField;

		[CompilerGenerated]
		private Action LODGGBEEHMM__BackingField;

		[CompilerGenerated]
		private List<EOICOPLMKAL> EDCJECFCEOE__BackingField;

		[CompilerGenerated]
		private List<DEFGCAFMGBI> OFIONHDPNPP__BackingField;

		[CompilerGenerated]
		private List<(uint, uint)> GMLIAKEIKLF__BackingField;

		[CompilerGenerated]
		private List<uint> JJEKAAHPIKN__BackingField;

		[CompilerGenerated]
		private bool KLFKNHDFMHB__BackingField;

		public Action DMMDHLCMGFG
		{
			[CompilerGenerated]
			get
			{
				return PACOCHEAKBG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PACOCHEAKBG__BackingField = value;
			}
		}

		public Action EPBNMMAHFHB
		{
			[CompilerGenerated]
			get
			{
				return LODGGBEEHMM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LODGGBEEHMM__BackingField = value;
			}
		}

		public List<EOICOPLMKAL> OHEODCOHKOB
		{
			[CompilerGenerated]
			get
			{
				return EDCJECFCEOE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EDCJECFCEOE__BackingField = value;
			}
		}

		public List<DEFGCAFMGBI> LCFKOMDGHGL
		{
			[CompilerGenerated]
			get
			{
				return OFIONHDPNPP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OFIONHDPNPP__BackingField = value;
			}
		}

		public List<(uint, uint)> LBOHDKMPONH
		{
			[CompilerGenerated]
			get
			{
				return GMLIAKEIKLF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GMLIAKEIKLF__BackingField = value;
			}
		}

		public List<uint> KEKLAAJHJGM
		{
			[CompilerGenerated]
			get
			{
				return JJEKAAHPIKN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JJEKAAHPIKN__BackingField = value;
			}
		}

		public bool NMPPMEGNDGF
		{
			[CompilerGenerated]
			get
			{
				return KLFKNHDFMHB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KLFKNHDFMHB__BackingField = value;
			}
		}

		public bool POGACAJCLAK()
		{
			if (KEKLAAJHJGM != null)
			{
				return KEKLAAJHJGM.Count > 0;
			}
			return false;
		}

		public bool IDAGAFGBCHM()
		{
			if (LBOHDKMPONH != null)
			{
				return LBOHDKMPONH.Count > 0;
			}
			return false;
		}

		public JHKEPIJKCDB(List<EOICOPLMKAL> OHEODCOHKOB, List<DEFGCAFMGBI> LCFKOMDGHGL, bool NMPPMEGNDGF, List<(uint, uint)> LBOHDKMPONH, List<uint> KEKLAAJHJGM, Action DMMDHLCMGFG, Action EPBNMMAHFHB)
		{
			this.DMMDHLCMGFG = DMMDHLCMGFG;
			this.EPBNMMAHFHB = EPBNMMAHFHB;
			this.OHEODCOHKOB = OHEODCOHKOB;
			this.LCFKOMDGHGL = LCFKOMDGHGL;
			this.NMPPMEGNDGF = NMPPMEGNDGF;
			this.LBOHDKMPONH = LBOHDKMPONH;
			this.KEKLAAJHJGM = KEKLAAJHJGM;
		}

		public bool PBMBDDBECPB()
		{
			if (OHEODCOHKOB != null)
			{
				return OHEODCOHKOB.Count > 0;
			}
			return false;
		}

		public static JHKEPIJKCDB OACDILKFKNL(List<HACMPHIEALO.HJANBGNEEHM> LOKMMAHKFPA, Action DMMDHLCMGFG, Action EPBNMMAHFHB)
		{
			List<EOICOPLMKAL> list = null;
			List<DEFGCAFMGBI> list2 = null;
			List<(uint, uint)> list3 = null;
			foreach (HACMPHIEALO.HJANBGNEEHM item in LOKMMAHKFPA)
			{
				if (item.MHHHCICOKGF())
				{
					if (list == null)
					{
						list = new List<EOICOPLMKAL>();
						list2 = new List<DEFGCAFMGBI>();
					}
					EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
					eOICOPLMKAL.PKBKGFGNFBL(item.JAEDCKKNHKM, FLFEPEIKMCB: true);
					list.Add(eOICOPLMKAL);
					list2.Add(DEFGCAFMGBI.NotOwned);
					continue;
				}
				if (list3 == null)
				{
					list3 = new List<(uint, uint)>();
				}
				if (item.OOEILBDMNNK != null)
				{
					foreach (uint item2 in item.OOEILBDMNNK)
					{
						list3.Add((item.OMPKIALFHKL, item2));
					}
				}
				if (item.PCFJHEDCCAJ == null)
				{
					continue;
				}
				foreach (uint item3 in item.PCFJHEDCCAJ)
				{
					list3.Add((item.OMPKIALFHKL, item3));
				}
			}
			return new JHKEPIJKCDB(list, list2, NMPPMEGNDGF: false, list3, null, DMMDHLCMGFG, EPBNMMAHFHB);
		}
	}

	private JHKEPIJKCDB NEEBPPIPBBP;

	private List<POHHMJFNEAD> KGDLBEPCJAH = new List<POHHMJFNEAD>();

	private List<HAHJPDOCNJA> AAINOFFMGAM = new List<HAHJPDOCNJA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform BCACFEJLOHH;

	private UIRichText EIPNMAANCAG;

	private RectTransform GIFPJEBIGIA;

	private ScrollListChild FIADCHLCLKP;

	private RectTransform PPEODLCHEJP;

	private ScrollListChild FJNKFGEOHGC;

	private Button EKLHLCICAGO;

	private Button HLBCLDBCECP;

	private Text OBFDBOFHBIL;

	private ScrollRect BHNLCJJCGPO;

	private RectTransform NCDFEKJBIBL;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private uint NJAJAKAPCAM()
	{
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.AHKECFPCJMB;
		uint num2 = Singleton<BGOLELMCJCK>.Instance.MHGAHHKJAFJ;
		new List<BAIKBMBFLNB>();
		MEPCGBPLBCN dataById = LKPKEOCIFAI.EMGNJCGAOEH.GetDataById(num2);
		if (dataById == null)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			BAIKBMBFLNB dataById2 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num3);
			if (dataById2.PAPJDGEPNMB == num && !Singleton<BGOLELMCJCK>.Instance.DFHBDCFPNAB(dataById2.BJHIGAPDGBP))
			{
				return dataById2.BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	private void MOHDNBGNGCM()
	{
		bool flag = NEEBPPIPBBP.PBMBDDBECPB();
		AGAKLCLLJEN.FPNPPHIPMGF(GIFPJEBIGIA, flag);
		if (!flag)
		{
			return;
		}
		ICGIBJMKKJL.IIKAEJAGLLB(NEEBPPIPBBP.OHEODCOHKOB.Count == NEEBPPIPBBP.LCFKOMDGHGL.Count, "长度不匹配!");
		bool flag2 = true;
		bool flag3 = true;
		for (int i = 0; i < NEEBPPIPBBP.OHEODCOHKOB.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = NEEBPPIPBBP.OHEODCOHKOB.get_Item(i);
			DEFGCAFMGBI dEFGCAFMGBI = NEEBPPIPBBP.LCFKOMDGHGL.get_Item(i);
			POHHMJFNEAD pOHHMJFNEAD = new POHHMJFNEAD(FIADCHLCLKP.GHHMGPGKEBD());
			pOHHMJFNEAD.FOJAFJINCEN(NMBFAHLNFFF: false);
			pOHHMJFNEAD.FNOENKPNKHI(eOICOPLMKAL.OMPKIALFHKL, i, AHENODLBMJL);
			KGDLBEPCJAH.Add(pOHHMJFNEAD);
			bool flag4 = dEFGCAFMGBI == DEFGCAFMGBI.NotOwned;
			bool flag5 = dEFGCAFMGBI == DEFGCAFMGBI.Used;
			if (NEEBPPIPBBP.NMPPMEGNDGF)
			{
				pOHHMJFNEAD.LFFDGKJDOLF(flag4);
				pOHHMJFNEAD.PPFLFFGMGJO(flag5);
			}
			else
			{
				pOHHMJFNEAD.LFFDGKJDOLF(ECACABAAFDJ: false);
				pOHHMJFNEAD.PPFLFFGMGJO(ECACABAAFDJ: false);
			}
			flag2 &= flag4;
			flag3 &= flag5;
		}
		if (flag2)
		{
			AGAKLCLLJEN.MEGBENKDIPG(OBFDBOFHBIL, HOMJKCMHFCE.OEFJKLGKDEC(390512));
		}
		else if (flag3)
		{
			AGAKLCLLJEN.MEGBENKDIPG(OBFDBOFHBIL, HOMJKCMHFCE.OEFJKLGKDEC(390513));
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(OBFDBOFHBIL, HOMJKCMHFCE.OEFJKLGKDEC(390513));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		BCACFEJLOHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffTipsRoot");
		EIPNMAANCAG = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Bufftips");
		GIFPJEBIGIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunTipsRoot");
		FIADCHLCLKP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Gun");
		PPEODLCHEJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TalentTipsRoot");
		FJNKFGEOHGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Talent");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		OBFDBOFHBIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunTitle");
		BHNLCJJCGPO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_TipsRoot");
		NCDFEKJBIBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPsContainer_Detail");
	}

	private void KIBABIOKJFN()
	{
		bool flag = NEEBPPIPBBP.IDAGAFGBCHM();
		AGAKLCLLJEN.FPNPPHIPMGF(PPEODLCHEJP, flag);
		if (!flag)
		{
			return;
		}
		foreach (var (gLMHFKJLMDP, eGKGCKCLHHJ) in NEEBPPIPBBP.LBOHDKMPONH)
		{
			new HAHJPDOCNJA(FJNKFGEOHGC.JBJILGPFMHJ()).PKBKGFGNFBL(gLMHFKJLMDP, eGKGCKCLHHJ);
		}
	}

	private void DHDFOFCDCND()
	{
	}

	private void OPAEOANOMJP()
	{
		bool flag = NEEBPPIPBBP.POGACAJCLAK();
		AGAKLCLLJEN.FPNPPHIPMGF(BCACFEJLOHH, flag);
		if (flag)
		{
			BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(NEEBPPIPBBP.KEKLAAJHJGM.get_Item(0));
			uint num = NJAJAKAPCAM();
			BAIKBMBFLNB dataById2 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num);
			string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390511), $"<keyword={NEEBPPIPBBP.KEKLAAJHJGM.get_Item(0)}>{dataById.LFGKLDPELDJ.EFBNCCHMFCE}</keyword>", $"<keyword={num}>{dataById2.LFGKLDPELDJ.EFBNCCHMFCE}</keyword>");
			AGAKLCLLJEN.MEGBENKDIPG(EIPNMAANCAG, iHIJNGMLPPK);
		}
	}

	private void LFLOKFMOHOK(string KPCLALOPPDC, PointerEventData DMLAAAJAFLL)
	{
		BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(KPCLALOPPDC.KBPCOLMMOPB());
		if (dataById != null)
		{
			OCMHIFBHOMD.IIIFEDDCEPK iIIFEDDCEPK = new OCMHIFBHOMD.IIIFEDDCEPK();
			iIIFEDDCEPK.HAMLNLPHDEN = new List<OCMHIFBHOMD.CDOFBNAEOPG>();
			iIIFEDDCEPK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(390180);
			OCMHIFBHOMD.CDOFBNAEOPG item = new OCMHIFBHOMD.CDOFBNAEOPG
			{
				NFFKJPBFJEF = OCMHIFBHOMD.ACELKAKFCMK.GuildBoss,
				EPHODNLCHGK = true,
				CEGOMBCLFEM = new OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO
				{
					IHFGDHGIMHD = true,
					LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>
					{
						new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
						{
							MCECGOJNAPA = dataById.CPDJOLKJDGL
						}
					}
				}
			};
			iIIFEDDCEPK.HAMLNLPHDEN.Add(item);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatBuffDialog, iIIFEDDCEPK);
		}
	}

	private void DHDPIBDBOLO()
	{
		foreach (POHHMJFNEAD item in KGDLBEPCJAH)
		{
			item.FOJAFJINCEN(NMBFAHLNFFF: true);
			item.MHEEICBDOEE();
		}
		KGDLBEPCJAH.Clear();
	}

	protected override void FALCDMCOLAO()
	{
		DHDPIBDBOLO();
		PBLPAKCELNL();
		DHDFOFCDCND();
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
		AGAKLCLLJEN.IHDPIKDLLLP(MDOKDHOMPNJ, GPHNFJHIPEF);
		AGAKLCLLJEN.IHDPIKDLLLP(EKLHLCICAGO, KFCMFJDMEJO);
		AGAKLCLLJEN.IHDPIKDLLLP(HLBCLDBCECP, KPEEPFJDGAN);
		base.FALCDMCOLAO();
	}

	private void PBLPAKCELNL()
	{
		foreach (HAHJPDOCNJA item in AAINOFFMGAM)
		{
			item.MHEEICBDOEE();
		}
		AAINOFFMGAM.Clear();
		FJNKFGEOHGC.PNIJEOPHBEE();
	}

	private void AHENODLBMJL(int JFDBEBMJNEE)
	{
		NNIBKCGLBNI nNIBKCGLBNI = new NNIBKCGLBNI();
		nNIBKCGLBNI.MDDGHKKLDJJ = true;
		nNIBKCGLBNI.PENBKGDBKDB = NEEBPPIPBBP.OHEODCOHKOB;
		nNIBKCGLBNI.PLNDEKDFFBJ = JFDBEBMJNEE;
		nNIBKCGLBNI.EDCKDNHNMFD = false;
		nNIBKCGLBNI.LIFLGPHCNNJ = HOMJKCMHFCE.OEFJKLGKDEC(390525);
		nNIBKCGLBNI.JLOCIPFFCOB = HOMJKCMHFCE.OEFJKLGKDEC(390523);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComChrInfoDialog, nNIBKCGLBNI);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GPHNFJHIPEF()
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE2*/;
	}

	private void KFCMFJDMEJO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		NEEBPPIPBBP.DMMDHLCMGFG?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NEEBPPIPBBP = (JHKEPIJKCDB)MMCIMBBDCPD.CEGOMBCLFEM;
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
		AGAKLCLLJEN.IBMAIAPBOFM(MDOKDHOMPNJ, GPHNFJHIPEF);
		AGAKLCLLJEN.IBMAIAPBOFM(EKLHLCICAGO, KFCMFJDMEJO);
		AGAKLCLLJEN.IBMAIAPBOFM(HLBCLDBCECP, KPEEPFJDGAN);
		EIPNMAANCAG.EDGMLECEGOB(LFLOKFMOHOK, LMIFAPIKJAL: false);
		OPAEOANOMJP();
		MOHDNBGNGCM();
		KIBABIOKJFN();
		AGAKLCLLJEN.MANOOFEBNEE(BHNLCJJCGPO);
	}

	private void KPEEPFJDGAN()
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE2*/;
	}

	public BOIEDEKHAPJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
