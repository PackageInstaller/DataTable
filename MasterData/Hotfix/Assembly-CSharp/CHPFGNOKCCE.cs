using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHPFGNOKCCE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<NNBCBKHGICA> JLKBDMCNCOF = new List<NNBCBKHGICA>(4);

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Text JDHONFBEKIM;

	private Image MIPKEKAFJHI;

	private ScrollListChild GKLPJBFCBDE;

	private ScrollListChild ICDDHCPIHJF;

	private ScrollListChild FNEHFJNMGKA;

	private ScrollListChild EJAHIPGBNAA;

	public CHPFGNOKCCE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = true;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < JLKBDMCNCOF.Count; i++)
		{
			JLKBDMCNCOF.get_Item(i).MHEEICBDOEE();
		}
		JLKBDMCNCOF.Clear();
		GKLPJBFCBDE.PNIJEOPHBEE();
		ICDDHCPIHJF.PNIJEOPHBEE();
		FNEHFJNMGKA.PNIJEOPHBEE();
		EJAHIPGBNAA.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		JLKBDMCNCOF.Add(new NNBCBKHGICA(GKLPJBFCBDE.JBJILGPFMHJ()));
		JLKBDMCNCOF.Add(new NNBCBKHGICA(ICDDHCPIHJF.JBJILGPFMHJ()));
		JLKBDMCNCOF.Add(new NNBCBKHGICA(FNEHFJNMGKA.JBJILGPFMHJ()));
		JLKBDMCNCOF.Add(new NNBCBKHGICA(EJAHIPGBNAA.JBJILGPFMHJ()));
		JDHONFBEKIM.text = OKIDDACBIPG.PCDDHOILLKH(Singleton<KILCFJOMFKF>.Instance.CBLHHMLLKCE, 26);
		for (int i = 0; i < JLKBDMCNCOF.Count; i++)
		{
			OHDGMEALJJP dataByIndex = LKPKEOCIFAI.GBAKKJLPGPN.GetDataByIndex(i);
			JLKBDMCNCOF.get_Item(i).PKBKGFGNFBL(dataByIndex);
			JLKBDMCNCOF.get_Item(i).ABAGOKIGIEJ(Singleton<KILCFJOMFKF>.Instance.KOLMHEOEHGN(dataByIndex.IHCHOJFOAAJ));
			JLKBDMCNCOF.get_Item(i).NEKENOLFAJM(!Singleton<KILCFJOMFKF>.Instance.ELMGPJIFNHD(dataByIndex.IHCHOJFOAAJ));
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		MIPKEKAFJHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Level");
		GKLPJBFCBDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Merchant1");
		ICDDHCPIHJF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Merchant2");
		FNEHFJNMGKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Merchant3");
		EJAHIPGBNAA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Merchant4");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
	}
}
