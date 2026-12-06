using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MAPECGHPGPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private OIEOAAKHNDM GEACFMBBCHL;

	private uint FGPLKPDODEB;

	private bool KIMKFEAGIBM;

	private List<OLPOAGEFGMA> GHGMCGKDMIO = new List<OLPOAGEFGMA>
	{
		OLPOAGEFGMA.All,
		OLPOAGEFGMA.Fight,
		OLPOAGEFGMA.System,
		OLPOAGEFGMA.Dark,
		OLPOAGEFGMA.Lobby,
		OLPOAGEFGMA.ES
	};

	private List<string> IBHLMMNDCCO = new List<string> { "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_All.png", "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_Battle.png", "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_System.png", "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_Darkzone.png", "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_Lobby.png", "Assets/_UI/UIRes/Atlas/Guide/Img_GuidePPT_Es.png" };

	private List<int> DNEOJKNNNME = new List<int> { 361003, 361004, 361005, 361006, 361012, 361013 };

	private List<CDCIKMCBOII> BNLOFLKAOJN = new List<CDCIKMCBOII>();

	private OLPOAGEFGMA ECBKMNGOOKA;

	private List<uint> CPLLNFBCEDH = new List<uint>();

	private int OCHHKJBMCHD;

	private List<NGAJBFHJENP> HJKONEKEDFB;

	private List<EMEAPOPCMKO> KJOIEHLPFBM = new List<EMEAPOPCMKO>();

	private Transform JKMHILANIGH;

	private Transform LJCGFFMLCFO;

	private ScrollRect MIAEJKKAHKC;

	private int BPDPOIBDKEA;

	private string FLFCPNLMLHG = "";

	private Action LCFOKDFLPPJ;

	private OLPOAGEFGMA GLOEDDLFGKO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private GFButton FFMKONOGMHJ;

	private GFButton MDJJAJDGMKP;

	private GFButton OMFMGBIJFIM;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild IGGMPHPFAMO;

	private ScrollListChild GNGMKBGIEMF;

	private ScrollListChild GEEAFDFHDJB;

	private ScrollListChild GBHEJIDLHGP;

	private SuperGridScrollerController BNBIKOOBJNC;

	private RectTransform NNDHHNCJCGI;

	private RectTransform DJMFDHADGIE;

	private RectTransform HFGHFMJGDEH;

	private RectTransform JEMKOIIHLAK;

	private RectTransform FMFJABGBBCM;

	private Image NNFNCCBIEPE;

	private CriManaMoviePlayerForUI IBFNLPNKKNJ;

	private RectTransform GJLCHPPFENH;

	private RectTransform CMJMIFBLGPM;

	private RectTransform IOIGNMNDIIL;

	private InputField GPGCPCMAAML;

	private Text BPNEMBIFKIP;

	private RectTransform HDNOCBKKKCH;

	private Animator EOBHELMIIEL;

	public MAPECGHPGPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		GEACFMBBCHL = BLBAOLKJKLI.CEGOMBCLFEM as OIEOAAKHNDM;
		FGPLKPDODEB = GEACFMBBCHL.NIGNAOPNOIE;
		KIMKFEAGIBM = Singleton<EAEEOLAIHFF>.Instance.FJMDKEKDLPJ();
		LCFOKDFLPPJ = GEACFMBBCHL.EKNGGLBKLLF;
		GLOEDDLFGKO = GEACFMBBCHL.AIMDLNCHBHC;
		Singleton<EAEEOLAIHFF>.Instance.IKMENFGEMGE();
	}

	private void KPOGOABHMPI(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		JBCKAEAGDLB iMBDBDFDNLH = new JBCKAEAGDLB(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NNHMLKBGNLH(string MMLFPFCNPEA)
	{
		FLFCPNLMLHG = MMLFPFCNPEA;
		IAMCLILGEDG();
	}

	private void MPPGHECOKBK()
	{
		int num = Singleton<EAEEOLAIHFF>.Instance.HPFELJLILBN(OCHHKJBMCHD, HJKONEKEDFB.Count, FGPLKPDODEB, CPLLNFBCEDH, MAIFJPCNBGP);
		JKMHILANIGH.gameObject.JMHGAPHAOEO((num & 1) == 0);
		LJCGFFMLCFO.gameObject.JMHGAPHAOEO((num & 8) == 0);
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			GEEAFDFHDJB.EJIOKCJNFOL((num & 1) == 0);
			GBHEJIDLHGP.EJIOKCJNFOL((num & 8) == 0);
		}
	}

	private void ONDNFIIFLAJ(GameObject PJIBLJBPEAO)
	{
		LCFOKDFLPPJ?.Invoke();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KMNFCDHGABJ(int JFDBEBMJNEE, NGAJBFHJENP DMLAAAJAFLL)
	{
		for (int i = 0; i < KJOIEHLPFBM.Count; i++)
		{
			if (JFDBEBMJNEE == i)
			{
				KJOIEHLPFBM.get_Item(i).BGJCJKNJGBE(DOPNDNCHIAB: true);
			}
			else
			{
				KJOIEHLPFBM.get_Item(i).BGJCJKNJGBE(DOPNDNCHIAB: false);
			}
		}
		if (DMLAAAJAFLL.NLCEOGLCJCH == 1)
		{
			FMFJABGBBCM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			FDLGICKLHEI(DMLAAAJAFLL);
		}
		else if (DMLAAAJAFLL.NLCEOGLCJCH == 2)
		{
			JEMKOIIHLAK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LNEHEMIBGPB(DMLAAAJAFLL);
		}
		OCHHKJBMCHD = JFDBEBMJNEE;
		DFIKKACHIPG dataById = LKPKEOCIFAI.PBOJFIFCADN.GetDataById(FGPLKPDODEB);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MJCCJIAMGLI);
		string text = DMLAAAJAFLL.ODABMLGKIBL.EFBNCCHMFCE.Replace(". ", ".");
		JLANDIPLNBF.text = text;
		MPPGHECOKBK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MKFMPMFFOLA.gameObject.EJIOKCJNFOL(!KIMKFEAGIBM);
		JKMHILANIGH = GEEAFDFHDJB.GHHMGPGKEBD();
		JKMHILANIGH.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(361010);
		LJCGFFMLCFO = GBHEJIDLHGP.GHHMGPGKEBD();
		LJCGFFMLCFO.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(361011);
		MIAEJKKAHKC = IGGMPHPFAMO.GetComponentInParent<ScrollRect>();
		GJLCHPPFENH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LDMNBNDGADG();
	}

	private void EIBBJJFHELP(OLPOAGEFGMA EPCAPMFKLCA)
	{
		int num = GHGMCGKDMIO.IndexOf(EPCAPMFKLCA);
		if (num <= -1)
		{
			return;
		}
		for (int i = 0; i < BNLOFLKAOJN.Count; i++)
		{
			if (BNLOFLKAOJN.get_Item(i) != null)
			{
				BNLOFLKAOJN.get_Item(i).FEPPONBJNMB(i == num);
			}
		}
		BPNEMBIFKIP.text = HOMJKCMHFCE.OEFJKLGKDEC(DNEOJKNNNME.get_Item(num));
		if (BNLOFLKAOJN.get_Item(num) != null)
		{
			EBPOFLJGDIC.JDDIIOKDCEM(IGGMPHPFAMO.transform, BNLOFLKAOJN.get_Item(num).IIOABMACGMK, MJCHDMEICGH: true);
			NCGOPKDBLGJ.CGIOBPOKJAL(MIAEJKKAHKC, BNLOFLKAOJN.get_Item(num).IIOABMACGMK as RectTransform);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void OLLEDPOHGGM(GameObject PJIBLJBPEAO)
	{
		EOBHELMIIEL.SetTrigger("Tab_02");
		if (OCHHKJBMCHD <= 0)
		{
			BPDPOIBDKEA--;
			if (BPDPOIBDKEA < 0)
			{
				BPDPOIBDKEA = 0;
			}
			HKGIJCIHMGA(BPDPOIBDKEA);
			BNBIKOOBJNC.CHMBEHKCGJE(BPDPOIBDKEA);
		}
		else
		{
			OCHHKJBMCHD--;
			KMNFCDHGABJ(OCHHKJBMCHD, HJKONEKEDFB.get_Item(OCHHKJBMCHD));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LNEHEMIBGPB(NGAJBFHJENP DMLAAAJAFLL)
	{
		FMFJABGBBCM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		IBFNLPNKKNJ.PDHKMCGAFGI(DMLAAAJAFLL.KBILJHPKPBB);
	}

	private void FDLGICKLHEI(NGAJBFHJENP DMLAAAJAFLL)
	{
		JEMKOIIHLAK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NNFNCCBIEPE.sprite = Singleton<JIHMNDGPNMF>.Instance.NOOLGABMGDJ(DMLAAAJAFLL.KBILJHPKPBB);
	}

	private void MAIFJPCNBGP(int FKIIPJDABHC)
	{
		for (int i = 0; i < BNLOFLKAOJN.Count; i++)
		{
			if (BNLOFLKAOJN.get_Item(i) != null)
			{
				BNLOFLKAOJN.get_Item(i).MKHOMKGKKHK();
			}
		}
		List<LoopGridViewItem> list = BNBIKOOBJNC.MPMPDFCPKKC();
		for (int j = 0; j < list.Count; j++)
		{
			(list.get_Item(j).DMLAAAJAFLL as JBCKAEAGDLB).MKHOMKGKKHK();
		}
		PEIPCLOBOND(0);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PEIPCLOBOND(0);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		MDJJAJDGMKP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSearch");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnClose");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		IGGMPHPFAMO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Class");
		GNGMKBGIEMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Search");
		GEEAFDFHDJB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LastPage");
		GBHEJIDLHGP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_NextPage");
		BNBIKOOBJNC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList_1");
		NNDHHNCJCGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TexNo_Left");
		DJMFDHADGIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TexNo_Right");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		JEMKOIIHLAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PicRoot");
		FMFJABGBBCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VideoRoot");
		NNFNCCBIEPE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_GuideImage");
		IBFNLPNKKNJ = EBPOFLJGDIC.GMBACJEEACH<CriManaMoviePlayerForUI>("mCriMovieCtrl");
		GJLCHPPFENH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgDot");
		CMJMIFBLGPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpDot");
		IOIGNMNDIIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Btn_Reward");
		GPGCPCMAAML = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField");
		BPNEMBIFKIP = EBPOFLJGDIC.GMBACJEEACH<Text>("mGroupType_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	private void LGOAOFGEGCM(GameObject PJIBLJBPEAO)
	{
		if (KIMKFEAGIBM)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(361002));
		}
		else
		{
			Singleton<EAEEOLAIHFF>.Instance.CCKKHBGNMHC();
		}
	}

	private void PGNPBJIAFOD()
	{
		for (int i = 0; i < GHGMCGKDMIO.Count; i++)
		{
			if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(GHGMCGKDMIO.get_Item(i)).Count > 0)
			{
				CDCIKMCBOII cDCIKMCBOII = new CDCIKMCBOII(IGGMPHPFAMO.GHHMGPGKEBD());
				cDCIKMCBOII.PKBKGFGNFBL(i, GHGMCGKDMIO.get_Item(i), IBHLMMNDCCO.get_Item(i));
				cDCIKMCBOII.FKJOMAEDDFN(NLEGMFCCLPK);
				BNLOFLKAOJN.Add(cDCIKMCBOII);
			}
			else
			{
				BNLOFLKAOJN.Add(null);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JEMKOIIHLAK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FMFJABGBBCM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PGNPBJIAFOD();
		ONACCBOBJNN();
		EIBBJJFHELP(ECBKMNGOOKA);
		PEIPCLOBOND(0);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void ONACCBOBJNN()
	{
		if (FGPLKPDODEB != 0)
		{
			ECBKMNGOOKA = Singleton<EAEEOLAIHFF>.Instance.ICHHNABDBLG(FGPLKPDODEB);
		}
		else
		{
			ECBKMNGOOKA = GLOEDDLFGKO;
		}
		IAMCLILGEDG();
	}

	private void HKGIJCIHMGA(int JFDBEBMJNEE)
	{
		EOBHELMIIEL.SetTrigger("Tab_02");
		List<LoopGridViewItem> list = BNBIKOOBJNC.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as JBCKAEAGDLB).FEPPONBJNMB(JFDBEBMJNEE);
		}
		FGPLKPDODEB = CPLLNFBCEDH.get_Item(JFDBEBMJNEE);
		BPDPOIBDKEA = JFDBEBMJNEE;
		OCHHKJBMCHD = 0;
		HJKONEKEDFB = HOMJKCMHFCE.GGIAHDKKBIE((int)FGPLKPDODEB);
		for (int j = 0; j < KJOIEHLPFBM.Count; j++)
		{
			KJOIEHLPFBM.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (KJOIEHLPFBM.Count >= HJKONEKEDFB.Count)
		{
			for (int k = 0; k < HJKONEKEDFB.Count; k++)
			{
				KJOIEHLPFBM.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
		else
		{
			for (int l = 0; l < KJOIEHLPFBM.Count; l++)
			{
				KJOIEHLPFBM.get_Item(l).AGHHMENBCAK(IDJOLHPECMD: true);
			}
			int num = HJKONEKEDFB.Count - KJOIEHLPFBM.Count;
			for (int m = 0; m < num; m++)
			{
				EMEAPOPCMKO eMEAPOPCMKO = new EMEAPOPCMKO(UnityEngine.Object.Instantiate(GJLCHPPFENH, CMJMIFBLGPM));
				eMEAPOPCMKO.AGHHMENBCAK(IDJOLHPECMD: true);
				KJOIEHLPFBM.Add(eMEAPOPCMKO);
			}
		}
		KMNFCDHGABJ(OCHHKJBMCHD, HJKONEKEDFB.get_Item(OCHHKJBMCHD));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JJKCIFFNICO(GameObject PJIBLJBPEAO)
	{
		GPGCPCMAAML.text = "";
		FLFCPNLMLHG = "";
		IAMCLILGEDG();
	}

	private void PEIPCLOBOND(int FKIIPJDABHC)
	{
		int num = Singleton<EAEEOLAIHFF>.Instance.FJIIPCFCMGK();
		IOIGNMNDIIL.gameObject.JMHGAPHAOEO(num > 0);
		HCCCMKBBEIF.gameObject.JMHGAPHAOEO(num > 0);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(num > 0 && !KIMKFEAGIBM);
		ALECGJNLLNK.text = "x" + num * LKPKEOCIFAI.HJEOEEHIBHG.HFHGMMJKEHN[1u];
	}

	private void LDMNBNDGADG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = ONDNFIIFLAJ;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = KPOGOABHMPI;
		MHCKECCEIAH.DCCGIKDBLPO(JKMHILANIGH).onClick = OLLEDPOHGGM;
		MHCKECCEIAH.DCCGIKDBLPO(LJCGFFMLCFO).onClick = JOGAIAJNPHA;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LGOAOFGEGCM;
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = JJKCIFFNICO;
		GPGCPCMAAML.onValueChanged.AddListener(NNHMLKBGNLH);
		BNBIKOOBJNC.FNDPOPNPFMI = KFPHNKPNIPP;
		BNBIKOOBJNC.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		JBCKAEAGDLB obj = OIAPNLFMIFI.DMLAAAJAFLL as JBCKAEAGDLB;
		obj.PKBKGFGNFBL(JFDBEBMJNEE, CPLLNFBCEDH.get_Item(JFDBEBMJNEE));
		obj.FEPPONBJNMB(BPDPOIBDKEA);
		obj.FKJOMAEDDFN(HKGIJCIHMGA);
	}

	private void IAMCLILGEDG()
	{
		if (FLFCPNLMLHG.Length > 0)
		{
			OMFMGBIJFIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CPLLNFBCEDH = Singleton<EAEEOLAIHFF>.Instance.JLGOAHODMPP(ECBKMNGOOKA, FLFCPNLMLHG);
		}
		else
		{
			OMFMGBIJFIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CPLLNFBCEDH = Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(ECBKMNGOOKA);
		}
		NNDHHNCJCGI.gameObject.JMHGAPHAOEO(CPLLNFBCEDH.Count <= 0);
		DJMFDHADGIE.gameObject.JMHGAPHAOEO(CPLLNFBCEDH.Count <= 0);
		HFGHFMJGDEH.gameObject.JMHGAPHAOEO(CPLLNFBCEDH.Count > 0);
		if (CPLLNFBCEDH.Count > 0)
		{
			BPDPOIBDKEA = 0;
			if (FGPLKPDODEB != 0 && CPLLNFBCEDH.IndexOf(FGPLKPDODEB) > -1)
			{
				BPDPOIBDKEA = CPLLNFBCEDH.IndexOf(FGPLKPDODEB);
			}
			HKGIJCIHMGA(BPDPOIBDKEA);
		}
		BNBIKOOBJNC.NDHGHLJMJKB = CPLLNFBCEDH.Count;
		BNBIKOOBJNC.OOBMAFNFHCM();
		BNBIKOOBJNC.CHMBEHKCGJE(BPDPOIBDKEA);
	}

	private void JOGAIAJNPHA(GameObject PJIBLJBPEAO)
	{
		EOBHELMIIEL.SetTrigger("Tab_02");
		if (OCHHKJBMCHD >= HJKONEKEDFB.Count - 1)
		{
			BPDPOIBDKEA++;
			if (BPDPOIBDKEA >= CPLLNFBCEDH.Count)
			{
				BPDPOIBDKEA = CPLLNFBCEDH.Count - 1;
			}
			HKGIJCIHMGA(BPDPOIBDKEA);
			BNBIKOOBJNC.CHMBEHKCGJE(BPDPOIBDKEA);
		}
		else
		{
			OCHHKJBMCHD++;
			KMNFCDHGABJ(OCHHKJBMCHD, HJKONEKEDFB.get_Item(OCHHKJBMCHD));
		}
	}

	private void NLEGMFCCLPK(int JFDBEBMJNEE)
	{
		if (ECBKMNGOOKA != GHGMCGKDMIO.get_Item(JFDBEBMJNEE))
		{
			EOBHELMIIEL.SetTrigger("Tab_01");
			ECBKMNGOOKA = GHGMCGKDMIO.get_Item(JFDBEBMJNEE);
			EIBBJJFHELP(ECBKMNGOOKA);
			IAMCLILGEDG();
		}
	}
}
