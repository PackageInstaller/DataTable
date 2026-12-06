using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHLONNBDHNI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float FHODOJOFOEB = 2.4f;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LLFHKOKHGCM;

	private Text FJNDPJNIHMP;

	private Text FPCKHFEHENJ;

	private Button GDAFPBPJKPG;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LLFHKOKHGCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Title");
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
		FPCKHFEHENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Tips");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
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

	private void AFHMBIBLODL(object BPNAMLNEDMJ)
	{
		IGGJIGCDGHA = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(887, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
	}

	public LHLONNBDHNI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GPHNFJHIPEF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(887, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
		if (MMCIMBBDCPD.CEGOMBCLFEM is bool)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(FPCKHFEHENJ, (bool)MMCIMBBDCPD.CEGOMBCLFEM);
			return;
		}
		(bool, int, int, int) tuple = ((bool, int, int, int))MMCIMBBDCPD.CEGOMBCLFEM;
		AGAKLCLLJEN.FPNPPHIPMGF(FPCKHFEHENJ, tuple.Item1);
		AGAKLCLLJEN.MEGBENKDIPG(LLFHKOKHGCM, HOMJKCMHFCE.OEFJKLGKDEC(tuple.Item2));
		AGAKLCLLJEN.MEGBENKDIPG(FJNDPJNIHMP, HOMJKCMHFCE.OEFJKLGKDEC(tuple.Item3));
		AGAKLCLLJEN.MEGBENKDIPG(FPCKHFEHENJ, HOMJKCMHFCE.OEFJKLGKDEC(tuple.Item4));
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IGGJIGCDGHA = null;
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
