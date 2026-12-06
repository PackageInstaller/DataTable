using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKDNGODFNPK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HMBOBHNDANA
	{
		public HEPFKLCBIDB PPGDKONNEKJ;

		public HMBOBHNDANA(HEPFKLCBIDB NKLOIHCAJOG)
		{
			PPGDKONNEKJ = NKLOIHCAJOG;
		}
	}

	private HEPFKLCBIDB FNDGIBAHNDJ;

	private bool PHAELFDAFNA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private CanvasGroup PMDFKBAOELD;

	private RectTransform EEEIHPMLMNN;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HAPHBIGIMBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Drag");
		PMDFKBAOELD = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GashaponSkipPanelV2");
		EEEIHPMLMNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_AniSkip");
	}

	private void EAIELJDFLDI()
	{
		Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
		Singleton<KCKFAOPPOGK>.Instance.NPIJFDHBCOF += ILICHNBPGEC;
		MHCKECCEIAH.DCCGIKDBLPO(INADDIKEGLM).onClick = NJHONCFMKGF;
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, EEEIHPMLMNN, () =>
		{
			NJHONCFMKGF(null);
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PMDFKBAOELD.interactable = false;
		PMDFKBAOELD.blocksRaycasts = false;
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			PMDFKBAOELD.interactable = true;
			PMDFKBAOELD.blocksRaycasts = true;
			HNPDKPBBNJF.EJIOKCJNFOL(INADDIKEGLM, JLDANEKNAAH: true);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HMBOBHNDANA hMBOBHNDANA = MMCIMBBDCPD.CEGOMBCLFEM as HMBOBHNDANA;
		FNDGIBAHNDJ = hMBOBHNDANA.PPGDKONNEKJ;
		FPKBBHPOEKB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		OPAKNOAFOML.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HNPDKPBBNJF.EJIOKCJNFOL(INADDIKEGLM, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(HAPHBIGIMBG, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		EAIELJDFLDI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void NJHONCFMKGF(GameObject PJIBLJBPEAO)
	{
		FNDGIBAHNDJ.KKECELKHGIL();
	}

	public BKDNGODFNPK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	public void ILICHNBPGEC(Vector2 IBJMGFFGNOP, int CKBONDGEPOG)
	{
		if (!PHAELFDAFNA)
		{
			PMDFKBAOELD.interactable = true;
			PMDFKBAOELD.blocksRaycasts = true;
			HNPDKPBBNJF.EJIOKCJNFOL(INADDIKEGLM, JLDANEKNAAH: true);
			PHAELFDAFNA = true;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHCKECCEIAH.DCCGIKDBLPO(INADDIKEGLM).onClick = null;
		Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
		Singleton<KCKFAOPPOGK>.Instance.NPIJFDHBCOF -= ILICHNBPGEC;
	}

	[CompilerGenerated]
	private void ADFFBKCILNH()
	{
		NJHONCFMKGF(null);
	}
}
