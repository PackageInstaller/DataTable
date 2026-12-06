using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NFCMGIHICME : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct AGHJJINCPJF
	{
		public string FGEANDDHBBM;

		public List<MPCAEBJJGFD> MJBEIBBKNIN;
	}

	private CMBMNGLPFIJ HLHAEBJOHLP;

	private List<AGHJJINCPJF> DOFJPMFCKPC = new List<AGHJJINCPJF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text JDHONFBEKIM;

	private ScrollListChild FODCAFJAEDG;

	private SuperChatScrollerController MAOGDINEBLN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ABDALNLHEPI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		FODCAFJAEDG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Merchant");
		MAOGDINEBLN = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_LevelUpDetail");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is FKCMKOLDLKG fKCMKOLDLKG)
		{
			fKCMKOLDLKG.PKBKGFGNFBL(DOFJPMFCKPC.get_Item(JFDBEBMJNEE).FGEANDDHBBM, DOFJPMFCKPC.get_Item(JFDBEBMJNEE).MJBEIBBKNIN);
		}
	}

	private void GMEFNBIMCGK(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		FKCMKOLDLKG iMBDBDFDNLH = new FKCMKOLDLKG(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MAOGDINEBLN.FNDPOPNPFMI = null;
		MAOGDINEBLN.PLPAJEHLGFB = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		JDHONFBEKIM.text = Singleton<KILCFJOMFKF>.Instance.CBLHHMLLKCE.ToString();
		HLHAEBJOHLP = Singleton<KILCFJOMFKF>.Instance.BPPDAAJFBML();
		HLHAEBJOHLP.ANPEEFAMHHC();
		int num = HLHAEBJOHLP.NALGFLPCHHK();
		for (int i = 0; i < num; i++)
		{
			JFLHEADMGFH cBJNHMPKKCN = HLHAEBJOHLP.GHHOCGCDFAB(i);
			new OFNKCDOMENC(FODCAFJAEDG.JBJILGPFMHJ()).PKBKGFGNFBL(cBJNHMPKKCN);
		}
		if (HLHAEBJOHLP.MEBIPEPJHAP.Count > 0)
		{
			DOFJPMFCKPC.Add(new AGHJJINCPJF
			{
				FGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(826125),
				MJBEIBBKNIN = HLHAEBJOHLP.MEBIPEPJHAP
			});
		}
		if (HLHAEBJOHLP.GBOPJBGGPHK.Count > 0)
		{
			DOFJPMFCKPC.Add(new AGHJJINCPJF
			{
				FGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(826126),
				MJBEIBBKNIN = HLHAEBJOHLP.GBOPJBGGPHK
			});
		}
		if (DOFJPMFCKPC.Count > 0)
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			MAOGDINEBLN.FHFAPLPACHG(DOFJPMFCKPC.Count);
		}
		else
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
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

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MAOGDINEBLN.FNDPOPNPFMI = GMEFNBIMCGK;
		MAOGDINEBLN.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		Singleton<KILCFJOMFKF>.Instance.CCDOBEEKBKF();
		base.FALCDMCOLAO();
	}

	public NFCMGIHICME(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}
}
