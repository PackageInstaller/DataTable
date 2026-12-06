using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIPPLHMJMOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DECNAKOAMAE ACMELIIHHHB;

	private List<PICCAADLCED> OALGOFEOJGL = new List<PICCAADLCED>();

	private FJHNGHNHGHD EHIHONOFMMG;

	private int FMEMAELHMOK;

	private List<BJOCNINDPLK> LFDDNONAEIJ = new List<BJOCNINDPLK>();

	private int KFOMBAIJIAI = 3;

	private DIDCBLPCPCB AGIFGCCCALB;

	private DIDCBLPCPCB BBPHFBBCACK;

	private DIDCBLPCPCB OADCEAIFNDK;

	private DIDCBLPCPCB CDEDJHJCOKC;

	private List<KOCIKHMJMAF> MMFJKFEJFJF = new List<KOCIKHMJMAF>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ODPJDGJHLEA;

	private RectTransform NGMANEINOCP;

	private SuperGridScrollerController HJILLEJACJN;

	private RectTransform LAAFPKIIJNJ;

	private ScrollListChild OBPGOAALCFM;

	private RectTransform FOLDOKCOMHP;

	private ScrollListChild MFCAOKGCFFE;

	private ScrollListChild EHEJCHMBMIP;

	private ScrollListChild CBMCJFNFGCK;

	private ScrollListChild ADLDDNGMKJN;

	private Button GFKJCDIECBK;

	private Button EFJPBLPJDAC;

	private Button BJHMPLONKEM;

	private Button NLHEFBAELJH;

	private SuperGridScrollerController CFGHONIDHGD;

	private Animator KNLOEPNJDIK;

	private void GGDIOGELLHC()
	{
		HJILLEJACJN.NDHGHLJMJKB = OALGOFEOJGL.Count;
		HJILLEJACJN.OOBMAFNFHCM();
	}

	private void IKFNAJOIBDO()
	{
		KNLOEPNJDIK.SetTrigger("Switch");
		foreach (BJOCNINDPLK item in LFDDNONAEIJ)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < EHIHONOFMMG.FOBCKJFECND.NBGGHLPKICG.Count; i++)
		{
			BJOCNINDPLK bJOCNINDPLK;
			if (i < LFDDNONAEIJ.Count)
			{
				bJOCNINDPLK = LFDDNONAEIJ.get_Item(i);
			}
			else
			{
				bJOCNINDPLK = new BJOCNINDPLK(OBPGOAALCFM.GHHMGPGKEBD());
				LFDDNONAEIJ.Add(bJOCNINDPLK);
			}
			bJOCNINDPLK.PLIJMBLEMED(EHIHONOFMMG.FOBCKJFECND.NBGGHLPKICG[i], i == EHIHONOFMMG.FOBCKJFECND.NBGGHLPKICG.Count - 1);
			bJOCNINDPLK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (AGIFGCCCALB == null)
		{
			AGIFGCCCALB = new DIDCBLPCPCB(MFCAOKGCFFE.GHHMGPGKEBD());
		}
		LJBNAAILHEL dataById = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(EHIHONOFMMG.FOBCKJFECND.EABIIIPHOIB);
		AGIFGCCCALB.PKBKGFGNFBL(dataById, AENJCKGJCKF.SkillAttack, KHFFNJEMHJL);
		KHFFNJEMHJL(AGIFGCCCALB);
		if (BBPHFBBCACK == null)
		{
			BBPHFBBCACK = new DIDCBLPCPCB(EHEJCHMBMIP.GHHMGPGKEBD());
		}
		LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(EHIHONOFMMG.FOBCKJFECND.EDOPELMMMDO);
		BBPHFBBCACK.PKBKGFGNFBL(dataById2, AENJCKGJCKF.SkillA, KHFFNJEMHJL);
		if (OADCEAIFNDK == null)
		{
			OADCEAIFNDK = new DIDCBLPCPCB(CBMCJFNFGCK.GHHMGPGKEBD());
		}
		LJBNAAILHEL dataById3 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(EHIHONOFMMG.FOBCKJFECND.NLEDEMNNOGJ);
		OADCEAIFNDK.PKBKGFGNFBL(dataById3, AENJCKGJCKF.SkillB, KHFFNJEMHJL);
	}

	private void KAAKKOOMEOL()
	{
		if (CDEDJHJCOKC == null)
		{
			return;
		}
		foreach (KOCIKHMJMAF item in MMFJKFEJFJF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		KOCIKHMJMAF kOCIKHMJMAF;
		if (MMFJKFEJFJF.Count > 0)
		{
			kOCIKHMJMAF = MMFJKFEJFJF.get_Item(0);
		}
		else
		{
			kOCIKHMJMAF = new KOCIKHMJMAF(ADLDDNGMKJN.GHHMGPGKEBD());
			MMFJKFEJFJF.Add(kOCIKHMJMAF);
		}
		kOCIKHMJMAF.OEHEAAEPNHH(CDEDJHJCOKC.JNFHKNADJIA.IHCHOJFOAAJ, CDEDJHJCOKC.IOLEKMPEOHE, JIOKPHGKJFI: true, JFOKJABCBND: true, CDEDJHJCOKC.IOLEKMPEOHE != AENJCKGJCKF.SkillAttack);
		kOCIKHMJMAF.AGHHMENBCAK(IDJOLHPECMD: true);
		if (CDEDJHJCOKC.IOLEKMPEOHE == AENJCKGJCKF.SkillAttack)
		{
			return;
		}
		KOCIKHMJMAF kOCIKHMJMAF2 = null;
		for (int i = 1; i < CDEDJHJCOKC.JNFHKNADJIA.DHCGOHLGEHM.Count + 1; i++)
		{
			if (CDEDJHJCOKC.JNFHKNADJIA.DHCGOHLGEHM[i - 1] != 0)
			{
				KOCIKHMJMAF kOCIKHMJMAF3;
				if (i < MMFJKFEJFJF.Count - 1)
				{
					kOCIKHMJMAF3 = MMFJKFEJFJF.get_Item(i);
				}
				else
				{
					kOCIKHMJMAF3 = new KOCIKHMJMAF(ADLDDNGMKJN.GHHMGPGKEBD());
					MMFJKFEJFJF.Add(kOCIKHMJMAF3);
				}
				kOCIKHMJMAF3.LMFFAAFBLNF(CDEDJHJCOKC.JNFHKNADJIA.DHCGOHLGEHM[i - 1], (PBLLDDPJBOL)(i - 1), JIOKPHGKJFI: true, JFOKJABCBND: true, i != CDEDJHJCOKC.JNFHKNADJIA.DHCGOHLGEHM.Count);
				kOCIKHMJMAF3.AGHHMENBCAK(IDJOLHPECMD: true);
				kOCIKHMJMAF2 = kOCIKHMJMAF3;
			}
		}
		kOCIKHMJMAF2?.KCKMOHCANIL(JNDKFFBEPID: false);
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

	private void NJDLNMCAGBH()
	{
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
		EFJPBLPJDAC.HNHNMLLJGOI(JKMMLPPKIGL);
		BJHMPLONKEM.HNHNMLLJGOI(HLEALPDHELG);
		GFKJCDIECBK.HNHNMLLJGOI(FACEKGCKGEN);
		HJILLEJACJN.FNDPOPNPFMI = KFPHNKPNIPP;
		HJILLEJACJN.PLPAJEHLGFB = IBKHNIKNMJB;
		CFGHONIDHGD.FNDPOPNPFMI = AEPHCDJJAPB;
		CFGHONIDHGD.PLPAJEHLGFB = HNMDEIHICMN;
	}

	public void HNMDEIHICMN(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as OJDOHEDOMIJ).PKBKGFGNFBL(JFDBEBMJNEE, CBODFPHILIG);
	}

	public CIPPLHMJMOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		ACMELIIHHHB = BLBAOLKJKLI.CEGOMBCLFEM as DECNAKOAMAE;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ODPJDGJHLEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NromalBg");
		NGMANEINOCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HardBg");
		HJILLEJACJN = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpDetailsList");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		OBPGOAALCFM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChrInfo");
		FOLDOKCOMHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skill");
		MFCAOKGCFFE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkillItem1");
		EHEJCHMBMIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkillItem2");
		CBMCJFNFGCK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkillItem3");
		ADLDDNGMKJN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SkillInfo");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		EFJPBLPJDAC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJoin");
		BJHMPLONKEM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeave");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		CFGHONIDHGD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpHeadList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		List<uint> list = Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP(LBOHAHPMCJI: false);
		if (list.Count < 3)
		{
			PDOCNHDPILG.LMNJKPJOPIG(660137);
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.NMOMPNKNLMK(ACMELIIHHHB.IHCHOJFOAAJ, list, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				IKLGPGLPCHM.LHKIHLPBPMC = true;
				OBBAHOMKLNP();
			}
		});
	}

	private void NOPAJKALPOJ()
	{
		KFOMBAIJIAI = (int)LKPKEOCIFAI.NOLHIAKOPNH.PHDCHKKHPIB;
		OALGOFEOJGL.Clear();
		foreach (uint item in ACMELIIHHHB.AHIMLLJCLLP)
		{
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(item);
			if (dataById != null)
			{
				OALGOFEOJGL.Add(dataById);
			}
		}
	}

	private void IIBELFKMMBK()
	{
		CFGHONIDHGD.NDHGHLJMJKB = KFOMBAIJIAI;
		CFGHONIDHGD.OOBMAFNFHCM();
		bool flag = Singleton<IKLGPGLPCHM>.Instance.LIEDJELLKJN(EHIHONOFMMG.FOBCKJFECND);
		EFJPBLPJDAC.transform.parent.KJKHOEOBEPE(!flag);
		BJHMPLONKEM.transform.parent.KJKHOEOBEPE(flag);
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		FJHNGHNHGHD iMBDBDFDNLH = new FJHNGHNHGHD(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NJDLNMCAGBH();
		NOPAJKALPOJ();
		GGDIOGELLHC();
	}

	[CompilerGenerated]
	private void CFPOGGHLCOJ(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			IKLGPGLPCHM.LHKIHLPBPMC = true;
			OBBAHOMKLNP();
		}
	}

	private void CBODFPHILIG(OJDOHEDOMIJ OIAPNLFMIFI)
	{
		Singleton<IKLGPGLPCHM>.Instance.KNLEGGODLDN(OIAPNLFMIFI.FOBCKJFECND);
		int jFDBEBMJNEE = OALGOFEOJGL.IndexOf(OIAPNLFMIFI.FOBCKJFECND);
		HJILLEJACJN.GDHKJHHKLAN(jFDBEBMJNEE);
		IIBELFKMMBK();
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		FJHNGHNHGHD fJHNGHNHGHD = OIAPNLFMIFI.DMLAAAJAFLL as FJHNGHNHGHD;
		fJHNGHNHGHD.PKBKGFGNFBL(OALGOFEOJGL.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, EHBFICGNFFB);
		if (JFDBEBMJNEE == FMEMAELHMOK)
		{
			EHBFICGNFFB(fJHNGHNHGHD);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void AEPHCDJJAPB(LoopGridViewItem FJBGLHBOJJI)
	{
		OJDOHEDOMIJ iMBDBDFDNLH = new OJDOHEDOMIJ(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void JKMMLPPKIGL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP(LBOHAHPMCJI: false).Count >= KFOMBAIJIAI)
		{
			PDOCNHDPILG.LMNJKPJOPIG(660182);
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.EKNCMNOAHPE(EHIHONOFMMG.FOBCKJFECND);
		HJILLEJACJN.GDHKJHHKLAN(EHIHONOFMMG.COACHGFPJNP);
		IIBELFKMMBK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void HLEALPDHELG(GameObject PJIBLJBPEAO)
	{
		Singleton<IKLGPGLPCHM>.Instance.KNLEGGODLDN(EHIHONOFMMG.FOBCKJFECND);
		HJILLEJACJN.GDHKJHHKLAN(EHIHONOFMMG.COACHGFPJNP);
		IIBELFKMMBK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KHFFNJEMHJL(DIDCBLPCPCB OIAPNLFMIFI)
	{
		if (CDEDJHJCOKC != null)
		{
			CDEDJHJCOKC.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		CDEDJHJCOKC = OIAPNLFMIFI;
		CDEDJHJCOKC.NKKEJDKGIKJ(GFDABLKFBKG: true);
		KAAKKOOMEOL();
	}

	private void EHBFICGNFFB(FJHNGHNHGHD DDIGONODMKN)
	{
		if (EHIHONOFMMG != null)
		{
			EHIHONOFMMG.DFIDBCJBPLO(GFDABLKFBKG: false);
		}
		EHIHONOFMMG = DDIGONODMKN;
		EHIHONOFMMG.DFIDBCJBPLO(GFDABLKFBKG: true);
		FMEMAELHMOK = DDIGONODMKN.COACHGFPJNP;
		IKFNAJOIBDO();
		IIBELFKMMBK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
