using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBFHNBFHOPC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<FDNGCICLJAA> KNOIGBGHNAJ = new List<FDNGCICLJAA>
	{
		FDNGCICLJAA.War,
		FDNGCICLJAA.Dynamic
	};

	private List<string> AINHCEKLAEH = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(399150),
		HOMJKCMHFCE.OEFJKLGKDEC(399151)
	};

	private List<string> FBBGGHMAHEA = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(399152),
		HOMJKCMHFCE.OEFJKLGKDEC(390073)
	};

	private List<int> HGCBOEGPDMN = new List<int>();

	private List<ANKPCLEFLPB> BMBJIJDBBFA = new List<ANKPCLEFLPB>();

	private FDNGCICLJAA FHIKGFDJGEH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private RectTransform MANBLPGGNOD;

	private RectTransform GJDCPEKIGCP;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild IIPPEAAFIJG;

	private SuperGridScrollerController PHGOGMKJDJG;

	private SuperChatScrollerController NHNBJOHIOAF;

	private void BPPBLEBCGPJ(int JFDBEBMJNEE)
	{
		MDPHBEDHNFI.text = FBBGGHMAHEA.get_Item(HGCBOEGPDMN.get_Item(JFDBEBMJNEE));
		FHIKGFDJGEH = KNOIGBGHNAJ.get_Item(HGCBOEGPDMN.get_Item(JFDBEBMJNEE));
		for (int i = 0; i < BMBJIJDBBFA.Count; i++)
		{
			BMBJIJDBBFA.get_Item(i).NKKEJDKGIKJ(i == JFDBEBMJNEE);
		}
		MANBLPGGNOD.KJKHOEOBEPE(FHIKGFDJGEH == FDNGCICLJAA.War);
		GJDCPEKIGCP.KJKHOEOBEPE(FHIKGFDJGEH == FDNGCICLJAA.Dynamic);
		if (FHIKGFDJGEH == FDNGCICLJAA.War)
		{
			int iMBDBDFDNLH = Mathf.Max(Singleton<DJPFBGFCPHG>.Instance.KDKEBEDGODK.Count, 4);
			PHGOGMKJDJG.NDHGHLJMJKB = iMBDBDFDNLH;
			PHGOGMKJDJG.OOBMAFNFHCM();
		}
		else if (FHIKGFDJGEH == FDNGCICLJAA.Dynamic)
		{
			NHNBJOHIOAF.NDHGHLJMJKB = Singleton<BGOLELMCJCK>.Instance.LGGMDECONAD.Count;
			NHNBJOHIOAF.OOBMAFNFHCM();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MANBLPGGNOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CampaignList");
		GJDCPEKIGCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicList");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		IIPPEAAFIJG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTopRight");
		PHGOGMKJDJG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSGSCCam");
		NHNBJOHIOAF = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSGSCDyn");
	}

	private void HNLLNHMCJIM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= Singleton<DJPFBGFCPHG>.Instance.KDKEBEDGODK.Count)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399355));
		}
		else if (JFDBEBMJNEE < Singleton<DJPFBGFCPHG>.Instance.KDKEBEDGODK.Count)
		{
			CBLHNAADKHA.KCKLPBGIEBI(LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(Singleton<DJPFBGFCPHG>.Instance.KDKEBEDGODK.get_Item(JFDBEBMJNEE)).IHCHOJFOAAJ, ECPOKAPOICN: true);
		}
		else
		{
			LoggerHelper.Error("[GuildWar] 没有数据！");
		}
	}

	private void IINBGKBKCBG(LoopGridViewItem OIAPNLFMIFI)
	{
		DFOPMAKOOGO iMBDBDFDNLH = new DFOPMAKOOGO(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KOFAJINNEJJ(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as DFOPMAKOOGO).PKBKGFGNFBL(JFDBEBMJNEE, HNLLNHMCJIM);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		NMGGHMIEONN();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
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

	private void NMGGHMIEONN()
	{
		PHGOGMKJDJG.FNDPOPNPFMI = IINBGKBKCBG;
		PHGOGMKJDJG.PLPAJEHLGFB = KOFAJINNEJJ;
		NHNBJOHIOAF.FNDPOPNPFMI = JJIHCMDGLHM;
		NHNBJOHIOAF.PLPAJEHLGFB = NMLJFLBIAFD;
		if (Singleton<DJPFBGFCPHG>.Instance.KDKEBEDGODK.Count > 0)
		{
			HGCBOEGPDMN.Add(0);
		}
		HGCBOEGPDMN.Add(1);
		for (int i = 0; i < HGCBOEGPDMN.Count; i++)
		{
			if (i >= BMBJIJDBBFA.Count)
			{
				ANKPCLEFLPB item = new ANKPCLEFLPB(IIPPEAAFIJG.GHHMGPGKEBD());
				BMBJIJDBBFA.Add(item);
			}
			BMBJIJDBBFA.get_Item(i).PKBKGFGNFBL(AINHCEKLAEH.get_Item(HGCBOEGPDMN.get_Item(i)), BPPBLEBCGPJ, i);
			BMBJIJDBBFA.get_Item(i).LDAEHIJLPDJ(JPCEOHBHHGJ: false);
		}
		BPPBLEBCGPJ(0);
	}

	private void JJIHCMDGLHM(LoopListViewItem2ForChat IDEKEJKJHCI)
	{
		EIIMNBAMDOE iMBDBDFDNLH = new EIIMNBAMDOE(IDEKEJKJHCI.transform);
		IDEKEJKJHCI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NMLJFLBIAFD(int JFDBEBMJNEE, LoopListViewItem2ForChat IDEKEJKJHCI)
	{
		(IDEKEJKJHCI.DMLAAAJAFLL as EIIMNBAMDOE).PKBKGFGNFBL(Singleton<BGOLELMCJCK>.Instance.LGGMDECONAD.get_Item(JFDBEBMJNEE));
	}

	public LBFHNBFHOPC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}
}
