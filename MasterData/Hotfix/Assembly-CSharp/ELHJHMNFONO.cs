using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ELHJHMNFONO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JKPHDKCBFJB> LNJKJOOGIAM;

	private List<JKPHDKCBFJB> NOIHDOFGEBH;

	private List<uint> FDMAFMNANLB = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button DOHCJDPAHMH;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform FOCFJHAFIMD;

	private Animator OJKFPJOMLLA;

	private Animator KAGNJLHPKEJ;

	private RectTransform PEKKDCNNGPE;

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

	public ELHJHMNFONO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void DFFODOABPAM(int FKIIPJDABHC)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(PGMJKLONNKM);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		Singleton<HNKJJLDNLFI>.Instance.JCHINEKLPOO(FDMAFMNANLB);
		FDMAFMNANLB.Clear();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	private void CLKGDNFMIEO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1856u, BPCLINBPLPA);
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		FDKEGDIKGND fDKEGDIKGND = (FDKEGDIKGND)(OIAPNLFMIFI.DMLAAAJAFLL = new FDKEGDIKGND(OIAPNLFMIFI.transform));
		fDKEGDIKGND.PPCLPDHBEPJ(OMFPONMBODP);
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		FDMAFMNANLB = Singleton<HNKJJLDNLFI>.Instance.BKMMKGFLCGJ(NOIHDOFGEBH);
		Singleton<HNKJJLDNLFI>.Instance.IGPBLIDGOEC(FDMAFMNANLB, DFFODOABPAM);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NDKIIECELIC();
		PGMJKLONNKM();
		Singleton<HNKJJLDNLFI>.Instance.MKJABHMNHKH();
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(DOHCJDPAHMH).onClick = BBBDNDNIHNJ;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ.GetComponentInChildren<GFButton>()).onClick = ELNDJNFKFON;
		Singleton<MessageSystemEx>.Instance.AddListener(1856u, BPCLINBPLPA);
	}

	private void BPCLINBPLPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NDKIIECELIC();
		PGMJKLONNKM();
	}

	private void NDKIIECELIC()
	{
		LNJKJOOGIAM = Singleton<HNKJJLDNLFI>.Instance.OICPBKIPBCP();
		OKCIKMNLDCD();
		AEAEMNGPIFA.text = Singleton<HNKJJLDNLFI>.Instance.GAFMDCEAGHO();
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
		List<uint> list = Singleton<HNKJJLDNLFI>.Instance.EKPNKIHFBKA();
		if (list.Count > 0)
		{
			KAGNJLHPKEJ.SetBool("Refresh", value: true);
			Singleton<HNKJJLDNLFI>.Instance.FAHMOGONHCG(list, JILDNADNBMM);
		}
	}

	private void OKCIKMNLDCD()
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.MGMFHBALOHL();
		MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
		uint num2 = Singleton<HNKJJLDNLFI>.Instance.IGDMBBHBHBE(num);
		if (num2 == 1)
		{
			if (num == 1)
			{
				GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(10014);
				return;
			}
			num--;
			dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			while (dataById.MOCPBJJIDNB == 1 && num > 1)
			{
				num--;
				dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num);
			}
			num2 = Singleton<HNKJJLDNLFI>.Instance.IGDMBBHBHBE(num);
			uint num3 = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(dataById.AKFBPHIKGDJ[0]).MKFKIGOPDGB[(int)(num2 - 1)];
			HFIMOAAKHJO dataById2 = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num3);
			GAPBBEOBNKF.text = $"{dataById.MLHNADDFDIM.EFBNCCHMFCE}·{dataById2.MOMHFEJGMIF.EFBNCCHMFCE}";
		}
		else
		{
			int num4 = Singleton<HNKJJLDNLFI>.Instance.APILMIFFMIL(num);
			if (num4 > -1)
			{
				num2 = (uint)num4;
			}
			uint num5 = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(dataById.AKFBPHIKGDJ[0]).MKFKIGOPDGB[(int)num2];
			HFIMOAAKHJO dataById3 = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(num5);
			GAPBBEOBNKF.text = $"{dataById.MLHNADDFDIM.EFBNCCHMFCE}·{dataById3.MOMHFEJGMIF.EFBNCCHMFCE}";
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(AEAEMNGPIFA))
		{
			AEAEMNGPIFA.text = Singleton<HNKJJLDNLFI>.Instance.GAFMDCEAGHO();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CLKGDNFMIEO();
	}

	private void JILDNADNBMM(int FKIIPJDABHC)
	{
		Singleton<HNKJJLDNLFI>.Instance.HHDMAGFKILB();
	}

	private void OMFPONMBODP(uint NAJIIMOICOE)
	{
		FDMAFMNANLB.Add(NAJIIMOICOE);
		Singleton<HNKJJLDNLFI>.Instance.IGPBLIDGOEC(FDMAFMNANLB, DFFODOABPAM);
	}

	private void PGMJKLONNKM()
	{
		NOIHDOFGEBH = Singleton<HNKJJLDNLFI>.Instance.BIDJLCEIJEI(LNJKJOOGIAM);
		bool flag = Singleton<HNKJJLDNLFI>.Instance.MNBACKNPDMH(LNJKJOOGIAM);
		FOCFJHAFIMD.gameObject.JMHGAPHAOEO(flag);
		List<uint> list = Singleton<HNKJJLDNLFI>.Instance.BKMMKGFLCGJ(NOIHDOFGEBH);
		DOHCJDPAHMH.transform.parent.gameObject.JMHGAPHAOEO(!flag && list.Count > 0);
		PEKKDCNNGPE.gameObject.JMHGAPHAOEO(flag || list.Count > 0);
		CMKMNMPAKDE.NDHGHLJMJKB = NOIHDOFGEBH.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DOHCJDPAHMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Btn_Receive");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		KAGNJLHPKEJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mTitle_Anima");
		PEKKDCNNGPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBottom");
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as FDKEGDIKGND).PKBKGFGNFBL(NOIHDOFGEBH.get_Item(JFDBEBMJNEE));
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimCombatMythicRewardDialog);
	}
}
