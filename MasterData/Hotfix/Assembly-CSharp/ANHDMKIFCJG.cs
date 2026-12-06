using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANHDMKIFCJG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<CBEBKBDMHEK> HADGCPCINFJ = new List<CBEBKBDMHEK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private Button PPLJEJLFHNH;

	private Text JDHONFBEKIM;

	private Image DDJOJFIFGHB;

	private SuperGridScrollerController COBKNCKHCEK;

	private Button MOJKCCNAFAG;

	private RectTransform AHLALEOKKKA;

	private Image JOCEBFNKJJJ;

	private Image LKFENJPNIEF;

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

	private void JCOFBFCJJOJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		COBKNCKHCEK.OOBMAFNFHCM();
		GBECHNFCHJH();
	}

	private void GBECHNFCHJH()
	{
		AHLALEOKKKA.KJKHOEOBEPE(Singleton<KILCFJOMFKF>.Instance.MGDLMBJPBKC());
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		List<LoopGridViewItem> list = COBKNCKHCEK.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).DMLAAAJAFLL is ONPDBPDADDJ oNPDBPDADDJ)
			{
				oNPDBPDADDJ.MHEEICBDOEE();
			}
		}
		base.FALCDMCOLAO();
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		ONPDBPDADDJ iMBDBDFDNLH = new ONPDBPDADDJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(PPLJEJLFHNH).onClick = FMEBHDLJBFJ;
		COBKNCKHCEK.FNDPOPNPFMI = GMEFNBIMCGK;
		COBKNCKHCEK.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	private void BCADEAHJDCJ(uint JJDBINEHHEK)
	{
		uint iNBEPFFJIJG = JJDBINEHHEK % 10;
		uint num = JJDBINEHHEK / 10;
		if (num > 9)
		{
			num = 9u;
		}
		LKFENJPNIEF.sprite = OKIDDACBIPG.HBLEMAGKFCJ(iNBEPFFJIJG);
		if (num != 0)
		{
			JOCEBFNKJJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			JOCEBFNKJJJ.sprite = OKIDDACBIPG.HBLEMAGKFCJ(num);
		}
		else
		{
			JOCEBFNKJJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		PPLJEJLFHNH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LevelHelp");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		DDJOJFIFGHB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelIcon");
		COBKNCKHCEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_LevelReward");
		MOJKCCNAFAG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ReceiveReward");
		AHLALEOKKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveReward");
		JOCEBFNKJJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelTenth");
		LKFENJPNIEF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelUnits");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		uint jJDBINEHHEK = Singleton<KILCFJOMFKF>.Instance.CBLHHMLLKCE;
		JDHONFBEKIM.text = OKIDDACBIPG.PCDDHOILLKH(jJDBINEHHEK, 54);
		BCADEAHJDCJ(jJDBINEHHEK);
		long count = LKPKEOCIFAI.CGMPDJGPCBM.Count;
		for (int i = 0; i < count; i++)
		{
			CBEBKBDMHEK dataById = LKPKEOCIFAI.CGMPDJGPCBM.GetDataById(i + 1);
			if (dataById != null && dataById.FEHPNFMGNLD != null && dataById.FEHPNFMGNLD.OMLJOLDNBOE.Count > 0)
			{
				HADGCPCINFJ.Add(dataById);
			}
		}
		COBKNCKHCEK.FHFAPLPACHG(HADGCPCINFJ.Count);
		GBECHNFCHJH();
	}

	public ANHDMKIFCJG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PPLJEJLFHNH).onClick = null;
		COBKNCKHCEK.FNDPOPNPFMI = null;
		COBKNCKHCEK.PLPAJEHLGFB = null;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void FMEBHDLJBFJ(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoLvDescribeDialog);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is ONPDBPDADDJ oNPDBPDADDJ)
		{
			CBEBKBDMHEK cBEBKBDMHEK = HADGCPCINFJ.get_Item(JFDBEBMJNEE);
			oNPDBPDADDJ.PKBKGFGNFBL(cBEBKBDMHEK);
			if (Singleton<KILCFJOMFKF>.Instance.JEPLCPPHIBD(cBEBKBDMHEK.IHCHOJFOAAJ))
			{
				oNPDBPDADDJ.LPPAJJGAGKC(ONPDBPDADDJ.AAIDJFALLLI.ReceivedReward);
			}
			else if (cBEBKBDMHEK.IHCHOJFOAAJ <= Singleton<KILCFJOMFKF>.Instance.CBLHHMLLKCE)
			{
				oNPDBPDADDJ.LPPAJJGAGKC(ONPDBPDADDJ.AAIDJFALLLI.Unlock);
			}
			else
			{
				oNPDBPDADDJ.LPPAJJGAGKC(ONPDBPDADDJ.AAIDJFALLLI.Lock);
			}
		}
	}
}
