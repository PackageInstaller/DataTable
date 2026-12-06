using UnityEngine;

public class MODBHHOGHGL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private KCHKPBIFPHK LDKFMNDJCKD;

	private Transform[] KKOMPLKMGML;

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LDKFMNDJCKD.KIFOOENDBJA()?.KOEBHNEGABE();
	}

	public MODBHHOGHGL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		LDKFMNDJCKD = new KCHKPBIFPHK();
		DACACKCEHOI.EOGBFAENNOG = LDKFMNDJCKD;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		CFLBLKFNEDD cFLBLKFNEDD = LDKFMNDJCKD.KIFOOENDBJA();
		cFLBLKFNEDD?.CNOJEBGJKCK(cFLBLKFNEDD.MDOEPDEILIN);
		cFLBLKFNEDD?.HPJINMPKBEM(NMBFAHLNFFF: true);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LDKFMNDJCKD.KIFOOENDBJA()?.KOEBHNEGABE();
	}

	protected override void FALCDMCOLAO()
	{
		if (LDKFMNDJCKD != null)
		{
			LDKFMNDJCKD.GCOIBHGFMOC();
			DACACKCEHOI.EOGBFAENNOG = null;
			LDKFMNDJCKD = null;
		}
		base.FALCDMCOLAO();
	}

	protected override void OBKOIINDKHH()
	{
		base.OBKOIINDKHH();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LDKFMNDJCKD.LKOLLIOIEBI(Time.deltaTime);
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

	protected override void MHEEICBDOEE()
	{
		if (LDKFMNDJCKD != null)
		{
			LDKFMNDJCKD.GCOIBHGFMOC();
			DACACKCEHOI.EOGBFAENNOG = null;
			LDKFMNDJCKD = null;
		}
		base.MHEEICBDOEE();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		int childCount = MLLNNPOCEDM.transform.childCount;
		KKOMPLKMGML = new Transform[childCount];
		for (int i = 0; i < childCount; i++)
		{
			KKOMPLKMGML[i] = MLLNNPOCEDM.transform.GetChild(i);
		}
		LDKFMNDJCKD.JFMPBAPKJHD(KKOMPLKMGML);
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
		LDKFMNDJCKD.KIFOOENDBJA()?.HPJINMPKBEM(NMBFAHLNFFF: false);
	}

	protected override void CBNHIAGIGNK()
	{
		LDKFMNDJCKD.KIFOOENDBJA()?.BNMIMODLHDJ();
		base.CBNHIAGIGNK();
	}
}
