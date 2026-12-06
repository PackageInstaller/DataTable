using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHNHONLPCGC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<MIBOCJJCMFE> MKEOLDGOINF = new List<MIBOCJJCMFE>();

	private CBCIJEHFGFN IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private Text KBOMLNAKKAE;

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		HANFMEFLAJP();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < MKEOLDGOINF.Count; i++)
		{
			MKEOLDGOINF.get_Item(i).MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
	}

	private void HANFMEFLAJP()
	{
		if (IEHJGDFOIFB.LHDBHFGNLEJ == IELLALDBBDC.GuildBattle)
		{
			List<EPPIGPEPNHC> list = LKPKEOCIFAI.BCPMGKDJJIP.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				MIBOCJJCMFE mIBOCJJCMFE = new MIBOCJJCMFE(FAALMOIFKAC.GHHMGPGKEBD());
				mIBOCJJCMFE.PKBKGFGNFBL(list.get_Item(i), i);
				MKEOLDGOINF.Add(mIBOCJJCMFE);
			}
			KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(390199);
		}
		else if (IEHJGDFOIFB.LHDBHFGNLEJ == IELLALDBBDC.GuildWar)
		{
			List<AMJGKNLEDFP> list2 = LKPKEOCIFAI.JHGEBPLOAFC.GetList();
			for (int j = 0; j < list2.Count; j++)
			{
				MIBOCJJCMFE mIBOCJJCMFE2 = new MIBOCJJCMFE(FAALMOIFKAC.GHHMGPGKEBD());
				mIBOCJJCMFE2.PKBKGFGNFBL(list2.get_Item(j), j);
				MKEOLDGOINF.Add(mIBOCJJCMFE2);
			}
			KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(399396);
		}
	}

	public LHNHONLPCGC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as CBCIJEHFGFN;
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}
}
