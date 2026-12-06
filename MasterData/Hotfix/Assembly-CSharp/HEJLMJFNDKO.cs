using System.Collections.Generic;
using CommonFrameWork;
using XLua.LuaUiBind;

public class HEJLMJFNDKO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<OJHNBCCACEI> CAPNNMANKKF = new List<OJHNBCCACEI>();

	private OJHNBCCACEI EDNKPFMDIKB;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FEOGAAAMFLH()
	{
		for (int i = 0; i < 1; i++)
		{
			OJHNBCCACEI oJHNBCCACEI = null;
			if (CAPNNMANKKF.Count > i)
			{
				oJHNBCCACEI = CAPNNMANKKF.get_Item(i);
			}
			else
			{
				oJHNBCCACEI = new OJHNBCCACEI(FAALMOIFKAC.GHHMGPGKEBD());
				CAPNNMANKKF.Add(oJHNBCCACEI);
			}
			EDNKPFMDIKB = oJHNBCCACEI;
			EDNKPFMDIKB.AGHHMENBCAK(IDJOLHPECMD: false);
			oJHNBCCACEI.PKBKGFGNFBL();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FEOGAAAMFLH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BMNGKBPFDNP()
	{
		if (EDNKPFMDIKB != null && Singleton<BNBBMLJDNKF>.Instance.BHDGIACLMKH())
		{
			EDNKPFMDIKB.NMGGLLBOOHC();
		}
		else
		{
			FALCDMCOLAO();
		}
	}

	public HEJLMJFNDKO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < CAPNNMANKKF.Count; i++)
		{
			if (CAPNNMANKKF.get_Item(i) != null)
			{
				CAPNNMANKKF.get_Item(i).MHEEICBDOEE();
			}
		}
		CAPNNMANKKF.Clear();
		EDNKPFMDIKB = null;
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BMNGKBPFDNP();
	}
}
