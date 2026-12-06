using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APLHKNNLGNE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<ANKPCLEFLPB> GBLGNOBFEOG = new List<ANKPCLEFLPB>();

	private int AFAIAHOHDHJ;

	private SortedDictionary<string, List<MCBDBHMHNGB>> DJNOPBJGDPE = new SortedDictionary<string, List<MCBDBHMHNGB>>(new LBHPGANGPIP());

	private SortedDictionary<string, List<MCBDBHMHNGB>> NGHMFDGMLHC = new SortedDictionary<string, List<MCBDBHMHNGB>>(new LBHPGANGPIP());

	private List<string> OEAGGGOIGFH = new List<string>();

	private List<string> EIOJMHMECJM = new List<string>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild OOFABCBKAND;

	private ScrollListChild FAALMOIFKAC;

	private SuperChatScrollerController CMKMNMPAKDE;

	private RectTransform NFKIDPLLFGA;

	public APLHKNNLGNE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			GBLGNOBFEOG.get_Item(i).MHEEICBDOEE();
		}
		GBLGNOBFEOG.Clear();
	}

	private void IDPEMHDODPO()
	{
		DJNOPBJGDPE.Clear();
		OEAGGGOIGFH.Clear();
		RepeatedField<MCBDBHMHNGB> repeatedField = Singleton<BGOLELMCJCK>.Instance.AKPBPMDOOCA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(repeatedField[i].CFAGEAGKLIM.KBHCBAHHAOO);
			if (DJNOPBJGDPE.TryGetValue(text, out var value))
			{
				value.Add(repeatedField[i]);
				continue;
			}
			List<MCBDBHMHNGB> list = new List<MCBDBHMHNGB>();
			list.Add(repeatedField[i]);
			DJNOPBJGDPE.Add(text, list);
			OEAGGGOIGFH.Add(text);
		}
	}

	private void DFCLAJHAKPH()
	{
		for (int i = 0; i < 2; i++)
		{
			ANKPCLEFLPB aNKPCLEFLPB = new ANKPCLEFLPB(OOFABCBKAND.GHHMGPGKEBD());
			aNKPCLEFLPB.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(390192 + i), JANJCJEIHJC, i);
			aNKPCLEFLPB.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			GBLGNOBFEOG.Add(aNKPCLEFLPB);
		}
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

	private void OCCHFPGJFDH(LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		IFHLEGCHCKD iMBDBDFDNLH = new IFHLEGCHCKD(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).NKKEJDKGIKJ(GFDABLKFBKG: false);
		AFAIAHOHDHJ = OFIODIIEEBC;
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).NKKEJDKGIKJ(GFDABLKFBKG: true);
		switch (OFIODIIEEBC)
		{
		case 0:
			NFKIDPLLFGA.KJKHOEOBEPE(DJNOPBJGDPE.Count == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = DJNOPBJGDPE.Count;
			break;
		case 1:
			NFKIDPLLFGA.KJKHOEOBEPE(NGHMFDGMLHC.Count == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = NGHMFDGMLHC.Count;
			break;
		}
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		DFCLAJHAKPH();
		IDPEMHDODPO();
		EGGFJFLAIGI();
		CMKMNMPAKDE.FNDPOPNPFMI = OCCHFPGJFDH;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		JANJCJEIHJC(0);
	}

	private void EGGFJFLAIGI()
	{
		NGHMFDGMLHC.Clear();
		EIOJMHMECJM.Clear();
		List<MCBDBHMHNGB> list = Singleton<BGOLELMCJCK>.Instance.HGLHFLCKAOA;
		for (int i = 0; i < list.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(list.get_Item(i).CFAGEAGKLIM.KBHCBAHHAOO);
			if (NGHMFDGMLHC.TryGetValue(text, out var value))
			{
				value.Add(list.get_Item(i));
				continue;
			}
			List<MCBDBHMHNGB> list2 = new List<MCBDBHMHNGB>();
			list2.Add(list.get_Item(i));
			NGHMFDGMLHC.Add(text, list2);
			EIOJMHMECJM.Add(text);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OOFABCBKAND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabContent");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		IFHLEGCHCKD obj = HPPBJHDCLJE.DMLAAAJAFLL as IFHLEGCHCKD;
		List<MCBDBHMHNGB> value = null;
		string empty = string.Empty;
		if (AFAIAHOHDHJ == 0)
		{
			empty = OEAGGGOIGFH.get_Item(JFDBEBMJNEE);
			DJNOPBJGDPE.TryGetValue(empty, out value);
		}
		else
		{
			empty = EIOJMHMECJM.get_Item(JFDBEBMJNEE);
			NGHMFDGMLHC.TryGetValue(empty, out value);
		}
		obj.PKBKGFGNFBL(empty, value);
	}
}
