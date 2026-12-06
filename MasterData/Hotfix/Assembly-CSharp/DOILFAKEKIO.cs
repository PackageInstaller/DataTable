using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOILFAKEKIO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DCNCDKKFJGD IEHJGDFOIFB;

	private List<GPLAGMOLFNA> LMONCBPPNJA = new List<GPLAGMOLFNA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private Button MAMDEAANJID;

	private ScrollListChild FAALMOIFKAC;

	public DOILFAKEKIO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as DCNCDKKFJGD;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IEHJGDFOIFB == null)
		{
			LoggerHelper.Error("缺少参数ShowGuildWarBatSupportTeamDialogData");
			return;
		}
		for (int i = 0; i < IEHJGDFOIFB.BGMEPDMOBJK.Count; i++)
		{
			if (i >= LMONCBPPNJA.Count)
			{
				GPLAGMOLFNA item = new GPLAGMOLFNA(FAALMOIFKAC.GHHMGPGKEBD());
				LMONCBPPNJA.Add(item);
			}
			LMONCBPPNJA.get_Item(i).PKBKGFGNFBL(i, IEHJGDFOIFB.BGMEPDMOBJK.get_Item(i));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		MAMDEAANJID = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MAMDEAANJID).onClick = ELNDJNFKFON;
	}
}
