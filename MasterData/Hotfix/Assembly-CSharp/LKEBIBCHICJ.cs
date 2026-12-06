using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKEBIBCHICJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private ScrollListChild FAALMOIFKAC;

	private AKIONMDGAAB JPCDKDEOKMG;

	private List<KHMEOIDPOPN> KPNMPENKPAE = new List<KHMEOIDPOPN>();

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		Transform iIHMKDNGOAA = componentInChildren.GMBACJEEACH<Transform>("mBtn_Close");
		GDAFPBPJKPG = MHCKECCEIAH.LAHMENLJLNI(iIHMKDNGOAA);
		DFKHKPJCBEP = componentInChildren.GMBACJEEACH<Button>("mBtn_BgClose");
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as AKIONMDGAAB;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		base.FAGHHFMMNLH();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (KHMEOIDPOPN item in KPNMPENKPAE)
		{
			item.MHEEICBDOEE();
		}
		KPNMPENKPAE.Clear();
		base.FALCDMCOLAO();
	}

	public LKEBIBCHICJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NGHOELNANMG = false;
		EIJFLKEIEOB = true;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void HEIOIBOCHLK()
	{
		if (JPCDKDEOKMG != null)
		{
			List<uint> list = JPCDKDEOKMG.CAPHKIHNBFF;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				uint iHCHOJFOAAJ = list.get_Item(i);
				if (i >= KPNMPENKPAE.Count)
				{
					KHMEOIDPOPN item = new KHMEOIDPOPN(FAALMOIFKAC.GHHMGPGKEBD(), HFAKLOGEFPC);
					KPNMPENKPAE.Add(item);
				}
				KPNMPENKPAE.get_Item(i).PKBKGFGNFBL(iHCHOJFOAAJ);
			}
		}
		base.HEIOIBOCHLK();
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
