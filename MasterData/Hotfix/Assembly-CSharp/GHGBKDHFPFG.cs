using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHGBKDHFPFG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float FHODOJOFOEB = 2.18f;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ODBKPPCJABF;

	private Text IOLAHELAGPI;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FHODOJOFOEB, AFHMBIBLODL);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		uint num = DMAIBPDOCDD.BNNAOFANOEO.BIBLPEENANH();
		AGAKLCLLJEN.MEGBENKDIPG(IOLAHELAGPI, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903426), num));
		AGAKLCLLJEN.MEGBENKDIPG(ODBKPPCJABF, HOMJKCMHFCE.OEFJKLGKDEC(903408));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		IOLAHELAGPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipsName");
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

	public GHGBKDHFPFG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void AFHMBIBLODL(object BPNAMLNEDMJ)
	{
		IGGJIGCDGHA = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(878, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
