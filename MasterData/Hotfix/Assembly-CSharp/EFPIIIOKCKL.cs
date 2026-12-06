using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFPIIIOKCKL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KNGJBJIEOAP
	{
		public int JFGJBOGNEBB = 1;
	}

	public const int HIDOAENGFDE = 0;

	public const int CJFBJIEBACH = 1;

	private uint MPEHBAAAEGM;

	private UIWeaponModelParameters ADLKMGNCJNE;

	private Image FIPOBKMHLGI;

	private GameObject PPFFIPNIGAE;

	private GameObject EBNHPCAAKLG;

	private readonly List<EEPGJNANANP> KNCOMHDPHMF = new List<EEPGJNANANP>();

	private EEPGJNANANP CFHADEJEMDE;

	private int DMCBGPENPOL;

	private int OLMPAHBHECE = 1;

	private EPAKPOIACIF ONOELHGOHMF;

	private ACDCJLOFEON PPNHLLEMDLH;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private RectTransform IOEGJBHDJDP;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild MHAFCHHOKHO;

	private RectTransform EGPEGCDCIND;

	private ScrollListChild FFNMGDPKLJG;

	private RectTransform JKFHBMCLOLG;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	private CCLIEPEBJPB HKBNEAIHIGM(uint EICKOKPLAJM, uint JCLIANGLPBP)
	{
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (cCLIEPEBJPB == null)
		{
			cCLIEPEBJPB = new CCLIEPEBJPB(EICKOKPLAJM);
		}
		HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(EICKOKPLAJM, null, null, HOLJOACHMPG: true, JCLIANGLPBP);
		cCLIEPEBJPB.OGJKFNOHBJN(eGPCDADEGAM);
		return cCLIEPEBJPB;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
		IGPABLEBJFG(KGLHBNLBMMA: true);
	}

	private void OGGEODBDLNL()
	{
		if (!(IOEGJBHDJDP == null) && !(EBNHPCAAKLG != null))
		{
			EBNHPCAAKLG = Singleton<MHJIIPMGNOD>.Instance.FMAMLBCNBHD(IOEGJBHDJDP);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		DGBOGOPLBBG();
		PFICLEPBOCG();
		AIFJJKOPINP();
		IDGNHGEMOJN(DMCBGPENPOL == 1);
		IGPABLEBJFG(KGLHBNLBMMA: true);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PPNHLLEMDLH?.PKBKGFGNFBL(MPEHBAAAEGM);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		MHAFCHHOKHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPreview");
		EGPEGCDCIND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPluginDetails");
		FFNMGDPKLJG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSpecifics");
		JKFHBMCLOLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPreview");
	}

	private void DGBOGOPLBBG()
	{
		GameObject gameObject = IADCFBGBEMO?.CMPJKPJFDBN;
		if (gameObject == null)
		{
			return;
		}
		PPFFIPNIGAE = gameObject.transform.Find("UICharacterCamera/3DCanvas")?.gameObject;
		if (!(PPFFIPNIGAE == null))
		{
			FIPOBKMHLGI = PPFFIPNIGAE.transform.Find("Panel")?.GetComponent<Image>();
			if (!(FIPOBKMHLGI == null))
			{
				FIPOBKMHLGI.transform.Find("Mask").KJKHOEOBEPE(JLDANEKNAAH: false);
				FIPOBKMHLGI.sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_ESAdvanceGun_Bg");
				KBEBLHEANKM.CKHENGIOEJI(PPFFIPNIGAE.transform, KBEBLHEANKM.HFBHJCMDEBI);
				PPFFIPNIGAE.SetActive(value: true);
				IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: true);
			}
		}
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
		if (BDMIKEEGEHP)
		{
			ONOELHGOHMF?.OABCLMNGAPE(KGLHBNLBMMA: false);
		}
	}

	private void PFICLEPBOCG()
	{
		IADCFBGBEMO?.FCHGPGONDMM(KGLHBNLBMMA: true);
		IADCFBGBEMO?.PFICLEPBOCG();
	}

	private void AIFJJKOPINP()
	{
		if (MPEHBAAAEGM == 0)
		{
			return;
		}
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(MPEHBAAAEGM, ignoreEmpty: true);
		if (dataById != null)
		{
			AFNLIALJFKH dataById2 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MPEHBAAAEGM);
			if (dataById2 != null)
			{
				CCLIEPEBJPB gCJKPDLBMCJ = HKBNEAIHIGM(dataById2.HPHLNJKNOOL, dataById.HPCACJFFBEO);
				UIWeaponModelParameters oIPNMIIEPGM = JFLACFJJPJJ(gCJKPDLBMCJ);
				IADCFBGBEMO?.AIFJJKOPINP(gCJKPDLBMCJ, oIPNMIIEPGM, HOOEMEJEBBK: false, HJLGCBDDHKM: true);
			}
		}
	}

	private void IHHNICELKCL()
	{
		IGPABLEBJFG(KGLHBNLBMMA: false);
	}

	public void MHOIIHCOJJF(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM != 0 && MPEHBAAAEGM != EICKOKPLAJM)
		{
			MPEHBAAAEGM = EICKOKPLAJM;
			if (BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				AIFJJKOPINP();
			}
		}
	}

	private void IDGNHGEMOJN(bool NMBFAHLNFFF, bool OOHHLECCPLB = true)
	{
		if (NMBFAHLNFFF)
		{
			Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
			IADCFBGBEMO?.CBMCAILKABF();
			IADCFBGBEMO?.GCHNGCCDNDI(IHHNICELKCL, BMCFIAHOJCJ);
			return;
		}
		IADCFBGBEMO?.GCHNGCCDNDI(null, null);
		IADCFBGBEMO?.IFPPPPHFMBE();
		Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
		if (OOHHLECCPLB)
		{
			IGPABLEBJFG(KGLHBNLBMMA: true);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LBFEKKAGJNJ()
	{
		PPFFIPNIGAE?.SetActive(value: false);
		FIPOBKMHLGI = null;
		PPFFIPNIGAE = null;
		IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: false);
	}

	private void CDFIJMLHHGD()
	{
		if (!(ADLKMGNCJNE == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
			ADLKMGNCJNE = null;
		}
	}

	private void KJJJKJAIKAB()
	{
		bool flag = DMCBGPENPOL == 1;
		EGPEGCDCIND.KJKHOEOBEPE(!flag);
		JKFHBMCLOLG.KJKHOEOBEPE(flag);
		if (flag)
		{
			if (ONOELHGOHMF == null && MHAFCHHOKHO != null)
			{
				ONOELHGOHMF = new EPAKPOIACIF(MHAFCHHOKHO.GHHMGPGKEBD());
			}
			ONOELHGOHMF?.PKBKGFGNFBL(MPEHBAAAEGM);
			ONOELHGOHMF?.AGHHMENBCAK(IDJOLHPECMD: true);
			PPNHLLEMDLH?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		else
		{
			if (PPNHLLEMDLH == null && FFNMGDPKLJG != null)
			{
				PPNHLLEMDLH = new ACDCJLOFEON(FFNMGDPKLJG.GHHMGPGKEBD());
			}
			PPNHLLEMDLH?.AGHHMENBCAK(IDJOLHPECMD: true);
			PPNHLLEMDLH?.PKBKGFGNFBL(MPEHBAAAEGM);
			ONOELHGOHMF?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		IDGNHGEMOJN(flag);
	}

	private void DFCLAJHAKPH()
	{
		if (ACFMFOBCFFI == null)
		{
			return;
		}
		string[] array = new string[2]
		{
			HOMJKCMHFCE.OEFJKLGKDEC(2021003),
			HOMJKCMHFCE.OEFJKLGKDEC(2021002)
		};
		for (int i = 0; i < array.Length; i++)
		{
			EEPGJNANANP eEPGJNANANP;
			if (i < KNCOMHDPHMF.Count)
			{
				eEPGJNANANP = KNCOMHDPHMF.get_Item(i);
			}
			else
			{
				eEPGJNANANP = new EEPGJNANANP(ACFMFOBCFFI.GHHMGPGKEBD());
				KNCOMHDPHMF.Add(eEPGJNANANP);
			}
			eEPGJNANANP.PKBKGFGNFBL(i, array[i], AJBHGGOAAGP);
			eEPGJNANANP.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (KNCOMHDPHMF.Count > 0)
		{
			int num = OLMPAHBHECE;
			if (num < 0 || num >= KNCOMHDPHMF.Count)
			{
				num = KNCOMHDPHMF.Count - 1;
			}
			AJBHGGOAAGP(KNCOMHDPHMF.get_Item(num));
		}
	}

	private void AJBHGGOAAGP(EEPGJNANANP OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			CFHADEJEMDE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
			CFHADEJEMDE = OIAPNLFMIFI;
			CFHADEJEMDE.NKKEJDKGIKJ(GFDABLKFBKG: true);
			DMCBGPENPOL = OIAPNLFMIFI.IHGDNGKAEBP;
			KJJJKJAIKAB();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		NJGOKDIGLHN();
		OGGEODBDLNL();
		DFCLAJHAKPH();
	}

	private void DAMKHABFOPN()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.LIBEKIPLHKN())
		{
			uint num = ((MPEHBAAAEGM != 0) ? MPEHBAAAEGM : Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD());
			if (num != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponReceiveDialog, new FDAFJEAFFIK.NIEAPBIJIMH
				{
					EICKOKPLAJM = num
				});
			}
		}
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DGBOGOPLBBG();
		PFICLEPBOCG();
		AIFJJKOPINP();
		IDGNHGEMOJN(DMCBGPENPOL == 1);
		DAMKHABFOPN();
	}

	private void BMCFIAHOJCJ()
	{
		IGPABLEBJFG(KGLHBNLBMMA: true);
	}

	private UIWeaponModelParameters JFLACFJJPJJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		UIWeaponModelParametersController.FDCLJMGBONH fDCLJMGBONH = (UIWeaponModelParametersController.FDCLJMGBONH)GCJKPDLBMCJ.NLCEOGLCJCH;
		uint num = GCJKPDLBMCJ.HGMCBKNLAEM.LIAKJDDNDCD();
		string lJOKKHADJFE = string.Concat(UIWeaponModelParametersController.parametersSavePath, fDCLJMGBONH, "_", num, ".asset");
		if (ADLKMGNCJNE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
		}
		ADLKMGNCJNE = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UIWeaponModelParameters>(lJOKKHADJFE);
		return ADLKMGNCJNE;
	}

	public EFPIIIOKCKL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KNGJBJIEOAP kNGJBJIEOAP)
		{
			OLMPAHBHECE = kNGJBJIEOAP.JFGJBOGNEBB;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
		IADCFBGBEMO?.JLEAHLJEMLC();
		IADCFBGBEMO?.ANGBPAOJLPO();
		IADCFBGBEMO?.LDKOOJIPNPH();
		CDFIJMLHHGD();
		LBFEKKAGJNJ();
		ONOELHGOHMF?.MHEEICBDOEE();
		ONOELHGOHMF = null;
		PPNHLLEMDLH?.MHEEICBDOEE();
		PPNHLLEMDLH = null;
		for (int i = 0; i < KNCOMHDPHMF.Count; i++)
		{
			KNCOMHDPHMF.get_Item(i)?.MHEEICBDOEE();
		}
		KNCOMHDPHMF.Clear();
		CFHADEJEMDE = null;
	}

	private void NJGOKDIGLHN()
	{
		NBKJEELCDOO dataById = LKPKEOCIFAI.EOKMMELMKFM.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById != null)
		{
			MPEHBAAAEGM = dataById.EPIJCEOKLOE;
		}
	}

	private void IGPABLEBJFG(bool KGLHBNLBMMA)
	{
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger(KGLHBNLBMMA ? "FadeIn" : "FadeOut");
		}
		ONOELHGOHMF?.OABCLMNGAPE(KGLHBNLBMMA);
	}

	[CompilerGenerated]
	private void FIMKFFOCBND(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
