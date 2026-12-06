using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UI.GFUIHelper;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEFHOCFMNHB : KKHHKPCKKKO
{
	public enum ALPHIDMGPNG
	{
		LevelUp = 2,
		Break = 1
	}

	private class BFPBIPDCDGO
	{
		public DOJMNCEFIOO BMCAEFMBOKO;

		public int IMBDBDFDNLH;

		public BFPBIPDCDGO()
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
	private sealed class NMHNDNGDBJB
	{
		public FEFHOCFMNHB _003C_003E4__this;

		public CCLIEPEBJPB data;

		public IBBDIFOJNDG item;

		public NMHNDNGDBJB()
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

		internal void BICOMKGPMGH(IBBDIFOJNDG tempItem)
		{
			_003C_003E4__this.GIHMMLNNCLB(tempItem);
			data.JDODPBDCOLM();
			item.MAIFJPCNBGP();
		}
	}

	[CompilerGenerated]
	private sealed class AEGNHNIHHAN
	{
		public List<uint> unlockAllWeaponSkin;

		public List<uint> unlockAllWeaponPartsSkin;

		public AEGNHNIHHAN()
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

		internal void IHGNICBFMHI()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				PDOCNHDPILG.LCJDKNCDOIF();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			foreach (uint item in unlockAllWeaponSkin)
			{
				Singleton<KOBBPNOHLFJ>.Instance.NKFDLMIPAPL(60, item);
			}
			foreach (uint item2 in unlockAllWeaponPartsSkin)
			{
				Singleton<KOBBPNOHLFJ>.Instance.NKFDLMIPAPL(61, item2);
			}
		}

		internal void NIHAOMJNPPC(int no)
		{
			if (no == -1000001)
			{
				IHGNICBFMHI();
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BDKFMHKMCGI
	{
		public CCLIEPEBJPB tmpWeaponCmdData;

		public FEFHOCFMNHB _003C_003E4__this;

		internal void FOJMCMEDPHK(int no)
		{
			if (no == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(29005u, tmpWeaponCmdData.IHCHOJFOAAJ);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220013));
				_003C_003E4__this.GCJKPDLBMCJ = tmpWeaponCmdData;
				_003C_003E4__this.BKAECLFLKLE = _003C_003E4__this.GCJKPDLBMCJ;
				_003C_003E4__this.HFFBNOLPGEK = _003C_003E4__this.PJLNDMCDEPD.HFFBNOLPGEK;
				_003C_003E4__this.MNHKFDMHIIM(HAGLNLAFGNA: false);
				_003C_003E4__this.HGPHAOJIIHC();
				_003C_003E4__this.PJLNDMCDEPD.HGPHAOJIIHC();
			}
		}

		public BDKFMHKMCGI()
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

	private Transform ENLHMKDOGFD;

	private Transform DHHILJEOHCK;

	private Transform HHHJDFMIFAK;

	private Animator OOHIMLEABNC;

	private EOICOPLMKAL HFFBNOLPGEK;

	private CCLIEPEBJPB GCJKPDLBMCJ;

	private CCLIEPEBJPB BKAECLFLKLE;

	private ComScreenItemV2Weapon CDFCFBLEBHA;

	private List<CCLIEPEBJPB> LKFDPPBGDAJ;

	private IBBDIFOJNDG ECPBKMAGGCB;

	private ulong HLPBONCLEGL;

	private ICGBLIANLLB[] PPDPBEMKKEM;

	private OIJFLKHENML OEDJAIAEONJ;

	private bool CMIEEJGMNJK;

	private MLKDHFOFLBM KBAPEPIEDBA;

	private bool FHBNAJACMLP;

	private NBFKGCFMLCC OOJCGDLBINL;

	private static readonly int ELIOHCMPBOF = Animator.StringToHash("Activated");

	private static readonly int OBIJECNIPDF = Animator.StringToHash("UnLock");

	private static readonly int ECFJNJHLJDG = Animator.StringToHash("Max");

	private bool GDDLLLENJJD;

	private bool LMFCHNAFICL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KLDJONFHKHM;

	private Text CJCHBGKAHCO;

	private Text JHLCGCEPODD;

	private Text MOEDAPCIJMG;

	private Text GAPBBEOBNKF;

	private Text PGNJGOFEKHH;

	private Text DCLHIBHKHKB;

	private Button APGAMIJCDHE;

	private GFButton PFICCGLGOPF;

	private GFButton EPICHPGAKMI;

	private GFButton FFMKONOGMHJ;

	private GFButton CLGCPGOHAND;

	private RectTransform NCCBJAOMJCD;

	private VirtualListEx DKJOPLEGCKK;

	private Button KKFJMLGGOOA;

	private RectTransform HCCCMKBBEIF;

	private Component HBFMDOOEKPE;

	private ScrollListChild ACKGBOCDCHD;

	private ScrollListChild NMKFKGLGIKF;

	private ScrollListChild DCGJNOPGCJM;

	private ScrollListChild CFGEKLEHOEE;

	private ScrollListChild IBGFDLMMOKL;

	private ScrollListChild OAGFEIGMPDK;

	private ScrollListChild ECPCOGMFEPE;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform ENLIPIHDHIJ;

	private RectTransform DBGLPEOJMHL;

	private Image MFKJAPBBBAB;

	private Image KNGEOLAIADA;

	private RectTransform JKGFPEAMHJH;

	private RectTransform OKECPCAHFLI;

	private UIRichText BBCOIGJDEBN;

	private RectTransform IPHGKJCPDCG;

	private RectTransform BCEBKKHGGBI;

	private TextFit GEAMLDDKMNK;

	private RectTransform NIJKCOOEHPG;

	private Button OMBLGEKENFA;

	private Animator AAKJJDACNLE;

	private RectTransform EMJCEIGHEIC;

	private Text NDPOHCPBDGA;

	private Text GCOAFIOCDJL;

	private CanvasGroup HHHAAFDLCKN;

	private Button NHIOLPAIFAK;

	private RectTransform HFIFOOHKIBM;

	private RectTransform GKEIJFNNIFH;

	private GFUIGroupList AFFPIFCNLGC;

	private GFButton CICABAIFFLL;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private GFToggle JGGBHJDECLM;

	private RectTransform LGEIHEPDMPC;

	private RectTransform NEMJEOIEOEM;

	private RectTransform ICFLGONHGME;

	private RectTransform DDAGDFALJDF;

	private RectTransform GHFMNGFIIOB;

	private RectTransform MOBNIPFLKHO;

	private RectTransform GAGNHKEMNMF;

	private Button HHLCCPMCHCB;

	private RectTransform PLIJHNIDNOC;

	private Animator GCFAHDEIKIC;

	private Image GCLAMIDCKEG;

	private Button GDAFPBPJKPG;

	private RectTransform NGAHDLCHJLE;

	private Text AODPFAINAII;

	private Text FHEABBCJPOI;

	private Animator JEPBCANDBBK;

	private Button INEGNHDAGEO;

	private Button EDAKICKLOJO;

	private GFButton HJDEIHOPEOH;

	private GFButton KNNFLHFAMDG;

	private RectTransform FNPCPCAIDHE;

	private Image FOBCCEGPHCE;

	private Text BGCLGDJBMIA;

	private GFButton IBPENNDOBCK;

	private GFButton DOLAENLDHNI;

	private RectTransform PCKKNCLGJHH;

	private Animator JBOMLKHDOAA;

	private RectTransform CIKEGCKNNMO;

	private Button IIMCGBNFLJL;

	private UIGray KPNDBDICPJO;

	private Image BAHGPDGFCIJ;

	private Text IPOOHBEJENE;

	private Button AOFKAKGAFJD;

	private HIDInputBindPage OLCBAKDJLPD;

	private HIDInputBindPage BKAHMHJOPPJ;

	private GFPSNavigableGrid JGDPDDAPENP;

	private RectTransform EGMFPKKIBJF;

	private RectTransform ENFGAFKHIGH;

	private void IMGHLAAAHKD()
	{
		if (PJLNDMCDEPD.EDAIHHBPMAL == KCDMAMEOMKH.BELKMBONICL.GachaPreview)
		{
			return;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(KKFJMLGGOOA.transform.parent.gameObject, JLDANEKNAAH: true);
		if (HFFBNOLPGEK == null)
		{
			NIJKCOOEHPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(KKFJMLGGOOA, JLDANEKNAAH: false);
		}
		else
		{
			bool flag = HFFBNOLPGEK.HOHEFNPLCLH == BKAECLFLKLE.IHCHOJFOAAJ;
			NIJKCOOEHPG.KJKHOEOBEPE(flag);
			HNPDKPBBNJF.EJIOKCJNFOL(KKFJMLGGOOA, !flag);
		}
		NGAHDLCHJLE.gameObject.SetActive(!CMIEEJGMNJK);
		if (!CMIEEJGMNJK)
		{
			if (KBAPEPIEDBA == null)
			{
				KBAPEPIEDBA = Singleton<AccountNetCmdHandler>.Instance.FEEPAFNLGHL(PIMBOIHDNAI.WeaponManage);
			}
			string text = MHCKECCEIAH.HIGIFJNJEGD(KBAPEPIEDBA);
			AODPFAINAII.text = text;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(FFMKONOGMHJ.gameObject, PJLNDMCDEPD.PIDNNPAJLMD);
		PJLNDMCDEPD.LCHFFIHBICE(PJLNDMCDEPD.PIDNNPAJLMD && !FHBNAJACMLP);
		OJFCEPEEJFE();
		bool flag2 = !BKAECLFLKLE.ANDKGHBJPCN;
		bool flag3 = !BKAECLFLKLE.MLMAPHNLEBE;
		EDAKICKLOJO.NPHPGCCJMMO(flag2);
		INEGNHDAGEO.interactable = flag3;
		if (flag2 | flag3)
		{
			bool flag4 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.WeaponUpgrade);
			bool jLDANEKNAAH = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.WeaponClass);
			HNPDKPBBNJF.EJIOKCJNFOL(EDAKICKLOJO.transform.parent.gameObject, jLDANEKNAAH);
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO.transform.parent.gameObject, flag3 & flag4);
			}
			else
			{
				HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO.transform.parent.gameObject, flag4);
			}
			FNPCPCAIDHE.gameObject.SetActive(value: false);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EDAKICKLOJO.transform.parent.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO.transform.parent.gameObject, JLDANEKNAAH: false);
			FNPCPCAIDHE.gameObject.SetActive(value: true);
		}
	}

	private void AAKJDJLOPIH()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSpecialEffectDialog, BKAECLFLKLE);
	}

	public override void FJCKNDEFDKB(bool JMIBAFKJDJF)
	{
		base.FJCKNDEFDKB(JMIBAFKJDJF);
		if (JMIBAFKJDJF)
		{
			BOALHPBAPIK();
			return;
		}
		KOHOOBALENF.EIAALJAAIPM();
		HLPBONCLEGL = 0uL;
		if (HFFBNOLPGEK != null && LKFDPPBGDAJ != null)
		{
			HFFBNOLPGEK.LANJBONMIKL(LKFDPPBGDAJ);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		CJCHBGKAHCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponType");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		APGAMIJCDHE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TouchPad");
		PFICCGLGOPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exclusive");
		EPICHPGAKMI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialEffect");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		NCCBJAOMJCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_BtnPowerUp");
		DKJOPLEGCKK = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_GrpList");
		KKFJMLGGOOA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReplace");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HBFMDOOEKPE = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_RedPoint1");
		ACKGBOCDCHD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts1");
		NMKFKGLGIKF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts2");
		DCGJNOPGCJM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts3");
		CFGEKLEHOEE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts4");
		IBGFDLMMOKL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts5");
		OAGFEIGMPDK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts6");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		ENLIPIHDHIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Visual");
		DBGLPEOJMHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponList");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		OKECPCAHFLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkill");
		BBCOIGJDEBN = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mTextFit_Describe");
		IPHGKJCPDCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrWeaponOverviewItem");
		BCEBKKHGGBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Polarity");
		GEAMLDDKMNK = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Describe1");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		AAKJJDACNLE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrWeaponOverviewItem");
		EMJCEIGHEIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BreakLv");
		NDPOHCPBDGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponQuality");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		HHHAAFDLCKN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ChrWeaponOverviewItem");
		NHIOLPAIFAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Mix");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		GKEIJFNNIFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeItem1");
		AFFPIFCNLGC = EBPOFLJGDIC.GMBACJEEACH<GFUIGroupList>("mGFUIGroupList_Overview");
		CICABAIFFLL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LevelUpConsume");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JGGBHJDECLM = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Contrast");
		LGEIHEPDMPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Compare");
		NEMJEOIEOEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowSel");
		ICFLGONHGME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Setted");
		DDAGDFALJDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvOpen");
		GHFMNGFIIOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BPToGet");
		MOBNIPFLKHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BpLocked");
		GAGNHKEMNMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BPHasReceied");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		PLIJHNIDNOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BpRoot");
		GCFAHDEIKIC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Exclusive");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		AODPFAINAII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockedName");
		FHEABBCJPOI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Toggle");
		JEPBCANDBBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Compare");
		INEGNHDAGEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PowerUp");
		EDAKICKLOJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Break");
		HJDEIHOPEOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCantLvUp");
		KNNFLHFAMDG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCantBreak");
		FNPCPCAIDHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CultivateFullLv");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		BGCLGDJBMIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponWeakpoint");
		IBPENNDOBCK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Specific");
		DOLAENLDHNI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeaponSkinChange");
		PCKKNCLGJHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_WeaponSkinRedPoint");
		JBOMLKHDOAA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_WeaponSkinChange");
		CIKEGCKNNMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkinIcon");
		IIMCGBNFLJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_WeaponRecommend");
		KPNDBDICPJO = EBPOFLJGDIC.GMBACJEEACH<UIGray>("mUIGray_Exclusive");
		BAHGPDGFCIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avator");
		IPOOHBEJENE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameExclusive");
		AOFKAKGAFJD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GachaMaxLvSwitch");
		OLCBAKDJLPD = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mBindPage_Overview");
		BKAHMHJOPPJ = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mBindPage_WeaponList");
		JGDPDDAPENP = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mNavGrid_WeaponList");
		EGMFPKKIBJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsBindRoot");
		ENFGAFKHIGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityReset");
	}

	[CompilerGenerated]
	private void LDIONFNNPKO()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: false);
	}

	public override void PDNCHHDFOHC(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		BKAECLFLKLE = (this.GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.NJBJFGMJPPJ(GCJKPDLBMCJ.CMJCEJMNODO, LMFCHNAFICL));
		DDGPFCOPLBM();
		EBEKANKLNIF();
		OLDDPPFABDO();
	}

	public FEFHOCFMNHB(Transform IIHMKDNGOAA, KCDMAMEOMKH PJLNDMCDEPD)
		: base(IIHMKDNGOAA, PJLNDMCDEPD)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IAFDIEKFGKO();
	}

	private void OJFCEPEEJFE()
	{
		PJLNDMCDEPD.AGGPLIJGEEJ((PJLNDMCDEPD.PIDNNPAJLMD && !FHBNAJACMLP && Singleton<JPNCPBHPNLA>.Instance.GNMALOHMGEH()) || PJLNDMCDEPD.KNJHLACGNEB != null);
	}

	[CompilerGenerated]
	private void HGEEJJANNNH(GameObject PJIBLJBPEAO)
	{
		DOBIJNPKJAH();
	}

	public override void MHEEICBDOEE()
	{
		OOJCGDLBINL.MHEEICBDOEE();
		OOJCGDLBINL = null;
	}

	[CompilerGenerated]
	private void KIGNAKOBJPO()
	{
		JGOIIPPGBON();
	}

	private void NEOFFOAPECC()
	{
		RepeatedField<uint> repeatedField = BKAECLFLKLE.HONDMKDLIFG;
		for (int i = 0; i < 4; i++)
		{
			EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts" + (i + 1)).gameObject.SetActive(value: false);
		}
		if (PJLNDMCDEPD.EDAIHHBPMAL == KCDMAMEOMKH.BELKMBONICL.GachaPreview || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart))
		{
			return;
		}
		PPDPBEMKKEM = new ICGBLIANLLB[4];
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (j < 4)
			{
				ScrollListChild scrollListChild = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpParts" + (j + 1));
				scrollListChild.gameObject.SetActive(value: true);
				Transform transform = null;
				transform = ((scrollListChild.transform.childCount <= 0) ? scrollListChild.GHHMGPGKEBD() : scrollListChild.transform.GetChild(0));
				ICGBLIANLLB iCGBLIANLLB = new ICGBLIANLLB(transform);
				uint eHIPLEEDKKK = BKAECLFLKLE.NPJEHAPJPDG(j);
				PACDLCIAFCK jJMOIGJDDKD = BKAECLFLKLE.JLMDPNLJOCM(j);
				iCGBLIANLLB.AAGFMMFHJIJ(eHIPLEEDKKK);
				iCGBLIANLLB.FOJPKBGKIKO(jJMOIGJDDKD);
				iCGBLIANLLB.EGIIBBHLJFA(HAGLNLAFGNA: false);
				PPDPBEMKKEM[j] = iCGBLIANLLB;
			}
		}
		BCEBKKHGGBI.KJKHOEOBEPE(PJLNDMCDEPD.EDAIHHBPMAL != KCDMAMEOMKH.BELKMBONICL.GachaPreview);
	}

	[CompilerGenerated]
	private void DMBIPIBFIIJ(GameObject PJIBLJBPEAO)
	{
		OHCOGBBGOGM(ALPHIDMGPNG.LevelUp);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HGPHAOJIIHC();
	}

	public void EBEKANKLNIF()
	{
		HOOKCBGHHLC hOOKCBGHHLC = BKAECLFLKLE.AMOOGBFOCCJ;
		OKECPCAHFLI.KJKHOEOBEPE(hOOKCBGHHLC != null);
		if (hOOKCBGHHLC != null)
		{
			MOEDAPCIJMG.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE;
			string text = BKAECLFLKLE.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
			BBCOIGJDEBN.text = text;
			GAPBBEOBNKF.text = KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
		}
		GEAMLDDKMNK.text = BKAECLFLKLE.JKBFIAPPDKF.CBKAMNBKFLA.EFBNCCHMFCE;
	}

	[CompilerGenerated]
	private void IGEJPJEOFDL(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(29005u, GCJKPDLBMCJ.IHCHOJFOAAJ);
		BKAECLFLKLE = GCJKPDLBMCJ;
		if (PJLNDMCDEPD.PIDNNPAJLMD)
		{
			MNHKFDMHIIM(HAGLNLAFGNA: false);
		}
		HGPHAOJIIHC();
	}

	public void GIHMMLNNCLB(IBBDIFOJNDG OIAPNLFMIFI)
	{
		BKAECLFLKLE = OIAPNLFMIFI.GCJKPDLBMCJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(29005u, BKAECLFLKLE.IHCHOJFOAAJ);
		HGPHAOJIIHC();
		if (ECPBKMAGGCB != null)
		{
			ECPBKMAGGCB.DPIGKLLNHHC(HAGLNLAFGNA: false);
		}
		ECPBKMAGGCB = OIAPNLFMIFI;
		ECPBKMAGGCB.DPIGKLLNHHC(HAGLNLAFGNA: true);
		HLPBONCLEGL = ECPBKMAGGCB.GCJKPDLBMCJ.IHCHOJFOAAJ;
	}

	private void LPNBGPMHCLC(bool ECACABAAFDJ)
	{
		GDDLLLENJJD = ECACABAAFDJ;
		if (!ECACABAAFDJ)
		{
			BKAHMHJOPPJ.ILLIIPANEOH();
			OLCBAKDJLPD.JHPBPHNNDNB();
			CDFCFBLEBHA?.EEPHCCGGNCD(DNKBNPIIJHJ: false);
			JGDPDDAPENP.ILLIIPANEOH();
			Singleton<MessageSystemEx>.Instance.SendMessage(29026u, true);
		}
		else
		{
			BKAHMHJOPPJ.JHPBPHNNDNB();
			OLCBAKDJLPD.ILLIIPANEOH();
			JGDPDDAPENP.JHPBPHNNDNB();
			CDFCFBLEBHA?.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(29026u, false);
		}
	}

	private void LFKGJCDLCJH()
	{
		BDKFMHKMCGI CS_0024_003C_003E8__locals13 = new BDKFMHKMCGI();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.tmpWeaponCmdData = BKAECLFLKLE;
		Singleton<KOBBPNOHLFJ>.Instance.GHPCMFOGBIE(CS_0024_003C_003E8__locals13.tmpWeaponCmdData.IHCHOJFOAAJ, (uint)HFFBNOLPGEK.BJHIGAPDGBP, (int no) =>
		{
			if (no == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(29005u, CS_0024_003C_003E8__locals13.tmpWeaponCmdData.IHCHOJFOAAJ);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220013));
				CS_0024_003C_003E8__locals13._003C_003E4__this.GCJKPDLBMCJ = CS_0024_003C_003E8__locals13.tmpWeaponCmdData;
				CS_0024_003C_003E8__locals13._003C_003E4__this.BKAECLFLKLE = CS_0024_003C_003E8__locals13._003C_003E4__this.GCJKPDLBMCJ;
				CS_0024_003C_003E8__locals13._003C_003E4__this.HFFBNOLPGEK = CS_0024_003C_003E8__locals13._003C_003E4__this.PJLNDMCDEPD.HFFBNOLPGEK;
				CS_0024_003C_003E8__locals13._003C_003E4__this.MNHKFDMHIIM(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals13._003C_003E4__this.HGPHAOJIIHC();
				CS_0024_003C_003E8__locals13._003C_003E4__this.PJLNDMCDEPD.HGPHAOJIIHC();
			}
		});
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		IBBDIFOJNDG iBBDIFOJNDG = new IBBDIFOJNDG(ECPCOGMFEPE.GHHMGPGKEBD());
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = iBBDIFOJNDG.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = iBBDIFOJNDG
		};
	}

	private void BOALHPBAPIK()
	{
		KOHOOBALENF.EIAALJAAIPM();
		KOHOOBALENF.AOIBNDJLMPL(() =>
		{
			PJLNDMCDEPD.ECLMJDJHMPD(HAGLNLAFGNA: true);
			PJLNDMCDEPD.AGGPLIJGEEJ(HAGLNLAFGNA: false);
		});
		KOHOOBALENF.FMJCJPBJCNJ(() =>
		{
			PJLNDMCDEPD.ECLMJDJHMPD(HAGLNLAFGNA: false);
			OJFCEPEEJFE();
		});
		KOHOOBALENF.BOALHPBAPIK();
	}

	[CompilerGenerated]
	private void CAFEPBOLCFI(GameObject PJIBLJBPEAO)
	{
		AAKJDJLOPIH();
	}

	private void DDGPFCOPLBM()
	{
		JCOGEKICAIO();
		KLDJONFHKHM.text = BKAECLFLKLE.MOLMKCBPIAH;
		DCLHIBHKHKB.text = BKAECLFLKLE.MOLMKCBPIAH;
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(BKAECLFLKLE.NLCEOGLCJCH);
		CJCHBGKAHCO.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)BKAECLFLKLE.IILPPJKCLIO);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.DFDJADKKMKI(BKAECLFLKLE.JKBFIAPPDKF.NOAHFPNCGBI);
		CIKEGCKNNMO.KJKHOEOBEPE(BKAECLFLKLE.OLEDCHBCNBE);
		NDPOHCPBDGA.gameObject.SetActive(value: false);
		BGCLGDJBMIA.gameObject.SetActive(value: true);
		BGCLGDJBMIA.text = BKAECLFLKLE.MDBLJLPALOK.LOFOELMBDBM.EFBNCCHMFCE;
		GCOAFIOCDJL.text = KOMCKEPGAAF.MJIJPLDACEL(BKAECLFLKLE.CBLHHMLLKCE);
		JHLCGCEPODD.text = "/" + BKAECLFLKLE.BFDIEKBOAAL;
		EMJCEIGHEIC.gameObject.SetActive(BKAECLFLKLE.ABNCCEFKMDP != 0);
		if (BKAECLFLKLE.ABNCCEFKMDP != 0)
		{
			KOHOOBALENF.FJNDJDPCFMI(KNGEOLAIADA, BKAECLFLKLE.ABNCCEFKMDP, BKAECLFLKLE.IJFOLBMLCGD, true);
			KOHOOBALENF.ANHHACKHMLD(FOBCCEGPHCE, BKAECLFLKLE.ABNCCEFKMDP, BKAECLFLKLE.IJFOLBMLCGD, false);
		}
		else
		{
			KOHOOBALENF.FJNDJDPCFMI(KNGEOLAIADA, 1u, BKAECLFLKLE.IJFOLBMLCGD, true);
			KOHOOBALENF.ANHHACKHMLD(FOBCCEGPHCE, 1u, BKAECLFLKLE.IJFOLBMLCGD, false);
		}
		AFFPIFCNLGC.DMHJACHPEIC("Unlock", IDJOLHPECMD: true);
		AFFPIFCNLGC.DMHJACHPEIC("Lock", IDJOLHPECMD: false);
	}

	[CompilerGenerated]
	private void CIJGBNDDNMO()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: true);
	}

	[CompilerGenerated]
	private void BJHKLEGOCMM(GameObject PJIBLJBPEAO)
	{
		BFHKIIJHNNE();
	}

	public override void FAGHHFMMNLH(CCLIEPEBJPB DMLAAAJAFLL)
	{
		base.FAGHHFMMNLH(GCJKPDLBMCJ);
		GCJKPDLBMCJ = DMLAAAJAFLL;
		BKAECLFLKLE = DMLAAAJAFLL;
		HFFBNOLPGEK = PJLNDMCDEPD.HFFBNOLPGEK;
		if (!JLIBMAPFCPI())
		{
			OOJCGDLBINL.HGPHAOJIIHC(GCJKPDLBMCJ);
		}
		ButtonEventTriggerListener.GMBACJEEACH(PFICCGLGOPF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MJMELLBEMEI();
		};
		EPICHPGAKMI.KJKHOEOBEPE(JLDANEKNAAH: false);
		LPNBGPMHCLC(ECACABAAFDJ: false);
		ButtonEventTriggerListener.GMBACJEEACH(IBPENNDOBCK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AAKJDJLOPIH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MNHKFDMHIIM(HAGLNLAFGNA: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(INEGNHDAGEO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OHCOGBBGOGM(ALPHIDMGPNG.LevelUp);
		};
		ButtonEventTriggerListener.GMBACJEEACH(EDAKICKLOJO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OHCOGBBGOGM(ALPHIDMGPNG.Break);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HJDEIHOPEOH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29002);
		};
		ButtonEventTriggerListener.GMBACJEEACH(KNNFLHFAMDG.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29003);
		};
		ButtonEventTriggerListener.GMBACJEEACH(KKFJMLGGOOA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FGJAIBILEAB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29005u, GCJKPDLBMCJ.IHCHOJFOAAJ);
			BKAECLFLKLE = GCJKPDLBMCJ;
			if (PJLNDMCDEPD.PIDNNPAJLMD)
			{
				MNHKFDMHIIM(HAGLNLAFGNA: false);
			}
			HGPHAOJIIHC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(IIMCGBNFLJL.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BFHKIIJHNNE();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AOFKAKGAFJD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DOBIJNPKJAH();
		};
		BOALHPBAPIK();
		if (PJLNDMCDEPD.PIDNNPAJLMD)
		{
			NGIGHLIDBLC();
		}
		Singleton<KLKAKCLCFMO>.Instance.PHPFEMAGBEI(2);
	}

	private void BBIFEBFGFNL()
	{
		bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100001) == 1;
		HNPDKPBBNJF.EJIOKCJNFOL(DOLAENLDHNI, (PJLNDMCDEPD.EDAIHHBPMAL != KCDMAMEOMKH.BELKMBONICL.GachaPreview) & flag);
		bool value = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.WeaponSkin);
		JBOMLKHDOAA.SetBool(OBIJECNIPDF, value);
		DOLAENLDHNI.ABKMCKCGHPF(() =>
		{
			if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(12101))
			{
				KCIPEGOGKFO();
				PJLNDMCDEPD.IEKJLCKDBMH(HAGLNLAFGNA: true);
			}
		});
	}

	private void KCIPEGOGKFO()
	{
		AEGNHNIHHAN CS_0024_003C_003E8__locals7 = new AEGNHNIHHAN();
		CS_0024_003C_003E8__locals7.unlockAllWeaponSkin = NCNAADPPIHC();
		CS_0024_003C_003E8__locals7.unlockAllWeaponPartsSkin = KPHOLOHFPGA();
		if (CS_0024_003C_003E8__locals7.unlockAllWeaponSkin.Count == 0 && CS_0024_003C_003E8__locals7.unlockAllWeaponPartsSkin.Count == 0)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
		Singleton<KOBBPNOHLFJ>.Instance.LELFLEJAAID(CS_0024_003C_003E8__locals7.unlockAllWeaponSkin, CS_0024_003C_003E8__locals7.unlockAllWeaponPartsSkin, (int no) =>
		{
			if (no == -1000001)
			{
				CS_0024_003C_003E8__locals7.IHGNICBFMHI();
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
			}
		});
	}

	public override void MAIFJPCNBGP()
	{
		if (BKAECLFLKLE != null)
		{
			int num = 0;
			if (BKAECLFLKLE.KOPEKKOAHAD != 0L)
			{
				num = Singleton<KOBBPNOHLFJ>.Instance.DELHDAAOGJI(BKAECLFLKLE.IHCHOJFOAAJ, (uint)BKAECLFLKLE.KOPEKKOAHAD);
			}
			JIHMFFKGFAF = num;
			ENLHMKDOGFD.gameObject.SetActive(num > 0);
			ENLHMKDOGFD.transform.parent.gameObject.SetActive(num > 0);
			bool active = Singleton<KOBBPNOHLFJ>.Instance.NBMPLFBFHLI(BKAECLFLKLE.IHCHOJFOAAJ) > 0;
			bool active2 = Singleton<KOBBPNOHLFJ>.Instance.AAIHAEGBOPE(BKAECLFLKLE.IHCHOJFOAAJ) > 0;
			DHHILJEOHCK.gameObject.SetActive(active);
			HHHJDFMIFAK.gameObject.SetActive(active2);
			int num2 = BKAECLFLKLE.CIJBIJIBHIM();
			PCKKNCLGJHH.transform.parent.gameObject.SetActive(num2 > 0);
		}
	}

	private void DEFNBDDKBCC()
	{
		if (GCJKPDLBMCJ.KOPEKKOAHAD != 0L && !(CDFCFBLEBHA != null))
		{
			CDFCFBLEBHA = Singleton<NNHAJKKJGGJ>.Instance.GIPMDINICKO(EIOLKJPFNDD.gameObject, LKFDPPBGDAJ, () =>
			{
				JGOIIPPGBON();
			}) as ComScreenItemV2Weapon;
			CDFCFBLEBHA.IsDown = false;
			CDFCFBLEBHA.HDOBCLLKPOF(DOPNDNCHIAB: false);
			CDFCFBLEBHA.GFAECFADMHI(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: true);
			});
			CDFCFBLEBHA.LNIMLDKACDE(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: false);
			});
		}
	}

	private void DOBIJNPKJAH()
	{
		LMFCHNAFICL = !LMFCHNAFICL;
		OOHIMLEABNC.SetBool(ECFJNJHLJDG, LMFCHNAFICL);
		PDNCHHDFOHC(BKAECLFLKLE);
	}

	public void JCOGEKICAIO()
	{
		PJLNDMCDEPD.AKNLCFNFIKP();
		bool flag = BKAECLFLKLE.MAGOEIHHBBM((uint)GCJKPDLBMCJ.KOPEKKOAHAD) || PJLNDMCDEPD.EDAIHHBPMAL == KCDMAMEOMKH.BELKMBONICL.GachaPreview;
		GCFAHDEIKIC.SetBool(ELIOHCMPBOF, flag);
		KPNDBDICPJO.HANLDOKMLNO(!flag);
		if (BKAECLFLKLE.FFHKAFDGNAD != null)
		{
			BAHGPDGFCIJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", BKAECLFLKLE.FFHKAFDGNAD.EIKDDGKKAMG);
			IPOOHBEJENE.text = BKAECLFLKLE.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	private void NGIGHLIDBLC()
	{
		LKFDPPBGDAJ = Singleton<KOBBPNOHLFJ>.Instance.OEMFMNJCDFD((uint)BKAECLFLKLE.KOPEKKOAHAD);
		DKJOPLEGCKK.ABEOKLHACPO = IMEGMNLEKDE;
		DKJOPLEGCKK.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void OLDDPPFABDO()
	{
		List<BFPBIPDCDGO> list = new List<BFPBIPDCDGO>();
		List<DOJMNCEFIOO> list2 = HOMJKCMHFCE.PJINIDGHPHA();
		for (int i = 0; i < list2.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list2.get_Item(i);
			int num = BKAECLFLKLE.MNFGFOGAECP(dOJMNCEFIOO.MGAHHAMNLIM, GFFCHNPBJLJ: false);
			if (num > 0)
			{
				BFPBIPDCDGO bFPBIPDCDGO = new BFPBIPDCDGO();
				bFPBIPDCDGO.BMCAEFMBOKO = dOJMNCEFIOO;
				bFPBIPDCDGO.IMBDBDFDNLH = num;
				list.Add(bFPBIPDCDGO);
			}
		}
		list.Sort((BFPBIPDCDGO a, BFPBIPDCDGO b) => a.BMCAEFMBOKO.CJNEODFGAGP.CompareTo(b.BMCAEFMBOKO.CJNEODFGAGP));
		Transform transform = HFIFOOHKIBM.transform;
		transform.gameObject.SetActive(value: false);
		transform.gameObject.SetActive(value: true);
		for (int num2 = 1; num2 <= 5; num2++)
		{
			HDPPIIOOJIA hDPPIIOOJIA = null;
			hDPPIIOOJIA = ((num2 >= transform.childCount) ? new HDPPIIOOJIA(Object.Instantiate(GKEIJFNNIFH, transform, worldPositionStays: false)) : new HDPPIIOOJIA(transform.GetChild(num2)));
			int num3 = num2 - 1;
			if (num3 < list.Count)
			{
				hDPPIIOOJIA.PKBKGFGNFBL(list.get_Item(num3).BMCAEFMBOKO, list.get_Item(num3).IMBDBDFDNLH);
			}
			else
			{
				hDPPIIOOJIA.ACICCCDGLIF(HAGLNLAFGNA: true);
			}
		}
		CLGCPGOHAND.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void LALEFOJHCAJ(GameObject PJIBLJBPEAO)
	{
		FGJAIBILEAB();
	}

	private void OHCOGBBGOGM(ALPHIDMGPNG FNIDFLMFKCM)
	{
		PJLNDMCDEPD.AGGPLIJGEEJ(HAGLNLAFGNA: false);
		if (FNIDFLMFKCM == ALPHIDMGPNG.Break)
		{
			BMBFDHLALDN.KBBCOBFEBDJ kBBCOBFEBDJ = new BMBFDHLALDN.KBBCOBFEBDJ();
			kBBCOBFEBDJ.CCLIEPEBJPB = GCJKPDLBMCJ;
			kBBCOBFEBDJ.EOICOPLMKAL = HFFBNOLPGEK;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponBreakWindowDialog, kBBCOBFEBDJ);
			return;
		}
		OKJOIMFABKP.HDOIMBLAPHM hDOIMBLAPHM = new OKJOIMFABKP.HDOIMBLAPHM();
		hDOIMBLAPHM.JMIFMGJCBAB = PJLNDMCDEPD.JMIFMGJCBAB;
		hDOIMBLAPHM.PFLMIFILLCD = PJLNDMCDEPD.PFLMIFILLCD;
		hDOIMBLAPHM.JNHEGMLCEEO = PJLNDMCDEPD.JNHEGMLCEEO;
		OKJOIMFABKP.DBGHABMJJJK dBGHABMJJJK = new OKJOIMFABKP.DBGHABMJJJK();
		dBGHABMJJJK.CCLIEPEBJPB = GCJKPDLBMCJ;
		dBGHABMJJJK.EOICOPLMKAL = HFFBNOLPGEK;
		dBGHABMJJJK.BIMKPLFMLEH = hDOIMBLAPHM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponLevelUpWindowDialog, dBGHABMJJJK);
	}

	public void BICDMLDKBAN()
	{
		List<HOOKCBGHHLC> list = BKAECLFLKLE.CEPNDKMJNJP;
		bool flag = list != null && list.Count != 0;
		IBPENNDOBCK.gameObject.SetActive(flag);
		IBPENNDOBCK.enabled = flag;
	}

	private bool JLIBMAPFCPI()
	{
		return PJLNDMCDEPD.EDAIHHBPMAL == KCDMAMEOMKH.BELKMBONICL.GachaPreview;
	}

	private void MNHKFDMHIIM(bool HAGLNLAFGNA)
	{
		FHBNAJACMLP = HAGLNLAFGNA;
		PJLNDMCDEPD.FHBNAJACMLP = HAGLNLAFGNA;
		PJLNDMCDEPD.LCHFFIHBICE(!HAGLNLAFGNA);
		if (HAGLNLAFGNA)
		{
			JGOIIPPGBON();
			PJLNDMCDEPD.KNLOEPNJDIK.ResetTrigger("FadeIn");
			PJLNDMCDEPD.KNLOEPNJDIK.SetTrigger("FadeOut");
			AAKJJDACNLE.ResetTrigger("WeaponList_FadeOut");
			AAKJJDACNLE.SetTrigger("WeaponList_FadeIn");
			PJLNDMCDEPD.NIKIOBLDAHG.ResetTrigger("WeaponList_FadeOut");
			PJLNDMCDEPD.NIKIOBLDAHG.SetTrigger("WeaponList_FadeIn");
			DKJOPLEGCKK.horizontalNormalizedPosition = 0f;
			PJLNDMCDEPD.MEKKNPHAJBP(DOPNDNCHIAB: true, OMBLGEKENFA);
			LPNBGPMHCLC(ECACABAAFDJ: true);
			Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.ReplaceView, ICMIEHAKDDN: true);
		}
		else
		{
			PJLNDMCDEPD.KNLOEPNJDIK.ResetTrigger("FadeOut");
			PJLNDMCDEPD.KNLOEPNJDIK.SetTrigger("FadeIn");
			AAKJJDACNLE.ResetTrigger("WeaponList_FadeIn");
			AAKJJDACNLE.SetTrigger("WeaponList_FadeOut");
			PJLNDMCDEPD.NIKIOBLDAHG.ResetTrigger("WeaponList_FadeIn");
			PJLNDMCDEPD.NIKIOBLDAHG.SetTrigger("WeaponList_FadeOut");
			PJLNDMCDEPD.MEKKNPHAJBP(DOPNDNCHIAB: true);
			ECPBKMAGGCB?.DPIGKLLNHHC(HAGLNLAFGNA: false);
			ECPBKMAGGCB = null;
			HLPBONCLEGL = 0uL;
			LPNBGPMHCLC(ECACABAAFDJ: false);
			Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.Overview, ICMIEHAKDDN: true);
			CDFCFBLEBHA.NKDMNMGGGKE();
		}
		OJFCEPEEJFE();
	}

	private void BFHKIIJHNNE()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRecommendDialog, HNPDKPBBNJF.MOBJEDBHJHD(HFFBNOLPGEK.BJHIGAPDGBP));
	}

	private void JIDCHIHOJIF(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(EGMFPKKIBJF);
		}
		else if (GDDLLLENJJD)
		{
			JGDPDDAPENP.JHPBPHNNDNB();
			EBPOFLJGDIC.LOBPLAJMABN(EGMFPKKIBJF);
		}
	}

	[CompilerGenerated]
	private void HDJKNCBKEFF(object BPHHALPPCME)
	{
		LFKGJCDLCJH();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void BJADFJONMBL(GameObject PJIBLJBPEAO)
	{
		MNHKFDMHIIM(HAGLNLAFGNA: true);
	}

	private List<uint> KPHOLOHFPGA()
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < GCJKPDLBMCJ.HONDMKDLIFG.Count; i++)
		{
			RepeatedField<uint> collection = Singleton<IDIKFEAIMIJ>.Instance.KEAMCDCIGNB(GCJKPDLBMCJ.NLCEOGLCJCH, i);
			list2.AddRange(collection);
		}
		foreach (uint item in list2)
		{
			int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(61u, item);
			bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(61u, item);
			if (num == 1 && flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public override void IMMBAAMFMKB(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		base.IMMBAAMFMKB(GCJKPDLBMCJ);
		this.GCJKPDLBMCJ = GCJKPDLBMCJ;
		BKAECLFLKLE = GCJKPDLBMCJ;
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GCJKPDLBMCJ.KOPEKKOAHAD);
		if (CDFCFBLEBHA != null)
		{
			LKFDPPBGDAJ = Singleton<KOBBPNOHLFJ>.Instance.OEMFMNJCDFD((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
			CDFCFBLEBHA.ELJBEGGFCNM(LKFDPPBGDAJ);
			CDFCFBLEBHA.HJGEEPHJFBJ();
			JGOIIPPGBON();
			return;
		}
		if (PJLNDMCDEPD.PIDNNPAJLMD)
		{
			LKFDPPBGDAJ = Singleton<KOBBPNOHLFJ>.Instance.OEMFMNJCDFD((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
			DEFNBDDKBCC();
			CDFCFBLEBHA.ELJBEGGFCNM(LKFDPPBGDAJ);
			CDFCFBLEBHA.HJGEEPHJFBJ();
		}
		HGPHAOJIIHC();
	}

	public override void PEJACNKMKPN(bool HAGLNLAFGNA)
	{
		CIKEGCKNNMO.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	[CompilerGenerated]
	private void FCOMMJJMEMK()
	{
		PJLNDMCDEPD.ECLMJDJHMPD(HAGLNLAFGNA: false);
		OJFCEPEEJFE();
	}

	public override void MGOPHNFALDN(EOICOPLMKAL HFFBNOLPGEK, bool JMIBAFKJDJF)
	{
		this.HFFBNOLPGEK = HFFBNOLPGEK;
		GCJKPDLBMCJ = HFFBNOLPGEK.GOOJKACKHMK;
		BKAECLFLKLE = GCJKPDLBMCJ;
		if (JMIBAFKJDJF)
		{
			HEIOIBOCHLK();
		}
		else
		{
			DDGPFCOPLBM();
		}
		if (!JLIBMAPFCPI())
		{
			OOJCGDLBINL.HGPHAOJIIHC(GCJKPDLBMCJ);
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		NMHNDNGDBJB CS_0024_003C_003E8__locals19 = new NMHNDNGDBJB();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.data = LKFDPPBGDAJ.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals19.item = FDMMKGKDJHI.DMLAAAJAFLL as IBBDIFOJNDG;
		CS_0024_003C_003E8__locals19.item.HGPHAOJIIHC(HFFBNOLPGEK, CS_0024_003C_003E8__locals19.data, (IBBDIFOJNDG tempItem) =>
		{
			CS_0024_003C_003E8__locals19._003C_003E4__this.GIHMMLNNCLB(tempItem);
			CS_0024_003C_003E8__locals19.data.JDODPBDCOLM();
			CS_0024_003C_003E8__locals19.item.MAIFJPCNBGP();
		});
		bool flag = CS_0024_003C_003E8__locals19.item.GCJKPDLBMCJ.IHCHOJFOAAJ == GCJKPDLBMCJ.IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals19.item.DPIGKLLNHHC(HAGLNLAFGNA: false);
		CS_0024_003C_003E8__locals19.item.PKMMEHHCFEG(flag);
		if (flag)
		{
			CS_0024_003C_003E8__locals19.item.GCKAPMEAFCG(HAGLNLAFGNA: false);
		}
		else
		{
			CS_0024_003C_003E8__locals19.item.GCKAPMEAFCG(CS_0024_003C_003E8__locals19.item.GCJKPDLBMCJ.KOPEKKOAHAD != 0);
		}
		if (HLPBONCLEGL != 0L && CS_0024_003C_003E8__locals19.item.GCJKPDLBMCJ.IHCHOJFOAAJ == HLPBONCLEGL)
		{
			GIHMMLNNCLB(CS_0024_003C_003E8__locals19.item);
		}
		else if ((ECPBKMAGGCB == null) & flag)
		{
			GIHMMLNNCLB(CS_0024_003C_003E8__locals19.item);
		}
		GameObject gameObject = CS_0024_003C_003E8__locals19.item.IIOABMACGMK.gameObject;
		uint kOKKEMABOMA = CS_0024_003C_003E8__locals19.data.CMJCEJMNODO;
		Singleton<MessageSystemEx>.Instance.SendMessage(301056u, new ALDGCMEKPEA(gameObject, kOKKEMABOMA, JFDBEBMJNEE));
	}

	public override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HGPHAOJIIHC();
		if (CDFCFBLEBHA != null)
		{
			LKFDPPBGDAJ = Singleton<KOBBPNOHLFJ>.Instance.OEMFMNJCDFD((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
			CDFCFBLEBHA.ELJBEGGFCNM(LKFDPPBGDAJ);
			CDFCFBLEBHA.HJGEEPHJFBJ();
			JGOIIPPGBON();
		}
	}

	private List<uint> NCNAADPPIHC()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in Singleton<KOBBPNOHLFJ>.Instance.IFNELFLJMFK(GCJKPDLBMCJ.JKBFIAPPDKF.PAPJDGEPNMB))
		{
			int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(60u, item);
			bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(60u, item);
			if (num == 1 && flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void FGJAIBILEAB()
	{
		if (BKAECLFLKLE.KOPEKKOAHAD != 0L)
		{
			string arg = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(BKAECLFLKLE.KOPEKKOAHAD).LOFOELMBDBM.EFBNCCHMFCE;
			MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(40015), arg), (object BPHHALPPCME) =>
			{
				LFKGJCDLCJH();
			});
		}
		else
		{
			LFKGJCDLCJH();
		}
	}

	public override void CADMIGPKNIM()
	{
		HGPHAOJIIHC();
		if (CDFCFBLEBHA != null)
		{
			LKFDPPBGDAJ = Singleton<KOBBPNOHLFJ>.Instance.OEMFMNJCDFD((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
			CDFCFBLEBHA.ELJBEGGFCNM(LKFDPPBGDAJ);
			CDFCFBLEBHA.HJGEEPHJFBJ();
			JGOIIPPGBON();
		}
	}

	[CompilerGenerated]
	private void CBHIOBFBEPC(GameObject PJIBLJBPEAO)
	{
		MJMELLBEMEI();
	}

	[CompilerGenerated]
	private void GHIIDMNCEGJ()
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(12101))
		{
			KCIPEGOGKFO();
			PJLNDMCDEPD.IEKJLCKDBMH(HAGLNLAFGNA: true);
		}
	}

	[CompilerGenerated]
	private void FDJOPHLEEKB(GameObject PJIBLJBPEAO)
	{
		OHCOGBBGOGM(ALPHIDMGPNG.Break);
	}

	private void HGPHAOJIIHC()
	{
		KBAPEPIEDBA = Singleton<KOBBPNOHLFJ>.Instance.OBHGFMAMLEA();
		CMIEEJGMNJK = KBAPEPIEDBA == null;
		if (BKAECLFLKLE == null)
		{
			BKAECLFLKLE = GCJKPDLBMCJ;
		}
		DDGPFCOPLBM();
		if (!JLIBMAPFCPI())
		{
			OOJCGDLBINL.HGPHAOJIIHC(GCJKPDLBMCJ);
		}
		PJLNDMCDEPD.IIHCAGNHGKF();
		DDAGDFALJDF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (PJLNDMCDEPD.EDAIHHBPMAL == KCDMAMEOMKH.BELKMBONICL.GachaPreview)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(FFMKONOGMHJ.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO.transform.parent.gameObject, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(EDAKICKLOJO.transform.parent.gameObject, JLDANEKNAAH: false);
			HJDEIHOPEOH.gameObject.SetActive(value: false);
			KNNFLHFAMDG.gameObject.SetActive(value: false);
			AOFKAKGAFJD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			OOHIMLEABNC.SetBool(ECFJNJHLJDG, LMFCHNAFICL);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(FFMKONOGMHJ.gameObject, PJLNDMCDEPD.PIDNNPAJLMD);
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.WeaponUpgrade);
			bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.WeaponClass);
			HNPDKPBBNJF.EJIOKCJNFOL(INEGNHDAGEO.transform.parent.gameObject, flag);
			HNPDKPBBNJF.EJIOKCJNFOL(EDAKICKLOJO.transform.parent.gameObject, flag2);
			HJDEIHOPEOH.gameObject.SetActive(!flag && CMIEEJGMNJK);
			KNNFLHFAMDG.gameObject.SetActive(!flag2 && CMIEEJGMNJK);
			AOFKAKGAFJD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		JGGBHJDECLM.gameObject.SetActive(value: false);
		MAIFJPCNBGP();
		if (PJLNDMCDEPD.PIDNNPAJLMD)
		{
			DEFNBDDKBCC();
		}
		NEOFFOAPECC();
		BICDMLDKBAN();
		IMGHLAAAHKD();
		EBEKANKLNIF();
		OLDDPPFABDO();
		BBIFEBFGFNL();
	}

	private void JGOIIPPGBON()
	{
		if (!(CDFCFBLEBHA == null))
		{
			CDFCFBLEBHA.LGCNDICBEGJ();
			object obj = CDFCFBLEBHA.FNOOFEDENDP();
			LKFDPPBGDAJ = obj as List<CCLIEPEBJPB>;
			ECPBKMAGGCB?.DPIGKLLNHHC(HAGLNLAFGNA: false);
			if (FHBNAJACMLP)
			{
				LKFDPPBGDAJ = HFFBNOLPGEK.MCNEODGEGIH(LKFDPPBGDAJ, GCJKPDLBMCJ.IHCHOJFOAAJ);
				List<uint> iMMMFJKCAHE = HNPDKPBBNJF.CGNGGDFNEIJ(LKFDPPBGDAJ);
				DKJOPLEGCKK.EIIEDBELKHI(iMMMFJKCAHE);
				DKJOPLEGCKK.NDHGHLJMJKB = LKFDPPBGDAJ.Count;
				DKJOPLEGCKK.OOBMAFNFHCM();
				_ = GDDLLLENJJD;
			}
		}
	}

	[CompilerGenerated]
	private void AJCCMPAICBM()
	{
		PJLNDMCDEPD.ECLMJDJHMPD(HAGLNLAFGNA: true);
		PJLNDMCDEPD.AGGPLIJGEEJ(HAGLNLAFGNA: false);
	}

	private void MJMELLBEMEI()
	{
		if (BKAECLFLKLE == null)
		{
			BKAECLFLKLE = GCJKPDLBMCJ;
		}
		string arg = BKAECLFLKLE.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE;
		string fGEANDDHBBM = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(220006), arg);
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(BKAECLFLKLE.NOLGKKHIFOJ.OCGNCPMIPCM);
		string fCMKJABEDAA = BKAECLFLKLE.AGIJELEGHFM(dataById.IHCHOJFOAAJ);
		MessageBox.GDIJNFPJOMH(fGEANDDHBBM, fCMKJABEDAA);
	}

	private void IAFDIEKFGKO()
	{
		ENLHMKDOGFD = HCCCMKBBEIF;
		DHHILJEOHCK = INEGNHDAGEO.gameObject.transform.Find("Root/Trans_RedPoint");
		HHHJDFMIFAK = EDAKICKLOJO.gameObject.transform.Find("Root/Trans_RedPoint");
		OOHIMLEABNC = AOFKAKGAFJD.GetComponent<Animator>();
		OOJCGDLBINL = new NBFKGCFMLCC(ENFGAFKHIGH.gameObject.transform);
	}
}
