using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCEACJPPGPM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DKGCAMEMDFF
	{
		public NCEACJPPGPM _003C_003E4__this;

		public GPLEPCHEFDE goodsInfo;

		internal void OHMIBGBAAIF(bool preorder)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(preorder ? 826140 : 826141));
			_003C_003E4__this.LCNAEOBLGHN(goodsInfo, preorder);
			_003C_003E4__this.HOPFOJCLADM();
		}

		public DKGCAMEMDFF()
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

	[CompilerGenerated]
	private sealed class HKOODBAODGB
	{
		public int num;

		public NCEACJPPGPM _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void PEGADDLFNAM(object _)
		{
			Singleton<KILCFJOMFKF>.Instance.NJPIPKIAOKN((uint)num, (int errorCode) =>
			{
				if (errorCode.PDGJBGCPCDD())
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					_003C_003E4__this.JCGGCAFIBJH(_003C_003E4__this.KNEDNKDDFJN + num);
				}
			});
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDiamondExchangeDialog);
		}

		public HKOODBAODGB()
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

		internal void CAHDBMIGJJK(int errorCode)
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				_003C_003E4__this.JCGGCAFIBJH(_003C_003E4__this.KNEDNKDDFJN + num);
			}
		}
	}

	private static readonly int OIGPDLCGDJO = Animator.StringToHash("L");

	private static readonly int ONIGEFNBMDP = Animator.StringToHash("R");

	private static readonly string PCGEKADNFID = "00";

	private List<GPLEPCHEFDE> OJGIGMPHAON = new List<GPLEPCHEFDE>();

	private Dictionary<uint, bool> FBIHBHLJKMG = new Dictionary<uint, bool>();

	private Dictionary<uint, int> AOHCJKHOGLP = new Dictionary<uint, int>();

	private int BNIIBKPDECI;

	private List<uint> ADEBNIKLHJL = new List<uint>();

	private Dictionary<uint, NNEHOBDGBPO> GHCPPHJHPCL = new Dictionary<uint, NNEHOBDGBPO>();

	private Color ADDEAJCDOPJ;

	private int KNEDNKDDFJN;

	private uint OJAECEHKBMA;

	private uint OMPLBMFCANE;

	private List<AODEIEMFELG> BCGPPICGBFH = new List<AODEIEMFELG>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController BKBHHKDFOAD;

	private ScrollListChild PKLDIJLOHMI;

	private RectTransform AOEDFKEBCAK;

	private GFButton HNLDKKAMHCA;

	private GFButton EHMGJPMOJMN;

	private Button KLAODEHKLGD;

	private Text FBPHLJIEKDI;

	private Text CNFDBGNKPPL;

	private Image HGFLKGKHPNL;

	private Animation JOHBOKJCMGI;

	private Text PFKMFGHMMFN;

	private RectTransform BLPPMKMHHDB;

	private GFButton FIBEIKNECJL;

	private GFButton KFAEDOGGEPL;

	private Button PEAICKHOMCN;

	private RectTransform CANPAPEJGJC;

	private RectTransform IHOJHFBGAAM;

	private Text DGHKPHABLCF;

	private RectTransform KFFOMLNHJEL;

	private RectTransform HIKOEDHDAPG;

	private Image KPHLOJDBEOO;

	private Animator LOJMADMGOFA;

	private Text PGDCPFPMEKL;

	private Text JOLKLOBJEMI;

	private Text KCIJJDBEDLC;

	private Text KNCMBJLCFPG;

	private RectTransform JJIFHJMIBNG;

	private Animator MGKKKLINEHF;

	private void IFCKOGBKIAK()
	{
		for (int i = 0; i < BCGPPICGBFH.Count; i++)
		{
			switch (BCGPPICGBFH.get_Item(i).CNJPNIMCFEB)
			{
			case EBGNFDGJCKI.GoodsDiscountChanged:
			case EBGNFDGJCKI.GoodsListAdd:
				JIJHPPEIGLI();
				break;
			case EBGNFDGJCKI.AddCoin:
				if (BCGPPICGBFH.get_Item(i) is KCJMPPDAPIK kCJMPPDAPIK)
				{
					JCGGCAFIBJH((int)kCJMPPDAPIK.KLBCGEIINLH);
				}
				break;
			}
		}
		BCGPPICGBFH.Clear();
		AOEDFKEBCAK.KJKHOEOBEPE(Singleton<KILCFJOMFKF>.Instance.MDEOEKBNINO());
	}

	private void JIJHPPEIGLI()
	{
		uint num = Singleton<KILCFJOMFKF>.Instance.AFINPIBDNLP();
		OMPLBMFCANE = Singleton<KILCFJOMFKF>.Instance.LMJNPBHICAA();
		BCGKPPADEFF dataById = LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(OMPLBMFCANE);
		if (dataById == null || dataById.MEABEPELKID != 0)
		{
			CANPAPEJGJC.KJKHOEOBEPE(JLDANEKNAAH: true);
			IHOJHFBGAAM.KJKHOEOBEPE(JLDANEKNAAH: false);
			DGHKPHABLCF.text = HOMJKCMHFCE.OEFJKLGKDEC(826130);
		}
		else
		{
			CANPAPEJGJC.KJKHOEOBEPE(JLDANEKNAAH: false);
			IHOJHFBGAAM.KJKHOEOBEPE(JLDANEKNAAH: true);
			DGHKPHABLCF.text = HOMJKCMHFCE.OEFJKLGKDEC(826122);
			Text kCIJJDBEDLC = KCIJJDBEDLC;
			string text = (KNCMBJLCFPG.text = num.ToString(PCGEKADNFID));
			kCIJJDBEDLC.text = text;
			Text pGDCPFPMEKL = PGDCPFPMEKL;
			text = (JOLKLOBJEMI.text = dataById.OLHFFECDNFK.ToString(PCGEKADNFID));
			pGDCPFPMEKL.text = text;
			if (Singleton<KILCFJOMFKF>.Instance.IBCNPJKNCKK() && dataById.OLHFFECDNFK - 1 != 0)
			{
				PGDCPFPMEKL.text = (dataById.OLHFFECDNFK - 1).ToString(PCGEKADNFID);
			}
			if (Singleton<KILCFJOMFKF>.Instance.ILPJILJEPIN())
			{
				KCIJJDBEDLC.text = Singleton<KILCFJOMFKF>.Instance.FNPIAIHNMHE().ToString(PCGEKADNFID);
			}
		}
		Singleton<KILCFJOMFKF>.Instance.HAKJPFBLBKD(OJGIGMPHAON);
		OJAECEHKBMA = 0u;
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			GPLEPCHEFDE gPLEPCHEFDE = OJGIGMPHAON.get_Item(i);
			if (KKAOOPABCGK(gPLEPCHEFDE.EEKPIJAHOFK))
			{
				OJAECEHKBMA += gPLEPCHEFDE.KOCHLLCBFOB;
			}
			AOHCJKHOGLP.TryGetValue(gPLEPCHEFDE.EEKPIJAHOFK, out var value);
			value++;
			AOHCJKHOGLP.set_Item(gPLEPCHEFDE.EEKPIJAHOFK, value);
			if (value > BNIIBKPDECI)
			{
				BNIIBKPDECI = value;
			}
		}
		OJGIGMPHAON.Sort(AMKKJPIGCHE);
		BKBHHKDFOAD.FHFAPLPACHG(OJGIGMPHAON.Count);
		IOGNAHDPLAN();
		BKBHHKDFOAD.CHMBEHKCGJE(0);
		MOAODHGDJCC();
	}

	private int AMKKJPIGCHE(GPLEPCHEFDE EPKAPFGDHLC, GPLEPCHEFDE JEOBKKJDPFE)
	{
		AOHCJKHOGLP.TryGetValue(EPKAPFGDHLC.EEKPIJAHOFK, out var value);
		AOHCJKHOGLP.TryGetValue(JEOBKKJDPFE.EEKPIJAHOFK, out var value2);
		int num = value.CompareTo(value2);
		if (num != 0)
		{
			return num;
		}
		GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(EPKAPFGDHLC.MHLBFDCIHJG);
		GPADDNFBDPJ dataById2 = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(JEOBKKJDPFE.MHLBFDCIHJG);
		num = -dataById.BOOFDMCOLIB.CompareTo(dataById2.BOOFDMCOLIB);
		if (num != 0)
		{
			return num;
		}
		return EPKAPFGDHLC.IJDPPLOPAIJ.CompareTo(JEOBKKJDPFE.IJDPPLOPAIJ);
	}

	private void JCGGCAFIBJH(int CCFNJIAIHMB)
	{
		int num = CCFNJIAIHMB - KNEDNKDDFJN;
		KNEDNKDDFJN = CCFNJIAIHMB;
		CNFDBGNKPPL.text = KNEDNKDDFJN.ToString();
		if (num > 0)
		{
			JOHBOKJCMGI.KJKHOEOBEPE(JLDANEKNAAH: true);
			PFKMFGHMMFN.text = num.ToString();
			JOHBOKJCMGI.Rewind();
			JOHBOKJCMGI.Play();
		}
		MOAODHGDJCC();
	}

	private void IPPHGLHMOEI()
	{
		JIJHPPEIGLI();
		List<CDEMELDJFOM> list = Singleton<KILCFJOMFKF>.Instance.HKLLGNOIGFF();
		list.Sort((CDEMELDJFOM l, CDEMELDJFOM r) => l.EIMLIGLDJLD.CompareTo(r.EIMLIGLDJLD));
		for (int num = 0; num < list.Count; num++)
		{
			CDEMELDJFOM cDEMELDJFOM = list.get_Item(num);
			if (!GHCPPHJHPCL.TryGetValue(cDEMELDJFOM.EIMLIGLDJLD, out var value))
			{
				value = new NNEHOBDGBPO(PKLDIJLOHMI.JBJILGPFMHJ());
				GHCPPHJHPCL.Add(cDEMELDJFOM.EIMLIGLDJLD, value);
			}
			value.BLAAPHLCEHN(cDEMELDJFOM);
		}
		LKDMEHKHLLJ();
		KMOBPOGGACE();
		HOPFOJCLADM();
	}

	private void DMCNHMPEDGL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AODEIEMFELG aODEIEMFELG = (AODEIEMFELG)IHIJNGMLPPK.NGKDJOAJPGD;
		MMPPECELPNN(aODEIEMFELG);
		EIJAAFBMLDJ.BMIJDKENAIG lCHDHKPOFMB = new EIJAAFBMLDJ.BMIJDKENAIG
		{
			EBIKBKEKOHI = aODEIEMFELG.EGMMPPMFOHG
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescEventDialog, lCHDHKPOFMB);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		BKBHHKDFOAD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_GoodsList");
		PKLDIJLOHMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_MerchantList");
		AOEDFKEBCAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Event");
		HNLDKKAMHCA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mButton_EventReview");
		EHMGJPMOJMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClearPreorder");
		KLAODEHKLGD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Purchase");
		FBPHLJIEKDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TotalCost");
		CNFDBGNKPPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CoinCount");
		HGFLKGKHPNL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Coin");
		JOHBOKJCMGI = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_AddCoin");
		PFKMFGHMMFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddCoinCount");
		BLPPMKMHHDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ClearButton");
		FIBEIKNECJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Coin");
		KFAEDOGGEPL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Task");
		PEAICKHOMCN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CoinAdd");
		CANPAPEJGJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EndlessState");
		IHOJHFBGAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialRefresh");
		DGHKPHABLCF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTip");
		KFFOMLNHJEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskAllFinish");
		HIKOEDHDAPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskUnFinish");
		KPHLOJDBEOO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Coin2");
		LOJMADMGOFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_RefreshCountText");
		PGDCPFPMEKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OldRefreshTurn");
		JOLKLOBJEMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrentRefreshTurn");
		KCIJJDBEDLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AllRefreshCountOld");
		KNCMBJLCFPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AllRefreshCount");
		JJIFHJMIBNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskRedPoint");
		MGKKKLINEHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_FadeIn");
	}

	private void MOAODHGDJCC()
	{
		FBPHLJIEKDI.text = OJAECEHKBMA.ToString();
		if (OJAECEHKBMA > KNEDNKDDFJN)
		{
			FBPHLJIEKDI.color = new Color(0.8549f, 0.3922f, 0.1647f, ADDEAJCDOPJ.a);
		}
		else
		{
			FBPHLJIEKDI.color = ADDEAJCDOPJ;
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		PKLDIJLOHMI.PNIJEOPHBEE();
		GHCPPHJHPCL.Clear();
		AOHCJKHOGLP.Clear();
		base.FALCDMCOLAO();
	}

	private void MCLPEILLKAK(GameObject ILBHDFODPJI)
	{
		NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
	}

	private void LCNAEOBLGHN(GPLEPCHEFDE EGAIGOOFGAF, bool OHJCFBAEAGG)
	{
		if (KKAOOPABCGK(EGAIGOOFGAF.EEKPIJAHOFK) != OHJCFBAEAGG)
		{
			FBIHBHLJKMG.set_Item(EGAIGOOFGAF.EEKPIJAHOFK, OHJCFBAEAGG);
			if (OHJCFBAEAGG)
			{
				OJAECEHKBMA += EGAIGOOFGAF.KOCHLLCBFOB;
				GHCPPHJHPCL.get_Item(EGAIGOOFGAF.IJDPPLOPAIJ).FAFBOOJIHJL(LKPKEOCIFAI.POPKBLDKFOI.MGIMOAJHLMB);
			}
			else
			{
				OJAECEHKBMA -= EGAIGOOFGAF.KOCHLLCBFOB;
				GHCPPHJHPCL.get_Item(EGAIGOOFGAF.IJDPPLOPAIJ).FPHDNHMPECI(LKPKEOCIFAI.POPKBLDKFOI.MGIMOAJHLMB);
			}
			MOAODHGDJCC();
			KMOBPOGGACE();
		}
	}

	[CompilerGenerated]
	private void KMKOEPMAHBD(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			FBIHBHLJKMG.Clear();
			AOHCJKHOGLP.Clear();
			if (OMPLBMFCANE != Singleton<KILCFJOMFKF>.Instance.LMJNPBHICAA())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoRenewalPanel);
			}
			else
			{
				IPPHGLHMOEI();
			}
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void CFANMMOMCCL()
	{
		if (!AHJAMFCBGJM())
		{
			IFCKOGBKIAK();
			ELJDHMKMDAK();
			JCGGCAFIBJH(Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA, 0L));
		}
	}

	private void LKDMEHKHLLJ()
	{
		foreach (KeyValuePair<uint, NNEHOBDGBPO> item in GHCPPHJHPCL)
		{
			item.Value.OEIOFEENLKM();
		}
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			GPLEPCHEFDE gPLEPCHEFDE = OJGIGMPHAON.get_Item(i);
			if (KKAOOPABCGK(gPLEPCHEFDE.EEKPIJAHOFK))
			{
				GHCPPHJHPCL.get_Item(gPLEPCHEFDE.IJDPPLOPAIJ).FAFBOOJIHJL(LKPKEOCIFAI.POPKBLDKFOI.MGIMOAJHLMB);
			}
		}
	}

	private void CFJHMELOCIA(LoopGridViewItem OIAPNLFMIFI)
	{
		JMFCFOFGNJH jMFCFOFGNJH = (JMFCFOFGNJH)(OIAPNLFMIFI.DMLAAAJAFLL = new JMFCFOFGNJH(OIAPNLFMIFI.HEBBAPGFALO));
		jMFCFOFGNJH.GHBDAFIBKJP(JGCAKDBOLNG);
		jMFCFOFGNJH.IOHGJCBIINK(MJIGCHLKDIP);
	}

	private void MMPPECELPNN(AODEIEMFELG OEHBJHOIKDN)
	{
		for (int i = 0; i < BCGPPICGBFH.Count; i++)
		{
			if (BCGPPICGBFH.get_Item(i).CNJPNIMCFEB == OEHBJHOIKDN.CNJPNIMCFEB)
			{
				BCGPPICGBFH.get_Item(i).ENLBOFHCEDO(OEHBJHOIKDN);
				return;
			}
		}
		BCGPPICGBFH.Add(OEHBJHOIKDN);
	}

	private void JGCAKDBOLNG(GPLEPCHEFDE EGAIGOOFGAF)
	{
		DKGCAMEMDFF CS_0024_003C_003E8__locals7 = new DKGCAMEMDFF();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.goodsInfo = EGAIGOOFGAF;
		LGDADHCLKIF.AINODEJOBGF lCHDHKPOFMB = new LGDADHCLKIF.AINODEJOBGF
		{
			EGAIGOOFGAF = CS_0024_003C_003E8__locals7.goodsInfo,
			IBNAHLNCFGN = KKAOOPABCGK(CS_0024_003C_003E8__locals7.goodsInfo.EEKPIJAHOFK),
			AKDHMCHGDML = (bool preorder) =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(preorder ? 826140 : 826141));
				CS_0024_003C_003E8__locals7._003C_003E4__this.LCNAEOBLGHN(CS_0024_003C_003E8__locals7.goodsInfo, preorder);
				CS_0024_003C_003E8__locals7._003C_003E4__this.HOPFOJCLADM();
			},
			DIFEEBJAPFJ = true
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoBoughtBuyDialog, lCHDHKPOFMB);
	}

	private bool AHJAMFCBGJM()
	{
		if (Singleton<KILCFJOMFKF>.Instance.FCPKNANCHNJ() != 0)
		{
			Singleton<KILCFJOMFKF>.Instance.BNKLDPIDLHG();
			return true;
		}
		return false;
	}

	private void KMOBPOGGACE()
	{
		BLPPMKMHHDB.KJKHOEOBEPE(!DFEDMMMGPNK());
	}

	[CompilerGenerated]
	private void LFHHOKEILHH(object NAPOICNDPCB)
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

	private void IOGNAHDPLAN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: starg 54 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0007: ldarg 27 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0013: Stack underflow*/% /*Error near IL_0013: Stack underflow*/;
		/*Error near IL_0013: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void MJIGCHLKDIP(JMFCFOFGNJH OIAPNLFMIFI, GPLEPCHEFDE EGAIGOOFGAF)
	{
		bool oHJCFBAEAGG = !KKAOOPABCGK(EGAIGOOFGAF.EEKPIJAHOFK);
		LCNAEOBLGHN(EGAIGOOFGAF, oHJCFBAEAGG);
		OIAPNLFMIFI.JCKBHNPHODB(PHNEAOOEKMI: true, KKAOOPABCGK(EGAIGOOFGAF.EEKPIJAHOFK));
	}

	private void PHCDHGJPFFE()
	{
		ADEBNIKLHJL.Clear();
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			GPLEPCHEFDE gPLEPCHEFDE = OJGIGMPHAON.get_Item(i);
			if (KKAOOPABCGK(gPLEPCHEFDE.EEKPIJAHOFK))
			{
				ADEBNIKLHJL.Add(gPLEPCHEFDE.EEKPIJAHOFK);
			}
		}
		if (ADEBNIKLHJL.Count > 0)
		{
			Singleton<KILCFJOMFKF>.Instance.ACDHLAIDAGA(ADEBNIKLHJL);
		}
	}

	private void PJIDKKFJPNG(GameObject ILBHDFODPJI)
	{
		if (OJAECEHKBMA > KNEDNKDDFJN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(826094));
		}
		else if (DFEDMMMGPNK())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(826115));
		}
		else if (!Singleton<KILCFJOMFKF>.Instance.MBGFBDPDMEI())
		{
			JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(HOMJKCMHFCE.OEFJKLGKDEC(826095), Singleton<KILCFJOMFKF>.Instance.EGDFEHPLJOM(), PHCDHGJPFFE, null, EIEFPGOLEPL: true, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD().ToString(), 826099);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
		}
		else
		{
			PHCDHGJPFFE();
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(EHMGJPMOJMN).onClick = HNJNMJLJIDP;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = PJIDKKFJPNG;
		MHCKECCEIAH.DCCGIKDBLPO(HNLDKKAMHCA).onClick = EPBOKJOMDOP;
		MHCKECCEIAH.DCCGIKDBLPO(FIBEIKNECJL).onClick = MCLPEILLKAK;
		MHCKECCEIAH.DCCGIKDBLPO(KFAEDOGGEPL).onClick = DNNAEHEMMFB;
		MHCKECCEIAH.DCCGIKDBLPO(PEAICKHOMCN).onClick = GEEDMJAGPNB;
		BKBHHKDFOAD.FNDPOPNPFMI = CFJHMELOCIA;
		BKBHHKDFOAD.PLPAJEHLGFB = HJJDJGNMIJC;
		Singleton<MessageSystemEx>.Instance.AddListener(42150u, EKNFKGJLJFK);
		Singleton<MessageSystemEx>.Instance.AddListener(42151u, DMCNHMPEDGL);
		Singleton<MessageSystemEx>.Instance.AddListener(42153u, DCPJEABKPBI);
	}

	private void EKNFKGJLJFK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<KILCFJOMFKF>.Instance.BFNMHCFDELN == MHJIDIKKJFB.Open)
		{
			return;
		}
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(826099), HOMJKCMHFCE.OEFJKLGKDEC(826090), (object NAPOICNDPCB) =>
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
		});
	}

	private void LEDLCPGFBCC()
	{
		IJKFMDOMIHB();
		CFANMMOMCCL();
	}

	private void DNNAEHEMMFB(GameObject ILBHDFODPJI)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void IJKFMDOMIHB()
	{
		bool flag = false;
		if (Singleton<KILCFJOMFKF>.Instance.IBCNPJKNCKK())
		{
			LOJMADMGOFA.SetTrigger(OIGPDLCGDJO);
			flag = true;
		}
		if (Singleton<KILCFJOMFKF>.Instance.ILPJILJEPIN())
		{
			LOJMADMGOFA.SetTrigger(ONIGEFNBMDP);
			flag = true;
		}
		if (flag)
		{
			Singleton<KILCFJOMFKF>.Instance.DNKOFPDEPLB();
		}
	}

	private void EPBOKJOMDOP(GameObject ILBHDFODPJI)
	{
		List<uint> list = Singleton<KILCFJOMFKF>.Instance.FKEBOJJJEIK();
		if (list.Count > 0)
		{
			EIJAAFBMLDJ.BMIJDKENAIG lCHDHKPOFMB = new EIJAAFBMLDJ.BMIJDKENAIG
			{
				EBIKBKEKOHI = list.get_Item(0),
				NNJLAEGLGPI = Singleton<KILCFJOMFKF>.Instance.FKEBOJJJEIK()
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescEventDialog, lCHDHKPOFMB);
		}
		else
		{
			LoggerHelper.Error("[Mayling]没有触发过任何事件");
		}
	}

	private bool ELJDHMKMDAK()
	{
		if (Singleton<KILCFJOMFKF>.Instance.INEGGPDKOCI())
		{
			IPPHGLHMOEI();
			return false;
		}
		if (Singleton<KILCFJOMFKF>.Instance.FCBNMPCKPHJ() != 0)
		{
			Singleton<KILCFJOMFKF>.Instance.OIGIIDCFDNG((int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO.PDGJBGCPCDD())
				{
					FBIHBHLJKMG.Clear();
					AOHCJKHOGLP.Clear();
					if (OMPLBMFCANE != Singleton<KILCFJOMFKF>.Instance.LMJNPBHICAA())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoRenewalPanel);
					}
					else
					{
						IPPHGLHMOEI();
					}
				}
				else
				{
					OBBAHOMKLNP();
				}
			});
			return true;
		}
		OBBAHOMKLNP();
		return false;
	}

	private void HJJDJGNMIJC(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is JMFCFOFGNJH jMFCFOFGNJH)
		{
			GPLEPCHEFDE gPLEPCHEFDE = OJGIGMPHAON.get_Item(JFDBEBMJNEE);
			jMFCFOFGNJH.PKBKGFGNFBL(gPLEPCHEFDE);
			jMFCFOFGNJH.JCKBHNPHODB(PHNEAOOEKMI: true, KKAOOPABCGK(gPLEPCHEFDE.EEKPIJAHOFK));
			if (AOHCJKHOGLP.TryGetValue(gPLEPCHEFDE.EEKPIJAHOFK, out var value))
			{
				jMFCFOFGNJH.KFAEDKKOJOL(value < BNIIBKPDECI);
			}
			else
			{
				jMFCFOFGNJH.KFAEDKKOJOL(OAONPMIMEJA: true);
			}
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

	private bool KKAOOPABCGK(uint LBDGPDDJFGL)
	{
		if (FBIHBHLJKMG.TryGetValue(LBDGPDDJFGL, out var value))
		{
			return value;
		}
		return false;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void AIIJIMIHKFI(int INBEPFFJIJG)
	{
		HKOODBAODGB CS_0024_003C_003E8__locals8 = new HKOODBAODGB();
		CS_0024_003C_003E8__locals8.num = INBEPFFJIJG;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		long num = CS_0024_003C_003E8__locals8.num / LKPKEOCIFAI.POPKBLDKFOI.CMLHDLBABOH;
		if (num <= Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.POPKBLDKFOI.PDLHEIBKAKH, 0L))
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LKPKEOCIFAI.POPKBLDKFOI.PDLHEIBKAKH);
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(826138), HOMJKCMHFCE.OEFJKLGKDEC(826139, num, dataById2.LOFOELMBDBM.EFBNCCHMFCE, CS_0024_003C_003E8__locals8.num, dataById.LOFOELMBDBM.EFBNCCHMFCE), (object _) =>
			{
				Singleton<KILCFJOMFKF>.Instance.NJPIPKIAOKN((uint)CS_0024_003C_003E8__locals8.num, (int errorCode) =>
				{
					if (errorCode.PDGJBGCPCDD())
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						CS_0024_003C_003E8__locals8._003C_003E4__this.JCGGCAFIBJH(CS_0024_003C_003E8__locals8._003C_003E4__this.KNEDNKDDFJN + CS_0024_003C_003E8__locals8.num);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDiamondExchangeDialog);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDiamondExchangeDialog);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
		}
	}

	[CompilerGenerated]
	private void OFAFGKCPPFC(object BPHHALPPCME)
	{
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			if (KKAOOPABCGK(OJGIGMPHAON.get_Item(i).EEKPIJAHOFK))
			{
				FBIHBHLJKMG.set_Item(OJGIGMPHAON.get_Item(i).EEKPIJAHOFK, false);
			}
		}
		OJAECEHKBMA = 0u;
		MOAODHGDJCC();
		LKDMEHKHLLJ();
		HOPFOJCLADM();
	}

	private void HOPFOJCLADM()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: starg 54 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0007: ldarg 27 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0013: Stack underflow*/% /*Error near IL_0013: Stack underflow*/;
		/*Error near IL_0013: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		UIRedPointWatcher.FNHOIPPPNIL(JJIFHJMIBNG, "Main/OnlyLobby/MaylingProcurement/TaskRewards");
		ADDEAJCDOPJ = FBPHLJIEKDI.color;
		Sprite sprite = APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA);
		HGFLKGKHPNL.sprite = sprite;
		KPHLOJDBEOO.sprite = sprite;
		KNEDNKDDFJN = Singleton<KILCFJOMFKF>.Instance.LPNJDKPIHJJ();
		JCGGCAFIBJH(KNEDNKDDFJN);
		AOEDFKEBCAK.KJKHOEOBEPE(Singleton<KILCFJOMFKF>.Instance.MDEOEKBNINO());
		IPPHGLHMOEI();
	}

	private bool DFEDMMMGPNK()
	{
		foreach (KeyValuePair<uint, bool> item in FBIHBHLJKMG)
		{
			if (item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EHMGJPMOJMN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HNLDKKAMHCA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FIBEIKNECJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KFAEDOGGEPL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PEAICKHOMCN).onClick = null;
		BKBHHKDFOAD.FNDPOPNPFMI = null;
		BKBHHKDFOAD.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42150u, EKNFKGJLJFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42151u, DMCNHMPEDGL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42153u, DCPJEABKPBI);
	}

	private void HNJNMJLJIDP(GameObject ILBHDFODPJI)
	{
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(826099), HOMJKCMHFCE.OEFJKLGKDEC(826096), null, (object BPHHALPPCME) =>
		{
			for (int i = 0; i < OJGIGMPHAON.Count; i++)
			{
				if (KKAOOPABCGK(OJGIGMPHAON.get_Item(i).EEKPIJAHOFK))
				{
					FBIHBHLJKMG.set_Item(OJGIGMPHAON.get_Item(i).EEKPIJAHOFK, false);
				}
			}
			OJAECEHKBMA = 0u;
			MOAODHGDJCC();
			LKDMEHKHLLJ();
			HOPFOJCLADM();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	public NCEACJPPGPM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void GEEDMJAGPNB(GameObject ILBHDFODPJI)
	{
		LEBELIBHEEA.CMFFCKPFJPH lCHDHKPOFMB = new LEBELIBHEEA.CMFFCKPFJPH
		{
			DNCHHEJFFAA = LKPKEOCIFAI.POPKBLDKFOI.PDLHEIBKAKH,
			MGPKMBNPLBH = LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA,
			NAEILGFFLAC = 1,
			GADGNGNFNIL = (int)LKPKEOCIFAI.POPKBLDKFOI.CMLHDLBABOH,
			OBFONJFBPIK = (int)(LKPKEOCIFAI.POPKBLDKFOI.PDAJNNFHKPO * LKPKEOCIFAI.POPKBLDKFOI.CMLHDLBABOH),
			CLGNCJBNILP = AIIJIMIHKFI
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog, lCHDHKPOFMB);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		bool flag = Singleton<KILCFJOMFKF>.Instance.DECHKEONKDG();
		KFFOMLNHJEL.KJKHOEOBEPE(flag);
		HIKOEDHDAPG.KJKHOEOBEPE(!flag);
		AnimatorWatcher.KDDFGHGBFJK(MGKKKLINEHF, LEDLCPGFBCC);
	}

	private void DCPJEABKPBI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is JMOKJDAEOEH jMOKJDAEOEH)
		{
			GMDOANHPHKE.GAMEGDMBAMN lCHDHKPOFMB = new GMDOANHPHKE.GAMEGDMBAMN
			{
				AABOFOJDBPG = jMOKJDAEOEH.PCDGAKJNFKG
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoOrderCopletePanel, lCHDHKPOFMB);
		}
	}
}
