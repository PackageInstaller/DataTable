using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCDJNDKDGIP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NJGFHIHKEJM
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public uint JFIKNMHKDKE;

		public OJDOEIFFCKK BDJGLNMBIHG;

		public NJGFHIHKEJM(uint DJNFMGONDPM, uint KDABBICNPDJ, uint JFIKNMHKDKE, OJDOEIFFCKK BDJGLNMBIHG)
		{
			this.DJNFMGONDPM = DJNFMGONDPM;
			this.KDABBICNPDJ = KDABBICNPDJ;
			this.JFIKNMHKDKE = JFIKNMHKDKE;
			this.BDJGLNMBIHG = BDJGLNMBIHG;
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private OABCBKACBDC HKDEECGGNOD = OABCBKACBDC.ActivityJigsaw;

	private uint JFIKNMHKDKE;

	private OJDOEIFFCKK BDJGLNMBIHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image FOBCCEGPHCE;

	private Image JLBKIALJNHP;

	private Image CJJNCHLLDOD;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	public GCDJNDKDGIP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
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
		EAIELJDFLDI();
		NJGFHIHKEJM nJGFHIHKEJM = MMCIMBBDCPD.CEGOMBCLFEM as NJGFHIHKEJM;
		DJNFMGONDPM = nJGFHIHKEJM.DJNFMGONDPM;
		KDABBICNPDJ = nJGFHIHKEJM.KDABBICNPDJ;
		JFIKNMHKDKE = nJGFHIHKEJM.JFIKNMHKDKE;
		BDJGLNMBIHG = nJGFHIHKEJM.BDJGLNMBIHG;
		CPCHHGOFGPK.ALFGLFCAOLK(MLLNNPOCEDM.transform, DJNFMGONDPM, 2u, (uint)HKDEECGGNOD, JFIKNMHKDKE);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.OOANGKAFMKK(BDJGLNMBIHG.FJCKNDEFDKB);
		JLBKIALJNHP.sprite = APCFNMEIDEM.OOANGKAFMKK(BDJGLNMBIHG.FJCKNDEFDKB);
		CJJNCHLLDOD.sprite = APCFNMEIDEM.OOANGKAFMKK(BDJGLNMBIHG.FJCKNDEFDKB);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		JLBKIALJNHP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic2");
		CJJNCHLLDOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic3");
	}
}
