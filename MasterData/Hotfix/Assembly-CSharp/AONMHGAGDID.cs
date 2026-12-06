using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AONMHGAGDID : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, GDKGLKCMGFB
{
	private float GAEKODFLKNJ;

	private LuaBindingNew EBPOFLJGDIC;

	private SmoothMask OFBCOGOCCKP;

	private Text HDLPCNLFAGL;

	private Animator MOGNCOGCACI;

	public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KNEHOBDMIMP => this;

	public bool JGNCMIAPFFJ()
	{
		return GAEKODFLKNJ >= 0.99f;
	}

	public void DCBAJJNBDMC(float PPOHPBNCOJC)
	{
		GAEKODFLKNJ = PPOHPBNCOJC;
		OFBCOGOCCKP.FillAmount = PPOHPBNCOJC;
		HDLPCNLFAGL.text = (int)(PPOHPBNCOJC * 100f) + "%";
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1135u, null);
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GAEKODFLKNJ = 0f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OFBCOGOCCKP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlide_Process");
		HDLPCNLFAGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Process");
		MOGNCOGCACI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Fade");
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

	protected override void ALOHINJCNFG()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
		AnimatorWatcher.KDDFGHGBFJK(MOGNCOGCACI, () =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1214u, null);
		});
		base.ALOHINJCNFG();
	}

	public AONMHGAGDID(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}
}
