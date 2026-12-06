using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDGMGBHJMIA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<HJJABIPLEOL> OLDCFFCHHMK = new List<HJJABIPLEOL>();

	private HashSet<KeyCode> JAJFMOEGDGB = new HashSet<KeyCode>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JLCKBNBCDPG;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AGAKLCLLJEN.FPNPPHIPMGF(JLCKBNBCDPG.gameObject, ECACABAAFDJ: false);
		foreach (KeyCode item in JAJFMOEGDGB)
		{
			HBOFFMCBFLO(item);
		}
		JAJFMOEGDGB.Clear();
		for (int i = 0; i < OLDCFFCHHMK.Count; i++)
		{
			OLDCFFCHHMK.get_Item(i).FALCDMCOLAO();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public KDGMGBHJMIA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	internal void KHKGDBDDLHI(KeyCode ENOPGNALLNL, GFButton IDOACKAACNL)
	{
		JAJFMOEGDGB.Add(ENOPGNALLNL);
		CPABNECANMF(ENOPGNALLNL, IDOACKAACNL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLCKBNBCDPG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_InteractItemRoot");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGAKLCLLJEN.FPNPPHIPMGF(JLCKBNBCDPG.gameObject, ECACABAAFDJ: false);
		List<NOALNOJLDFL> list = (List<NOALNOJLDFL>)MMCIMBBDCPD.CEGOMBCLFEM;
		for (int i = 0; i < list.Count; i++)
		{
			HJJABIPLEOL hJJABIPLEOL = null;
			if (OLDCFFCHHMK.Count <= i)
			{
				hJJABIPLEOL = new HJJABIPLEOL(AGAKLCLLJEN.KELFAFLJCMA(JLCKBNBCDPG.childItem.transform, JLCKBNBCDPG.transform));
				OLDCFFCHHMK.Add(hJJABIPLEOL);
			}
			else
			{
				hJJABIPLEOL = OLDCFFCHHMK.get_Item(i);
			}
			hJJABIPLEOL.LLKKLGIOMMI(list.get_Item(i), i, this);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AGAKLCLLJEN.FPNPPHIPMGF(JLCKBNBCDPG.gameObject, ECACABAAFDJ: true);
	}
}
