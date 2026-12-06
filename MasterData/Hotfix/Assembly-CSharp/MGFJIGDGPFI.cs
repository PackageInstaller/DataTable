using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MGFJIGDGPFI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private GFButton CAPDINEEMPF;

	private Text ALECGJNLLNK;

	private GFButton NBKCOCLKFHG;

	private GFButton FJDLAGBJJMB;

	private GFButton EBOLJDFEFMK;

	private GFButton PDLFEPNABKI;

	private GFButton EFHIKPBGMBH;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
		CAPDINEEMPF.HNHNMLLJGOI(HLEBHMOHAPF);
		EBOLJDFEFMK.HNHNMLLJGOI(IMJFADBMMBP);
		NBKCOCLKFHG.HNHNMLLJGOI(HCJCOIILOKM);
		PDLFEPNABKI.HNHNMLLJGOI(CLADADELILG);
		FJDLAGBJJMB.HNHNMLLJGOI(FMINGALFOLH);
		EFHIKPBGMBH.HNHNMLLJGOI(KEGJIAKPCIN);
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

	private void HLEBHMOHAPF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookPanel, NBKACKMEIMB.Map);
	}

	public MGFJIGDGPFI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		CAPDINEEMPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Map");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NBKCOCLKFHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Quest");
		FJDLAGBJJMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Data");
		EBOLJDFEFMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Items");
		PDLFEPNABKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gun");
		EFHIKPBGMBH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skin");
	}

	private void BLNADMDHGNK()
	{
		uint num = 0u;
		uint num2 = 0u;
		uint cNIAKPFKFJF = Singleton<MHJIIPMGNOD>.Instance.HFNKKMCJFON;
		foreach (GGKNNFIEMNN item in LKPKEOCIFAI.CAIBGPKMLNG.GetList())
		{
			num += Singleton<MHJIIPMGNOD>.Instance.IJFIOIGKJII(item.AKLDKDNDKIP);
			num2 += Singleton<MHJIIPMGNOD>.Instance.AEJFFPJNPCN(item.AKLDKDNDKIP, cNIAKPFKFJF);
		}
		ALECGJNLLNK.text = ((num2 != 0) ? $"{LBKIEKEGODH.KJPHGIKBMNC((int)num, (int)num2)}%" : "");
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESHandbookRedRoot");
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESHandbookInternalRedRoot");
	}

	private void KEGJIAKPCIN(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void IMJFADBMMBP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookPanel, NBKACKMEIMB.Items);
	}

	private void FMINGALFOLH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookPanel, NBKACKMEIMB.Data);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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
		HJOMJBKODMC();
		FNHOIPPPNIL();
		BLNADMDHGNK();
	}

	private void FNHOIPPPNIL()
	{
		UIRedPointWatcher.FNHOIPPPNIL(CAPDINEEMPF.transform.Find("Root/Trans_RedPoint"), "ESMainPanelRedRoot/ESHandbookRedRoot/ESHandbook_Map_Root");
		UIRedPointWatcher.FNHOIPPPNIL(EBOLJDFEFMK.transform.Find("Root/Trans_GrpNew"), "ESHandbookInternalRedRoot/ESHandbook_Items_Root");
		UIRedPointWatcher.FNHOIPPPNIL(NBKCOCLKFHG.transform.Find("Root/Trans_GrpNew"), "ESHandbookInternalRedRoot/ESHandbook_Quest_Root");
		UIRedPointWatcher.FNHOIPPPNIL(FJDLAGBJJMB.transform.Find("Root/Trans_RedPoint"), "ESHandbookInternalRedRoot/ESHandbook_Data_Root");
		UIRedPointWatcher.FNHOIPPPNIL(EFHIKPBGMBH.transform.Find("Root/Trans_GrpNew"), "ESHandbookInternalRedRoot/ESHandbook_Skin_Root");
		UIRedPointWatcher.FNHOIPPPNIL(PDLFEPNABKI.transform.Find("Root/Trans_GrpNew"), "ESHandbookInternalRedRoot/ESHandbook_Gun_Root");
	}

	private void CLADADELILG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookPanel, NBKACKMEIMB.Gun);
	}

	private void HCJCOIILOKM(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}
}
