using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIHHCKEJOIN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint JDFKIAJKFMN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Text GCLONJHBHCB;

	private Text GCOAFIOCDJL;

	private ScrollRect OLIIPDMBPGG;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EKIFFOHJCLB()
	{
		List<EBDLIHGJFIC> list = new List<EBDLIHGJFIC>();
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < 2; i++)
		{
			Transform iIHMKDNGOAA = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			EBDLIHGJFIC item = new EBDLIHGJFIC(iIHMKDNGOAA);
			list.Add(item);
		}
		list.get_Item(0).PKBKGFGNFBL(400064, JDFKIAJKFMN, EBDLIHGJFIC.CAEADPNMPCN.Attribute);
		list.get_Item(1).PKBKGFGNFBL(400065, JDFKIAJKFMN, EBDLIHGJFIC.CAEADPNMPCN.Benefit);
	}

	public MIHHCKEJOIN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JDFKIAJKFMN = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void PKBKGFGNFBL()
	{
		GCLONJHBHCB.text = HOMJKCMHFCE.OEFJKLGKDEC(400078, JDFKIAJKFMN);
		GCOAFIOCDJL.text = HOMJKCMHFCE.OEFJKLGKDEC(400078, JDFKIAJKFMN + 1);
		HABMCHPHLKJ();
	}

	private void HABMCHPHLKJ()
	{
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: true);
		OLIIPDMBPGG.verticalNormalizedPosition = 1f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GCLONJHBHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		OLIIPDMBPGG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_AttributeList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomLvSettlementPanel);
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		EKIFFOHJCLB();
	}
}
