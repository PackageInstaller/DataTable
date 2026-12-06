using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJIENHCLKOJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float PNKLIMPGNFK = 0.5f;

	private AJKNCHEJGEA LHOHBODNCDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Button OEBBOMKBAPE;

	private Button BCMMFFHPJFD;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OEBBOMKBAPE.interactable = false;
		OEBBOMKBAPE.HNHNMLLJGOI(NDAOBEOHOFP);
		BCMMFFHPJFD.interactable = false;
		BCMMFFHPJFD.HNHNMLLJGOI(LEOCDDEDKDM);
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PNKLIMPGNFK, (object BPHHALPPCME) =>
		{
			OEBBOMKBAPE.interactable = true;
			BCMMFFHPJFD.interactable = true;
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OEBBOMKBAPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAgain");
		BCMMFFHPJFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGameOver");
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

	[CompilerGenerated]
	private void HGIAEHNKAIA(object BPHHALPPCME)
	{
		OEBBOMKBAPE.interactable = true;
		BCMMFFHPJFD.interactable = true;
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

	public EJIENHCLKOJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private unsafe void LEOCDDEDKDM(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 2;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)6;
		/*Error near IL_0008: Invalid branch target*/;
	}

	private unsafe void NDAOBEOHOFP(GameObject PJIBLJBPEAO)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 0;
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error near IL_0007: Unknown opcode: 0xE5*/;
		}
		*(_003F*)(nint)/*Error near IL_0014: Stack underflow*/ = /*Error near IL_0014: Stack underflow*/;
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0018: Stack underflow*/% 8;
		/*Error near IL_0018: Unknown opcode: 0xEC*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
