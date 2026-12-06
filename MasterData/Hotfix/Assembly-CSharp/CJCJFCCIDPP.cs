using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJCJFCCIDPP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA GNKJNEGAHPL;

	public bool IFBKPCJAFDD;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HLBCLDBCECP;

	private Animator EOBHELMIIEL;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void KENJIIEMMIO(object BLBAOLKJKLI)
	{
		Singleton<KIENJEIHOOM>.Instance.LOPMBDOKECI();
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(object BPHHALPPCME)
	{
		if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
		{
			KFBFPCCLFJI();
		}
	}

	[CompilerGenerated]
	private void MEAPOICEJOB(object BPHHALPPCME)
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

	private void GCBILNMIFDL(GameObject PJIBLJBPEAO)
	{
		Singleton<KIENJEIHOOM>.Instance.GPHCBFPLGFC();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(360017), null, OAPMGHLGOJM, KENJIIEMMIO, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public void KFBFPCCLFJI()
	{
		if (IFBKPCJAFDD)
		{
			return;
		}
		IFBKPCJAFDD = true;
		EOBHELMIIEL.SetTrigger("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.166f, (object BPHHALPPCME) =>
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
		GNKJNEGAHPL?.OFCHJEBIIKP();
		GNKJNEGAHPL = null;
	}

	private void OAPMGHLGOJM(object BLBAOLKJKLI)
	{
		Singleton<KIENJEIHOOM>.Instance.IJLOBKNAMBJ();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = GCBILNMIFDL;
		IFBKPCJAFDD = false;
		GNKJNEGAHPL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
			{
				KFBFPCCLFJI();
			}
		}, null, -1);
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

	public static void EBKHBDLNBLG()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CJCJFCCIDPP>(LODPNJFOIBN.UIAFKAssistantTipsDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo)?.KFBFPCCLFJI();
	}

	public CJCJFCCIDPP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cancel");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}
}
