using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOEOIMHGDBK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private JEGPBOODPDA EEGFGMPPFMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private GFButton EGGKIIMNKMC;

	private GFButton FOMLGNMAFPJ;

	private GFButton NPLHBCPBHEM;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Restart");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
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

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		EEGFGMPPFMK.LNDPINBLLDM();
	}

	public NOEOIMHGDBK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		EEGFGMPPFMK.JOLEDCPEHGK();
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		EEGFGMPPFMK.BNBHFBPAMNB();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		EEGFGMPPFMK = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(EGGKIIMNKMC).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(FOMLGNMAFPJ).onClick = FBFDCCKDONP;
		ButtonEventTriggerListener.GMBACJEEACH(NPLHBCPBHEM).onClick = CAEBIIHMHNN;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = CAEBIIHMHNN;
		if (EEGFGMPPFMK.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
			{
				HOCBFALEKIO.text = "";
			}
			else
			{
				HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(808035);
			}
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench)
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.BICGDAFKGPB);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Punch)
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.MCIBIGPAINK);
		}
		else if (EEGFGMPPFMK.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Treadmill)
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.EKHMACPNGDP);
		}
		EEGFGMPPFMK.CGCIJAFOEMM();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
