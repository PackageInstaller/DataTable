using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIGFCFNFGCG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float PNKLIMPGNFK = 0.5f;

	private AJKNCHEJGEA LHOHBODNCDL;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton DBMNIHKPFEJ;

	private GFButton EGGKIIMNKMC;

	private Animator KNLOEPNJDIK;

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DBMNIHKPFEJ.interactable = false;
		DBMNIHKPFEJ.HNHNMLLJGOI(NDAOBEOHOFP);
		EGGKIIMNKMC.interactable = false;
		EGGKIIMNKMC.HNHNMLLJGOI(LEOCDDEDKDM);
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PNKLIMPGNFK, (object BPHHALPPCME) =>
		{
			DBMNIHKPFEJ.interactable = true;
			EGGKIIMNKMC.interactable = true;
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DBMNIHKPFEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Again");
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	public HIGFCFNFGCG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	[CompilerGenerated]
	private void HGIAEHNKAIA(object BPHHALPPCME)
	{
		DBMNIHKPFEJ.interactable = true;
		EGGKIIMNKMC.interactable = true;
	}
}
