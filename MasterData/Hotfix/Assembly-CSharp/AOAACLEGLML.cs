using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using XLua.LuaUiBind;

public class AOAACLEGLML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GEHGNHLMKCG NKNDJACGFIF;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private float LDFDKFBCNIF = 1.5f;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform FHLBBIFDLFA;

	private RectTransform BCMEDLDPKNK;

	private RectTransform LODCKOPNCEE;

	[CompilerGenerated]
	private void CPPADKGGMPJ(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		LoggerHelper.Info($"UIChessTipsDialog BattleResult = {NKNDJACGFIF}");
		FHLBBIFDLFA.KJKHOEOBEPE(NKNDJACGFIF == GEHGNHLMKCG.Success);
		BCMEDLDPKNK.KJKHOEOBEPE(NKNDJACGFIF == GEHGNHLMKCG.Failed);
		LODCKOPNCEE.KJKHOEOBEPE(NKNDJACGFIF == GEHGNHLMKCG.TimeOver);
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(LDFDKFBCNIF, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FHLBBIFDLFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTipFinish");
		BCMEDLDPKNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTipFail");
		LODCKOPNCEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTipTimeEnd");
	}

	public AOAACLEGLML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NKNDJACGFIF = (GEHGNHLMKCG)BLBAOLKJKLI.CEGOMBCLFEM;
	}
}
