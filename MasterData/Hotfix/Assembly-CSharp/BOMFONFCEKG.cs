using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOMFONFCEKG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum NNAKPMPBKEL
	{
		Cn,
		Global
	}

	public class MDLKGHHPMBP
	{
		public uint GKAJGGPDEPI;

		public uint CIHOBLAFLGL;

		public MDLKGHHPMBP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint BBADBPKMNDA;

	private bool JEMENOPPPJM;

	private HashSet<HGGOFJIEHFL> CFDEIGOPNNN = new HashSet<HGGOFJIEHFL>();

	private OLDEEANKNNL AFMGAJCPLGL;

	private List<EJLJILONIPI> KMMFAPHPICP = new List<EJLJILONIPI>();

	private const int DGJNEKMPOBC = 30;

	private const int IALNICGLEMH = 12;

	private const int PHAALHENEMM = 4;

	private const float IMEJIFAKFHK = 1.25f;

	private bool OMOGFNILMLP;

	private float GCOGKFLDMOE;

	private JOLHHPKIEIJ[] HOHFHMGFPEL;

	private List<MDLKGHHPMBP> LKAKDFDGGGN = new List<MDLKGHHPMBP>();

	private int FCMKEJAMJLK;

	private int MFEHBNLBAJD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text OAJPIPAJCDM;

	private Text LCMMIIEOPIC;

	private Text BEDLBDHKKLG;

	private Text BCNFENGMLMB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button GHINPAFHJAJ;

	private ScrollListChild OOFABCBKAND;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild NPOKMAKLLFI;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform AOJDGMLABDG;

	private Animator KNLOEPNJDIK;

	private RectTransform ABDALNLHEPI;

	private Image BHOMGKGPHKA;

	private RectTransform JLGDAPDJKFB;

	private RectTransform IGNCAGGJNFN;

	private RectTransform ICNPIAEKMDK;

	private Text HFNPHAELKID;

	private Text GCCECLGBNNO;

	private Image LEHHLNMPDPO;

	public unsafe int JGGGBAFGJCE
	{
		get
		{
			//IL_0001: Expected native int or pointer, but got F8
			_ = *(uint*)(nint)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/);
			/*Error near IL_0002: Invalid metadata token*/;
		}
	}

	public BOMFONFCEKG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			BBADBPKMNDA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
		HOHFHMGFPEL = new JOLHHPKIEIJ[JGGGBAFGJCE];
	}

	private void DFCLAJHAKPH()
	{
		foreach (EJLJILONIPI item in KMMFAPHPICP)
		{
			item?.MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
		OOFABCBKAND.EJIOKCJNFOL(KBEBLHEANKM.LHPJEEKKJCE());
		EJLJILONIPI eJLJILONIPI = new EJLJILONIPI(OOFABCBKAND.GHHMGPGKEBD());
		eJLJILONIPI.LINKDLNDCCP(0, HOMJKCMHFCE.OEFJKLGKDEC(597043), JANJCJEIHJC);
		KMMFAPHPICP.Add(eJLJILONIPI);
		EJLJILONIPI eJLJILONIPI2 = new EJLJILONIPI(OOFABCBKAND.GHHMGPGKEBD());
		eJLJILONIPI2.LINKDLNDCCP(1, HOMJKCMHFCE.OEFJKLGKDEC(597044), JANJCJEIHJC);
		KMMFAPHPICP.Add(eJLJILONIPI2);
		JANJCJEIHJC(0);
	}

	private string IHJFAMGIPGI()
	{
		if (KBEBLHEANKM.OKNPILEHHAG())
		{
			return ClientConfig.CurrentServerName;
		}
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			return "vn";
		}
		return "us";
	}

	private void BGDEGEFKNLC(uint CONEILLICCH, JOLHHPKIEIJ[] FAGMGGJEEDO)
	{
		if (HOHFHMGFPEL == null)
		{
			HOHFHMGFPEL = new JOLHHPKIEIJ[JGGGBAFGJCE];
		}
		HHMDIMBMMCE((int)(CONEILLICCH - 1 + FAGMGGJEEDO.Length));
		Array.Copy(FAGMGGJEEDO, 0L, HOHFHMGFPEL, CONEILLICCH - 1, FAGMGGJEEDO.Length);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DFCLAJHAKPH();
		DLOFEACKEEJ();
		OMFLBACCBKL();
		Singleton<MessageSystemEx>.Instance.AddListener(42053u, NBMADHHNAPF);
		if (BBADBPKMNDA != 0)
		{
			Singleton<EFEPLNMFCBB>.Instance.EMEODMBMCJI(BBADBPKMNDA);
			Singleton<EFEPLNMFCBB>.Instance.ELBKOLLNKKJ(BBADBPKMNDA);
		}
	}

	private void PAGBIOFMGNJ(int INBEPFFJIJG, bool LDMHEHEFKNL = false)
	{
		CMKMNMPAKDE.FHFAPLPACHG(INBEPFFJIJG);
		if (LDMHEHEFKNL)
		{
			CMKMNMPAKDE.HCGEOCMKBIB();
		}
	}

	private void HHMDIMBMMCE(int CCFNJIAIHMB)
	{
		FCMKEJAMJLK = CCFNJIAIHMB;
	}

	private void HLNOMCLHFFH()
	{
		EFEPLNMFCBB.HKHKOJCANEC hKHKOJCANEC = null;
		hKHKOJCANEC = (JEMENOPPPJM ? Singleton<EFEPLNMFCBB>.Instance.NAGNFEMFODO(BBADBPKMNDA) : Singleton<EFEPLNMFCBB>.Instance.CFEBPAFDIIH(BBADBPKMNDA));
		uint num = 4u;
		if (hKHKOJCANEC == null)
		{
			IGNCAGGJNFN.EJIOKCJNFOL(JMIBAFKJDJF: true);
			ICNPIAEKMDK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BCNFENGMLMB.text = "0";
			LCMMIIEOPIC.text = HOMJKCMHFCE.OEFJKLGKDEC(102111, Singleton<AccountNetCmdHandler>.Instance.GetLevel());
			BEDLBDHKKLG.text = "0%";
			OAJPIPAJCDM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
			ALGJFDCGKLB();
			LEHHLNMPDPO.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_{num}.png");
			return;
		}
		if (hKHKOJCANEC.JHKAPJMIBFK != 0)
		{
			num = ((hKHKOJCANEC.JHKAPJMIBFK > num) ? num : hKHKOJCANEC.JHKAPJMIBFK);
		}
		LEHHLNMPDPO.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_{num}.png");
		IGNCAGGJNFN.EJIOKCJNFOL(hKHKOJCANEC.JHKAPJMIBFK == 0 && hKHKOJCANEC.BDCJPCCFAEL == 0);
		ICNPIAEKMDK.EJIOKCJNFOL(hKHKOJCANEC.JHKAPJMIBFK != 0 || hKHKOJCANEC.BDCJPCCFAEL != 0);
		if (hKHKOJCANEC.JHKAPJMIBFK != 0)
		{
			GNKBGIIPLIC.text = hKHKOJCANEC.JHKAPJMIBFK.ToString();
		}
		else
		{
			uint num2 = ((hKHKOJCANEC.BDCJPCCFAEL >= 90) ? 90u : hKHKOJCANEC.BDCJPCCFAEL);
			GNKBGIIPLIC.text = HOMJKCMHFCE.OEFJKLGKDEC(597022, num2);
		}
		BCNFENGMLMB.text = hKHKOJCANEC.HIMCENGDGKE.ToString();
		LCMMIIEOPIC.text = HOMJKCMHFCE.OEFJKLGKDEC(102111, Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		BEDLBDHKKLG.text = hKHKOJCANEC.NAEJIDJEDKH + "%";
		OAJPIPAJCDM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		if (AFMGAJCPLGL == null)
		{
			AFMGAJCPLGL = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		}
		FAKAOGGEFPN fAKAOGGEFPN = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		if (fAKAOGGEFPN != null)
		{
			AFMGAJCPLGL.PKBKGFGNFBL(fAKAOGGEFPN);
			AFMGAJCPLGL.HGLGGKOKINM(DOPNDNCHIAB: false);
		}
		ALGJFDCGKLB();
	}

	private void OEFFAEDMLNH()
	{
		MIELMNDMNKP(1);
	}

	private void ALGJFDCGKLB()
	{
		if (!JEMENOPPPJM)
		{
			BHOMGKGPHKA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		string fGHFOIAEKAC = EFEPLNMFCBB.AACBELDIEIP(IHJFAMGIPGI());
		HGGOFJIEHFL.MKHOKJHBHIC(BHOMGKGPHKA, fGHFOIAEKAC);
	}

	private void OMFLBACCBKL()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LHHHPBKIBJF;
		CMKMNMPAKDE.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
	}

	[CompilerGenerated]
	private void ILGNHMIEBEA(GameObject BPHHALPPCME)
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

	private void GMEFNBIMCGK(LoopGridViewItem HPPBJHDCLJE)
	{
		HGGOFJIEHFL item = (HGGOFJIEHFL)(HPPBJHDCLJE.DMLAAAJAFLL = new HGGOFJIEHFL(HPPBJHDCLJE.transform));
		CFDEIGOPNNN.Add(item);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void EGACHHLFFCK(int FBALCCPOKGO)
	{
		OMOGFNILMLP = false;
	}

	private void MIAAKIBLPDG(uint CONEILLICCH, uint JCECOLIPJCB)
	{
		OMOGFNILMLP = true;
		Singleton<EFEPLNMFCBB>.Instance.ALPDINOEFCJ(BBADBPKMNDA, CONEILLICCH, JCECOLIPJCB, (int FBALCCPOKGO) =>
		{
			OMOGFNILMLP = false;
		});
	}

	private bool LELNMHNINPL(uint CONEILLICCH, uint JCECOLIPJCB)
	{
		bool flag = false;
		int num = -1;
		foreach (MDLKGHHPMBP item2 in LKAKDFDGGGN)
		{
			num++;
			if (item2.GKAJGGPDEPI == CONEILLICCH && item2.CIHOBLAFLGL == JCECOLIPJCB)
			{
				flag = true;
				break;
			}
		}
		if (flag && num != LKAKDFDGGGN.Count - 1)
		{
			MDLKGHHPMBP item = LKAKDFDGGGN.get_Item(num);
			LKAKDFDGGGN.RemoveAt(num);
			LKAKDFDGGGN.Add(item);
		}
		return flag;
	}

	private void IFEIJADIPFO(bool JCKLKPMBLED)
	{
		ABDALNLHEPI.KJKHOEOBEPE(JCKLKPMBLED);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BJDMEAAHIAE();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	private void BJDMEAAHIAE()
	{
		GCOGKFLDMOE -= Time.unscaledDeltaTime;
		if (GCOGKFLDMOE < 0f && LKAKDFDGGGN.Count > 0 && !OMOGFNILMLP)
		{
			int index = LKAKDFDGGGN.Count - 1;
			MDLKGHHPMBP mDLKGHHPMBP = LKAKDFDGGGN.get_Item(index);
			MIAAKIBLPDG(mDLKGHHPMBP.GKAJGGPDEPI, mDLKGHHPMBP.CIHOBLAFLGL);
			LKAKDFDGGGN.RemoveAt(index);
			GCOGKFLDMOE = 1.25f;
		}
	}

	private void KGMJGHFAPOK(uint EFCEBNIHIPF, out bool LDMHEHEFKNL)
	{
		LDMHEHEFKNL = EFCEBNIHIPF != MFEHBNLBAJD;
		MFEHBNLBAJD = (int)EFCEBNIHIPF;
	}

	private void MIELMNDMNKP(int CONEILLICCH, int JKGKBGCPPDN = 12, bool KOIOGLNOFPH = false)
	{
		int num = Mathf.Clamp(CONEILLICCH, 1, JGGGBAFGJCE);
		int num2 = Mathf.Clamp(JKGKBGCPPDN, 0, 30);
		int num3 = Mathf.Clamp(num + num2 - 1, num, JGGGBAFGJCE);
		bool flag = true;
		for (int i = 0; i < num2; i++)
		{
			int jFDBEBMJNEE = i + num - 1;
			if (FCPAIJIANMF(jFDBEBMJNEE) == null)
			{
				flag = false;
				break;
			}
		}
		if (!flag && num3 >= num && num <= JGGGBAFGJCE && (num3 >= FCMKEJAMJLK || KOIOGLNOFPH))
		{
			uint num4 = (uint)num;
			uint num5 = (uint)num3;
			if (!LELNMHNINPL(num4, num5))
			{
				MDLKGHHPMBP item = new MDLKGHHPMBP
				{
					GKAJGGPDEPI = num4,
					CIHOBLAFLGL = num5
				};
				LKAKDFDGGGN.Add(item);
			}
		}
	}

	private void OJCLIFPNAKI(int CONEILLICCH, int JKGKBGCPPDN)
	{
		bool flag = MFEHBNLBAJD > 0;
		IFEIJADIPFO(!flag);
		if (flag)
		{
			for (int i = 0; i < JKGKBGCPPDN; i++)
			{
				int jFDBEBMJNEE = i + CONEILLICCH;
				CMKMNMPAKDE.GDHKJHHKLAN(jFDBEBMJNEE);
			}
		}
	}

	private void KCADCMFCLFJ(int CHIHCKBGDBK)
	{
		int fCMKEJAMJLK = FCMKEJAMJLK;
		int mFEHBNLBAJD = MFEHBNLBAJD;
		if (CHIHCKBGDBK >= mFEHBNLBAJD)
		{
			return;
		}
		int num = CHIHCKBGDBK / 12 * 12 + 1;
		if (num > fCMKEJAMJLK && num <= mFEHBNLBAJD)
		{
			MIELMNDMNKP(num);
		}
		if (num < fCMKEJAMJLK)
		{
			if (fCMKEJAMJLK < mFEHBNLBAJD && CHIHCKBGDBK > fCMKEJAMJLK - 4)
			{
				MIELMNDMNKP(fCMKEJAMJLK + 1);
			}
			if (FCPAIJIANMF(CHIHCKBGDBK) == null)
			{
				MIELMNDMNKP(num, 12, KOIOGLNOFPH: true);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		OAJPIPAJCDM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfName");
		LCMMIIEOPIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfLevel ");
		BEDLBDHKKLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfProgress");
		BCNFENGMLMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfHighest");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
		OOFABCBKAND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabContent");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		AOJDGMLABDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerInfoList_01");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		BHOMGKGPHKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CountryIcon");
		JLGDAPDJKFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfPlayerAvatar");
		IGNCAGGJNFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankEmpty");
		ICNPIAEKMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		GCCECLGBNNO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTip");
		LEHHLNMPDPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PlayerRank");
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

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		HGGOFJIEHFL hGGOFJIEHFL = (HGGOFJIEHFL)HPPBJHDCLJE.DMLAAAJAFLL;
		if (JEMENOPPPJM)
		{
			List<EFEPLNMFCBB.MDFLMKNINIG> list = Singleton<EFEPLNMFCBB>.Instance.CDIJICAELAK(BBADBPKMNDA);
			if (list != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < list.Count)
			{
				EFEPLNMFCBB.MDFLMKNINIG mDFLMKNINIG = list.get_Item(JFDBEBMJNEE);
				if (mDFLMKNINIG != null)
				{
					hGGOFJIEHFL.FMLEGEDNPPI(mDFLMKNINIG);
				}
			}
		}
		else
		{
			KCADCMFCLFJ(JFDBEBMJNEE);
			JOLHHPKIEIJ jOLHHPKIEIJ = FCPAIJIANMF(JFDBEBMJNEE);
			if (jOLHHPKIEIJ == null)
			{
				hGGOFJIEHFL.AGHHMENBCAK(IDJOLHPECMD: false);
				return;
			}
			hGGOFJIEHFL.KMIKMAGMCLE(jOLHHPKIEIJ);
			hGGOFJIEHFL.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private JOLHHPKIEIJ FCPAIJIANMF(int JFDBEBMJNEE)
	{
		if (HOHFHMGFPEL == null)
		{
			return null;
		}
		int fCMKEJAMJLK = FCMKEJAMJLK;
		if (JFDBEBMJNEE >= fCMKEJAMJLK || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= HOHFHMGFPEL.Length)
		{
			return null;
		}
		return HOHFHMGFPEL[JFDBEBMJNEE];
	}

	[CompilerGenerated]
	private void PFKHBLNGJOD(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerRankRewardDialog, BBADBPKMNDA);
	}

	private void NBMADHHNAPF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!JEMENOPPPJM)
		{
			HLNOMCLHFFH();
			KAPBOFIHHBN kAPBOFIHHBN = (KAPBOFIHHBN)DKMPBDOFJNA.PGLIFEADPLM;
			if (kAPBOFIHHBN != null && kAPBOFIHHBN.LBPOADKAFHA != null)
			{
				uint num = kAPBOFIHHBN.KPGNGBOPEAB;
				RepeatedField<JOLHHPKIEIJ> source = kAPBOFIHHBN.LBPOADKAFHA;
				BGDEGEFKNLC(num, source.ToArray());
				bool LDMHEHEFKNL = false;
				KGMJGHFAPOK(kAPBOFIHHBN.MGOOPEMIPCH, out LDMHEHEFKNL);
				PAGBIOFMGNJ((int)kAPBOFIHHBN.MGOOPEMIPCH, LDMHEHEFKNL);
				OJCLIFPNAKI((int)(num - 1), kAPBOFIHHBN.LBPOADKAFHA.Count);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (EJLJILONIPI item in KMMFAPHPICP)
		{
			item?.MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42053u, NBMADHHNAPF);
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(GHINPAFHJAJ).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerRankRewardDialog, BBADBPKMNDA);
		};
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE == 0)
		{
			if (KMMFAPHPICP != null && KMMFAPHPICP.Count > 1)
			{
				KMMFAPHPICP.get_Item(1).NKKEJDKGIKJ(GFDABLKFBKG: false);
				KMMFAPHPICP.get_Item(0).NKKEJDKGIKJ(GFDABLKFBKG: true);
			}
			JEMENOPPPJM = false;
			if (MFEHBNLBAJD == 0)
			{
				OEFFAEDMLNH();
			}
			else
			{
				CMKMNMPAKDE.NDHGHLJMJKB = MFEHBNLBAJD;
				CMKMNMPAKDE.OOBMAFNFHCM();
				if (MFEHBNLBAJD > 0)
				{
					CMKMNMPAKDE.CHMBEHKCGJE(0);
				}
			}
			GCCECLGBNNO.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GHINPAFHJAJ.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
			HLNOMCLHFFH();
			return;
		}
		if (KMMFAPHPICP != null && KMMFAPHPICP.Count > 1)
		{
			KMMFAPHPICP.get_Item(1).NKKEJDKGIKJ(GFDABLKFBKG: true);
			KMMFAPHPICP.get_Item(0).NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		JEMENOPPPJM = true;
		List<EFEPLNMFCBB.MDFLMKNINIG> list = Singleton<EFEPLNMFCBB>.Instance.CDIJICAELAK(BBADBPKMNDA);
		if (list == null)
		{
			list = new List<EFEPLNMFCBB.MDFLMKNINIG>();
		}
		CMKMNMPAKDE.NDHGHLJMJKB = list.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		if (list.Count > 0)
		{
			CMKMNMPAKDE.CHMBEHKCGJE(0);
		}
		IFEIJADIPFO(list.Count == 0);
		GCCECLGBNNO.EJIOKCJNFOL(JMIBAFKJDJF: true);
		GHINPAFHJAJ.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		HLNOMCLHFFH();
	}
}
