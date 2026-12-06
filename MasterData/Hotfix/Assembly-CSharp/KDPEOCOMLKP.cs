using System;
using System.Runtime.CompilerServices;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDPEOCOMLKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FGGFNPGJHFF
	{
		public GGCJNLGIJMO EGPCHEFIMAG;

		public Action FLENMJFHPKK;

		public FGGFNPGJHFF()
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

	private GGCJNLGIJMO CGFEDEANLPB;

	private Action ANJOHJCAHBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text AEAEMNGPIFA;

	private Image EFEGNMHMMLE;

	private ScrollRect FGCAIJDMMHH;

	private Text JLANDIPLNBF;

	private void LLFLLKOJOLK()
	{
		if (CGFEDEANLPB != null)
		{
			MDPHBEDHNFI.text = CGFEDEANLPB.OFMPDOCELNF.EFBNCCHMFCE;
			EFEGNMHMMLE.sprite = APCFNMEIDEM.GNJPECGNGKP(CGFEDEANLPB.HJANMMINPGN);
			DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL((uint)CGFEDEANLPB.ACFFDNHHDGH);
			DateTime dateTime2 = DKPKAKAEJLO.EEOAMDDGONL((uint)CGFEDEANLPB.GINCOJIAGKC);
			AEAEMNGPIFA.text = $"{dateTime:MM/dd hh:mm}-{dateTime2:MM/dd hh:mm}";
			JLANDIPLNBF.text = CGFEDEANLPB.BFMLOLHOLPC.EFBNCCHMFCE;
		}
	}

	public KDPEOCOMLKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FGGFNPGJHFF fGGFNPGJHFF)
		{
			CGFEDEANLPB = fGGFNPGJHFF.EGPCHEFIMAG;
			ANJOHJCAHBJ = fGGFNPGJHFF.FLENMJFHPKK;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LLFLLKOJOLK();
		CNOJGHEHAFA();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		ANJOHJCAHBJ?.Invoke();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		FGCAIJDMMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDescribe");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
	}

	[CompilerGenerated]
	private void JCBEEGJFPOG(object BPHHALPPCME)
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

	private void CNOJGHEHAFA()
	{
		JMNKAHAFJKC(GuildWar_LD_Debug.Instance?.StepDialogLastSecond ?? 2f, (object BPHHALPPCME) =>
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
}
