using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCDIOBMNOEB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<LBABDJGODFP> BHJPACGPLAM = new List<LBABDJGODFP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Button DIEIJGEPEAP;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DIEIJGEPEAP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose_1");
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HBACGGGLJHI()
	{
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
		DIEIJGEPEAP.ABKMCKCGHPF(NLDOADIGHNG);
	}

	private void IPNFKGMIGKJ()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		List<AINEJLDIPDC> list = LKPKEOCIFAI.GIMIEPCGHED.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			AINEJLDIPDC cKJGEHFDJBN = list.get_Item(i);
			((BHJPACGPLAM.Count > i) ? BHJPACGPLAM.get_Item(i) : new LBABDJGODFP(FAALMOIFKAC.JBJILGPFMHJ())).GCFMNEDNOCH(cKJGEHFDJBN);
		}
	}

	public KCDIOBMNOEB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FALCDMCOLAO()
	{
		BHJPACGPLAM.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IPNFKGMIGKJ();
		HBACGGGLJHI();
	}
}
