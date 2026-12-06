using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDPGFBFIOND : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AFDPDAMINDP FJOHFBDLKDH;

	private AJKNCHEJGEA POMJAFHMFNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CJJJDJBMLID;

	private Text NHLBKFOLBMJ;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CJJJDJBMLID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelBefore");
		NHLBKFOLBMJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelAfter");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPLLHILLAJP();
	}

	private void PPLLHILLAJP()
	{
		CJJJDJBMLID.text = Singleton<LPLPFHDNJHM>.Instance.EDKBABOPDHN(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.COALPCGFHHG);
		NHLBKFOLBMJ.text = Singleton<LPLPFHDNJHM>.Instance.EDKBABOPDHN(FJOHFBDLKDH.HADLJHNHFNC, FJOHFBDLKDH.CDDNEHGMLHK);
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.3f, (object BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<MessageSystemEx>.Instance.SendMessage(1902u, this, FJOHFBDLKDH);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void BOJDBBFJBCE(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(1902u, this, FJOHFBDLKDH);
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

	public NDPGFBFIOND(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			FJOHFBDLKDH = (AFDPDAMINDP)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}
}
