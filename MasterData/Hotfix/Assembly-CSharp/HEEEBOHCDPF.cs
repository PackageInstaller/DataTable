using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HEEEBOHCDPF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float FHODOJOFOEB = 2.4f;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LLFHKOKHGCM;

	private Text FJNDPJNIHMP;

	private Button GDAFPBPJKPG;

	private Animator KHAMCEDLLAK;

	public HEEEBOHCDPF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LLFHKOKHGCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Title");
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KHAMCEDLLAK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mRootAnimator");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
	}

	private void GPHNFJHIPEF()
	{
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FHODOJOFOEB * 0.5f, AFHMBIBLODL);
		AGAKLCLLJEN.EHMDJBPDNHP(KHAMCEDLLAK, "FadeIn");
		AGAKLCLLJEN.CIAEDPEJOJI(KHAMCEDLLAK, "FadeOut");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IGGJIGCDGHA = null;
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AGAKLCLLJEN.EHMDJBPDNHP(KHAMCEDLLAK, "FadeOut");
		AGAKLCLLJEN.CIAEDPEJOJI(KHAMCEDLLAK, "FadeIn");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void AFHMBIBLODL(object BPNAMLNEDMJ)
	{
		IGGJIGCDGHA = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(2605, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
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
}
