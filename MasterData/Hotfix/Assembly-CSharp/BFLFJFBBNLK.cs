using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFLFJFBBNLK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FIABLEOPIPD
	{
		public Action LBICNHFEIDA;

		public FIABLEOPIPD()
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

	private List<BKBKLNCKDAK> LAAGMKNMGDF;

	private bool LHILNIEBGJE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private GFButton AMBEEBOKJPP;

	private GFButton AICMNJHAJBN;

	private SmoothMask GLHDCHJCONI;

	private Text OKBOMDIKMNJ;

	private GFButton OKPFFEIGBEA;

	private GFButton MGMJJGENKBM;

	private GFButton COLEIJINPND;

	private GFButton KBCFKFMDFHL;

	private GFButton FAINFJBCLHD;

	private RectTransform FNACPNBEBFI;

	private RectTransform GKBBNHFNGMF;

	private RectTransform PHLEHFGENGN;

	private RectTransform DBHFIHKGCAG;

	private RectTransform IEIMKKCGFJM;

	private RectTransform GBHNIGDIFJE;

	private RectTransform MFJFMNPODGO;

	private ScrollListChild DLEGILDOJIP;

	private ScrollListChild NKFDKELHKIH;

	private ScrollListChild DMGBHIEHLPE;

	private Text JJNHKFDLDIJ;

	private Text GDFGLPHGLBP;

	private Text KMIBLABMJAM;

	private Text BIDJOAGBKDI;

	private Text KCJOIHOEIBN;

	private Text LHJDCDCGEFC;

	private RectTransform EKDMGAAMGJB;

	private RectTransform HCCKIPLBONA;

	private ScrollRect JBOBDDPIHMG;

	private RectTransform ODOMALMILNJ;

	private Text DANMEHGLEOD;

	private Text DBEAIGFOCGA;

	private Text KCGEDLMHMJC;

	private Text PPENNEHFAOC;

	private RectTransform FIABLOKAGAM;

	private RectTransform GPAMAADAJAA;

	private RectTransform MJLMCMGOLPM;

	private GFButton MGBNAJKFAOF;

	private RectTransform AHJFJNDONDD;

	private void LGGIIMMCINC(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.PHOGFPGLOFF();
			DBHFIHKGCAG.KJKHOEOBEPE(pOAEMPEPFLG.ALMJKHBDDPM());
			BEBNOIIDPLE();
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10805L);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
	}

	private void BEBNOIIDPLE()
	{
		bool flag = ECFHPCFJMGF(HCCKIPLBONA) || ECFHPCFJMGF(GKBBNHFNGMF) || ECFHPCFJMGF(PHLEHFGENGN) || ECFHPCFJMGF(DBHFIHKGCAG) || ECFHPCFJMGF(IEIMKKCGFJM);
		bool flag2 = FFOFDAJMKEA(HCCKIPLBONA) || FFOFDAJMKEA(GKBBNHFNGMF) || FFOFDAJMKEA(PHLEHFGENGN) || FFOFDAJMKEA(DBHFIHKGCAG) || FFOFDAJMKEA(IEIMKKCGFJM);
		ODOMALMILNJ.KJKHOEOBEPE(LHILNIEBGJE && !flag2);
		FIABLOKAGAM.KJKHOEOBEPE(flag | flag2);
		GPAMAADAJAA.KJKHOEOBEPE(flag);
		MJLMCMGOLPM.KJKHOEOBEPE(flag2);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JBOBDDPIHMG.normalizedPosition = Vector2.zero;
		BAPLPIKFMKH();
		UIRedPointWatcher.FNHOIPPPNIL(EKDMGAAMGJB, "Main/LobbyDailyQuest");
		LAAGMKNMGDF = new List<BKBKLNCKDAK>(5);
		LAAGMKNMGDF.Add(new ADIIOJADGJB(GBHNIGDIFJE));
		LAAGMKNMGDF.Add(new ADIIOJADGJB(MFJFMNPODGO));
		LAAGMKNMGDF.Add(new GBLJOGNPKMP(DLEGILDOJIP.JBJILGPFMHJ()));
		LAAGMKNMGDF.Add(new GBLJOGNPKMP(NKFDKELHKIH.JBJILGPFMHJ()));
		LAAGMKNMGDF.Add(new GBLJOGNPKMP(DMGBHIEHLPE.JBJILGPFMHJ()));
		LHILNIEBGJE = true;
		OOBMAFNFHCM();
	}

	private void AEBMHGEMGFI(GameObject ILBHDFODPJI)
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(730027));
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.CJEHHGKJKOJ();
			GKBBNHFNGMF.KJKHOEOBEPE(pOAEMPEPFLG.BHNPIILMECC());
			BEBNOIIDPLE();
		}
	}

	private void ELABMBPHOJK()
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			FNACPNBEBFI.KJKHOEOBEPE(pOAEMPEPFLG.CPLDIOBFCGJ());
			GKBBNHFNGMF.KJKHOEOBEPE(pOAEMPEPFLG.BHNPIILMECC());
			PHLEHFGENGN.KJKHOEOBEPE(pOAEMPEPFLG.NJINIBLDHLL());
			DBHFIHKGCAG.KJKHOEOBEPE(pOAEMPEPFLG.ALMJKHBDDPM());
			IEIMKKCGFJM.KJKHOEOBEPE(pOAEMPEPFLG.NKJECABOOJE());
			AHJFJNDONDD.KJKHOEOBEPE(pOAEMPEPFLG.HIDKCAJKIHG());
			HCCKIPLBONA.KJKHOEOBEPE(pOAEMPEPFLG.NCGKDAENBJC());
		}
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		DLEGILDOJIP.PNIJEOPHBEE();
		NKFDKELHKIH.PNIJEOPHBEE();
		DMGBHIEHLPE.PNIJEOPHBEE();
		if (MMCIMBBDCPD.CEGOMBCLFEM is FIABLEOPIPD { LBICNHFEIDA: { } lBICNHFEIDA })
		{
			lBICNHFEIDA();
		}
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		AMBEEBOKJPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GoToLobby");
		AICMNJHAJBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeeklyReward");
		GLHDCHJCONI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlide_WeekProcess");
		OKBOMDIKMNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeekProcess");
		OKPFFEIGBEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityLobby");
		MGMJJGENKBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityGunMail");
		COLEIJINPND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityMonthLimitStore");
		KBCFKFMDFHL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityFreeRewards");
		FAINFJBCLHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityLimitPackage");
		FNACPNBEBFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityLobbyRedPoint");
		GKBBNHFNGMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityGunMailRedPoint");
		PHLEHFGENGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityMonthLimitStoreRedPoint");
		DBHFIHKGCAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityFreeRewardsRedPoint");
		IEIMKKCGFJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityLimitPackageRedPoint");
		GBHNIGDIFJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot1");
		MFJFMNPODGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot2");
		DLEGILDOJIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Dot3");
		NKFDKELHKIH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Dot4");
		DMGBHIEHLPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Dot5");
		JJNHKFDLDIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityLobbyStartTime");
		GDFGLPHGLBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityLobbyEndTime");
		KMIBLABMJAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityGunMailStartTime");
		BIDJOAGBKDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityGunMailEndTime");
		KCJOIHOEIBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityStartTime");
		LHJDCDCGEFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActivityEndTime");
		EKDMGAAMGJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeekProcessRedPoint");
		HCCKIPLBONA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyRedPoint");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Content");
		ODOMALMILNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScrollHint");
		DANMEHGLEOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FreeGiftStartTime");
		DBEAIGFOCGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FreeGiftEndTime");
		KCGEDLMHMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LimitGiftStartTime");
		PPENNEHFAOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LimitGiftEndTime");
		FIABLOKAGAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointHint");
		GPAMAADAJAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftRedPointHint");
		MJLMCMGOLPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightRedPointHint");
		MGBNAJKFAOF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GoToBuy");
		AHJFJNDONDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GoToBuyRedPoint");
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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

	private void JGDDJNKBFPD(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.AILGLBMKECG();
			FNACPNBEBFI.KJKHOEOBEPE(pOAEMPEPFLG.CPLDIOBFCGJ());
			BEBNOIIDPLE();
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10802L);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
	}

	[CompilerGenerated]
	private void OEIKJGDAEOG(object NAPOICNDPCB)
	{
		BEBNOIIDPLE();
	}

	private void AKMCDOMKAGP()
	{
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(108L);
		KCJOIHOEIBN.text = NJLJGIPKOMP.HPGLFOCLBGB((uint)dataById.ACFFDNHHDGH);
		LHJDCDCGEFC.text = NJLJGIPKOMP.HPGLFOCLBGB((uint)dataById.EIDLLAIHCCC);
		NIKCPMJOHBM(10802u, JJNHKFDLDIJ, GDFGLPHGLBP);
		NIKCPMJOHBM(10803u, KMIBLABMJAM, BIDJOAGBKDI);
		NIKCPMJOHBM(10805u, DANMEHGLEOD, DBEAIGFOCGA);
		NIKCPMJOHBM(10806u, KCGEDLMHMJC, PPENNEHFAOC);
	}

	protected override void CGECMKLPJAO()
	{
		HGCGKHFJOCA();
		AKMCDOMKAGP();
		ELABMBPHOJK();
		BEBNOIIDPLE();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(AMBEEBOKJPP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MGBNAJKFAOF).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(AICMNJHAJBN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(OKPFFEIGBEA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MGMJJGENKBM).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(COLEIJINPND).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KBCFKFMDFHL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FAINFJBCLHD).onClick = null;
		JBOBDDPIHMG.onValueChanged.RemoveListener(PINGMKMJHLE);
	}

	private void HGCGKHFJOCA()
	{
		OKBOMDIKMNJ.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF}";
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby) || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			EKDMGAAMGJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		}
		GLHDCHJCONI.FillAmount = fillAmount;
		for (int i = 0; i < LAAGMKNMGDF.Count; i++)
		{
			OJCKAPJJMJO dataByIndex = LKPKEOCIFAI.NICFBNOONBK.GetDataByIndex(i);
			LAAGMKNMGDF.get_Item(i).PKBKGFGNFBL(dataByIndex);
		}
	}

	private void FIHEHCJBOBF(GameObject ILBHDFODPJI)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!string.IsNullOrWhiteSpace(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			string text2 = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.LobbyDailyMisshion);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text2);
			}
		}
		else
		{
			Singleton<BNBBMLJDNKF>.Instance.HDNKEOHMGAC(1, FLKFODDFPPH: false);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(AMBEEBOKJPP).onClick = NODJBFBNMFO;
		MHCKECCEIAH.DCCGIKDBLPO(MGBNAJKFAOF).onClick = BEDMHMCJBIL;
		MHCKECCEIAH.DCCGIKDBLPO(AICMNJHAJBN).onClick = FIHEHCJBOBF;
		MHCKECCEIAH.DCCGIKDBLPO(OKPFFEIGBEA).onClick = JGDDJNKBFPD;
		MHCKECCEIAH.DCCGIKDBLPO(MGMJJGENKBM).onClick = AEBMHGEMGFI;
		MHCKECCEIAH.DCCGIKDBLPO(COLEIJINPND).onClick = JOKOKILCAFG;
		MHCKECCEIAH.DCCGIKDBLPO(KBCFKFMDFHL).onClick = LGGIIMMCINC;
		MHCKECCEIAH.DCCGIKDBLPO(FAINFJBCLHD).onClick = KEDAFGKIBOC;
		JBOBDDPIHMG.onValueChanged.AddListener(PINGMKMJHLE);
	}

	private bool FFOFDAJMKEA(Transform PMIPONOIJKN)
	{
		if (PMIPONOIJKN == null || !PMIPONOIJKN.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (JBOBDDPIHMG == null || JBOBDDPIHMG.viewport == null)
		{
			return false;
		}
		RectTransform viewport = JBOBDDPIHMG.viewport;
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, PMIPONOIJKN);
		Rect rect = viewport.rect;
		return bounds.min.x - rect.max.x > 0f;
	}

	private void PINGMKMJHLE(Vector2 OPADFCOKLIM)
	{
		LHILNIEBGJE = LHILNIEBGJE && JBOBDDPIHMG.normalizedPosition.x < 0.1f;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
		{
			BEBNOIIDPLE();
		});
	}

	public BFLFJFBBNLK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void HEKGDJBHLCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NODJBFBNMFO(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.CHIMJKOBNFG();
			HCCKIPLBONA.KJKHOEOBEPE(pOAEMPEPFLG.NCGKDAENBJC());
			BEBNOIIDPLE();
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!string.IsNullOrWhiteSpace(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
		}
	}

	private void JOKOKILCAFG(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.GHOCFBKFHPA();
			PHLEHFGENGN.KJKHOEOBEPE(pOAEMPEPFLG.NJINIBLDHLL());
			BEBNOIIDPLE();
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureShop))
		{
			Singleton<AccountNetCmdHandler>.Instance.MBEJMLEEJLB(44006u);
			return;
		}
		PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
		lEAPIPKKACH.MICMKHPPDJB = 17u;
		lEAPIPKKACH.IALKBGCDBPM = 1008u;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreFurniturePanel, lEAPIPKKACH);
	}

	private unsafe void NIKCPMJOHBM(uint IMMJDDPMPDO, Text CONEILLICCH, Text JCECOLIPJCB)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0006: Stack underflow*/ <= 8)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_0011: Stack underflow*/ >= 942555484)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0014: Unknown opcode: 0xAB*/;
	}

	private void KEDAFGKIBOC(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.EPELDLIPBPB();
			IEIMKKCGFJM.KJKHOEOBEPE(pOAEMPEPFLG.NKJECABOOJE());
			BEBNOIIDPLE();
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10806L);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
	}

	private void BEDMHMCJBIL(GameObject ILBHDFODPJI)
	{
		POAEMPEPFLG pOAEMPEPFLG = Singleton<LKAAHHHFGCK>.Instance.BIEGNCPDFID<POAEMPEPFLG>(108u);
		if (pOAEMPEPFLG != null)
		{
			pOAEMPEPFLG.OONACDLGLFM();
			AHJFJNDONDD.KJKHOEOBEPE(pOAEMPEPFLG.HIDKCAJKIHG());
			BEBNOIIDPLE();
		}
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10801L);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KNEMMMIOCAB);
	}

	private bool ECFHPCFJMGF(Transform PMIPONOIJKN)
	{
		if (PMIPONOIJKN == null || !PMIPONOIJKN.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (JBOBDDPIHMG == null || JBOBDDPIHMG.viewport == null)
		{
			return false;
		}
		RectTransform viewport = JBOBDDPIHMG.viewport;
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, PMIPONOIJKN);
		Rect rect = viewport.rect;
		return bounds.max.x - rect.min.x < 0f;
	}
}
