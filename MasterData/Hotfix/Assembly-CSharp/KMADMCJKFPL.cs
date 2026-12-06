using CommonFrameWork;
using GF2.Message;
using XLua.LuaUiBind;

public class KMADMCJKFPL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA POMJAFHMFNI;

	private int OPADFCOKLIM;

	private LuaBindingNew EBPOFLJGDIC;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchNewMissionDialog);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		NMCLELOJNBE nMCLELOJNBE = new NMCLELOJNBE
		{
			FJCKNDEFDKB = true,
			BMPKMJAHGJB = OPADFCOKLIM
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(1853u, this, nMCLELOJNBE);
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

	public KMADMCJKFPL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			OPADFCOKLIM = (int)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}
}
