using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIIAMODGPHD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint BPIINPOBIOD;

	private int NMJGIKODDBJ;

	private int NNLHMFBCFBI = 1;

	private List<PICCAADLCED> OALGOFEOJGL = new List<PICCAADLCED>();

	private OBNEHOLLCCC ILPEBJJNFPL;

	private List<NBAGKPFJFAJ> DKHJGBINBGK = new List<NBAGKPFJFAJ>();

	private List<FPBCEDOHOLD> NFOKCHOEMOB = new List<FPBCEDOHOLD>();

	private List<FPBCEDOHOLD> PMHDAKIDOOC = new List<FPBCEDOHOLD>();

	private List<LCBLEONIMMM> JMCNJAKMFHE = new List<LCBLEONIMMM>();

	private DJBCIHDDGJF PJKKODCECAK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button DLOOICJMMMD;

	private Button FBCFJGAFANL;

	private SuperGridScrollerController ACMHOLFIKCH;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HGJCGPCDENA;

	private RectTransform OJFAJDMNBHI;

	private Image BAHNNJJDHLL;

	private Image HJJFKAAPBBD;

	private Image IIFOGNJODMD;

	private Image JKOJCJNILPM;

	private RectTransform GAJNMMIBOMI;

	private Text FJCANCFNLHG;

	private Text DOIDDACBMGL;

	private Text DCMBJCNLOPN;

	private RectTransform GIGIBDCPNPK;

	private Image PKAOIGNJNDF;

	private Text IIIHEPKHLCN;

	private RectTransform KAIGOALINJO;

	private Image FAEPBIBJJOI;

	private Text PCHDGGIPBKD;

	private GFButton MKLMFELELFM;

	private RectTransform FACEBPGFMND;

	private RectTransform ABDALNLHEPI;

	private SuperChatScrollerController PAJDPFEBHHI;

	private ScrollListChild FDPDBEDDCJL;

	private RectTransform LBJAMBJGDIO;

	private Animator KNLOEPNJDIK;

	public void BANIFDCHNOP(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as JGFLMIEDAJJ).PKBKGFGNFBL(JFDBEBMJNEE, JMCNJAKMFHE.get_Item(JFDBEBMJNEE), (JMCNJAKMFHE.get_Item(JFDBEBMJNEE) == LCBLEONIMMM.Item) ? NFOKCHOEMOB : PMHDAKIDOOC, AJCLMNNKJBH);
	}

	private void MJCEGMDHBFN(GameObject PJIBLJBPEAO)
	{
		NNLHMFBCFBI = 1;
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch_Tab");
	}

	[CompilerGenerated]
	private void DCAMDHNKJBA(int ACLKPJIAEPK)
	{
		if (!ACLKPJIAEPK.PDGJBGCPCDD())
		{
			Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
		}
		else
		{
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			EFDHHMCPJKO();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660170));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPLIIIPALCB();
	}

	private void IFGKECJEGHI()
	{
		if (PJKKODCECAK == null)
		{
			return;
		}
		JKOJCJNILPM.KJKHOEOBEPE(PJKKODCECAK.MPEHMIAKDBJ == LCBLEONIMMM.Item);
		IIFOGNJODMD.KJKHOEOBEPE(PJKKODCECAK.MPEHMIAKDBJ == LCBLEONIMMM.Skill);
		if (PJKKODCECAK.MPEHMIAKDBJ == LCBLEONIMMM.Item)
		{
			JKOJCJNILPM.sprite = APCFNMEIDEM.HKAOKHNKAIE(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.HJANMMINPGN);
		}
		else if (PJKKODCECAK.MPEHMIAKDBJ == LCBLEONIMMM.Skill)
		{
			IIFOGNJODMD.sprite = APCFNMEIDEM.HKAOKHNKAIE(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.HJANMMINPGN);
		}
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.LLHOLOLDGHL);
		BAHNNJJDHLL.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.LLHOLOLDGHL);
		FJCANCFNLHG.text = LKPKEOCIFAI.IMKBEOKKEBE.GetDataById((long)PJKKODCECAK.MPEHMIAKDBJ).LOFOELMBDBM.EFBNCCHMFCE;
		DOIDDACBMGL.text = PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.LOFOELMBDBM.EFBNCCHMFCE;
		DCMBJCNLOPN.text = DLPLGNHPJKE.EPDFFHFCNMB(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.CKDEHPPKOEB.EFBNCCHMFCE);
		GIGIBDCPNPK.KJKHOEOBEPE(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.EIHBLNKMIKN != 0);
		if (PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.EIHBLNKMIKN != 0)
		{
			PKAOIGNJNDF.sprite = DLPLGNHPJKE.EKNGEJOEJBB(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.EIHBLNKMIKN);
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(PJKKODCECAK.ONDGKFBKNJA.JKBFIAPPDKF.EIHBLNKMIKN);
			if (dataById != null)
			{
				IIIHEPKHLCN.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
		}
		KAIGOALINJO.KJKHOEOBEPE(JLDANEKNAAH: false);
		LBJAMBJGDIO.KJKHOEOBEPE(JLDANEKNAAH: false);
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

	private void EFDHHMCPJKO()
	{
		OKFFKBBMAJF();
		ABDALNLHEPI.KJKHOEOBEPE(JMCNJAKMFHE.Count == 0);
		FACEBPGFMND.KJKHOEOBEPE(JMCNJAKMFHE.Count > 0);
		PAJDPFEBHHI.NDHGHLJMJKB = JMCNJAKMFHE.Count;
		PAJDPFEBHHI.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DLOOICJMMMD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChr");
		FBCFJGAFANL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkill");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HGJCGPCDENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrDetails");
		OJFAJDMNBHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCardDetails");
		BAHNNJJDHLL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality2");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		JKOJCJNILPM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PropsIcon");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
		FJCANCFNLHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TypeName");
		DOIDDACBMGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CardName");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		GIGIBDCPNPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrExclusive");
		PKAOIGNJNDF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExclusiveHead");
		IIIHEPKHLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExclusiveName");
		KAIGOALINJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSell");
		FAEPBIBJJOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SellIcon");
		PCHDGGIPBKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SellNum");
		MKLMFELELFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sell");
		FACEBPGFMND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Card");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		PAJDPFEBHHI = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_GrpDetailsList");
		FDPDBEDDCJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_GrpCurrency");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void DPJDHFJDACP()
	{
		foreach (NBAGKPFJFAJ item in DKHJGBINBGK)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < 5; i++)
		{
			NBAGKPFJFAJ nBAGKPFJFAJ;
			if (i < DKHJGBINBGK.Count)
			{
				nBAGKPFJFAJ = DKHJGBINBGK.get_Item(i);
			}
			else
			{
				nBAGKPFJFAJ = new NBAGKPFJFAJ(FAALMOIFKAC.GHHMGPGKEBD());
				DKHJGBINBGK.Add(nBAGKPFJFAJ);
			}
			nBAGKPFJFAJ.AGHHMENBCAK(IDJOLHPECMD: true);
			nBAGKPFJFAJ.PKBKGFGNFBL(ILPEBJJNFPL.DILCKKBCIOP, (APDMMFCDMAM)i);
		}
	}

	private void EHBFICGNFFB(OBNEHOLLCCC OIAPNLFMIFI)
	{
		if (ILPEBJJNFPL != null)
		{
			ILPEBJJNFPL.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		ILPEBJJNFPL = OIAPNLFMIFI;
		ILPEBJJNFPL.NKKEJDKGIKJ(GFDABLKFBKG: true);
		NMJGIKODDBJ = OIAPNLFMIFI.COACHGFPJNP;
		DPJDHFJDACP();
		KNLOEPNJDIK.SetTrigger("Switch_Info");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void AJCLMNNKJBH(DJBCIHDDGJF DLDMNGAMEOC)
	{
		if (PJKKODCECAK != null)
		{
			PJKKODCECAK.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		PJKKODCECAK = DLDMNGAMEOC;
		PJKKODCECAK.NKKEJDKGIKJ(GFDABLKFBKG: true);
		IFGKECJEGHI();
		KNLOEPNJDIK.SetTrigger("Switch_Info");
	}

	public void JOFFMEDKELF(LoopListViewItem2ForChat FJBGLHBOJJI)
	{
		JGFLMIEDAJJ iMBDBDFDNLH = new JGFLMIEDAJJ(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void GGHFHIGOFDC(LoopGridViewItem FJBGLHBOJJI)
	{
		OBNEHOLLCCC iMBDBDFDNLH = new OBNEHOLLCCC(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NOPAJKALPOJ()
	{
		OALGOFEOJGL.Clear();
		foreach (uint item in Singleton<IKLGPGLPCHM>.Instance.ABEHPMLHEGP().ToList())
		{
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(item);
			if (dataById != null)
			{
				OALGOFEOJGL.Add(dataById);
			}
		}
		if (BPIINPOBIOD == 0)
		{
			return;
		}
		for (int i = 0; i < OALGOFEOJGL.Count; i++)
		{
			if (OALGOFEOJGL.get_Item(i).IHCHOJFOAAJ == BPIINPOBIOD)
			{
				NMJGIKODDBJ = i;
				break;
			}
		}
		BPIINPOBIOD = 0u;
	}

	private void MDHLBODANBL()
	{
		NOPAJKALPOJ();
		ACMHOLFIKCH.NDHGHLJMJKB = OALGOFEOJGL.Count;
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	public void BALMCCKHLNI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		OBNEHOLLCCC oBNEHOLLCCC = OIAPNLFMIFI.DMLAAAJAFLL as OBNEHOLLCCC;
		oBNEHOLLCCC.PKBKGFGNFBL(OALGOFEOJGL.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ, JFDBEBMJNEE, EHBFICGNFFB);
		if (JFDBEBMJNEE == NMJGIKODDBJ)
		{
			EHBFICGNFFB(oBNEHOLLCCC);
		}
	}

	public DIIAMODGPHD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint)
		{
			BPIINPOBIOD = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void IGOPICOKBIJ(GameObject PJIBLJBPEAO)
	{
		if (NNLHMFBCFBI != 2 || PJKKODCECAK == null)
		{
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.AMIOACBMCJD(PJKKODCECAK.ONDGKFBKNJA.BJHIGAPDGBP, 1u, (int ACLKPJIAEPK) =>
		{
			if (!ACLKPJIAEPK.PDGJBGCPCDD())
			{
				Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
				EFDHHMCPJKO();
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660170));
			}
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BLNADMDHGNK();
	}

	protected override void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)(uint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0007: Unknown opcode: 0xA6*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BLNADMDHGNK()
	{
		DLOOICJMMMD.interactable = NNLHMFBCFBI != 1;
		DLOOICJMMMD.GetComponent<Animator>().SetBool("Select", NNLHMFBCFBI == 1);
		FBCFJGAFANL.interactable = NNLHMFBCFBI != 2;
		FBCFJGAFANL.GetComponent<Animator>().SetBool("Select", NNLHMFBCFBI == 2);
		HGJCGPCDENA.KJKHOEOBEPE(NNLHMFBCFBI == 1);
		OJFAJDMNBHI.KJKHOEOBEPE(NNLHMFBCFBI == 2);
		switch (NNLHMFBCFBI)
		{
		case 1:
			MDHLBODANBL();
			break;
		case 2:
			EFDHHMCPJKO();
			break;
		}
	}

	private void COKFDBMFOJN(GameObject PJIBLJBPEAO)
	{
		NNLHMFBCFBI = 2;
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch_Tab");
	}

	private void MPLIIIPALCB()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		DLOOICJMMMD.HNHNMLLJGOI(MJCEGMDHBFN);
		FBCFJGAFANL.HNHNMLLJGOI(COKFDBMFOJN);
		MKLMFELELFM.HNHNMLLJGOI(IGOPICOKBIJ);
		ACMHOLFIKCH.FNDPOPNPFMI = GGHFHIGOFDC;
		ACMHOLFIKCH.PLPAJEHLGFB = BALMCCKHLNI;
		PAJDPFEBHHI.FNDPOPNPFMI = JOFFMEDKELF;
		PAJDPFEBHHI.PLPAJEHLGFB = BANIFDCHNOP;
	}

	private void OKFFKBBMAJF()
	{
		NFOKCHOEMOB.Clear();
		foreach (FPBCEDOHOLD item in Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Item))
		{
			if (item.IICDABKOBMN != 0)
			{
				NFOKCHOEMOB.Add(item);
			}
		}
		PMHDAKIDOOC = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Skill, IFJEAGDBLID: false, FBNDDLMEIIE: true);
		NFOKCHOEMOB.Sort((FPBCEDOHOLD a, FPBCEDOHOLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		});
		PMHDAKIDOOC.Sort((FPBCEDOHOLD a, FPBCEDOHOLD b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		});
		JMCNJAKMFHE.Clear();
		if (NFOKCHOEMOB.Count > 0)
		{
			JMCNJAKMFHE.Add(LCBLEONIMMM.Item);
		}
		if (PMHDAKIDOOC.Count > 0)
		{
			JMCNJAKMFHE.Add(LCBLEONIMMM.Skill);
		}
	}
}
