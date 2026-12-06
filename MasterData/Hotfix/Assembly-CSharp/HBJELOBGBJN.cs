using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBJELOBGBJN
{
	private class EAGDLNIGOFM
	{
		private GameObject AAFLPOEJELP;

		private Text CJNMEDMNFDB;

		public EAGDLNIGOFM(GameObject PJPBOPBPAIF, Transform AODBIMBPMPA)
		{
			AAFLPOEJELP = Object.Instantiate(PJPBOPBPAIF, AODBIMBPMPA, worldPositionStays: false);
			LuaBindingNew component = AAFLPOEJELP.GetComponent<LuaBindingNew>();
			CJNMEDMNFDB = component.GMBACJEEACH<Text>("mStageStepDesc");
		}

		public void PPFAMNKOMPJ(string OAONFEIPLLC)
		{
			CJNMEDMNFDB.text = OAONFEIPLLC;
		}

		public void DGOAFEDJBMG()
		{
			Object.Destroy(AAFLPOEJELP);
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH)
		{
			AAFLPOEJELP.SetActive(JLDANEKNAAH);
		}
	}

	public class CCHKFMILIPL
	{
		public List<uint> JDIOPLGDMBD;

		public List<uint> FMCNHDOBNOK;

		public Text CFPDINLKEEA;

		public Text FCILLNLJEMA;

		public Text NGLNBHEIOLH;

		public long GBHOOLMELCG;

		private Animator OKFLJFIDGIM;

		public void HCBMGOFIGLH()
		{
			OKFLJFIDGIM?.Rebind();
		}

		public CCHKFMILIPL(Transform MMPFCIJKLCO, KNIOEIAIJNI DMLAAAJAFLL)
		{
			Transform lCHJEOPGGJH = MMPFCIJKLCO.Find("Root");
			CFPDINLKEEA = BJELBPNBMGF.HFDJAMHIMAA<Text>(lCHJEOPGGJH, "Text_Score");
			FCILLNLJEMA = BJELBPNBMGF.HFDJAMHIMAA<Text>(lCHJEOPGGJH, "Text_Tier");
			NGLNBHEIOLH = BJELBPNBMGF.HFDJAMHIMAA<Text>(lCHJEOPGGJH, "Text_EnemyTier");
			OKFLJFIDGIM = MMPFCIJKLCO.GetComponent<Animator>();
			FCILLNLJEMA.gameObject.SetActive(value: false);
			NGLNBHEIOLH.gameObject.SetActive(value: false);
		}

		public CCHKFMILIPL(Transform MMPFCIJKLCO, IFDFNKDPLIN DMLAAAJAFLL)
		{
			JDIOPLGDMBD = new List<uint>();
			FMCNHDOBNOK = new List<uint>();
			GBHOOLMELCG = 0L;
			for (int i = 0; i < DMLAAAJAFLL.CBENDBFGKOF.Count; i++)
			{
				uint num = DMLAAAJAFLL.CBENDBFGKOF[i];
				GBHOOLMELCG += num;
				switch (num)
				{
				case 1u:
					JDIOPLGDMBD.Add((DMLAAAJAFLL.ILNNEEMOCDB.Count > i) ? DMLAAAJAFLL.ILNNEEMOCDB[i] : 0u);
					break;
				case 2u:
					FMCNHDOBNOK.Add((DMLAAAJAFLL.ILNNEEMOCDB.Count > i) ? DMLAAAJAFLL.ILNNEEMOCDB[i] : 0u);
					break;
				}
			}
			Transform transform = MMPFCIJKLCO.Find("Root");
			CFPDINLKEEA = BJELBPNBMGF.HFDJAMHIMAA<Text>(transform, "Text_Score");
			FCILLNLJEMA = BJELBPNBMGF.HFDJAMHIMAA<Text>(transform, "Text_Tier");
			NGLNBHEIOLH = BJELBPNBMGF.HFDJAMHIMAA<Text>(transform, "Text_EnemyTier");
			OKFLJFIDGIM = MMPFCIJKLCO.GetComponent<Animator>();
			FCILLNLJEMA.gameObject.SetActive(JDIOPLGDMBD.Count > 0);
			NGLNBHEIOLH.gameObject.SetActive(FMCNHDOBNOK.Count > 0);
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH { OFCHBADIANN: MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final })
			{
				CFPDINLKEEA.gameObject.SetActive(value: false);
				transform.gameObject.SetActive(JDIOPLGDMBD.Count > 0 || FMCNHDOBNOK.Count > 0);
			}
		}
	}

	public Transform IIHMKDNGOAA;

	public Transform GCHKNHHMFIA;

	public Button HMDKHFPBMFC;

	public GameObject BFCLLCABBAL;

	public Button ODHPJNMEBPG;

	public GameObject JLIIOBANHBA;

	public GameObject IMICBHLABCM;

	public GameObject GLIMJPMAPCA;

	public Image HFEKAIJHEFE;

	public Button GOJOODFMCHB;

	public Button HBGHEAMCOEB;

	public Button AMDCMBNAOGF;

	public GFButton FGFGGACNMCL;

	public Transform LEHCDCFOCGM;

	public LuaBindingNew KJBPNFPAGKG;

	public Text ANOFECNMNIP;

	public Animation JGMDNGNDNEB;

	private Camera FGPFOOEEIMP;

	private readonly RectTransform IMAGLGACCJJ;

	private readonly RectTransform CCFAGMBFGDB;

	public readonly Transform CEGOFEOCMKE;

	public Button IKKGOEIHJKL;

	public GameObject KPBAFBJJLHK;

	public Transform JNPDPDAAMDM;

	public Animator MNGGLMCIOAK;

	private readonly Text GPJAPHKNBMB;

	private readonly Text DBOBIBDDEJF;

	public Text PMDCBMJLDMF;

	public Transform LBMGAAGPLJD;

	public readonly Animator AMLGKCHLICP;

	public Transform NIPBAHOMLDJ;

	public Text IFBOLBHAJJO;

	public Button PHINPJBEJAI;

	public GFButton DNMAPLFBENO;

	public ScrollListChild GFIKODNPFFB;

	public ScrollListChild CBGIFBDAFOO;

	public ScrollListChild GPFMPCDOBAF;

	public ScrollListChild PHPHFANJMAM;

	public ScrollListChild IEKNIOJDPHC;

	public ScrollListChild NIJPKFNMNBE;

	public Transform GHNMBCHPHKF;

	private readonly Text IMHBNKDKDFL;

	public Text EBAPAFIDMMO;

	public Image AJMOLHDHKHK;

	public Transform NOCIMAAELOG;

	public SmoothMask KPNNHKLINGJ;

	public Text OKBMEJFDEEE;

	public Transform NOLPNIOPPJM;

	public CCHKFMILIPL KICJNGNIACN;

	public Transform GHBMGFIKOHM;

	public Transform IIKGLNHNOAD;

	public Button FMHCAJBONOC;

	public GFButton EFHCNINGFHE;

	public Animator INIHDGKAFOJ;

	public Transform KLMOOEBCFKN;

	public Text HGJBKHDMCMN;

	public Transform ABECGAONJNE;

	public Transform NKAKMEDJPCA;

	public Transform CALJEMDDDMC;

	public GFButton CDEMNJJIGAE;

	public Image MNACHAKJOPM;

	public Image FKPDKOAMBBG;

	public Text IAHMHBOAHGF;

	public Text ENMHILJNNJO;

	public SmoothMask AMBGCNNAGDL;

	public Transform EICNFKMMIIA;

	public Transform BOKLLDACKGA;

	public ScrollListChild CAIOMOOOEJJ;

	public Transform GHOKIFAIHAL;

	public Transform FGJPFEODDPG;

	public Transform OKKPNFOPAAI;

	public ScrollListChild AMAFOEGFAFC;

	public CanvasGroup OMLEMBFFKGF;

	public Transform NECEKILMGDA;

	public Text OEMPMKPNDIB;

	public Text AOLLLEBHMNO;

	public Transform PHOHPNIPAKI;

	private EAGDLNIGOFM GIMLBCKOIJC;

	private EAGDLNIGOFM KIEFEJGEHJG;

	private EAGDLNIGOFM DDMFIAANLDE;

	public Transform OLCLOGAPDIC;

	public Text IHNJDAPBAEP;

	public ScrollListChild KMDHMMAKHKJ;

	public Transform DJEBFDLAFMI;

	public ScrollListChild FDONCNPDDJP;

	public ScrollListChild FMLMNOHLFJC;

	public GFPSHintContainer LAEBOCHHDLB;

	public GFPSHintContainer GNMNDDCEGDP;

	public GFPSHintContainer OAMIFMMGCMI;

	public GFPSHintContainer HPPMBBODHHI;

	public GFPSHintContainer IKOFMILLEPL;

	public GFPSHintContainer JGDGLFDAKPG;

	public GFPSHintContainer EEHJIJJPPFG;

	public GFPSHintContainer IJHPCFPJIAH;

	public GFPSHintContainer BKKGLMJACOF;

	public GFPSHintContainer FMGMHBBEBEN;

	public GFPSHintContainer OACLDFKGPNJ;

	public GFPSHintContainer FCHKEDNJIOP;

	public GFPSHintContainer IJLOMLMGDLK;

	public GFPSHintContainer OCLPOHGPAIE;

	public GFPSHintContainer LFDCCFFOKNI;

	public GFPSHintContainer GNKPNIJKBCC;

	public GFPSHintContainer BFJEEDKAELH;

	public void PGMKNPMEBOH()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA && IHNJDAPBAEP != null)
		{
			IHNJDAPBAEP.text = DMAIBPDOCDD.CNEGNMJOJDI.MCFBHKJLPJF();
		}
	}

	public void BDJLFLLBDIK(uint NDPDLEEFKFJ)
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH cEGMFEDDFFH))
		{
			return;
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(NDPDLEEFKFJ);
		float num = 0f;
		num = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG()?.JJIDAMGCEDH() ?? 0;
		NOLPNIOPPJM.gameObject.SetActive(dataById.NLCEOGLCJCH == 24);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP && cEGMFEDDFFH.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
		{
			num += (float)Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		}
		if (KICJNGNIACN == null)
		{
			LMJOHDDOEKH();
			if (KICJNGNIACN == null)
			{
				return;
			}
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		int num2 = 0;
		int num3 = 0;
		foreach (GEDOJPFMCMG value in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL.Values)
		{
			if (value is MJDGGFCLNLM mJDGGFCLNLM)
			{
				foreach (uint item in KICJNGNIACN.FMCNHDOBNOK)
				{
					FPJOLKOMCBK fPJOLKOMCBK = mJDGGFCLNLM.JLDFADONOKJ((int)item);
					if (fPJOLKOMCBK != null && fPJOLKOMCBK.NGPABPFGPOL > 0)
					{
						dictionary2.set_Item(item, fPJOLKOMCBK.NGPABPFGPOL);
					}
				}
			}
			if (value is JLHMKBPLDGB jLHMKBPLDGB)
			{
				foreach (uint item2 in KICJNGNIACN.FMCNHDOBNOK)
				{
					FPJOLKOMCBK fPJOLKOMCBK2 = jLHMKBPLDGB.JLDFADONOKJ((int)item2);
					if (fPJOLKOMCBK2 != null)
					{
						dictionary2.set_Item(item2, fPJOLKOMCBK2.NGPABPFGPOL);
					}
				}
			}
			if (!(value is IMIPKEGHHMP iMIPKEGHHMP))
			{
				continue;
			}
			foreach (uint item3 in KICJNGNIACN.JDIOPLGDMBD)
			{
				FPJOLKOMCBK fPJOLKOMCBK3 = iMIPKEGHHMP.JLDFADONOKJ((int)item3);
				if (fPJOLKOMCBK3 != null && fPJOLKOMCBK3.NGPABPFGPOL > 0)
				{
					dictionary.set_Item(item3, fPJOLKOMCBK3.NGPABPFGPOL);
				}
			}
		}
		foreach (KeyValuePair<uint, int> item4 in dictionary)
		{
			num2 += item4.Value;
		}
		foreach (KeyValuePair<uint, int> item5 in dictionary2)
		{
			num3 += item5.Value;
		}
		KICJNGNIACN.CFPDINLKEEA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108143), num, HOMJKCMHFCE.OEFJKLGKDEC(80117));
		KICJNGNIACN.FCILLNLJEMA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108144), num2, HOMJKCMHFCE.OEFJKLGKDEC(80119));
		KICJNGNIACN.NGLNBHEIOLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108145), num3, HOMJKCMHFCE.OEFJKLGKDEC(80120));
	}

	public void IMGHHAHBBPN()
	{
		IJIFFCCKLJN();
		HCACJNFFHHH();
	}

	public void LMJOHDDOEKH()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH cEGMFEDDFFH)
		{
			IFDFNKDPLIN dataById = LKPKEOCIFAI.AMODLBEBBLO.GetDataById(cEGMFEDDFFH.FOMNMGMFCOC);
			KICJNGNIACN = new CCHKFMILIPL(NOLPNIOPPJM, dataById);
		}
	}

	public void HGFPCGKONLP(StageSide JHFANBOIACB, int NKKFEHLDJOH)
	{
		int value = 0;
		string format = string.Empty;
		switch (JHFANBOIACB)
		{
		case StageSide.Player1:
		{
			bool flag2 = JHFANBOIACB == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
			value = ((!flag2) ? 1 : 0);
			format = JPKBLHJDOAI.MEKONCAOKFG(flag2 ? LKPKEOCIFAI.FJHELPGOLFH(80124).NHIJNFCHPLL : LKPKEOCIFAI.FJHELPGOLFH(80125).NHIJNFCHPLL);
			break;
		}
		case StageSide.Player2:
		{
			bool flag = JHFANBOIACB == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
			value = ((JHFANBOIACB != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? 1 : 0);
			format = JPKBLHJDOAI.MEKONCAOKFG(flag ? LKPKEOCIFAI.FJHELPGOLFH(80124).NHIJNFCHPLL : LKPKEOCIFAI.FJHELPGOLFH(80125).NHIJNFCHPLL);
			break;
		}
		case StageSide.Player3:
			value = 2;
			format = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80134).NHIJNFCHPLL);
			break;
		case StageSide.Player4:
			value = 3;
			format = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80133).NHIJNFCHPLL);
			break;
		}
		GPJAPHKNBMB.text = NKKFEHLDJOH.ToString("D2");
		AMLGKCHLICP.SetInteger("Color", value);
		uint num = Singleton<OGNDAJIEOHA>.Instance.OAECLABODEA();
		DBOBIBDDEJF.gameObject.SetActive(num != 0);
		DBOBIBDDEJF.text = "/" + num.ToString("D2");
		IFBOLBHAJJO.text = string.Format(format, NKKFEHLDJOH);
		MLOPPDCKPAG(JHFANBOIACB);
		IJIFFCCKLJN();
	}

	public void HFJHMFAIAAE()
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ;
		int num = 0;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			Singleton<OGNDAJIEOHA>.Instance.HFJHMFAIAAE(99);
			num = 99;
		}
		else
		{
			num = hNOIJIAPLAD.KMFAKHNMPGJ + (int)(Singleton<MFLIDGNAOFD>.Instance.PCCFJANHIDM?.MKFKIGOPDGB?.ExtraSlgUndoTimes ?? 0);
			Singleton<OGNDAJIEOHA>.Instance.HFJHMFAIAAE(num);
		}
		if (!Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JMGIPECJDGI)
		{
			GameSettingConfig.SetInt("TurnBackTime", Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK);
			return;
		}
		int num2 = GameSettingConfig.GetInt("TurnBackTime");
		if (num2 < 0)
		{
			num2 = num;
		}
		Singleton<OGNDAJIEOHA>.Instance.HFJHMFAIAAE(num2);
	}

	public void OKDBMDEHJFN(uint NDPDLEEFKFJ)
	{
		if (Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG() != null)
		{
			_ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH;
		}
	}

	public void IJIFFCCKLJN(bool IEOAAAFONEP = false)
	{
		if (Singleton<OGNDAJIEOHA>.Instance == null || Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM == null)
		{
			return;
		}
		PMDCBMJLDMF.text = Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK.ToString();
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EEJDOMEICDN.GJPJLECLPHJ;
		ABFHMCKGGAH dataById = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(hNOIJIAPLAD.PAPJDGEPNMB);
		bool flag = LKPKEOCIFAI.MBKHPJMFDEC.BKJFPNENMHM == 1 && dataById != null && dataById.PLCMEBDCNEK == 1 && Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK >= 0;
		bool flag2 = Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListWithdraw, hNOIJIAPLAD);
		EFHCNINGFHE.gameObject.EJIOKCJNFOL(flag & flag2);
		if (flag)
		{
			bool flag3 = !flag2 || Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK == 0 || !EFHCNINGFHE.interactable;
			bool active = flag2;
			if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) & IEOAAAFONEP)
			{
				GameSettingConfig.SetInt("TurnBackTime", Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK);
			}
			LBMGAAGPLJD.gameObject.SetActive(active);
			INIHDGKAFOJ.SetBool("Bool", !flag3);
		}
	}

	private void OLBGLAABAHH(GFCIPKGKJGL CBJNHMPKKCN)
	{
		HFJHMFAIAAE();
	}

	private void HCACJNFFHHH()
	{
		AMLGKCHLICP.enabled = true;
		AMLGKCHLICP.Rebind();
	}

	public void MHEEICBDOEE()
	{
		if (KICJNGNIACN != null)
		{
			KICJNGNIACN = null;
		}
		KIEFEJGEHJG?.DGOAFEDJBMG();
		KIEFEJGEHJG = null;
		GIMLBCKOIJC?.DGOAFEDJBMG();
		GIMLBCKOIJC = null;
		DDMFIAANLDE?.DGOAFEDJBMG();
		DDMFIAANLDE = null;
		LPODCIIGHID.GGBAEPMBPOH<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgScStageInto, OLBGLAABAHH);
	}

	public void JFPAEFJLMOA()
	{
		if (GIMLBCKOIJC == null)
		{
			GIMLBCKOIJC = new EAGDLNIGOFM(PHOHPNIPAKI.gameObject, NECEKILMGDA);
		}
		if (KIEFEJGEHJG == null)
		{
			KIEFEJGEHJG = new EAGDLNIGOFM(PHOHPNIPAKI.gameObject, NECEKILMGDA);
		}
		if (DDMFIAANLDE == null)
		{
			DDMFIAANLDE = new EAGDLNIGOFM(PHOHPNIPAKI.gameObject, NECEKILMGDA);
		}
	}

	public void MLOPPDCKPAG(StageSide JHFANBOIACB)
	{
		GCHKNHHMFIA.gameObject.SetActive(value: false);
		StageSide eCPLMNIMDGH = (CABDKIHGEDP.NKFPKIKGMLE ? Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM : Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB);
		if (Singleton<OGNDAJIEOHA>.Instance.MBOPBIPCMEP(eCPLMNIMDGH) && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			GCHKNHHMFIA.gameObject.SetActive(value: true);
			int value = 0;
			switch (JHFANBOIACB)
			{
			case StageSide.Player1:
				value = ((JHFANBOIACB != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? 1 : 0);
				break;
			case StageSide.Player2:
				value = ((JHFANBOIACB != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? 1 : 0);
				break;
			case StageSide.Player3:
				value = 2;
				break;
			case StageSide.Player4:
				value = 3;
				break;
			}
			GCHKNHHMFIA.Find("Root").GetComponent<Animator>().SetInteger("Switch", value);
		}
	}

	public HBJELOBGBJN(Transform KMJIHGABOMM, IMACBEIAMOK DOOKDDOEPED)
	{
		FGPFOOEEIMP = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IIHMKDNGOAA = component.GMBACJEEACH<Transform>("mRoot");
		GOJOODFMCHB = component.GMBACJEEACH<Button>("mBtnSpecialCmd");
		EBAPAFIDMMO = component.GMBACJEEACH<Text>("mTxtSpecialCmd");
		AJMOLHDHKHK = component.GMBACJEEACH<Image>("mImgSpecialCmd");
		OMLEMBFFKGF = component.GMBACJEEACH<CanvasGroup>("m_CanvasRoot");
		CEGOFEOCMKE = component.GMBACJEEACH<Transform>("mKeyRootSpecialcmd");
		CCFAGMBFGDB = GOJOODFMCHB.GetComponent<RectTransform>();
		IMAGLGACCJJ = KMJIHGABOMM.GetComponent<RectTransform>();
		LEHCDCFOCGM = component.GMBACJEEACH<Transform>("mTransGrpTips");
		KJBPNFPAGKG = LEHCDCFOCGM.GetComponentInChildren<LuaBindingNew>();
		ANOFECNMNIP = KJBPNFPAGKG.GMBACJEEACH<Text>("mText_Title");
		JGMDNGNDNEB = KJBPNFPAGKG.GMBACJEEACH<Animation>("mAni_Root");
		JNPDPDAAMDM = component.GMBACJEEACH<Transform>("mTransSLGRoundRoot");
		MNGGLMCIOAK = component.GMBACJEEACH<Animator>("mAnimator_Top");
		GPJAPHKNBMB = component.GMBACJEEACH<Text>("mSlgRoundText");
		DBOBIBDDEJF = component.GMBACJEEACH<Text>("mSlgTotalRoundText");
		PMDCBMJLDMF = component.GMBACJEEACH<Text>("mTurnBackTextNum");
		LBMGAAGPLJD = component.GMBACJEEACH<Transform>("mTransTurnBackTextRoot");
		AMLGKCHLICP = component.GMBACJEEACH<Animator>("mAniSlgRoundTurn");
		ABECGAONJNE = component.GMBACJEEACH<Transform>("mGrpDarkZone");
		NKAKMEDJPCA = component.GMBACJEEACH<Transform>("mBtnEvent");
		CALJEMDDDMC = component.GMBACJEEACH<Transform>("mAir");
		CDEMNJJIGAE = component.GMBACJEEACH<GFButton>("mBtnAir");
		ENMHILJNNJO = component.GMBACJEEACH<Text>("mAirText");
		AMBGCNNAGDL = component.GMBACJEEACH<SmoothMask>("mAirValuebar");
		MNACHAKJOPM = component.GMBACJEEACH<Image>("m_AirBarBg");
		FKPDKOAMBBG = component.GMBACJEEACH<Image>("m_AirBg");
		IAHMHBOAHGF = component.GMBACJEEACH<Text>("mAirAddText");
		NIPBAHOMLDJ = component.GMBACJEEACH<Transform>("mRoundTurnTxtTrans");
		IFBOLBHAJJO = component.GMBACJEEACH<Text>("mRoundTurnTipsTxt");
		IFBOLBHAJJO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80124).NHIJNFCHPLL), 1);
		HMDKHFPBMFC = component.GMBACJEEACH<Button>("mAutoCombatBtn");
		BFCLLCABBAL = component.GMBACJEEACH<Transform>("mAutoCombatBtnRoot").gameObject;
		HBGHEAMCOEB = component.GMBACJEEACH<Button>("mGuideInfoBtn");
		HNPDKPBBNJF.EJIOKCJNFOL(HBGHEAMCOEB, JLDANEKNAAH: true);
		AMDCMBNAOGF = component.GMBACJEEACH<Button>("mGuideNewChrInfo");
		FGFGGACNMCL = component.GMBACJEEACH<GFButton>("mBtnSupportInfo");
		FGFGGACNMCL.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMDHMMAKHKJ = component.GMBACJEEACH<ScrollListChild>("mChildList_ControlFightScore");
		FMLMNOHLFJC = component.GMBACJEEACH<ScrollListChild>("mChildList_ExScore");
		PHINPJBEJAI = component.GMBACJEEACH<Button>("mSettingBtn");
		DNMAPLFBENO = component.GMBACJEEACH<GFButton>("mSandboxBuffBtn");
		DNMAPLFBENO.gameObject.SetActive(value: false);
		GFIKODNPFFB = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Energy");
		CBGIFBDAFOO = component.GMBACJEEACH<ScrollListChild>("mGrpSupportInfoTab");
		GPFMPCDOBAF = component.GMBACJEEACH<ScrollListChild>("mGrpSupportInfoTabSkill");
		PHPHFANJMAM = component.GMBACJEEACH<ScrollListChild>("mGrpTacticSkill");
		IEKNIOJDPHC = component.GMBACJEEACH<ScrollListChild>("mGrpSecondary");
		NIJPKFNMNBE = component.GMBACJEEACH<ScrollListChild>("mGrpSupportInfo");
		GHNMBCHPHKF = component.GMBACJEEACH<Transform>("mGrpSupportInfoParent");
		IKKGOEIHJKL = component.GMBACJEEACH<Button>("mRoundOverBtn");
		KPBAFBJJLHK = component.GMBACJEEACH<Transform>("mRoundOverBtnRoot").gameObject;
		NECEKILMGDA = component.GMBACJEEACH<Transform>("mGrpDarkCar");
		OEMPMKPNDIB = component.GMBACJEEACH<Text>("mTextDzCarHp");
		AOLLLEBHMNO = component.GMBACJEEACH<Text>("mDzDarkState");
		PHOHPNIPAKI = NECEKILMGDA.GetComponent<ScrollListChild>().childItem;
		NOLPNIOPPJM = component.GMBACJEEACH<Transform>("mTransGrpScore");
		GHBMGFIKOHM = component.GMBACJEEACH<Transform>("mGrpStageStepList");
		ODHPJNMEBPG = component.GMBACJEEACH<Button>("mBattleChangeSpeedBtn");
		JLIIOBANHBA = component.GMBACJEEACH<Transform>("mSpeedIcon1").gameObject;
		IMICBHLABCM = component.GMBACJEEACH<Transform>("mSpeedIcon2").gameObject;
		GLIMJPMAPCA = component.GMBACJEEACH<Transform>("mSpeedIcon3").gameObject;
		HFEKAIJHEFE = JLIIOBANHBA.GetComponent<Image>();
		GCHKNHHMFIA = component.GMBACJEEACH<Transform>("mAIActive");
		GCHKNHHMFIA.Find("Root").GetComponent<Animator>().keepAnimatorControllerStateOnDisable = true;
		IIKGLNHNOAD = component.GMBACJEEACH<Transform>("mTransAffixBuff");
		FMHCAJBONOC = component.GMBACJEEACH<Button>("mMythicBuffBtn");
		EFHCNINGFHE = component.JOKJKBCBJAG("mBtnTurnBack") as GFButton;
		INIHDGKAFOJ = component.GMBACJEEACH<Animator>("mAnimatorTurnBack");
		INIHDGKAFOJ.keepAnimatorControllerStateOnDisable = true;
		BOKLLDACKGA = component.GMBACJEEACH<Transform>("mTrans_GoldScore");
		CAIOMOOOEJJ = component.GMBACJEEACH<ScrollListChild>("mTrans_GuildWarScore");
		GHOKIFAIHAL = component.GMBACJEEACH<Transform>("Trans_WorldBossScore");
		FGJPFEODDPG = component.GMBACJEEACH<Transform>("mTrans_CombatInfo");
		EICNFKMMIIA = component.GMBACJEEACH<Transform>("mTransChrInfo");
		NOCIMAAELOG = component.GMBACJEEACH<Transform>("mTransRoundTime");
		KPNNHKLINGJ = component.GMBACJEEACH<SmoothMask>("mRoundLeftTimeBar");
		OKBMEJFDEEE = component.GMBACJEEACH<Text>("mRoundLeftTimeTxt");
		KLMOOEBCFKN = component.GMBACJEEACH<Transform>("mTransPlayerTime");
		HGJBKHDMCMN = component.GMBACJEEACH<Text>("mTxtPlayerTime");
		LPODCIIGHID.LAJFHCIHOJL<GFCIPKGKJGL>(AFKDMDMGOAJ.MsgScStageInto, OLBGLAABAHH);
		OKKPNFOPAAI = component.GMBACJEEACH<Transform>("mTransBossSkill");
		AMAFOEGFAFC = component.GMBACJEEACH<ScrollListChild>("mScrollListChildBossSkill");
		OLCLOGAPDIC = component.GMBACJEEACH<Transform>("mTransPlayerLeftTime");
		IHNJDAPBAEP = component.GMBACJEEACH<Text>("mTxtPlayerLeftTime");
		DJEBFDLAFMI = component.GMBACJEEACH<Transform>("mTransPopup");
		FDONCNPDDJP = component.GMBACJEEACH<ScrollListChild>("mTransPopupListChild");
		LAEBOCHHDLB = component.GMBACJEEACH<Transform>("ZoomInPS")?.GetComponent<GFPSHintContainer>();
		GNMNDDCEGDP = component.GMBACJEEACH<Transform>("ZoomOutPS")?.GetComponent<GFPSHintContainer>();
		OAMIFMMGCMI = component.GMBACJEEACH<Transform>("ChrInfoPS")?.GetComponent<GFPSHintContainer>();
		HPPMBBODHHI = component.GMBACJEEACH<Transform>("ChrChangePS")?.GetComponent<GFPSHintContainer>();
		IKOFMILLEPL = component.GMBACJEEACH<Transform>("VisualAnglePS")?.GetComponent<GFPSHintContainer>();
		JGDGLFDAKPG = component.GMBACJEEACH<Transform>("VisualMovePS")?.GetComponent<GFPSHintContainer>();
		EEHJIJJPPFG = component.GMBACJEEACH<Transform>("CancelPS")?.GetComponent<GFPSHintContainer>();
		IJHPCFPJIAH = component.GMBACJEEACH<Transform>("DirectionPS")?.GetComponent<GFPSHintContainer>();
		BKKGLMJACOF = component.GMBACJEEACH<Transform>("VisualPS")?.GetComponent<GFPSHintContainer>();
		FMGMHBBEBEN = component.GMBACJEEACH<Transform>("SkillPS")?.GetComponent<GFPSHintContainer>();
		OACLDFKGPNJ = component.GMBACJEEACH<Transform>("EnemySkillPS")?.GetComponent<GFPSHintContainer>();
		FCHKEDNJIOP = component.GMBACJEEACH<Transform>("SkillDesckPS")?.GetComponent<GFPSHintContainer>();
		IJLOMLMGDLK = component.GMBACJEEACH<Transform>("CancelVisualPS")?.GetComponent<GFPSHintContainer>();
		OCLPOHGPAIE = component.GMBACJEEACH<Transform>("BtnConfirmSkillPS")?.GetComponent<GFPSHintContainer>();
		LFDCCFFOKNI = component.GMBACJEEACH<Transform>("BtnSwitchTargetPS")?.GetComponent<GFPSHintContainer>();
		GNKPNIJKBCC = component.GMBACJEEACH<Transform>("BtnSwitchGridPS")?.GetComponent<GFPSHintContainer>();
		BFJEEDKAELH = component.GMBACJEEACH<Transform>("BtnSelectRolePS")?.GetComponent<GFPSHintContainer>();
	}

	public void EPFELMIKKAE()
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA || !DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsHaveDzCar))
		{
			return;
		}
		FNFMPJCPLFL fNFMPJCPLFL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<FGGLNBCJEKL>().DCKPBPAGOLG;
		if (fNFMPJCPLFL == null)
		{
			NECEKILMGDA.gameObject.SetActive(value: false);
			return;
		}
		OEMPMKPNDIB.text = $"{fNFMPJCPLFL.OBELJBAFONM}/{fNFMPJCPLFL.BOLNHJPCGLC}";
		if (fNFMPJCPLFL.BFNMHCFDELN == 2)
		{
			GIMLBCKOIJC.FPNPPHIPMGF(JLDANEKNAAH: false);
			KIEFEJGEHJG.FPNPPHIPMGF(JLDANEKNAAH: false);
			DDMFIAANLDE.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		else
		{
			GIMLBCKOIJC.FPNPPHIPMGF(fNFMPJCPLFL.IEHAHIOKPEA >= 0);
			if (fNFMPJCPLFL.IEHAHIOKPEA >= 0)
			{
				GIMLBCKOIJC.PPFAMNKOMPJ(string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903563L).NHIJNFCHPLL.EFBNCCHMFCE, fNFMPJCPLFL.IEHAHIOKPEA.ToString()));
			}
			DDMFIAANLDE.FPNPPHIPMGF(fNFMPJCPLFL.LJMDEKBKLGE > 0);
			if (fNFMPJCPLFL.LJMDEKBKLGE >= 0)
			{
				DDMFIAANLDE.PPFAMNKOMPJ(string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903600L).NHIJNFCHPLL.EFBNCCHMFCE, fNFMPJCPLFL.LJMDEKBKLGE.ToString()));
			}
			KIEFEJGEHJG.FPNPPHIPMGF(!fNFMPJCPLFL.GAJAAJGFAFE);
			if (!fNFMPJCPLFL.GAJAAJGFAFE)
			{
				int num = Mathf.Max(0, fNFMPJCPLFL.LGFJDJBONFO - fNFMPJCPLFL.PBKHAEPHDDN);
				if (fNFMPJCPLFL.MIBMBECHPHP)
				{
					KIEFEJGEHJG.PPFAMNKOMPJ(string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903598L).NHIJNFCHPLL.EFBNCCHMFCE, num.ToString(), fNFMPJCPLFL.KIKBLDDJGDM.ToString()));
				}
				else
				{
					KIEFEJGEHJG.PPFAMNKOMPJ(string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903599L).NHIJNFCHPLL.EFBNCCHMFCE, num.ToString(), fNFMPJCPLFL.KIKBLDDJGDM.ToString()));
				}
			}
		}
		if (fNFMPJCPLFL.OBELJBAFONM == 0)
		{
			AOLLLEBHMNO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903713L).NHIJNFCHPLL.EFBNCCHMFCE;
		}
		else if (fNFMPJCPLFL.BFNMHCFDELN == 2)
		{
			AOLLLEBHMNO.text = $"<color=#c9c8ce>{LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903556L).NHIJNFCHPLL.EFBNCCHMFCE}</color>";
		}
		else if (fNFMPJCPLFL.BFNMHCFDELN == 1)
		{
			AOLLLEBHMNO.text = $"<color=#e53f3f>{LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903558L).NHIJNFCHPLL.EFBNCCHMFCE}</color>";
		}
		else if (fNFMPJCPLFL.BFNMHCFDELN == 0)
		{
			AOLLLEBHMNO.text = $"<color=#f26c1c >{LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903557L).NHIJNFCHPLL.EFBNCCHMFCE}</color>";
		}
	}

	public void INFEMKDJDKC()
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA || !DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
		{
			return;
		}
		FGGLNBCJEKL fGGLNBCJEKL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<FGGLNBCJEKL>();
		ENMHILJNNJO.text = $"{fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK}/{fGGLNBCJEKL.JCAIGNJFKBG.NHDHPPHIPCD}";
		AMBGCNNAGDL.FillAmount = (float)fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK / (float)fGGLNBCJEKL.JCAIGNJFKBG.NHDHPPHIPCD;
		List<uint> list = LKPKEOCIFAI.MGMNIHOKNCO.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.NCCDKHJAJDH).NCJOAIHMEEO.ToList();
		list.Sort((uint x, uint y) => x.CompareTo(y));
		if (list.Count == 2)
		{
			OHGKPEBGFBG((fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK <= list.get_Item(0)) ? "#cc3647" : "#3882af");
		}
		if (list.Count >= 3)
		{
			if (fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK <= list.get_Item(0))
			{
				OHGKPEBGFBG("#cc3647");
			}
			else if (fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK <= list.get_Item(list.Count - 1) && fGGLNBCJEKL.JCAIGNJFKBG.IIIGGOLFMIK >= list.get_Item(list.Count - 2))
			{
				OHGKPEBGFBG("#3882af");
			}
			else
			{
				OHGKPEBGFBG("#cd993c");
			}
		}
	}

	public void HOCONMIJFDI(long JODIDHFKLMO, long GNLLDGGGEAG)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
		if (gEDOJPFMCMG == null)
		{
			return;
		}
		if (gEDOJPFMCMG.GPNEDNDNELJ != JODIDHFKLMO)
		{
			GOJOODFMCHB.gameObject.SetActive(value: false);
		}
		BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(GNLLDGGGEAG);
		IPCDJEOIKLI iPCDJEOIKLI = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<JGLBEOGJFKB>().BNDHOGCGPEB(GNLLDGGGEAG);
		if (gEDOJPFMCMG.GPNEDNDNELJ == JODIDHFKLMO && GOJOODFMCHB.gameObject.activeSelf)
		{
			Vector3 mJKKFAGFKPA = bIGJNAILOBD?.BHHDFGNPJGE.DNDDFBCEICN ?? iPCDJEOIKLI?.BHHDFGNPJGE.DNDDFBCEICN ?? Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD?.BHHDFGNPJGE.DNDDFBCEICN ?? gEDOJPFMCMG.BHHDFGNPJGE.DNDDFBCEICN;
			if (FGPFOOEEIMP == null)
			{
				FGPFOOEEIMP = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			if (FGPFOOEEIMP != null)
			{
				HNPDKPBBNJF.IHNJBBGADJC(FGPFOOEEIMP, mJKKFAGFKPA, IMAGLGACCJJ, CCFAGMBFGDB, Camera.main);
			}
		}
	}

	private void OHGKPEBGFBG(string DEMILDDLMBN)
	{
		if (ColorUtility.TryParseHtmlString(DEMILDDLMBN, out var color))
		{
			FKPDKOAMBBG.color = color;
			MNACHAKJOPM.color = color;
		}
	}
}
