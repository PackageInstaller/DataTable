using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGEJLJJFPNJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JACOCOFMGFM> OKNFAMEKGGH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform HFGHFMJGDEH;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		for (int num = 0; num < LKPKEOCIFAI.MPNKBMMMJNL.Count; num++)
		{
			JACOCOFMGFM item = new JACOCOFMGFM(HFGHFMJGDEH, LKPKEOCIFAI.MPNKBMMMJNL[num]);
			OKNFAMEKGGH.Add(item);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public AGEJLJJFPNJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		OKNFAMEKGGH = new List<JACOCOFMGFM>();
	}

	protected override void FALCDMCOLAO()
	{
		List<JACOCOFMGFM> oKNFAMEKGGH = OKNFAMEKGGH;
		if (oKNFAMEKGGH != null && oKNFAMEKGGH.Count > 0)
		{
			foreach (JACOCOFMGFM item in OKNFAMEKGGH)
			{
				item?.MHEEICBDOEE();
			}
			OKNFAMEKGGH.Clear();
		}
		base.FALCDMCOLAO();
	}
}
