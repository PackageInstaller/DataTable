using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGFJAEADHAM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum JFHOJBNCIHD
	{
		Chr,
		Card
	}

	private JFHOJBNCIHD FJHGGCEEEAA;

	private BNDAHONLCFD NNGJHMNPPBI;

	private EOFGBJMBMEM LGHCEKJNJOP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button KOLLBELBEBA;

	private Button MPNMMJMADMP;

	private RectTransform KHKIHFFNJNI;

	private RectTransform AJLAKNMLMCJ;

	private Animator NDDEDDLFIPA;

	private Animator KNLOEPNJDIK;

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

	public HGFJAEADHAM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void FALCDMCOLAO()
	{
		LGHCEKJNJOP.FALCDMCOLAO();
		NNGJHMNPPBI.FALCDMCOLAO();
		base.FALCDMCOLAO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PENPJMOFLIJ(JFHOJBNCIHD GFFCKNOMJLP)
	{
		switch (GFFCKNOMJLP)
		{
		case JFHOJBNCIHD.Chr:
			KOLLBELBEBA.interactable = false;
			MPNMMJMADMP.interactable = true;
			KHKIHFFNJNI.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJLAKNMLMCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LGHCEKJNJOP.FJCKNDEFDKB(KNLOEPNJDIK);
			break;
		case JFHOJBNCIHD.Card:
			KOLLBELBEBA.interactable = true;
			MPNMMJMADMP.interactable = false;
			KHKIHFFNJNI.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJLAKNMLMCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NNGJHMNPPBI.FJCKNDEFDKB();
			break;
		}
		FJHGGCEEEAA = GFFCKNOMJLP;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FJHGGCEEEAA = JFHOJBNCIHD.Chr;
		FNGNNBIAFNC();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FNGNNBIAFNC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KOLLBELBEBA).onClick = MJCEGMDHBFN;
		MHCKECCEIAH.DCCGIKDBLPO(MPNMMJMADMP).onClick = COKFDBMFOJN;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
	}

	private void COKFDBMFOJN(GameObject PJIBLJBPEAO)
	{
		if (FJHGGCEEEAA != JFHOJBNCIHD.Card)
		{
			PENPJMOFLIJ(JFHOJBNCIHD.Card);
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		KOLLBELBEBA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChr_1");
		MPNMMJMADMP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkill_1");
		KHKIHFFNJNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrGuide");
		AJLAKNMLMCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCardGuide");
		NDDEDDLFIPA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCardGuide");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LGHCEKJNJOP = new EOFGBJMBMEM(KHKIHFFNJNI);
		NNGJHMNPPBI = new BNDAHONLCFD(AJLAKNMLMCJ);
		PENPJMOFLIJ(JFHOJBNCIHD.Chr);
	}

	private void MJCEGMDHBFN(GameObject PJIBLJBPEAO)
	{
		if (FJHGGCEEEAA != JFHOJBNCIHD.Chr)
		{
			PENPJMOFLIJ(JFHOJBNCIHD.Chr);
		}
	}
}
