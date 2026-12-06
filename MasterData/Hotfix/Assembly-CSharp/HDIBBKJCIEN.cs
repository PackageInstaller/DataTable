using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDIBBKJCIEN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<PAEHHHDOJFP> NMADCNHILHG = new List<PAEHHHDOJFP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private ScrollListChild FAALMOIFKAC;

	private AutoScrollFade APLOLOJCNGA;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int num = NMADCNHILHG.Count - 1; num >= 0; num--)
		{
			NMADCNHILHG.get_Item(num).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		APLOLOJCNGA = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mMonoFindChildFadeManager_Content");
	}

	public HDIBBKJCIEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void DCFHCCMEEEM()
	{
		List<KOMLADGNAHH> list = Singleton<DMDCDBLCFBL>.Instance.LKEOANGBEKL();
		for (int i = 0; i < list.Count; i++)
		{
			KOMLADGNAHH dMLAAAJAFLL = list.get_Item(i);
			if (NMADCNHILHG.Count > i)
			{
				NMADCNHILHG.get_Item(i).PKBKGFGNFBL(dMLAAAJAFLL);
				continue;
			}
			PAEHHHDOJFP pAEHHHDOJFP = new PAEHHHDOJFP(FAALMOIFKAC.GHHMGPGKEBD());
			pAEHHHDOJFP.PKBKGFGNFBL(dMLAAAJAFLL);
			NMADCNHILHG.Add(pAEHHHDOJFP);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JMDHCBBJGDL();
		Singleton<DMDCDBLCFBL>.Instance.MJGFGIMNBEI(1u, (int x) =>
		{
		});
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		DCFHCCMEEEM();
	}

	public void JMDHCBBJGDL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterEnterPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DCFHCCMEEEM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
