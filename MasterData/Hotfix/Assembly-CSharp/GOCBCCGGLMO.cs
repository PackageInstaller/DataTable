using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOCBCCGGLMO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DGLPLMEJKOP
	{
		public uint MPLMLPNCBLE;

		public DGLPLMEJKOP()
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

	private float CBGAMDBBHFM;

	private uint IBEGCIBBLBF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text GAPBBEOBNKF;

	private ScrollListChild FAALMOIFKAC;

	private Text DCLHIBHKHKB;

	private UIRichText LLKDAGHDLCL;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LLKDAGHDLCL = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Text_Describe");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public GOCBCCGGLMO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IBEGCIBBLBF = ((DGLPLMEJKOP)BLBAOLKJKLI.CEGOMBCLFEM).MPLMLPNCBLE;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CBGAMDBBHFM = Time.time;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (CBGAMDBBHFM + 0.5f < Time.time)
			{
				OBBAHOMKLNP();
			}
		};
		GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(IBEGCIBBLBF);
		DJLMPMPJEBI dJLMPMPJEBI = gFPDJEOLCMC.BMHDJIOLBML();
		CDKEAIBCBLG.DEPNOIDIMHC(gFPDJEOLCMC, FAALMOIFKAC);
		HOOKCBGHHLC hOOKCBGHHLC = gFPDJEOLCMC.CMFKNPKNIGO();
		DCLHIBHKHKB.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE + KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
		string text = EOICOPLMKAL.JGDNDCLHBNO(hOOKCBGHHLC.IHCHOJFOAAJ);
		LLKDAGHDLCL.EDGMLECEGOB(null);
		LLKDAGHDLCL.text = text;
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(823031), dJLMPMPJEBI.GFIJHLCFOMD + 1);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
	private void NKDNKJPEONN(GameObject BPHHALPPCME)
	{
		if (CBGAMDBBHFM + 0.5f < Time.time)
		{
			OBBAHOMKLNP();
		}
	}
}
