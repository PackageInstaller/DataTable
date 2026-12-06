using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHKGLKPGKBJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MGPIDFNAHJN
	{
		public string PPHAGOAIDPN;

		public string DPNKEELNENO;

		public Action FLENMJFHPKK;

		public MGPIDFNAHJN()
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

	private MGPIDFNAHJN IDGJLKCJKIE;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text MDPHBEDHNFI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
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
		PKBKGFGNFBL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void IPMFLMFHECG(object PJIDFHDHOIK)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomAssessTipsDialog);
		IDGJLKCJKIE.FLENMJFHPKK?.Invoke();
	}

	public KHKGLKPGKBJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IDGJLKCJKIE = BLBAOLKJKLI.CEGOMBCLFEM as MGPIDFNAHJN;
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		ADCEMEHOMOE(1, (object PJIDFHDHOIK) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomAssessTipsDialog);
			IDGJLKCJKIE.FLENMJFHPKK?.Invoke();
		});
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

	private void PKBKGFGNFBL()
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(IDGJLKCJKIE.PPHAGOAIDPN))
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(400108, IDGJLKCJKIE.PPHAGOAIDPN);
		}
		else
		{
			LDIMAGLOLCN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MDPHBEDHNFI.text = IDGJLKCJKIE.DPNKEELNENO;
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
