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

public class OFAPENHNKFF : DODPENOBKGN
{
	private int PMPJKKDOLDE;

	private List<CODCDHCNLGE> NACFBFJIPIC = new List<CODCDHCNLGE>();

	private List<Transform> IEDOABCNFFE = new List<Transform>();

	private List<NNEPKCPFIJJ> JFHEOKJIKHN = new List<NNEPKCPFIJJ>();

	private GKOIOCCLJFK GMHFIJFNMFF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Button CLGCPGOHAND;

	private GFButton JPEEFKIHBGL;

	private GFButton OEGOMHBHPMI;

	private SuperGridScrollerController CMKMNMPAKDE;

	private GFButton LBALFLMDNEJ;

	private ScrollListChild KAJIADBBMCL;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private ScrollListChild CEIPFGDAMAD;

	private Animator KNLOEPNJDIK;

	private Button FBNGMNDNMDL;

	private RectTransform FBPPKEACGKM;

	private Button LFABMFGHCCP;

	private Button BLIDOLIAKDA;

	private Button GCFAHEKOLPA;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private RectTransform BAAOGGDMGEA;

	private RectTransform MIFFBPIFCIB;

	private ScrollListChild AOGDPBKHKLH;

	private GFButton FBHCEEKDOJG;

	private ScrollListChild FMFIOOOADGL;

	private GFButton EHHCDDFNJNL;

	private GFButton DNNONOAMHKF;

	private RectTransform KPBEGEEADJI;

	[CompilerGenerated]
	private void GAMHOHOOAHM(GameObject BPHHALPPCME)
	{
		JFPKHFBJOAI(GNNMPHMIFFF: true);
	}

	public override void CPJBEGADIPP()
	{
		CMKMNMPAKDE.FFBODONHIOJ();
		GAPBBEOBNKF.text = "Lv." + Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		KPBEGEEADJI.KJKHOEOBEPE(Singleton<CHBCOICEBKF>.Instance.AIFENDEHCOM());
		GMHFIJFNMFF.PKBKGFGNFBL(KNAJHLIHOKB);
		foreach (CODCDHCNLGE item in NACFBFJIPIC)
		{
			item.JFGGCJKOGFD(PJNMDOBGOEN);
		}
		EHHCDDFNJNL.interactable = PJNMDOBGOEN != Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB;
		for (int i = 1; i <= 3; i++)
		{
			JFHEOKJIKHN.get_Item(i - 1).PKBKGFGNFBL(i, KNAJHLIHOKB.FIIBMIKDFLK[i - 1]);
		}
	}

	public override void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void OJNFDMJOOEF(GameObject BPHHALPPCME)
	{
		MCIEBGCODHC.CLHPKCEFGDK(FCBGDDIAMML.ONOMAMFCGBM);
	}

	public void DHACNMNPNKD(int LIIAEDJDEMG)
	{
		PMPJKKDOLDE = LIIAEDJDEMG;
		JGBCBIELGPC jGBCBIELGPC = KNAJHLIHOKB.GBAGPFHFPKB(LIIAEDJDEMG).INPCDELNIBI();
		if (jGBCBIELGPC != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(jGBCBIELGPC.NKJEENJHGMG);
			BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(jGBCBIELGPC.JNKJGPLPKNN);
		}
		int num = 0;
		foreach (EIMCGCHFEJM item in KNAJHLIHOKB.OABOLLJOILE)
		{
			if (item.HMLOCELPAKD != 0)
			{
				num++;
			}
		}
		CEIPFGDAMAD.KJKHOEOBEPE(num > 1);
		for (int i = 1; i <= 3; i++)
		{
			EIMCGCHFEJM eIMCGCHFEJM = KNAJHLIHOKB.GBAGPFHFPKB(i);
			Transform transform = IEDOABCNFFE.get_Item(i - 1);
			transform.KJKHOEOBEPE((eIMCGCHFEJM != null) & (eIMCGCHFEJM.HMLOCELPAKD != 0));
			transform.Find("Trans_ImgCircle").KJKHOEOBEPE(PMPJKKDOLDE == i);
		}
		NCICKHMMJKO();
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as CLBCNBIOMEG).OHFJMCBNFPN(AJHOHMNKFJH + 1, AJHOHMNKFJH + 1 == PJNMDOBGOEN);
	}

	private void BFHCPLDPELO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CPJBEGADIPP();
	}

	public void MODKHCGLMJL(bool FMDHHEJLPML)
	{
		KNLOEPNJDIK.SetBool("Visual", FMDHHEJLPML);
		int num = 0;
		foreach (EIMCGCHFEJM item in KNAJHLIHOKB.OABOLLJOILE)
		{
			if (item.HMLOCELPAKD != 0)
			{
				num++;
			}
		}
		CEIPFGDAMAD.KJKHOEOBEPE(!FMDHHEJLPML && num > 1);
	}

	public override void CADMIGPKNIM()
	{
		KNLOEPNJDIK.SetTrigger("FadeIn_2");
		EIPOHMEKCGC(PJNMDOBGOEN, PKMOINEKCNC: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		JPEEFKIHBGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LvUp");
		OEGOMHBHPMI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Character");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		LBALFLMDNEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrPowerUpAiItem");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		CEIPFGDAMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FBNGMNDNMDL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_TL");
		FBPPKEACGKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpVisual");
		LFABMFGHCCP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_TR");
		BLIDOLIAKDA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_BL");
		GCFAHEKOLPA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ExitVisual_BR");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BAAOGGDMGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTips_Top");
		MIFFBPIFCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTips_Bottom");
		AOGDPBKHKLH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuffList");
		FBHCEEKDOJG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buff");
		FMFIOOOADGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute");
		EHHCDDFNJNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Set");
		DNNONOAMHKF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpAttributeInfo");
		KPBEGEEADJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_LvUp");
	}

	[CompilerGenerated]
	private void LEKMNHNLKLG(GameObject BPHHALPPCME)
	{
		JFPKHFBJOAI(GNNMPHMIFFF: false);
	}

	public void NCICKHMMJKO()
	{
		EIMCGCHFEJM eIMCGCHFEJM = KNAJHLIHOKB.GBAGPFHFPKB(PMPJKKDOLDE);
		JGBCBIELGPC jGBCBIELGPC = eIMCGCHFEJM.INPCDELNIBI();
		if (jGBCBIELGPC != null)
		{
			Singleton<KPAPOJAFCEN>.Instance.KHMJPPBGPMK(eIMCGCHFEJM.HMLOCELPAKD);
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.KHMJPPBGPMK(0u);
		}
		if (Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
		{
			PJOKPBJCEIJ.AGLCFCFLHEA(jGBCBIELGPC != null);
		}
	}

	private void OEBEDECKGLO(GameObject PJIBLJBPEAO)
	{
		Singleton<CHBCOICEBKF>.Instance.EJNCHMMPFMB((uint)PJNMDOBGOEN);
	}

	public override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29103u, BFHCPLDPELO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(31003u, AFMCODKAMOF);
	}

	public OFAPENHNKFF(Transform IIHMKDNGOAA, FCBGDDIAMML DHPPGIAJIIB)
		: base(IIHMKDNGOAA, DHPPGIAJIIB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (PPDKKLPAAIC)
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportLevelDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(JPEEFKIHBGL).onClick = (GameObject o) =>
		{
			uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
			uint num2 = LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL;
			if (hKCFDGJBEHK >= num2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(823042));
			}
			else if (hKCFDGJBEHK == 0)
			{
				LoggerHelper.Error("当前支援等级为0，无法升级");
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportLvUpDialog);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(LBALFLMDNEJ).onClick = (GameObject o) =>
		{
		};
		MHCKECCEIAH.DCCGIKDBLPO(OEGOMHBHPMI).onClick = (GameObject o) =>
		{
			PJOKPBJCEIJ.AGLCFCFLHEA();
			PJOKPBJCEIJ.MGJHPBMEPGL = true;
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LAHMFOBEOJH>(LODPNJFOIBN.UIChrPowerUpPanelV3) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrSupportMainPanel);
			}
			else
			{
				PKEMFFJHEPD lCHDHKPOFMB = new PKEMFFJHEPD
				{
					NDEHCNHCAEP = (Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG != 0)
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrPowerUpPanelV3, lCHDHKPOFMB);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = (GameObject BPHHALPPCME) =>
		{
			JFPKHFBJOAI(GNNMPHMIFFF: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EHHCDDFNJNL).onClick = OEBEDECKGLO;
		MHCKECCEIAH.DCCGIKDBLPO(DNNONOAMHKF).onClick = (GameObject BPHHALPPCME) =>
		{
			MCIEBGCODHC.CLHPKCEFGDK(FCBGDDIAMML.ONOMAMFCGBM);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = (GameObject BPHHALPPCME) =>
		{
			JFPKHFBJOAI(GNNMPHMIFFF: true);
		};
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		CMKMNMPAKDE.NDHGHLJMJKB = (int)LKPKEOCIFAI.DCFFKEDABGN.HJEIEMAONMA;
		for (int num = 1; num <= 3; num++)
		{
			NACFBFJIPIC.Add(new CODCDHCNLGE(KAJIADBBMCL.GHHMGPGKEBD(), num, this));
			IEDOABCNFFE.Add(CEIPFGDAMAD.GHHMGPGKEBD());
			JFHEOKJIKHN.Add(new NNEPKCPFIJJ(AOGDPBKHKLH.GHHMGPGKEBD()));
		}
		GMHFIJFNMFF = new GKOIOCCLJFK(FMFIOOOADGL.GHHMGPGKEBD());
		if (MCIEBGCODHC.DKGDABDJMHG != 0)
		{
			EIPOHMEKCGC(MCIEBGCODHC.DKGDABDJMHG, PKMOINEKCNC: true);
			MCIEBGCODHC.DKGDABDJMHG = 0;
		}
		else
		{
			EIPOHMEKCGC((int)Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB, PKMOINEKCNC: true);
		}
		FBNGMNDNMDL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		LFABMFGHCCP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLIDOLIAKDA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCFAHEKOLPA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(FBNGMNDNMDL.gameObject).onClick = OBIFJHGKINJ;
		MHCKECCEIAH.DCCGIKDBLPO(LFABMFGHCCP.gameObject).onClick = OBIFJHGKINJ;
		MHCKECCEIAH.DCCGIKDBLPO(BLIDOLIAKDA.gameObject).onClick = OBIFJHGKINJ;
		MHCKECCEIAH.DCCGIKDBLPO(GCFAHEKOLPA.gameObject).onClick = OBIFJHGKINJ;
		MHCKECCEIAH.DCCGIKDBLPO(FBHCEEKDOJG.gameObject).onClick = LFLOKFMOHOK;
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, BFHCPLDPELO);
		Singleton<MessageSystemEx>.Instance.AddListener(31003u, AFMCODKAMOF);
	}

	public override void HEKGDJBHLCE()
	{
		EIPOHMEKCGC(PJNMDOBGOEN, PKMOINEKCNC: true, PMPJKKDOLDE);
	}

	public void EIPOHMEKCGC(int IHCHOJFOAAJ, bool PKMOINEKCNC = false, int ONGAKDPNHLO = 1)
	{
		if (IHCHOJFOAAJ < 1)
		{
			IHCHOJFOAAJ = 1;
		}
		if (!PKMOINEKCNC)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		MCIEBGCODHC.EIPOHMEKCGC(IHCHOJFOAAJ);
		CPJBEGADIPP();
		for (int i = 1; i <= 3; i++)
		{
			if (KNAJHLIHOKB.GBAGPFHFPKB(i).HMLOCELPAKD != 0)
			{
				DHACNMNPNKD(i);
				return;
			}
		}
		DHACNMNPNKD(ONGAKDPNHLO);
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		CLBCNBIOMEG iMBDBDFDNLH = new CLBCNBIOMEG(BPNAMLNEDMJ.transform, this);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void AFMCODKAMOF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is int num)
		{
			FBNGMNDNMDL.transform.parent.KJKHOEOBEPE(num == 0);
			LFABMFGHCCP.transform.parent.KJKHOEOBEPE(num == 1);
			BLIDOLIAKDA.transform.parent.KJKHOEOBEPE(num == -1);
			GCFAHEKOLPA.transform.parent.KJKHOEOBEPE(num == 2);
			BAAOGGDMGEA.KJKHOEOBEPE(num == 0);
			MIFFBPIFCIB.KJKHOEOBEPE(num == 2);
		}
	}

	private void JFPKHFBJOAI(bool GNNMPHMIFFF)
	{
		int num = PMPJKKDOLDE;
		for (uint num2 = 1u; num2 <= 3; num2++)
		{
			if (GNNMPHMIFFF)
			{
				num++;
				if (num > 3)
				{
					num = 1;
				}
			}
			else
			{
				num--;
				if (num < 1)
				{
					num = 3;
				}
			}
			if (KNAJHLIHOKB.GBAGPFHFPKB(num).HMLOCELPAKD != 0)
			{
				break;
			}
		}
		DHACNMNPNKD(num);
	}

	private void LFLOKFMOHOK(GameObject PJIBLJBPEAO)
	{
		DJLEIPHCHGC.FIAPOPPKJMH fIAPOPPKJMH = new DJLEIPHCHGC.FIAPOPPKJMH();
		fIAPOPPKJMH.JONOLPJOCKG = PJNMDOBGOEN;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportModuleEffectDialog, fIAPOPPKJMH);
	}

	public override void NKOFBAOLNLH(bool AMPAPIMMJND = true)
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		if (AMPAPIMMJND)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	private void OBIFJHGKINJ(GameObject PJIBLJBPEAO)
	{
		MCIEBGCODHC.OJGBGBJAKBO(DOPNDNCHIAB: false);
	}
}
