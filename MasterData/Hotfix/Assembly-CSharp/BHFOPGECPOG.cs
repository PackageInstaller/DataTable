using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHFOPGECPOG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint EKJGADMFLCP;

	private DFKIFNDGCDC JJMDAEONCFM;

	private CELONHEICEF CDNOHBGEDIC;

	private GameObject BAOHHJPDPNJ;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image IGKNIHCIEIB;

	private Image IHDCCOKPKPL;

	private Image IIIGKKHHIEM;

	private RectTransform EDOGGLLBNCF;

	private Image MANGGLNHHMN;

	private void CNGJNMCOAHL()
	{
		if (JJMDAEONCFM != null)
		{
			IGKNIHCIEIB.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/" + JJMDAEONCFM.EALJECLNFOG);
			IHDCCOKPKPL.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/" + JJMDAEONCFM.HGFNGPGDCJL);
			IIIGKKHHIEM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/" + JJMDAEONCFM.LLHMEMINMPO);
			MANGGLNHHMN.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/" + JJMDAEONCFM.LLHMEMINMPO);
		}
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
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IGKNIHCIEIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RightBg");
		IHDCCOKPKPL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RightDeco");
		IIIGKKHHIEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LeftBg");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		MANGGLNHHMN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LeftBgMask");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (BAOHHJPDPNJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BAOHHJPDPNJ);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EMEDFKPNLHK(GameObject PJIBLJBPEAO)
	{
		FOLJPFNDEHN.PIMPIFPGGPL(EKJGADMFLCP);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void JIPEOGLNGFO()
	{
		if (BAOHHJPDPNJ != null)
		{
			Object.DestroyImmediate(BAOHHJPDPNJ);
			BAOHHJPDPNJ = null;
		}
		string oICLNGFHCKK;
		if (JJMDAEONCFM == null)
		{
			oICLNGFHCKK = "ChrBlessing/Enter/ChrBlessingEnterDialogBg_Birthday.prefab";
		}
		else
		{
			oICLNGFHCKK = ((!(JJMDAEONCFM.NPEOIBPKGAB != string.Empty)) ? "ChrBlessing/Enter/ChrBlessingEnterDialogBg_Birthday.prefab" : $"ChrBlessing/Enter/{JJMDAEONCFM.NPEOIBPKGAB}.prefab");
		}
		BAOHHJPDPNJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK);
		if (BAOHHJPDPNJ != null)
		{
			BAOHHJPDPNJ.transform.SetParent(EDOGGLLBNCF);
			BAOHHJPDPNJ.transform.localPosition = Vector3.zero;
			RectTransform component = BAOHHJPDPNJ.GetComponent<RectTransform>();
			if (component != null)
			{
				component.sizeDelta = Vector2.zero;
			}
			BAOHHJPDPNJ.transform.localScale = Vector3.one;
		}
	}

	public BHFOPGECPOG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			OAIFDDIDNGB oAIFDDIDNGB = (OAIFDDIDNGB)MMCIMBBDCPD.CEGOMBCLFEM;
			if (oAIFDDIDNGB != null)
			{
				EKJGADMFLCP = oAIFDDIDNGB.MAFLBKOBJPK;
				if (EKJGADMFLCP != 0)
				{
					CDNOHBGEDIC = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(EKJGADMFLCP);
					if (CDNOHBGEDIC != null)
					{
						JJMDAEONCFM = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(CDNOHBGEDIC.EOBBHLLGECD);
					}
				}
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = EMEDFKPNLHK;
		CNGJNMCOAHL();
		JIPEOGLNGFO();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
