using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBBJMMPBFJO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private UICountdown AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public IBBJMMPBFJO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void NGOGNOKEMDK(bool CEDIIINDDMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	protected override void HEIOIBOCHLK()
	{
		uint num = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO()?.PFINJNBFBFG ?? 0;
		long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num)?.DPNEGCDHJHI ?? 0;
		AEAEMNGPIFA.GMBABDPHHIL(jLKKOINJCJM);
		AEAEMNGPIFA.LANABCFKEAD(NGOGNOKEMDK);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}
}
