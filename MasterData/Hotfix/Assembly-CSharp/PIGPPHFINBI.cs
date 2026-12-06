using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PIGPPHFINBI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IJJAMIPBLDF
	{
		public uint JCLIANGLPBP;

		public IJJAMIPBLDF()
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

	private uint PELAELOMLDL;

	private uint FPFOLIDNJCA;

	private uint NAJLGICBCHE;

	private UIWeaponModelParameters ADLKMGNCJNE;

	private Image FIPOBKMHLGI;

	private GameObject PPFFIPNIGAE;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private Image GBAMFAAOPBD;

	private Text BFHCDDBABKH;

	private Image DAAFDIPNBBK;

	private Text NGCELIHOJCI;

	private RectTransform CFCEFBJPPAE;

	private GFButton PFICCGLGOPF;

	private Image FMEHMGFGOMO;

	private Text BPDEAKALPEC;

	private RectTransform NCHPDJBFEPD;

	private GFButton GEIJIKDLDPO;

	private TextImgColorList NLCOJDICEGB;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ICAMHLAKDGH();
	}

	private void LBFEKKAGJNJ()
	{
		PPFFIPNIGAE?.SetActive(value: false);
		FIPOBKMHLGI = null;
		PPFFIPNIGAE = null;
		IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: false);
	}

	private static uint BCHOHLJGIDP(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return 0u;
		}
		uint num = MHJIIPMGNOD.JCNKCJOKEDO(GLMHFKJLMDP);
		if (num != 0)
		{
			return num;
		}
		return LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.JLIBOCHGJIE ?? 0;
	}

	private void KFGLJNIIOII()
	{
		bool flag = PELAELOMLDL == 0;
		KMNNAKMEPGJ kMNNAKMEPGJ = (flag ? null : LKPKEOCIFAI.MGADKEJCHOL.GetDataById(PELAELOMLDL, ignoreEmpty: true));
		MKMOGDHAEGO mKMOGDHAEGO = (flag ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(PELAELOMLDL, ignoreEmpty: true));
		uint num = mKMOGDHAEGO?.FABHGKBLCDP ?? 0;
		OIJFLKHENML oIJFLKHENML = ((num == 0) ? null : LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true));
		bool flag2 = kMNNAKMEPGJ?.GCIAFDBOAMP != null && kMNNAKMEPGJ.GCIAFDBOAMP.Count > 0;
		CFCEFBJPPAE.KJKHOEOBEPE(flag2);
		if (flag2)
		{
			OMNCDBFMIOH();
		}
		GBAMFAAOPBD.KJKHOEOBEPE(!flag);
		NCHPDJBFEPD.KJKHOEOBEPE(!flag);
		bool flag3 = mKMOGDHAEGO?.IICELMMHJHB ?? false;
		if (!flag && GBAMFAAOPBD != null)
		{
			string oICLNGFHCKK = (flag3 ? "UIRes/Sprites/GeneralUI/Icon_WeaponSkin_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponSkin");
			GBAMFAAOPBD.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK));
			List<Color> list = ((NLCOJDICEGB != null) ? NLCOJDICEGB.ImageColor : null);
			int num2 = (flag3 ? 1 : 0);
			if (list != null && num2 < list.Count)
			{
				GBAMFAAOPBD.color = list.get_Item(num2);
			}
		}
		if (BFHCDDBABKH != null)
		{
			Text bFHCDDBABKH = BFHCDDBABKH;
			string text;
			if (flag)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(2027013);
			}
			else
			{
				text = ((oIJFLKHENML != null && oIJFLKHENML.LOFOELMBDBM != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
			}
			bFHCDDBABKH.text = text;
		}
		int lLHOLOLDGHL = oIJFLKHENML?.LLHOLOLDGHL ?? 1;
		if (DAAFDIPNBBK != null)
		{
			DAAFDIPNBBK.color = HOMJKCMHFCE.BNKHNBLJLLJ(lLHOLOLDGHL, DAAFDIPNBBK.color.a);
		}
		if (NGCELIHOJCI != null)
		{
			NGCELIHOJCI.text = ((oIJFLKHENML != null && oIJFLKHENML.HPIFBBHAPHL != null) ? oIJFLKHENML.HPIFBBHAPHL.EFBNCCHMFCE : string.Empty);
		}
	}

	private void IGPABLEBJFG(bool KGLHBNLBMMA)
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger(KGLHBNLBMMA ? "FadeIn" : "FadeOut");
		}
	}

	private void OMNCDBFMIOH()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(FPFOLIDNJCA, ignoreEmpty: true);
		string text = ((dataById != null && dataById.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		if (FMEHMGFGOMO != null)
		{
			FMEHMGFGOMO.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(FPFOLIDNJCA));
		}
		if (BPDEAKALPEC != null)
		{
			BPDEAKALPEC.text = (string.IsNullOrEmpty(text) ? string.Empty : HOMJKCMHFCE.OEFJKLGKDEC(800242, text));
		}
	}

	public PIGPPHFINBI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is IJJAMIPBLDF iJJAMIPBLDF)
		{
			PELAELOMLDL = iJJAMIPBLDF.JCLIANGLPBP;
		}
	}

	private static uint PFAKNDDOBCJ(uint JCLIANGLPBP)
	{
		if (JCLIANGLPBP == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.MGADKEJCHOL.GetDataById(JCLIANGLPBP, ignoreEmpty: true)?.DABACABPPDM ?? 0;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ICAMHLAKDGH();
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		base.EOOJECNCONI(MKNJOJLENFF, LNNJAJPDCIK);
		ICAMHLAKDGH();
	}

	private void AIFJJKOPINP()
	{
		if (NAJLGICBCHE != 0)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
			if (dataById != null)
			{
				CCLIEPEBJPB gCJKPDLBMCJ = HKBNEAIHIGM(dataById.HPHLNJKNOOL, PELAELOMLDL);
				UIWeaponModelParameters oIPNMIIEPGM = JFLACFJJPJJ(gCJKPDLBMCJ);
				IADCFBGBEMO?.AIFJJKOPINP(gCJKPDLBMCJ, oIPNMIIEPGM, HOOEMEJEBBK: false, HJLGCBDDHKM: false, DMDLDAAANGE: false, BDPDMJCOIMM: false, MADMKBNOLPB: true);
				IDGNHGEMOJN(NMBFAHLNFFF: true);
			}
		}
	}

	private void CDFIJMLHHGD()
	{
		if (!(ADLKMGNCJNE == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
			ADLKMGNCJNE = null;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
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
				FIPOBKMHLGI.sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_ESWeapon_Bg");
				KBEBLHEANKM.CKHENGIOEJI(PPFFIPNIGAE.transform, KBEBLHEANKM.HFBHJCMDEBI);
				PPFFIPNIGAE.SetActive(value: true);
				IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: true);
			}
		}
	}

	private void BMCFIAHOJCJ()
	{
		IGPABLEBJFG(KGLHBNLBMMA: true);
	}

	private unsafe static CCLIEPEBJPB HKBNEAIHIGM(uint EICKOKPLAJM, uint JCLIANGLPBP = 0u)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I8, but got Unknown
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > -32)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0011: Stack underflow*/;
		/*Error near IL_0011: Unknown opcode: 0x24*/;
	}

	private void MJMELLBEMEI(GameObject PJIBLJBPEAO)
	{
		if (PELAELOMLDL != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookKillEffectVideoDialog, new CAMJOBJEOLF.BGPIPNMKCNC
			{
				JCLIANGLPBP = PELAELOMLDL
			});
		}
	}

	private void KCEGLDGAOAN(GameObject PJIBLJBPEAO)
	{
		MKMOGDHAEGO mKMOGDHAEGO = ((PELAELOMLDL == 0) ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(PELAELOMLDL, ignoreEmpty: true));
		GNHHLMOFCEC.LIDIICAHPEO nIBPJNFAFLJ = ((mKMOGDHAEGO != null && mKMOGDHAEGO.IICELMMHJHB) ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(null, nIBPJNFAFLJ));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FPLICBKKEGM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		GBAMFAAOPBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinIcon");
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		DAAFDIPNBBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgQualityLine");
		NGCELIHOJCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDesc");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		PFICCGLGOPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exclusive");
		FMEHMGFGOMO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrAvatar1");
		BPDEAKALPEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName1");
		NCHPDJBFEPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Desc");
		GEIJIKDLDPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSkin");
		NLCOJDICEGB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Icon");
	}

	private void ICAMHLAKDGH()
	{
		IADCFBGBEMO?.FCHGPGONDMM(KGLHBNLBMMA: true);
		IADCFBGBEMO?.PFICLEPBOCG();
		DGBOGOPLBBG();
		AIFJJKOPINP();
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

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject BPHHALPPCME)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (NLHEFBAELJH != null)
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
		if (GEIJIKDLDPO != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GEIJIKDLDPO).onClick = KCEGLDGAOAN;
		}
		if (PFICCGLGOPF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(PFICCGLGOPF).onClick = MJMELLBEMEI;
		}
		FPFOLIDNJCA = PFAKNDDOBCJ(PELAELOMLDL);
		NAJLGICBCHE = BCHOHLJGIDP(FPFOLIDNJCA);
		KFGLJNIIOII();
	}

	private void FPLICBKKEGM()
	{
		IDGNHGEMOJN(NMBFAHLNFFF: false, OOHHLECCPLB: false);
		IADCFBGBEMO?.LDKOOJIPNPH();
		LBFEKKAGJNJ();
		CDFIJMLHHGD();
	}

	private void IHHNICELKCL()
	{
		IGPABLEBJFG(KGLHBNLBMMA: false);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		ICAMHLAKDGH();
	}
}
