using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKCPGJNINGC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JIOLMFMOOAP
	{
		public CAHNNGEOBAG APGGKPMLGMO;

		public int DCNPKJEJCGF;

		public JIOLMFMOOAP()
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

	private CAHNNGEOBAG KLBAGJAAHKG;

	private float PNKLIMPGNFK = 0.5f;

	private AJKNCHEJGEA LHOHBODNCDL;

	private int HEAALJJKLHP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private ScrollListChild FAALMOIFKAC;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GKBFEECGCKB();
		GDAFPBPJKPG.interactable = false;
		GDAFPBPJKPG.HNHNMLLJGOI(ELNDJNFKFON);
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PNKLIMPGNFK, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.interactable = true;
		});
	}

	[CompilerGenerated]
	private void BCCJPFICBNH(object BPHHALPPCME)
	{
		GDAFPBPJKPG.interactable = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public PKCPGJNINGC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JIOLMFMOOAP jIOLMFMOOAP = BLBAOLKJKLI.CEGOMBCLFEM as JIOLMFMOOAP;
		KLBAGJAAHKG = jIOLMFMOOAP?.APGGKPMLGMO;
		HEAALJJKLHP = jIOLMFMOOAP?.DCNPKJEJCGF ?? 0;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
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

	private void GKBFEECGCKB()
	{
		int num = (int)KLBAGJAAHKG.AGIAEBKPEIM + HEAALJJKLHP;
		if (num > 0)
		{
			new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()).OEFDOBHINHI(LKPKEOCIFAI.NOLHIAKOPNH.LBCBCFACACE, num, 0L);
		}
	}
}
