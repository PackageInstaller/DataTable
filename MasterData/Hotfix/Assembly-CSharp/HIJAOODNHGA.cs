using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class HIJAOODNHGA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA EDADFKEFBIN;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EDADFKEFBIN?.OFCHJEBIIKP();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGNDHMKHCAB();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public HIJAOODNHGA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void AGNDHMKHCAB()
	{
		double num = HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "FadeIn");
		if (num <= 0.0)
		{
			num = 1.0;
		}
		EDADFKEFBIN?.OFCHJEBIIKP();
		EDADFKEFBIN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)num, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMainPanel);
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIKittyCafeLoadingDialog);
		});
	}
}
