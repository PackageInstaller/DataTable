using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAAKOMEFBDA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class EMCCJBJLAFC
	{
		public uint OMPKIALFHKL;

		public NDHMMAOAIGH AMOIIDJFOIF;

		public Action HFLANMONGEC;

		public EMCCJBJLAFC()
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

	private uint AJOLKBDEEKI;

	private EMCCJBJLAFC IJEOHMPLPHK;

	private uint DFIBFEHLPGA;

	private KOOODOBOGBA.OFPKOLFGBEM DDEBMOENKHH = KOOODOBOGBA.OFPKOLFGBEM.Default;

	private IFGIIKLHPHA PPPDHODNAIF;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FFELGEGMHBP;

	private GFButton HNHEBIMJKEK;

	private GFButton LEBBBCEBLGB;

	private Button DNPHKJDIMJG;

	private Image IIELFLBGACH;

	private Text MFFCCEMAJJE;

	private RectTransform IDCJMGMHKAN;

	private RectTransform LALGEPPLINM;

	private Text FENCDNHLHJA;

	private RectTransform KKGAMFDDGIL;

	private RectTransform PIHDOMGIGDH;

	private int PLPAHGFJAMC => (int)IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP;

	private NDHMMAOAIGH GHCHBAONKHD => IJEOHMPLPHK.AMOIIDJFOIF;

	private void GJKBNCHJCFD()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AJOLKBDEEKI);
		MFFCCEMAJJE.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		APCFNMEIDEM.PLDEMHHKIGI(IIELFLBGACH, "Avatar", AJOLKBDEEKI);
		FENCDNHLHJA.text = PLPAHGFJAMC.ToString();
		KKGAMFDDGIL.KJKHOEOBEPE(IJEOHMPLPHK.AMOIIDJFOIF != null && IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP != 0);
		PIHDOMGIGDH.KJKHOEOBEPE(IJEOHMPLPHK.AMOIIDJFOIF != null && IJEOHMPLPHK.AMOIIDJFOIF.BJHIGAPDGBP == 0);
		uint obj = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(AJOLKBDEEKI, GHCHBAONKHD).FMKFMEAFALO;
		LALGEPPLINM.KJKHOEOBEPE(DFIBFEHLPGA.Equals(obj));
		HNHEBIMJKEK.KJKHOEOBEPE(!DFIBFEHLPGA.Equals(obj));
		IDCJMGMHKAN.KJKHOEOBEPE(!DFIBFEHLPGA.Equals(obj));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFELGEGMHBP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChildList_Core");
		HNHEBIMJKEK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("Confirm_Btn");
		LEBBBCEBLGB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("CloseBg_Btn");
		DNPHKJDIMJG = EBPOFLJGDIC.GMBACJEEACH<Button>("Close_Btn");
		IIELFLBGACH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconIcon");
		MFFCCEMAJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IconName");
		IDCJMGMHKAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChangeCoreTip");
		LALGEPPLINM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiping");
		FENCDNHLHJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PresetTeamId");
		KKGAMFDDGIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PresetTeam");
		PIHDOMGIGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Prepare");
	}

	private void FEIDCFJENKH()
	{
		HNHEBIMJKEK.ABKMCKCGHPF(KFCMFJDMEJO);
		DNPHKJDIMJG.ABKMCKCGHPF(GPHNFJHIPEF);
		LEBBBCEBLGB.ABKMCKCGHPF(GPHNFJHIPEF);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	public NAAKOMEFBDA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void LGFIOBFMHPB()
	{
		FFELGEGMHBP.PNIJEOPHBEE();
		foreach (uint item in LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AJOLKBDEEKI).BCFPNALHMNP)
		{
			IFGIIKLHPHA iFGIIKLHPHA = new IFGIIKLHPHA(FFELGEGMHBP.JBJILGPFMHJ());
			DKNLBJLDEBP aDPCOMBJHDC = Singleton<LIKELBFEHGG>.Instance.PDNOCKAFPEF(AJOLKBDEEKI, item, GHCHBAONKHD);
			iFGIIKLHPHA.DOPNNAFMJNE(aDPCOMBJHDC, item == DFIBFEHLPGA, OKBEDKOHMLO);
		}
	}

	private void GPHNFJHIPEF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		GJKBNCHJCFD();
		FEIDCFJENKH();
		LGFIOBFMHPB();
	}

	private void OKBEDKOHMLO(IFGIIKLHPHA OIAPNLFMIFI)
	{
		PPPDHODNAIF?.DLJNLGFJHMH(GFDABLKFBKG: false);
		PPPDHODNAIF = OIAPNLFMIFI;
		DFIBFEHLPGA = OIAPNLFMIFI.FMKFMEAFALO;
		OIAPNLFMIFI.DLJNLGFJHMH(GFDABLKFBKG: true);
	}

	private void KFCMFJDMEJO()
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.PDNOCKAFPEF(AJOLKBDEEKI, DFIBFEHLPGA, GHCHBAONKHD);
		string fCMKJABEDAA = HOMJKCMHFCE.CEKDGPMKOLP(180016, dKNLBJLDEBP.MOLMKCBPIAH);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, PNKBBFGILPA, null, null, null, null, null, null, DDEBMOENKHH);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		IJEOHMPLPHK.HFLANMONGEC?.Invoke();
	}

	[CompilerGenerated]
	private void OKELKFEIGOH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[(short)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0x77*/;
	}

	[CompilerGenerated]
	private void APJNAAPKCHK(int DGFEBFLBECB)
	{
		MPCNKJNKGOL();
		GJKBNCHJCFD();
		LGFIOBFMHPB();
		DLODMMBEMDK(NGADOECMJMP: true);
	}

	private void PNKBBFGILPA(object BPNAMLNEDMJ)
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.PDNOCKAFPEF(AJOLKBDEEKI, DFIBFEHLPGA, GHCHBAONKHD);
		PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398016), dKNLBJLDEBP.MOLMKCBPIAH));
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<LIKELBFEHGG>.Instance.GOFMPLMLCGK(AJOLKBDEEKI, DFIBFEHLPGA, (int DGFEBFLBECB) =>
		{
			MPCNKJNKGOL();
			GJKBNCHJCFD();
			LGFIOBFMHPB();
			DLODMMBEMDK(NGADOECMJMP: true);
		});
	}

	private void MPCNKJNKGOL()
	{
		IJEOHMPLPHK = (EMCCJBJLAFC)MMCIMBBDCPD.CEGOMBCLFEM;
		AJOLKBDEEKI = IJEOHMPLPHK.OMPKIALFHKL;
		DFIBFEHLPGA = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(AJOLKBDEEKI, GHCHBAONKHD).FMKFMEAFALO;
	}
}
