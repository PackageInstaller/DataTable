using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCEIINDBFIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<GCFEODMMMNN> EELCAFIPHHL = new List<GCFEODMMMNN>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BJNFMPMMGFN;

	private Button GDAFPBPJKPG;

	private GFButton AGPLEHHNMDL;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		CIBHKKGJLFC();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = OONPCFFJLGJ;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AGPLEHHNMDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Content");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneModePointInfoDialog);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < EELCAFIPHHL.Count; i++)
		{
			EELCAFIPHHL.get_Item(i).MHEEICBDOEE();
		}
		EELCAFIPHHL.Clear();
	}

	private void CIBHKKGJLFC()
	{
		BPIMPJGFIMB dataById = LKPKEOCIFAI.EBPIFLLHFMI.GetDataById(1L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			GCFEODMMMNN gCFEODMMMNN = null;
			if (i >= EELCAFIPHHL.Count)
			{
				gCFEODMMMNN = new GCFEODMMMNN(FAALMOIFKAC.transform, FAALMOIFKAC);
				EELCAFIPHHL.Add(gCFEODMMMNN);
			}
			else
			{
				gCFEODMMMNN = EELCAFIPHHL.get_Item(i);
			}
			gCFEODMMMNN.PKBKGFGNFBL(dataById.BJHIGAPDGBP[i]);
			if (i == dataById.BJHIGAPDGBP.Count - 1)
			{
				gCFEODMMMNN.FPEFBOPOHJM(AOJLKMGGJCD: false);
			}
			else
			{
				gCFEODMMMNN.FPEFBOPOHJM(AOJLKMGGJCD: true);
			}
		}
	}

	public OCEIINDBFIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
