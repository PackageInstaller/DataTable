using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GGFHOFBCKCD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<ANKPCLEFLPB> GBLGNOBFEOG = new List<ANKPCLEFLPB>();

	private int AFAIAHOHDHJ;

	private SortedDictionary<string, List<HHMIHELLKCN>> DJNOPBJGDPE = new SortedDictionary<string, List<HHMIHELLKCN>>(new EAFEDNLMALJ());

	private SortedDictionary<string, List<HHMIHELLKCN>> NGHMFDGMLHC = new SortedDictionary<string, List<HHMIHELLKCN>>(new EAFEDNLMALJ());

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

	private Animator KNLOEPNJDIK;

	private SuperChatScrollerController ADPABEAHJKH;

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		if (OFIODIIEEBC == 0 && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			CBLHNAADKHA.PMIEOFEPIJN();
			return;
		}
		KNLOEPNJDIK.SetTrigger("TabSwitch");
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).NKKEJDKGIKJ(GFDABLKFBKG: false);
		AFAIAHOHDHJ = OFIODIIEEBC;
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).NKKEJDKGIKJ(GFDABLKFBKG: true);
		CMKMNMPAKDE.KJKHOEOBEPE(JLDANEKNAAH: false);
		ADPABEAHJKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (OFIODIIEEBC)
		{
		case 0:
			NFKIDPLLFGA.KJKHOEOBEPE(DJNOPBJGDPE.Count == 0);
			CMKMNMPAKDE.KJKHOEOBEPE(DJNOPBJGDPE.Count > 0);
			CMKMNMPAKDE.NDHGHLJMJKB = DJNOPBJGDPE.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
			break;
		case 1:
			NFKIDPLLFGA.KJKHOEOBEPE(NGHMFDGMLHC.Count == 0);
			ADPABEAHJKH.KJKHOEOBEPE(NGHMFDGMLHC.Count > 0);
			ADPABEAHJKH.NDHGHLJMJKB = NGHMFDGMLHC.Count;
			ADPABEAHJKH.OOBMAFNFHCM();
			break;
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
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ADPABEAHJKH = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_ListPlayer");
	}

	private void AEOMBEEKLFH(LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public GGFHOFBCKCD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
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

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
	}

	private void EAIBKPEJMFB(int JFDBEBMJNEE, LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		BHLBNHIGNIL obj = HPPBJHDCLJE.DMLAAAJAFLL as BHLBNHIGNIL;
		List<HHMIHELLKCN> value = null;
		string empty = string.Empty;
		empty = EIOJMHMECJM.get_Item(JFDBEBMJNEE);
		NGHMFDGMLHC.TryGetValue(empty, out value);
		obj.PKBKGFGNFBL(empty, value);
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
		ADPABEAHJKH.FNDPOPNPFMI = AEOMBEEKLFH;
		ADPABEAHJKH.PLPAJEHLGFB = EAIBKPEJMFB;
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			JANJCJEIHJC(0);
		}
		else
		{
			JANJCJEIHJC(1);
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		BHLBNHIGNIL obj = HPPBJHDCLJE.DMLAAAJAFLL as BHLBNHIGNIL;
		List<HHMIHELLKCN> value = null;
		string empty = string.Empty;
		empty = OEAGGGOIGFH.get_Item(JFDBEBMJNEE);
		DJNOPBJGDPE.TryGetValue(empty, out value);
		obj.PKBKGFGNFBL(empty, value);
	}

	private void OCCHFPGJFDH(LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void DFCLAJHAKPH()
	{
		for (int i = 0; i < 2; i++)
		{
			ANKPCLEFLPB aNKPCLEFLPB = new ANKPCLEFLPB(OOFABCBKAND.GHHMGPGKEBD());
			aNKPCLEFLPB.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(399307 + i), JANJCJEIHJC, i);
			if (i == 0 && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
			{
				aNKPCLEFLPB.PIFGMGFDHBM(FMDHHEJLPML: false);
			}
			aNKPCLEFLPB.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			GBLGNOBFEOG.Add(aNKPCLEFLPB);
		}
	}

	private void EGGFJFLAIGI()
	{
		NGHMFDGMLHC.Clear();
		EIOJMHMECJM.Clear();
		RepeatedField<HHMIHELLKCN> gMFHKBFHMOM = Singleton<DJPFBGFCPHG>.Instance.GMFHKBFHMOM;
		for (int i = 0; i < gMFHKBFHMOM.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(gMFHKBFHMOM[i].NMDEIGADJOP.KBHCBAHHAOO);
			if (NGHMFDGMLHC.TryGetValue(text, out var value))
			{
				value.Add(gMFHKBFHMOM[i]);
				continue;
			}
			List<HHMIHELLKCN> list = new List<HHMIHELLKCN>();
			list.Add(gMFHKBFHMOM[i]);
			NGHMFDGMLHC.Add(text, list);
			EIOJMHMECJM.Add(text);
		}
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
		RepeatedField<HHMIHELLKCN> lLINDKNFABI = Singleton<DJPFBGFCPHG>.Instance.LLINDKNFABI;
		for (int i = 0; i < lLINDKNFABI.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(lLINDKNFABI[i].NMDEIGADJOP.KBHCBAHHAOO);
			if (DJNOPBJGDPE.TryGetValue(text, out var value))
			{
				value.Add(lLINDKNFABI[i]);
				continue;
			}
			List<HHMIHELLKCN> list = new List<HHMIHELLKCN>();
			list.Add(lLINDKNFABI[i]);
			DJNOPBJGDPE.Add(text, list);
			OEAGGGOIGFH.Add(text);
		}
	}
}
