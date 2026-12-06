using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGLOLOBBKMN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JGHAJABOKBB
	{
		public List<uint> CHEMDMICIOP = new List<uint>();

		public Action JFPNLPHGMGC;
	}

	private JGHAJABOKBB IGJAFCADFBC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (uint item in IGJAFCADFBC.CHEMDMICIOP)
		{
			new FOMFJNNILAB(FAALMOIFKAC.JBJILGPFMHJ()).PKBKGFGNFBL(item);
		}
		List<ADFEIBNANCI> list = Singleton<ELCLECKEIGP>.Instance.ECFABLCFKOP();
		int num = 0;
		foreach (ADFEIBNANCI item2 in list)
		{
			if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(item2.NFNNCOGKONI))
			{
				num++;
			}
		}
		AMFPGGLMNAH.text = $"{num}/{list.Count}";
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (IGJAFCADFBC.JFPNLPHGMGC != null)
		{
			IGJAFCADFBC.JFPNLPHGMGC();
			OBBAHOMKLNP();
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	public AGLOLOBBKMN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IGJAFCADFBC = BLBAOLKJKLI.CEGOMBCLFEM as JGHAJABOKBB;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
