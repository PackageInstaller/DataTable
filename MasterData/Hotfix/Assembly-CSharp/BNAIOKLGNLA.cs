using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNAIOKLGNLA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private PACDLCIAFCK JJMOIGJDDKD;

	private List<OJOEAPPGAHB> FJCKKPPFOEF = new List<OJOEAPPGAHB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild CAGOOGALKNF;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
	}

	public BNAIOKLGNLA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is CPAPNFNFLNK cPAPNFNFLNK)
		{
			JJMOIGJDDKD = cPAPNFNFLNK.JJMOIGJDDKD;
		}
	}

	protected override void FALCDMCOLAO()
	{
		foreach (OJOEAPPGAHB item in FJCKKPPFOEF)
		{
			item?.MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		base.FALCDMCOLAO();
	}

	private void PKBKGFGNFBL()
	{
		if (JJMOIGJDDKD == null)
		{
			return;
		}
		_ = FAALMOIFKAC;
		foreach (OJOEAPPGAHB item in FJCKKPPFOEF)
		{
			item?.MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		foreach (KeyValuePair<DOJMNCEFIOO, uint> item2 in JJMOIGJDDKD.NMJNBDMCNEF)
		{
			DOJMNCEFIOO key = item2.Key;
			float iMBDBDFDNLH = (float)item2.Value / 10f;
			OJOEAPPGAHB oJOEAPPGAHB = new OJOEAPPGAHB(FAALMOIFKAC.GHHMGPGKEBD());
			oJOEAPPGAHB.PKBKGFGNFBL(key.JNBNDPLPCHO.EFBNCCHMFCE, iMBDBDFDNLH, key.HJANMMINPGN);
			FJCKKPPFOEF.Add(oJOEAPPGAHB);
		}
	}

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
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}
}
