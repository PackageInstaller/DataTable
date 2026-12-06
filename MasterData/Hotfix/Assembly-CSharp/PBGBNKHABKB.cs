using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

[Obsolete]
public class PBGBNKHABKB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LMAIIFAKIDH LJNJDFJIAPE;

	private Dictionary<uint, AODFIJKINIM> GGOMDEAHBIE = new Dictionary<uint, AODFIJKINIM>();

	private List<LMAIIFAKIDH.CAIGMFBNPEB> PFNIIHLHKGG = new List<LMAIIFAKIDH.CAIGMFBNPEB>
	{
		LMAIIFAKIDH.CAIGMFBNPEB.None,
		LMAIIFAKIDH.CAIGMFBNPEB.Normal,
		LMAIIFAKIDH.CAIGMFBNPEB.Special,
		LMAIIFAKIDH.CAIGMFBNPEB.Rare
	};

	private List<ADMEPPGFGHI> MCPKMOPBJFD = new List<ADMEPPGFGHI>();

	private Dictionary<LMAIIFAKIDH.CAIGMFBNPEB, List<AODFIJKINIM>> CKAELMDCDCK = new Dictionary<LMAIIFAKIDH.CAIGMFBNPEB, List<AODFIJKINIM>>();

	private LMAIIFAKIDH.CAIGMFBNPEB DEAJIIKBOOI;

	private AODFIJKINIM EMDFAMJIPAB;

	private List<AODFIJKINIM> FJOHPIHLBFG = new List<AODFIJKINIM>();

	private Dictionary<int, OPABPFPOHOF> FAMCMACLNGI = new Dictionary<int, OPABPFPOHOF>();

	private uint LBGFHOPHMBE;

	private ELFHGMIKNKC OCJFAKDDALN;

	private DEBDEJBLFDG OMCBLBPEOBP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MOOGNJGIHMB;

	private Text BNNBJPEJLJI;

	private Text DDBKJDKHJNM;

	private Text MAIHCCFHCJL;

	private Text JLANDIPLNBF;

	private Text PMJNMNCODMF;

	private Text KBFDDAAHFMG;

	private Button DFKHKPJCBEP;

	private GFButton BKNKOEJNIGO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild JHCNDPNOPLN;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform EJEEAHBHJKC;

	private RectTransform JEEKEMCJJEK;

	private Text PCGBIFIJDPB;

	private Image DMNNIMIGJCL;

	private Image OPENJCCIEGP;

	private Image JLAOPHIJGLJ;

	private TextImgColorList KEJFGKNBOPB;

	private RectTransform BDNNIHPCGCM;

	private RectTransform HPFNONJNHMK;

	private RectTransform NLBHANFIGKJ;

	private Animator KNLOEPNJDIK;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void IALIAPDLNJJ()
	{
		if (EMDFAMJIPAB == null)
		{
			LoggerHelper.Error("KittyCafe Handbook Dialog RefreshKittyCafeCatName mCurKittyCafeCatData == null");
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (OCJFAKDDALN != null)
		{
			OCJFAKDDALN.OFCHJEBIIKP();
		}
		OCJFAKDDALN = null;
		if (OMCBLBPEOBP != null)
		{
			OMCBLBPEOBP.GCOIBHGFMOC();
		}
		OMCBLBPEOBP = null;
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		LJNJDFJIAPE = null;
		PFNIIHLHKGG.Clear();
		MCPKMOPBJFD.Clear();
		CKAELMDCDCK.Clear();
		DEAJIIKBOOI = LMAIIFAKIDH.CAIGMFBNPEB.None;
		EMDFAMJIPAB = null;
		FJOHPIHLBFG.Clear();
		FAMCMACLNGI.Clear();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MOOGNJGIHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Version");
		BNNBJPEJLJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTipsText");
		DDBKJDKHJNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftTipsNum");
		MAIHCCFHCJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CatName");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		KBFDDAAHFMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarInfo");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		BKNKOEJNIGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RightTopClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JHCNDPNOPLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_Tab");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		EJEEAHBHJKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MiddleContentEmpty");
		JEEKEMCJJEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MiddleContent");
		PCGBIFIJDPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextEmpty");
		DMNNIMIGJCL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChatCatQualityDeco1");
		OPENJCCIEGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChatCatQualityColor ");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		KEJFGKNBOPB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_QualityDeco1");
		BDNNIHPCGCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCatInfo");
		HPFNONJNHMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrText");
		NLBHANFIGKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cat");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void GOFBMILLAFM()
	{
		if (EMDFAMJIPAB == null)
		{
			LoggerHelper.Error("KittyCafe Handbook Dialog RefreshAvatarInfo mCurKittyCafeCatData == null");
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(BKNKOEJNIGO).onClick = PMFPKGHKKNI;
	}

	private void DNCPMAOKPIB()
	{
		LJNJDFJIAPE = Singleton<LMAIIFAKIDH>.Instance;
		GGOMDEAHBIE = LJNJDFJIAPE.PFCIHPPDEOL;
		foreach (AODFIJKINIM item in LJNJDFJIAPE.PICIEEPDBKE)
		{
			LMAIIFAKIDH.CAIGMFBNPEB cAIGMFBNPEB = (LMAIIFAKIDH.CAIGMFBNPEB)item.NCDOFJMKNEO.LPJIPKBBGEL;
			if (PFNIIHLHKGG.Contains(cAIGMFBNPEB))
			{
				if (!CKAELMDCDCK.ContainsKey(cAIGMFBNPEB))
				{
					CKAELMDCDCK.set_Item(cAIGMFBNPEB, new List<AODFIJKINIM>());
				}
				CKAELMDCDCK.get_Item(cAIGMFBNPEB).Add(item);
			}
			if (!CKAELMDCDCK.ContainsKey(LMAIIFAKIDH.CAIGMFBNPEB.None))
			{
				CKAELMDCDCK.set_Item(LMAIIFAKIDH.CAIGMFBNPEB.None, new List<AODFIJKINIM>());
			}
			CKAELMDCDCK.get_Item(LMAIIFAKIDH.CAIGMFBNPEB.None).Add(item);
		}
	}

	private void FONAHDOMDDK(bool EALDBFHACFG)
	{
		EJEEAHBHJKC.KJKHOEOBEPE(EALDBFHACFG);
		JEEKEMCJJEK.KJKHOEOBEPE(!EALDBFHACFG);
	}

	private void MKCFHKPGFEI()
	{
		BNNBJPEJLJI.text = LKPKEOCIFAI.FJHELPGOLFH(275060).EIMFKKINHMG.EFBNCCHMFCE;
		int num = 0;
		if (DEAJIIKBOOI == LMAIIFAKIDH.CAIGMFBNPEB.None)
		{
			num = Singleton<LMAIIFAKIDH>.Instance.BNAAJIMDNFG;
		}
		else if (DEAJIIKBOOI == LMAIIFAKIDH.CAIGMFBNPEB.Normal)
		{
			num = Singleton<LMAIIFAKIDH>.Instance.CAEDGJFHPHH;
		}
		else if (DEAJIIKBOOI == LMAIIFAKIDH.CAIGMFBNPEB.Special)
		{
			num = Singleton<LMAIIFAKIDH>.Instance.ILCJHCFEJDK;
		}
		else if (DEAJIIKBOOI == LMAIIFAKIDH.CAIGMFBNPEB.Rare)
		{
			num = Singleton<LMAIIFAKIDH>.Instance.PONGDOOOEPN;
		}
		DDBKJDKHJNM.text = $"{FJOHPIHLBFG.Count}/{num}";
	}

	private void GOABJFGMGLL()
	{
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	private void JDBIJPBPDBN()
	{
		if (EMDFAMJIPAB == null)
		{
			LoggerHelper.Error("KittyCafe Handbook Dialog RefreshKittyCafeCatInfo mCurKittyCafeCatData == null");
		}
		else
		{
			JLANDIPLNBF.text = JPKBLHJDOAI.MEKONCAOKFG(EMDFAMJIPAB.NCDOFJMKNEO.NPJOLLGPCEH);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EAIELJDFLDI();
	}

	private void OKMJELLMMKN()
	{
		if (EMDFAMJIPAB == null)
		{
			LoggerHelper.Error("KittyCafe Handbook Dialog RefreshQualityColor mCurKittyCafeCatData == null");
			return;
		}
		JIJPKODOOEP.ABJHFFNICFB(DMNNIMIGJCL, KEJFGKNBOPB, (LMAIIFAKIDH.CAIGMFBNPEB)EMDFAMJIPAB.NCDOFJMKNEO.LPJIPKBBGEL);
		JIJPKODOOEP.IPPHEICEFJM(OPENJCCIEGP, (LMAIIFAKIDH.CAIGMFBNPEB)EMDFAMJIPAB.NCDOFJMKNEO.LPJIPKBBGEL);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FHKFDHKPFFL()
	{
		OKMJELLMMKN();
		KEEFAEJACEJ();
		IALIAPDLNJJ();
		JDBIJPBPDBN();
		GOFBMILLAFM();
	}

	private void DAIMOLCHOCF()
	{
		MKCFHKPGFEI();
		if (FJOHPIHLBFG.Count == 0)
		{
			CMKMNMPAKDE.NBMOCKPCHGI();
			FAMCMACLNGI.Clear();
		}
		else
		{
			CMKMNMPAKDE.NDHGHLJMJKB = FJOHPIHLBFG.Count;
			CMKMNMPAKDE.CHHMMJAGMHA();
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		FONAHDOMDDK(FJOHPIHLBFG.Count == 0);
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FJOHPIHLBFG.Count)
		{
			_ = OIAPNLFMIFI.DMLAAAJAFLL is OPABPFPOHOF;
		}
	}

	private void KEEFAEJACEJ()
	{
		if (EMDFAMJIPAB == null)
		{
			LoggerHelper.Error("KittyCafe Handbook Dialog RefreshKittyCafeCatImg mCurKittyCafeCatData == null");
			return;
		}
		_ = EMDFAMJIPAB.ODOOGKNMLHD;
		if (OMCBLBPEOBP != null)
		{
			OMCBLBPEOBP.GCOIBHGFMOC();
			OMCBLBPEOBP = null;
		}
		OMCBLBPEOBP = JIJPKODOOEP.BDJFCGOGBHO(EMDFAMJIPAB.ODOOGKNMLHD, NLBHANFIGKJ);
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new OPABPFPOHOF(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public PBGBNKHABKB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNCPMAOKPIB();
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
	}

	private void BOMPKJHKHGB()
	{
	}
}
