using System;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class HOJBEICOCLD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LCFPAJDKOED
	{
		public Action EKNGGLBKLLF;

		public LCFPAJDKOED()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Action LCFOKDFLPPJ;

	private AJKNCHEJGEA LMOBMDAIPHC;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		double num = HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "FadeIn");
		LMOBMDAIPHC?.OFCHJEBIIKP();
		LMOBMDAIPHC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)num, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomNewPlaceTipsDialog);
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public HOJBEICOCLD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		LCFPAJDKOED lCFPAJDKOED = (LCFPAJDKOED)BLBAOLKJKLI.CEGOMBCLFEM;
		LCFOKDFLPPJ = lCFPAJDKOED.EKNGGLBKLLF;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LCFOKDFLPPJ?.Invoke();
		LMOBMDAIPHC?.OFCHJEBIIKP();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
