using System;
using IWanna;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPJCJILFPEO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, GDKGLKCMGFB
{
	public class HEBOIBDPHHA
	{
		public bool MLONKKDPICO = true;

		public Action JJKNCOLEFOO;
	}

	private int OBCMBFIKEIC;

	private int ECOABNENOII;

	private SmoothMask LCBJOGMKDHK;

	private bool MLONKKDPICO;

	private Action GABHIJJKEOE;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DFOHAOMJPJG;

	public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KNEHOBDMIMP => this;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public FPJCJILFPEO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is HEBOIBDPHHA hEBOIBDPHHA)
		{
			MLONKKDPICO = hEBOIBDPHHA.MLONKKDPICO;
			GABHIJJKEOE = hEBOIBDPHHA.JJKNCOLEFOO;
		}
		else
		{
			MLONKKDPICO = false;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BCEJMPBBNAB.IMEHFOJFKKB.FLCPDEJBPON();
	}

	public void DCBAJJNBDMC(float PPOHPBNCOJC)
	{
		OBCMBFIKEIC = (int)(PPOHPBNCOJC * 100f);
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFOHAOMJPJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (MLONKKDPICO && AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ != null)
		{
			OBCMBFIKEIC = AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.Progress;
		}
		if (ECOABNENOII < OBCMBFIKEIC)
		{
			ECOABNENOII += 3;
			LCBJOGMKDHK.FillAmount = 1f * (float)ECOABNENOII / 100f;
		}
		if (MLONKKDPICO && JGNCMIAPFFJ())
		{
			GABHIJJKEOE?.Invoke();
			OBBAHOMKLNP();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLLNNPOCEDM.GGIKAPJFCNL<IWannaPauseMask>();
		LCBJOGMKDHK = DFOHAOMJPJG.GetComponent<SmoothMask>();
		LCBJOGMKDHK.FillAmount = 0f;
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

	public bool JGNCMIAPFFJ()
	{
		if (OBCMBFIKEIC >= 99)
		{
			return ECOABNENOII >= 99;
		}
		return false;
	}
}
