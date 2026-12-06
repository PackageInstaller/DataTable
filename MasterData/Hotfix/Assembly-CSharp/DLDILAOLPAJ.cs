using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLDILAOLPAJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float FHODOJOFOEB = 2.63f;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private FAMGANGLKCF HCPOADIFHII;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text MIHCDABMKJN;

	private Text FJNDPJNIHMP;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MIHCDABMKJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Name");
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
	}

	public DLDILAOLPAJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		AIFBHMMBMNM = false;
		KOGMNNPOCNG = false;
		AMJABJPOCMD = true;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KMPGIANBKKC(object BPNAMLNEDMJ)
	{
		IGGJIGCDGHA = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(888, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IGGJIGCDGHA = null;
		HCPOADIFHII = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HCPOADIFHII = (FAMGANGLKCF)MMCIMBBDCPD.CEGOMBCLFEM;
		AGAKLCLLJEN.JCDBOJLIDBB(GCLAMIDCKEG, APCFNMEIDEM.FNGBEPHDKOC(HCPOADIFHII.HJANMMINPGN));
		AGAKLCLLJEN.MEGBENKDIPG(MIHCDABMKJN, HCPOADIFHII.LOFOELMBDBM.EFBNCCHMFCE);
		AGAKLCLLJEN.MEGBENKDIPG(FJNDPJNIHMP, HCPOADIFHII.JNKJGPLPKNN.EFBNCCHMFCE);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FHODOJOFOEB, KMPGIANBKKC);
	}
}
