using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOGBFDPJMCF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint DMNJEFGCLIP;

	private uint NEJMNDECLKI;

	private LLKBOHHCBMP NALCCJEFDAL;

	private JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE OBIECNNAJNC;

	private List<OAOJAPKLNJB> LDJMIBLAPME = new List<OAOJAPKLNJB>();

	private List<PPHBGFLBCMH> LIEEKAHMGPO = new List<PPHBGFLBCMH>();

	private PPHBGFLBCMH EJDBIFLELGF;

	private HNEDKMNDCME PEPDBMLJCBF;

	private Animator KAFDCBLHHAK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JBBOJIPKOHF;

	private RectTransform EOLEPGLMBEN;

	private Text LHFFJJFEMFM;

	private Text ECFFNGOJMOO;

	private RectTransform DMJCCIDEPAN;

	private Text PNDCIAEAIHM;

	private GFButton ACIGMDEHIGH;

	private Image LMOJAIEHJMC;

	private Text FOMBDHEJGCP;

	private ScrollListChild HCBLCCNIMAD;

	private RectTransform NIEIKMGILCG;

	private Image APHHEIOHOAA;

	private Text IAEEFHEBAJM;

	private Button KEFGGIIJJIL;

	private Button LKGJEJHCJJB;

	private Button GGPMFIEAIDD;

	private RectTransform JLABCDLFMCP;

	private RectTransform IDIIJDPIMGM;

	private RectTransform OFCBCPLJACP;

	[CompilerGenerated]
	private void IOMBCEGFEHP(GameObject PJIBLJBPEAO)
	{
		LHKOFHPBAMG();
	}

	private void KJGNKIEBNJB()
	{
		if (NEJMNDECLKI != 0)
		{
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(NEJMNDECLKI);
			if (dataById != null)
			{
				LDJMIBLAPME.Add(dataById);
			}
			return;
		}
		if (NALCCJEFDAL == LLKBOHHCBMP.Purchase && OBIECNNAJNC != null)
		{
			OAOJAPKLNJB dataById2 = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(OBIECNNAJNC.BJHIGAPDGBP);
			if (dataById2 != null)
			{
				LDJMIBLAPME.Add(dataById2);
			}
			return;
		}
		foreach (OAOJAPKLNJB item2 in LKPKEOCIFAI.HKOGCJJHNOJ.GetList())
		{
			LDJMIBLAPME.Add(item2);
		}
		LDJMIBLAPME.Sort((OAOJAPKLNJB ACCGGGPIHAM, OAOJAPKLNJB FMDHHEJLPML) =>
		{
			bool flag = IHPOLNFKKAE(ACCGGGPIHAM);
			bool flag2 = IHPOLNFKKAE(FMDHHEJLPML);
			return (flag != flag2) ? (-1) : ACCGGGPIHAM.IHCHOJFOAAJ.CompareTo(FMDHHEJLPML.IHCHOJFOAAJ);
		});
		if (OBIECNNAJNC == null)
		{
			return;
		}
		int index = 0;
		for (int num = 0; num < LDJMIBLAPME.Count; num++)
		{
			if (LDJMIBLAPME.get_Item(num).BJHIGAPDGBP == OBIECNNAJNC.BJHIGAPDGBP)
			{
				index = num;
				break;
			}
		}
		OAOJAPKLNJB item = LDJMIBLAPME.get_Item(index);
		LDJMIBLAPME.RemoveAt(index);
		LDJMIBLAPME.Insert(0, item);
	}

	[CompilerGenerated]
	private void KGBBNBGLNNM(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			Singleton<KMLMIFNHHKP>.Instance.ODPBMLLEBCC(DMNJEFGCLIP);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
		}
	}

	public DOGBFDPJMCF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.GCNKLFAOIPO gCNKLFAOIPO)
		{
			DMNJEFGCLIP = gCNKLFAOIPO.BHHDFGNPJGE;
			NEJMNDECLKI = gCNKLFAOIPO.GNPGPJNIHPO;
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is Tuple<uint, uint> tuple)
		{
			DMNJEFGCLIP = tuple.Item1;
			NEJMNDECLKI = tuple.Item2;
		}
	}

	[CompilerGenerated]
	private void DFAAKDBKMJC(GameObject PJIBLJBPEAO)
	{
		LHKOFHPBAMG();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OBIECNNAJNC = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(DMNJEFGCLIP);
		if (OBIECNNAJNC != null)
		{
			if (OBIECNNAJNC.GIHKAGKCKEL == 0)
			{
				NALCCJEFDAL = LLKBOHHCBMP.ReBuild;
			}
			else
			{
				NALCCJEFDAL = LLKBOHHCBMP.Purchase;
			}
		}
		else
		{
			NALCCJEFDAL = LLKBOHHCBMP.NewBuild;
		}
		EAIELJDFLDI();
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void LAKFDNKCBKI(object BPNAMLNEDMJ)
	{
		Singleton<HNODGCDADKL>.Instance.BCLHEIHHKBD(0u, IFNKOGPEFBM: true, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				Singleton<KMLMIFNHHKP>.Instance.ODPBMLLEBCC(DMNJEFGCLIP);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
			}
		});
	}

	private void EAIELJDFLDI()
	{
		ACIGMDEHIGH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			string fCMKJABEDAA = "";
			switch (NALCCJEFDAL)
			{
			case LLKBOHHCBMP.NewBuild:
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410231);
				break;
			case LLKBOHHCBMP.Purchase:
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410233);
				break;
			case LLKBOHHCBMP.ReBuild:
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410232);
				break;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
			{
				Singleton<HNODGCDADKL>.Instance.BCLHEIHHKBD(0u, IFNKOGPEFBM: true, (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL == -1000001)
					{
						OBBAHOMKLNP();
						Singleton<KMLMIFNHHKP>.Instance.ODPBMLLEBCC(DMNJEFGCLIP);
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
					}
				});
			}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
		});
		KEFGGIIJJIL.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LHKOFHPBAMG();
		});
		GGPMFIEAIDD.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LHKOFHPBAMG();
		});
		LKGJEJHCJJB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LHKOFHPBAMG();
		});
	}

	private void HJHHIJHCGKC()
	{
		KAFDCBLHHAK.ResetTrigger("FadeIn");
		KAFDCBLHHAK.ResetTrigger("FadeOut");
	}

	[CompilerGenerated]
	private void DLFOFECAFNC(GameObject PJIBLJBPEAO)
	{
		LHKOFHPBAMG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JBBOJIPKOHF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GridDetailContent");
		EOLEPGLMBEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHave");
		LHFFJJFEMFM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HaveTitle");
		ECFFNGOJMOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HaveNum");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		ACIGMDEHIGH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Quit");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		FOMBDHEJGCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum");
		HCBLCCNIMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BuildContent");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		APHHEIOHOAA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BuyIcon");
		IAEEFHEBAJM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildPrice");
		KEFGGIIJJIL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuilding");
		LKGJEJHCJJB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRenovation");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		JLABCDLFMCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNow");
		IDIIJDPIMGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum1");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LDJMIBLAPME.Clear();
		foreach (PPHBGFLBCMH item in LIEEKAHMGPO)
		{
			item.MHEEICBDOEE();
		}
		LIEEKAHMGPO.Clear();
		EJDBIFLELGF = null;
		PEPDBMLJCBF.MHEEICBDOEE();
		PEPDBMLJCBF = null;
		KAFDCBLHHAK = null;
	}

	[CompilerGenerated]
	private void AMBIDNHGJMB(GameObject PJIBLJBPEAO)
	{
		string fCMKJABEDAA = "";
		switch (NALCCJEFDAL)
		{
		case LLKBOHHCBMP.NewBuild:
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410231);
			break;
		case LLKBOHHCBMP.Purchase:
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410233);
			break;
		case LLKBOHHCBMP.ReBuild:
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(410232);
			break;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
		{
			Singleton<HNODGCDADKL>.Instance.BCLHEIHHKBD(0u, IFNKOGPEFBM: true, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					OBBAHOMKLNP();
					Singleton<KMLMIFNHHKP>.Instance.ODPBMLLEBCC(DMNJEFGCLIP);
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
				}
			});
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private int KEPFBEDBMJE(OAOJAPKLNJB ACCGGGPIHAM, OAOJAPKLNJB FMDHHEJLPML)
	{
		bool flag = IHPOLNFKKAE(ACCGGGPIHAM);
		bool flag2 = IHPOLNFKKAE(FMDHHEJLPML);
		if (flag != flag2)
		{
			return -1;
		}
		return ACCGGGPIHAM.IHCHOJFOAAJ.CompareTo(FMDHHEJLPML.IHCHOJFOAAJ);
	}

	public void OFMPGODBBDO()
	{
		if (PEPDBMLJCBF != null && KAFDCBLHHAK != null)
		{
			HJHHIJHCGKC();
			KAFDCBLHHAK.SetTrigger("FadeOut");
		}
	}

	private bool IHPOLNFKKAE(OAOJAPKLNJB AAIAALOALPH)
	{
		Tuple<uint, uint> tuple = Singleton<HNODGCDADKL>.Instance.LFLFDIIEEEN(AAIAALOALPH.IHCHOJFOAAJ, DMNJEFGCLIP);
		uint num = 0u;
		if (tuple != null)
		{
			num = tuple.Item2;
		}
		JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(0u);
		if (hFEONDBAKJL != null && hFEONDBAKJL.EMFNNDNKJDA != null && hFEONDBAKJL.EMFNNDNKJDA.DGELGBKMCFC)
		{
			return Singleton<HNODGCDADKL>.Instance.OEINPAPKNHO(0u) >= num;
		}
		return Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA >= num;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CFHIPHDPNFF(PPHBGFLBCMH OIAPNLFMIFI)
	{
		if (EJDBIFLELGF != null)
		{
			EJDBIFLELGF.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		EJDBIFLELGF = OIAPNLFMIFI;
		EJDBIFLELGF.NKKEJDKGIKJ(GFDABLKFBKG: true);
		OFCBCPLJACP.KJKHOEOBEPE(NALCCJEFDAL != LLKBOHHCBMP.Purchase);
		EOLEPGLMBEN.KJKHOEOBEPE(NALCCJEFDAL != LLKBOHHCBMP.Purchase);
		if (NALCCJEFDAL != LLKBOHHCBMP.Purchase)
		{
			LHFFJJFEMFM.text = HOMJKCMHFCE.OEFJKLGKDEC(410225);
			ECFFNGOJMOO.text = Singleton<HNODGCDADKL>.Instance.JHFOBCBJHLF(0u, OIAPNLFMIFI.JPCDKDEOKMG.IHCHOJFOAAJ).ToString();
		}
		LKGJEJHCJJB.transform.parent.KJKHOEOBEPE(NALCCJEFDAL == LLKBOHHCBMP.ReBuild && EJDBIFLELGF.JPCDKDEOKMG.IHCHOJFOAAJ != OBIECNNAJNC.BJHIGAPDGBP);
		IDIIJDPIMGM.KJKHOEOBEPE(NALCCJEFDAL != LLKBOHHCBMP.ReBuild || (NALCCJEFDAL == LLKBOHHCBMP.ReBuild && EJDBIFLELGF.JPCDKDEOKMG.IHCHOJFOAAJ != OBIECNNAJNC.BJHIGAPDGBP));
		JLABCDLFMCP.KJKHOEOBEPE(NALCCJEFDAL == LLKBOHHCBMP.ReBuild && EJDBIFLELGF.JPCDKDEOKMG.IHCHOJFOAAJ == OBIECNNAJNC.BJHIGAPDGBP);
		IAEEFHEBAJM.text = (((float)Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA >= OIAPNLFMIFI.CNJDFCDMMDJ) ? OIAPNLFMIFI.CNJDFCDMMDJ.ToString() : $"<color=#ff5e41>{OIAPNLFMIFI.CNJDFCDMMDJ}</color>");
		PEPDBMLJCBF.AGHHMENBCAK(IDJOLHPECMD: true);
		PEPDBMLJCBF.GNKHMAMPGLA(DMNJEFGCLIP, OIAPNLFMIFI.JPCDKDEOKMG.IHCHOJFOAAJ);
		CIPLBJOKJGB();
		Singleton<KMLMIFNHHKP>.Instance.OIAHNBLPPPK(DMNJEFGCLIP)?.BIOGBAMNJCB(OIAPNLFMIFI.JPCDKDEOKMG.IHCHOJFOAAJ);
	}

	private void BLNADMDHGNK()
	{
		KEFGGIIJJIL.transform.parent.KJKHOEOBEPE(NALCCJEFDAL == LLKBOHHCBMP.NewBuild);
		GGPMFIEAIDD.transform.parent.KJKHOEOBEPE(NALCCJEFDAL == LLKBOHHCBMP.Purchase);
		switch (NALCCJEFDAL)
		{
		case LLKBOHHCBMP.NewBuild:
			PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(410221);
			break;
		case LLKBOHHCBMP.Purchase:
			PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(410223);
			break;
		case LLKBOHHCBMP.ReBuild:
			PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(410222);
			break;
		}
		APHHEIOHOAA.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		LMOJAIEHJMC.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		FOMBDHEJGCP.text = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA.ToString();
		if (PEPDBMLJCBF == null)
		{
			Transform iIHMKDNGOAA = JBBOJIPKOHF.GHHMGPGKEBD();
			PEPDBMLJCBF = new HNEDKMNDCME(iIHMKDNGOAA);
			KAFDCBLHHAK = PEPDBMLJCBF.IIOABMACGMK.GetComponent<Animator>();
			PEPDBMLJCBF.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		KJGNKIEBNJB();
		for (int i = 0; i < LDJMIBLAPME.Count; i++)
		{
			PPHBGFLBCMH pPHBGFLBCMH = ((i < LIEEKAHMGPO.Count) ? LIEEKAHMGPO.get_Item(i) : new PPHBGFLBCMH(HCBLCCNIMAD.GHHMGPGKEBD()));
			pPHBGFLBCMH.PKBKGFGNFBL(LDJMIBLAPME.get_Item(i), i, DMNJEFGCLIP, CFHIPHDPNFF);
			if (NALCCJEFDAL == LLKBOHHCBMP.ReBuild)
			{
				pPHBGFLBCMH.MFGADDJOJEM((OBIECNNAJNC != null) ? OBIECNNAJNC.BJHIGAPDGBP : 0u);
			}
			LIEEKAHMGPO.Add(pPHBGFLBCMH);
		}
		CFHIPHDPNFF(LIEEKAHMGPO.get_Item(0));
	}

	public void CIPLBJOKJGB()
	{
		if (PEPDBMLJCBF != null && KAFDCBLHHAK != null)
		{
			PEPDBMLJCBF.AGHHMENBCAK(IDJOLHPECMD: false);
			PEPDBMLJCBF.AGHHMENBCAK(IDJOLHPECMD: true);
			HJHHIJHCGKC();
			KAFDCBLHHAK.SetTrigger("FadeIn");
		}
	}

	private void LHKOFHPBAMG()
	{
		if (EJDBIFLELGF == null)
		{
			return;
		}
		if (NALCCJEFDAL != LLKBOHHCBMP.ReBuild && !IHPOLNFKKAE(EJDBIFLELGF.JPCDKDEOKMG))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410230));
			return;
		}
		Singleton<HNODGCDADKL>.Instance.BCLHEIHHKBD(EJDBIFLELGF.JPCDKDEOKMG.IHCHOJFOAAJ, IFNKOGPEFBM: false, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
			}
		});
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OFMPGODBBDO();
	}

	[CompilerGenerated]
	private void LJFKANEFAGD(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnBuildingConfirmed, null, null);
		}
	}
}
