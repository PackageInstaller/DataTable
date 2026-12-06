using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OEDHFKOHAFO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class PMIALALGPDJ
	{
		private class JDAOLFGGIFM
		{
			private Transform IIHMKDNGOAA;

			private Text ALMMPFIOPIG;

			private Text GDHGEMNKJBC;

			public Transform MEEDMDMIPFM => IIHMKDNGOAA;

			private void LPGHBBNLIFA()
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				ALMMPFIOPIG = component.GMBACJEEACH<Text>("mText_SkillName");
				GDHGEMNKJBC = component.GMBACJEEACH<Text>("mText_Describe");
			}

			public JDAOLFGGIFM(Transform IIHMKDNGOAA)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				LPGHBBNLIFA();
			}

			public void PKBKGFGNFBL(GCBPHKHPKBE IDEMJDODJOK)
			{
				ALMMPFIOPIG.text = JPKBLHJDOAI.MEKONCAOKFG(IDEMJDODJOK.LOFOELMBDBM);
				EEEDIEHKNPC hEPFGNFKAMD = new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L);
				string text = EOICOPLMKAL.JGDNDCLHBNO(IDEMJDODJOK.IHCHOJFOAAJ, null, hEPFGNFKAMD);
				GDHGEMNKJBC.text = text;
			}

			public void OOBMAFNFHCM()
			{
			}
		}

		public RectTransform IIHMKDNGOAA;

		private CEAEFDODDFO AHIMLLJCLLP;

		private ScrollListChild MEKMODEEJDO;

		private List<JDAOLFGGIFM> OFJKJKKKONM = new List<JDAOLFGGIFM>();

		private RectTransform DHPKMGAKDNA;

		private Text IHIIEPEKBOJ;

		private Text IOBCCAIKKCD;

		private Animation NGGAGLCLPCC;

		private RectTransform KFOAGCLHJKM;

		private void LPGHBBNLIFA()
		{
			UIBlockHepler uIBlockHepler = IIHMKDNGOAA.gameObject.AddComponent<UIBlockHepler>();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(Singleton<BAOMMGKLFOI>.Instance.EDENJOLENLH);
			if (mCCHHLJGDBF != null)
			{
				uIBlockHepler.MGPCJJANMAI(IIHMKDNGOAA, mCCHHLJGDBF.MLLNNPOCEDM.GetComponent<RectTransform>(), OONPCFFJLGJ);
			}
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			IHIIEPEKBOJ = component.GMBACJEEACH<Text>("mText_SkillName");
			IOBCCAIKKCD = component.GMBACJEEACH<Text>("mText_Describe");
			DHPKMGAKDNA = component.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
			MEKMODEEJDO = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
			KFOAGCLHJKM = component.GMBACJEEACH<RectTransform>("mTrans_GrpList");
			NGGAGLCLPCC = component.GMBACJEEACH<Animation>("animation");
			NGGAGLCLPCC.playAutomatically = false;
		}

		[CompilerGenerated]
		private void LBNGDBBLNHJ(object DMLAAAJAFLL)
		{
			IIHMKDNGOAA.gameObject.SetActive(value: false);
		}

		public void OOBMAFNFHCM()
		{
			DHPKMGAKDNA.gameObject.SetActive(value: false);
			uint num;
			if (AHIMLLJCLLP.LBPJFICJPJO == MEIMFDABNLB.Preset)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AHIMLLJCLLP.BJHIGAPDGBP);
				num = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(dataById.PLGPDIPMBIF).HDHGKOEDENH).OOOMLDFDAFD;
			}
			else
			{
				num = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(AHIMLLJCLLP.BJHIGAPDGBP).HDHGKOEDENH).OOOMLDFDAFD;
			}
			GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(num);
			IHIIEPEKBOJ.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			IOBCCAIKKCD.text = dataById2.JNKJGPLPKNN.EFBNCCHMFCE;
			List<uint> list = (from d in AHIMLLJCLLP.IPBAKPFEIOL.Concat(AHIMLLJCLLP.FIBMEDLEBAH).Where((uint s) =>
				{
					if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})
				select LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(d).OOOMLDFDAFD).ToList();
			for (int num2 = 0; num2 < AHIMLLJCLLP.FMJKKLNJBLA.Count; num2++)
			{
				uint num3 = AHIMLLJCLLP.FMJKKLNJBLA[num2];
				if (num3 == 0)
				{
					continue;
				}
				NDODIDCKCDK dataById3 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num3);
				if (dataById3 != null && dataById3.BCLPJLOHLBP != 0)
				{
					if (list == null)
					{
						list = new List<uint>();
					}
					list.Add(dataById3.BCLPJLOHLBP);
				}
			}
			foreach (uint item in list)
			{
				if (item != 0)
				{
					JDAOLFGGIFM jDAOLFGGIFM = new JDAOLFGGIFM(Object.Instantiate(MEKMODEEJDO.childItem, MEKMODEEJDO.transform));
					jDAOLFGGIFM.PKBKGFGNFBL(LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(item));
					OFJKJKKKONM.Add(jDAOLFGGIFM);
					jDAOLFGGIFM.OOBMAFNFHCM();
				}
			}
			DHPKMGAKDNA.gameObject.SetActive(list.Count == 0);
			KFOAGCLHJKM.gameObject.SetActive(list.Count > 0);
		}

		private void OONPCFFJLGJ()
		{
			BNMIMODLHDJ();
		}

		public void FJCKNDEFDKB()
		{
			IIHMKDNGOAA.gameObject.SetActive(value: true);
			AnimationState animationState = NGGAGLCLPCC.get_Item("Ani_Com_CanvasGroup");
			animationState.speed = 1f;
			animationState.time = 0f;
			NGGAGLCLPCC.Play(animationState.name);
		}

		public void BNMIMODLHDJ()
		{
			AnimationState animationState = NGGAGLCLPCC.get_Item("Ani_Com_CanvasGroup");
			animationState.speed = -1f;
			animationState.time = animationState.length;
			NGGAGLCLPCC.Play(animationState.name);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(animationState.time, (object DMLAAAJAFLL) =>
			{
				IIHMKDNGOAA.gameObject.SetActive(value: false);
			});
		}

		public void PKBKGFGNFBL(CEAEFDODDFO AHIMLLJCLLP)
		{
			this.AHIMLLJCLLP = AHIMLLJCLLP;
		}

		public PMIALALGPDJ(RectTransform IIHMKDNGOAA)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			IIHMKDNGOAA.gameObject.SetActive(value: false);
			LPGHBBNLIFA();
		}

		public void GCOIBHGFMOC()
		{
			foreach (JDAOLFGGIFM item in OFJKJKKKONM)
			{
				Object.Destroy(item.MEEDMDMIPFM.gameObject);
			}
		}
	}

	private class FOPHFLKLKBN
	{
		private DevelopProperty KEGLEGMIMBA;

		[CompilerGenerated]
		private readonly bool IMGDHLEKIOH__BackingField;

		private Image DPALLAMJDAL;

		private Text OPJALGPNDCJ;

		private Text MLCLAMFAIBP;

		private bool OFJIJABJKLF;

		private Transform EJEGNOCICPL;

		private Image MLPDGIMDLDB;

		private Image PAGPOBAOFFB;

		private Animator OKFLJFIDGIM;

		public Transform CGALHNDBCOK;

		private Transform FNJPMABJONB;

		public DevelopProperty HDCHGNJBKCA
		{
			get
			{
				if (LHCIBKEBMLM && KEGLEGMIMBA == DevelopProperty.MaxShieldHp)
				{
					return DevelopProperty.ShieldHp;
				}
				if (LHCIBKEBMLM && KEGLEGMIMBA == DevelopProperty.MaxWillValue)
				{
					return DevelopProperty.WillValue;
				}
				return KEGLEGMIMBA;
			}
		}

		public bool GKOMBKJDDLB
		{
			[CompilerGenerated]
			get
			{
				return IMGDHLEKIOH__BackingField;
			}
		}

		public void FPNPPHIPMGF(bool JMIBAFKJDJF)
		{
			CGALHNDBCOK.gameObject.SetActive(JMIBAFKJDJF);
		}

		private void EADBCFNNKFK(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, CKLMGEBLGBE LAJJNFHNLGF = CKLMGEBLGBE.NoChange)
		{
			LAJJNFHNLGF = ((ECPEOJKNEBC < HPNKMKGEAKL) ? CKLMGEBLGBE.Reduce : ((ECPEOJKNEBC > HPNKMKGEAKL) ? CKLMGEBLGBE.Add : CKLMGEBLGBE.NoChange));
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = string.Format("{0}<color=#f0af14>{1}</color>", "?/", "?");
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = string.Format("{0}<color=#FF5E41>{1}</color>", "?/", "?");
					break;
				default:
					MLCLAMFAIBP.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = string.Format("{0}<color=#f0af14>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = string.Format("{0}<color=#FF5E41>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				default:
					MLCLAMFAIBP.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = $"{IMBDBDFDNLH}/<color=#f0af14>{ECPEOJKNEBC}</color>";
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = $"{IMBDBDFDNLH}/<color=#FF5E41>{ECPEOJKNEBC}</color>";
					break;
				default:
					MLCLAMFAIBP.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public void GGDJNBLADFD()
		{
			if (!(CGALHNDBCOK == null) && !(OKFLJFIDGIM == null))
			{
				OKFLJFIDGIM.SetTrigger("Trigger");
			}
		}

		public bool HEFNMPNECFI(int JFDBEBMJNEE, int IMBDBDFDNLH, int ILDEBEKHMED, int EMGOLGOGIHC, CKLMGEBLGBE LAJJNFHNLGF = CKLMGEBLGBE.NoChange, bool ADPIKAACAEF = false)
		{
			bool result = true;
			if (HDCHGNJBKCA == DevelopProperty.Hit)
			{
				IMBDBDFDNLH += 1000;
			}
			MLCLAMFAIBP.text = (OFJIJABJKLF ? IMBDBDFDNLH.ToString() : (((float)IMBDBDFDNLH * 0.1f).ToString("F1") + "%"));
			MLCLAMFAIBP.color = Color.white;
			if (IMBDBDFDNLH >= 1000000)
			{
				MLCLAMFAIBP.text = "?";
			}
			if (HDCHGNJBKCA == DevelopProperty.MaxShieldHp || HDCHGNJBKCA == DevelopProperty.ShieldHp)
			{
				NDKKJGECHNN dataById = LKPKEOCIFAI.NNEBDJDAEGM.GetDataById(GKEEJACLPKF);
				OPJALGPNDCJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
				DPALLAMJDAL.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById.HJANMMINPGN);
				if (IMBDBDFDNLH == 0)
				{
					CGALHNDBCOK.gameObject.SetActive(value: false);
					result = false;
				}
			}
			else if (HDCHGNJBKCA == DevelopProperty.MaxAp)
			{
				MLCLAMFAIBP.text = Mathf.Floor(IMBDBDFDNLH / 100).ToString();
			}
			EJEGNOCICPL.gameObject.SetActive(value: false);
			if (ILDEBEKHMED != 0)
			{
				if (EMGOLGOGIHC < ILDEBEKHMED)
				{
					EJEGNOCICPL.gameObject.SetActive(value: true);
					MLPDGIMDLDB.gameObject.SetActive(value: true);
					PAGPOBAOFFB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color);
					MLPDGIMDLDB.color = color;
				}
				else if (EMGOLGOGIHC > ILDEBEKHMED)
				{
					EJEGNOCICPL.gameObject.SetActive(value: true);
					MLPDGIMDLDB.gameObject.SetActive(value: false);
					PAGPOBAOFFB.gameObject.SetActive(value: true);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color2);
					PAGPOBAOFFB.color = color2;
				}
				else
				{
					MLPDGIMDLDB.gameObject.SetActive(value: false);
					PAGPOBAOFFB.gameObject.SetActive(value: false);
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
				{
					EJEGNOCICPL.gameObject.SetActive(value: true);
					MLPDGIMDLDB.gameObject.SetActive(value: true);
					PAGPOBAOFFB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color4);
					MLCLAMFAIBP.text = $"<color=#f0af14>{MLCLAMFAIBP.text}</color>";
					MLPDGIMDLDB.color = color4;
					break;
				}
				case CKLMGEBLGBE.Reduce:
				{
					EJEGNOCICPL.gameObject.SetActive(value: true);
					PAGPOBAOFFB.gameObject.SetActive(value: true);
					MLPDGIMDLDB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color3);
					MLCLAMFAIBP.text = $"<color=#FF5E41>{MLCLAMFAIBP.text}</color>";
					PAGPOBAOFFB.color = color3;
					break;
				}
				}
			}
			if (ILDEBEKHMED != 0)
			{
				int eCPEOJKNEBC = ((ILDEBEKHMED != 0) ? ILDEBEKHMED : IMBDBDFDNLH);
				EADBCFNNKFK(IMBDBDFDNLH, eCPEOJKNEBC, EMGOLGOGIHC, LAJJNFHNLGF);
			}
			if (ADPIKAACAEF && ILDEBEKHMED != 0)
			{
				BDHHAKJPNLA(IMBDBDFDNLH, ILDEBEKHMED, EMGOLGOGIHC, LAJJNFHNLGF);
			}
			FNJPMABJONB.gameObject.SetActive(JFDBEBMJNEE % 2 != 0);
			bool flag = HDCHGNJBKCA.ToString().Contains("Element") && IMBDBDFDNLH == 0;
			if (CGALHNDBCOK.gameObject.activeSelf & flag)
			{
				FPNPPHIPMGF(JMIBAFKJDJF: false);
				result = false;
			}
			if (!CGALHNDBCOK.gameObject.activeSelf)
			{
				result = false;
			}
			return result;
		}

		private void BDHHAKJPNLA(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, CKLMGEBLGBE LAJJNFHNLGF = CKLMGEBLGBE.NoChange)
		{
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = string.Format("<color=#f0af14>{0}{1}</color>", "?/", "?");
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = string.Format("<color=#FF5E41>{0}{1}</color>", "?/", "?");
					break;
				default:
					MLCLAMFAIBP.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = string.Format("<color=#f0af14>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = string.Format("<color=#FF5E41>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				default:
					MLCLAMFAIBP.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case CKLMGEBLGBE.Add:
					MLCLAMFAIBP.text = $"<color=#f0af14>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				case CKLMGEBLGBE.Reduce:
					MLCLAMFAIBP.text = $"<color=#FF5E41>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				default:
					MLCLAMFAIBP.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public FOPHFLKLKBN(Transform PPJGFEAOAKE, DevelopProperty NKDPKJDDACC, bool ANOKGNMIBBO, bool DALNCAFCBKH = false)
		{
			KEGLEGMIMBA = NKDPKJDDACC;
			CGALHNDBCOK = PPJGFEAOAKE;
			IMGDHLEKIOH__BackingField = ANOKGNMIBBO;
			LuaBindingNew component = CGALHNDBCOK.GetComponent<LuaBindingNew>();
			DPALLAMJDAL = component.GMBACJEEACH<Image>("m_IconImage");
			OPJALGPNDCJ = component.GMBACJEEACH<Text>("m_NameText");
			MLCLAMFAIBP = component.GMBACJEEACH<Text>("m_ValueText");
			EJEGNOCICPL = component.GMBACJEEACH<Transform>("m_TransStateIcon");
			MLPDGIMDLDB = component.GMBACJEEACH<Image>("m_ImageStateUp");
			PAGPOBAOFFB = component.GMBACJEEACH<Image>("m_ImageStateDown");
			OKFLJFIDGIM = component.GMBACJEEACH<Animator>("m_Animator");
			FNJPMABJONB = component.GMBACJEEACH<Transform>("m_TransBg");
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(NKDPKJDDACC.ToString());
			if (dOJMNCEFIOO != null)
			{
				OPJALGPNDCJ.text = JPKBLHJDOAI.MEKONCAOKFG(dOJMNCEFIOO.JNBNDPLPCHO);
				DPALLAMJDAL.sprite = APCFNMEIDEM.LJKFCBPIPDA(dOJMNCEFIOO.HJANMMINPGN);
				OFJIJABJKLF = dOJMNCEFIOO.LHDBHFGNLEJ == 1;
				if (DALNCAFCBKH)
				{
					ColorUtility.TryParseHtmlString("#F26C1C", out var color);
					DPALLAMJDAL.color = color;
					OPJALGPNDCJ.color = color;
					MLCLAMFAIBP.color = color;
				}
				FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
		}
	}

	public struct GKEFFGMGNHM(HOOKCBGHHLC DMLAAAJAFLL, bool BPLAIKECKJD, bool OEJGDMDLELF = false)
	{
		public readonly HOOKCBGHHLC MDOEPDEILIN = DMLAAAJAFLL;

		public readonly uint LMFMNLLOOPJ = DMLAAAJAFLL.LMFMNLLOOPJ;

		public readonly bool GJLCMMIDDGE = BPLAIKECKJD;

		public readonly bool HDIMCKIIKAJ = OEJGDMDLELF;
	}

	public class JKHEDKLIMPE
	{
		private Image EKOOKPDFGON;

		private Text LJCLCNBCPND;

		private Transform GKLAPNBAHKJ;

		public readonly GameObject LLJMDMEOLKJ;

		private OEDHFKOHAFO IFHBNLBMBCL;

		private GKEFFGMGNHM JAJDCPHMGPC;

		private Button PELBLDDLJHA;

		private uint GHILAMKNFDB;

		private CCLIEPEBJPB ABNNBIGLEAF;

		private Transform FPIAGMCHEII;

		private Transform ELFEFIOPCAD;

		private Image PMEOOJGIODJ;

		private Transform GOMBLFHPADI;

		private Image NHJGJMOPEDA;

		private Transform HHADBMIKDGP;

		public void NMDMDCJBLIN(uint CMIJCFHPPEM)
		{
			GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM);
			if (dataById != null)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
				JAJDCPHMGPC = new GKEFFGMGNHM(dataById2, BPLAIKECKJD: true);
				EKOOKPDFGON.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
				if (CABDKIHGEDP.NKFPKIKGMLE && MFOJJCADFLK.FNGCCMMKDEK(dataById.HJANMMINPGN))
				{
					EKOOKPDFGON.sprite = APCFNMEIDEM.FJJMIHIFIEA("Skill_MechaMelee_Active_1");
				}
				GKLAPNBAHKJ.gameObject.SetActive(value: false);
			}
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			PELBLDDLJHA.interactable = !IMBDBDFDNLH;
		}

		public JKHEDKLIMPE(Transform PPJGFEAOAKE, OEDHFKOHAFO IIHMKDNGOAA)
		{
			IFHBNLBMBCL = IIHMKDNGOAA;
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			EKOOKPDFGON = component.GMBACJEEACH<Image>("m_SkillIcon");
			GKLAPNBAHKJ = component.GMBACJEEACH<Transform>("m_TransSkillLV");
			LJCLCNBCPND = component.GMBACJEEACH<Text>("m_SkillLV");
			PELBLDDLJHA = component.GMBACJEEACH<Button>("m_RootBtn");
			FPIAGMCHEII = component.GMBACJEEACH<Transform>("mTrans_ImgFrame");
			ELFEFIOPCAD = component.GMBACJEEACH<Transform>("mTrans_Element");
			PMEOOJGIODJ = component.GMBACJEEACH<Image>("mImg_Element");
			GOMBLFHPADI = component.GMBACJEEACH<Transform>("mTrans_WeaponWeak");
			NHJGJMOPEDA = component.GMBACJEEACH<Image>("mImg_WeaponWeak");
			HHADBMIKDGP = component.GMBACJEEACH<Transform>("mTrans_ExpandSkill");
			PELBLDDLJHA.onClick.AddListener(LFOBCGNGCPB);
		}

		private void LFOBCGNGCPB()
		{
			IFHBNLBMBCL.GAFICLJDAFO(JAJDCPHMGPC, ABNNBIGLEAF);
			IFHBNLBMBCL.FLHMAFECGBD();
			IFHBNLBMBCL.OHGKCEDOMFA(LAJGLDOBIEM.Skill);
		}

		public void MPCNKJNKGOL(GKEFFGMGNHM OAMIKBIBJNA, CCLIEPEBJPB JPEAMCBKFNF, IPJEBGDPLAL FHHHHHIMABG)
		{
			JAJDCPHMGPC = OAMIKBIBJNA;
			ABNNBIGLEAF = JPEAMCBKFNF;
			HOOKCBGHHLC mDOEPDEILIN = OAMIKBIBJNA.MDOEPDEILIN;
			FKMFKJHEBJL.LJFFMCFOPHK(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI, out var EJPEBFLLLEB);
			HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, 0, EJPEBFLLLEB);
			EKOOKPDFGON.sprite = APCFNMEIDEM.CJBCCEIKJMB(mDOEPDEILIN.OOIALDOLBOF(jJHIEGJDPCP), 0u);
			LJCLCNBCPND.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(160039).NHIJNFCHPLL), mDOEPDEILIN.ELDHIKJAECJ(jJHIEGJDPCP));
			int num = FKMFKJHEBJL.LHLJLJLLGLG(mDOEPDEILIN.IHCHOJFOAAJ);
			ELFEFIOPCAD.gameObject.SetActive(num > 0);
			if (num > 0)
			{
				MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
				PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
			}
			FPIAGMCHEII.gameObject.SetActive(!mDOEPDEILIN.MIPELPHMBBM);
			GKLAPNBAHKJ.gameObject.SetActive(CHIKBNGLJJG);
			GOMBLFHPADI.gameObject.SetActive(value: false);
			HHADBMIKDGP?.gameObject.SetActive(value: false);
			if (JPEAMCBKFNF != null && JAJDCPHMGPC.MDOEPDEILIN != null)
			{
				List<OGPIJOIFLLB> list = HCMNLKAONJG.NOOMIIMJBDP((int)JPEAMCBKFNF.CMJCEJMNODO, (int)JAJDCPHMGPC.MDOEPDEILIN.IHCHOJFOAAJ);
				if (list != null && list.Count > 0)
				{
					Sprite sprite = APCFNMEIDEM.NBGFBKGKBJN(list.get_Item(0).GPCAEFFCAME + "_Weakpoint");
					NHJGJMOPEDA.sprite = sprite;
					GOMBLFHPADI.gameObject.SetActive(value: true);
				}
			}
			if (Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF != null)
			{
				List<OGPIJOIFLLB> list2 = HCMNLKAONJG.AHCIOIJIDOD((int)Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF.BJHIGAPDGBP, (int)JAJDCPHMGPC.MDOEPDEILIN.IHCHOJFOAAJ);
				if (list2 != null && list2.Count > 0)
				{
					Sprite sprite2 = APCFNMEIDEM.NBGFBKGKBJN(list2.get_Item(0).GPCAEFFCAME + "_Weakpoint");
					NHJGJMOPEDA.sprite = sprite2;
					GOMBLFHPADI.gameObject.SetActive(value: true);
				}
				HHADBMIKDGP?.gameObject.SetActive(OAMIKBIBJNA.HDIMCKIIKAJ);
			}
		}
	}

	public class ILCKKKHKFNM
	{
		public readonly GameObject LLJMDMEOLKJ;

		private Transform CGALHNDBCOK;

		private Text JPPOIJGICHL;

		private Text MEPBLFAMDDH;

		private Text CODKLNBBDHB;

		private ScrollRect BHIFKJAJKLK;

		private Text EAHEAOIDOEJ;

		private Text OOGJGKHIBBD;

		private Text IDNGKFAHEKA;

		private Text KCINANOCFCM;

		private Text NEBDMKGBLOM;

		private Text LCBLLJLIDNL;

		private Text ACBPHPMFDNP;

		private Transform CHKNIGLNLJA;

		private Image EKOOKPDFGON;

		private Transform HHADBMIKDGP;

		private GFButton NGKCNDINBCP;

		private Text EFOKGPINLHH;

		private Text EFLCABPOMFN;

		private GridLayout[] GBHCHCNIKPJ = new GridLayout[3];

		private uint GFAPAMANJPJ = 1u;

		private HOOKCBGHHLC LKALAAJENMF;

		private string IKPAHPEBIEN = "";

		private Animator IJKLMKIKJAM;

		private Image OBEBNCHOOLC;

		private Text NFLIIPPDIGL;

		private Text PNIGOAGPJEB;

		public List<GameObject> KIDBCBEBCOO = new List<GameObject>();

		private string[] CILDPFHNKHH = new string[5] { "f76b0c", "1f80e2", "f0af14", "cbe731", "4a4a4a" };

		private int[] CIPCGLMMJJH = new int[5] { 80202, 80203, 80204, 80205, 80049 };

		private void MLPAADJLEPK()
		{
			DJAMJFNIMCG = !DJAMJFNIMCG;
			JIIJABOAFEK();
		}

		private void JIIJABOAFEK()
		{
			string iKPAHPEBIEN = IKPAHPEBIEN;
			MEPBLFAMDDH.text = iKPAHPEBIEN;
			IJKLMKIKJAM.SetBool("Bool", DJAMJFNIMCG);
		}

		public void NJJGCEIPKMG(uint MICLJJNHJEA)
		{
			GFAPAMANJPJ = MICLJJNHJEA;
		}

		public ILCKKKHKFNM(Transform PPJGFEAOAKE)
		{
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			CGALHNDBCOK = PPJGFEAOAKE;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			JPPOIJGICHL = component.GMBACJEEACH<Text>("m_SkillNameText");
			EKOOKPDFGON = component.GMBACJEEACH<Image>("m_SkillIcon");
			HHADBMIKDGP = component.GMBACJEEACH<Transform>("mTrans_ExpandSkill");
			MEPBLFAMDDH = component.GMBACJEEACH<Text>("m_SkillDescribeText");
			LCBLLJLIDNL = component.GMBACJEEACH<Text>("m_SkillRangeText");
			BHIFKJAJKLK = component.GMBACJEEACH<ScrollRect>("m_ScrollRect");
			EAHEAOIDOEJ = component.GMBACJEEACH<Text>("m_SkillNeedConcentrationText");
			OOGJGKHIBBD = component.GMBACJEEACH<Text>("m_SkillCostConcentrationText");
			IDNGKFAHEKA = component.GMBACJEEACH<Text>("m_CDTotalText");
			NGKCNDINBCP = component.GMBACJEEACH<GFButton>("m_SkillDescriptionButton");
			EFOKGPINLHH = component.GMBACJEEACH<Text>("m_SkillDescriptionButtonText");
			IJKLMKIKJAM = component.GMBACJEEACH<Animator>("m_AnimatorBtn");
			EFLCABPOMFN = component.GMBACJEEACH<Text>("m_TalentUnlockText");
			CHKNIGLNLJA = component.GMBACJEEACH<Transform>("m_CdTrans");
			GBHCHCNIKPJ[0] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_9x9");
			GBHCHCNIKPJ[1] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_17x17");
			GBHCHCNIKPJ[2] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_21x21");
			NGKCNDINBCP.onClick.AddListener(MLPAADJLEPK);
			NFLIIPPDIGL = component.GMBACJEEACH<Text>("mText_SkillElement");
			OBEBNCHOOLC = component.GMBACJEEACH<Image>("mImage_SkillElement");
			PNIGOAGPJEB = component.GMBACJEEACH<Text>("mText_Steady");
			ACBPHPMFDNP = component.GMBACJEEACH<Text>("m_SkillRangeEffectText");
		}

		public void GCOIBHGFMOC()
		{
			NGKCNDINBCP.onClick.RemoveListener(MLPAADJLEPK);
		}

		public void GAFICLJDAFO(GKEFFGMGNHM OAMIKBIBJNA, CCLIEPEBJPB JPEAMCBKFNF, bool FLGPCCDCBPD = false, bool PAKENBFMBAL = true, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.BlankStage)
		{
			MEPBLFAMDDH.GetComponent<UIRichText>().EDGMLECEGOB(null, LMIFAPIKJAL: true, Singleton<BAOMMGKLFOI>.Instance.MMEOFLMLNJG());
			LLJMDMEOLKJ.SetActive(value: true);
			LKALAAJENMF = OAMIKBIBJNA.MDOEPDEILIN;
			HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, 0);
			HHADBMIKDGP.gameObject.SetActive(value: false);
			if (CHIKBNGLJJG & PAKENBFMBAL)
			{
				JPPOIJGICHL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(jJHIEGJDPCP)) + " " + string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), LKALAAJENMF.ELDHIKJAECJ(jJHIEGJDPCP));
			}
			else
			{
				JPPOIJGICHL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(jJHIEGJDPCP));
			}
			EKOOKPDFGON.sprite = APCFNMEIDEM.CJBCCEIKJMB(LKALAAJENMF.OOIALDOLBOF(jJHIEGJDPCP), 0u);
			int num = LKALAAJENMF.FHIAKEBHKHK;
			if (num == 0)
			{
				OBEBNCHOOLC.gameObject.SetActive(value: false);
			}
			else
			{
				OBEBNCHOOLC.gameObject.SetActive(value: true);
				MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
				if (dataById != null)
				{
					OBEBNCHOOLC.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN);
				}
			}
			NFLIIPPDIGL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.CPMAFHKJNGC(jJHIEGJDPCP));
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
			if (LHCIBKEBMLM && gEDOJPFMCMG != null)
			{
				int num2 = ((gEDOJPFMCMG.KFEFKPKMNBF > (int)LKALAAJENMF.MHPOBCKNJDL) ? ((int)LKALAAJENMF.MHPOBCKNJDL) : gEDOJPFMCMG.KFEFKPKMNBF);
				OOGJGKHIBBD.text = $"{num2}/{LKALAAJENMF.MHPOBCKNJDL}";
			}
			else
			{
				OOGJGKHIBBD.text = LKALAAJENMF.OIANFKMHNNL.ToString();
			}
			OOGJGKHIBBD.transform.parent.gameObject.SetActive(CHIKBNGLJJG && LKALAAJENMF.OIANFKMHNNL != 0);
			IDNGKFAHEKA.transform.parent.gameObject.SetActive(LKALAAJENMF.FNCNCBJOBGL != 0);
			IDNGKFAHEKA.text = LKALAAJENMF.FNCNCBJOBGL.ToString();
			CHKNIGLNLJA.gameObject.SetActive(LKALAAJENMF.FNCNCBJOBGL != 0);
			BHIFKJAJKLK.verticalNormalizedPosition = 1f;
			EEEDIEHKNPC hEPFGNFKAMD = new EEEDIEHKNPC(0u, null, StageSide.Player2, 0L);
			string text = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.IHCHOJFOAAJ, null, hEPFGNFKAMD);
			MEPBLFAMDDH.text = text;
			PNIGOAGPJEB.gameObject.SetActive(value: false);
			uint num3 = 0u;
			HOOKCBGHHLC lKALAAJENMF = LKALAAJENMF;
			if (CHIKBNGLJJG)
			{
				uint pPNGODFBGID = Singleton<BAOMMGKLFOI>.Instance.PPNGODFBGID;
				if (pPNGODFBGID != 0)
				{
					string text2 = FKMFKJHEBJL.KBGHPMDONAK(LKALAAJENMF, pPNGODFBGID);
					if (!string.IsNullOrEmpty(text2))
					{
						PNIGOAGPJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text2;
						PNIGOAGPJEB.gameObject.SetActive(value: true);
					}
				}
			}
			else if (Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF != null)
			{
				HHKDFLPHHAJ lNPMKHJONMF = Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF;
				num3 = lNPMKHJONMF.BJHIGAPDGBP;
				int num4 = FKMFKJHEBJL.CIKNAPGFBME(num3, LKALAAJENMF.IHCHOJFOAAJ);
				if (num4 != 0)
				{
					HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num4);
					if (dataById2 != null)
					{
						lKALAAJENMF = dataById2;
					}
				}
				string text3 = FKMFKJHEBJL.KBGHPMDONAK(lKALAAJENMF, lNPMKHJONMF.BJHIGAPDGBP, 2);
				if (!string.IsNullOrEmpty(text3))
				{
					uint result = uint.MaxValue;
					if (uint.TryParse(text3, out result) && result != 0)
					{
						PNIGOAGPJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text3;
						PNIGOAGPJEB.gameObject.SetActive(value: true);
					}
				}
				HHADBMIKDGP.gameObject.SetActive(OAMIKBIBJNA.HDIMCKIIKAJ);
			}
			FKMFKJHEBJL.HAPICFANANA(LCBLLJLIDNL, ACBPHPMFDNP, lKALAAJENMF, (int)FHHHHHIMABG, 0);
			int count = KIDBCBEBCOO.Count;
			for (int i = 0; i < count; i++)
			{
				Object.Destroy(KIDBCBEBCOO.get_Item(i));
			}
			KIDBCBEBCOO.Clear();
			AJGBDHKNDPM.BGLLNPAGHMF(GBHCHCNIKPJ, GFAPAMANJPJ, LKALAAJENMF, EFDIEAOEGJM: true, gEDOJPFMCMG, num3);
			_ = Singleton<BAOMMGKLFOI>.Instance.OFDDANOOCGO;
			string iKPAHPEBIEN = text;
			IKPAHPEBIEN = iKPAHPEBIEN;
			NGKCNDINBCP.KJKHOEOBEPE(JLDANEKNAAH: false);
			EFLCABPOMFN.gameObject.SetActive(FLGPCCDCBPD);
			EFLCABPOMFN.text = HOMJKCMHFCE.OEFJKLGKDEC(180020);
			JIIJABOAFEK();
		}
	}

	private class KDKBCLNIIGL
	{
		private class COFJFFCHIMP
		{
			private Transform IIHMKDNGOAA;

			private Text ALMMPFIOPIG;

			private Text LDPMEGKCNHN;

			private Text GDHGEMNKJBC;

			private Image EKOIFHMCDJO;

			public void PKBKGFGNFBL(JANPHCABLFB LGMOONFKLGB)
			{
				if (LGMOONFKLGB != null)
				{
					if (LGMOONFKLGB.NJAPFKJDJBP != 0)
					{
						GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(LGMOONFKLGB.BOEJKPDMCBH);
						string text = HOMJKCMHFCE.CEKDGPMKOLP(80057, LGMOONFKLGB.CBLHHMLLKCE.ToString());
						ALMMPFIOPIG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM) + " " + text;
						GDHGEMNKJBC.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CBKAMNBKFLA);
					}
					else if (LGMOONFKLGB.BOEJKPDMCBH != 0)
					{
						GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(LGMOONFKLGB.BOEJKPDMCBH);
						string text2 = HOMJKCMHFCE.CEKDGPMKOLP(80057, LGMOONFKLGB.CBLHHMLLKCE.ToString());
						ALMMPFIOPIG.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE + " " + text2;
						GDHGEMNKJBC.text = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
						EKOIFHMCDJO.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById2.GPCAEFFCAME);
					}
				}
			}

			private void FLAMEJAMMIM()
			{
				ALMMPFIOPIG = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpText/Text_SkillName");
				GDHGEMNKJBC = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpText/Text_Describe");
				EKOIFHMCDJO = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpIcon/Icon_Skill");
			}

			public COFJFFCHIMP(Transform IIHMKDNGOAA)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				FLAMEJAMMIM();
			}

			public void OOBMAFNFHCM()
			{
			}
		}

		private RectTransform IIHMKDNGOAA;

		private CEAEFDODDFO AHIMLLJCLLP;

		private ScrollListChild MEKMODEEJDO;

		private List<COFJFFCHIMP> OFJKJKKKONM = new List<COFJFFCHIMP>();

		private Image FAECLJFBNFK;

		private RectTransform DHPKMGAKDNA;

		private RectTransform KFOAGCLHJKM;

		private Text FGEANDDHBBM;

		private Animation NGGAGLCLPCC;

		[CompilerGenerated]
		private void LBNGDBBLNHJ(object DMLAAAJAFLL)
		{
			IIHMKDNGOAA.gameObject.SetActive(value: false);
		}

		public void PKBKGFGNFBL(CEAEFDODDFO AHIMLLJCLLP)
		{
			this.AHIMLLJCLLP = AHIMLLJCLLP;
		}

		private void OONPCFFJLGJ()
		{
			BNMIMODLHDJ();
		}

		public void OOBMAFNFHCM()
		{
			uint num = Singleton<IPOOJMGOLIE>.Instance.PJCOHIPKNNH(AHIMLLJCLLP.BJHIGAPDGBP);
			GICAIAAJKCK dataById = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				FGEANDDHBBM.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				Sprite sprite = APCFNMEIDEM.CAANCDOBAJO(dataById.GPCAEFFCAME);
				if (sprite == null)
				{
					FAECLJFBNFK.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					FAECLJFBNFK.KJKHOEOBEPE(JLDANEKNAAH: true);
					FAECLJFBNFK.sprite = sprite;
				}
			}
			else
			{
				FGEANDDHBBM.text = HOMJKCMHFCE.OEFJKLGKDEC(140035);
				FAECLJFBNFK.sprite = APCFNMEIDEM.CAANCDOBAJO("Icon_ChrTalent_0");
			}
			DHPKMGAKDNA.gameObject.SetActive(value: false);
			KFOAGCLHJKM.gameObject.SetActive(value: false);
			List<JANPHCABLFB> list = Singleton<IPOOJMGOLIE>.Instance.CEIJBNIOFIH(AHIMLLJCLLP);
			if (list.Count == 0)
			{
				DHPKMGAKDNA.gameObject.SetActive(value: true);
			}
			else
			{
				KFOAGCLHJKM.gameObject.SetActive(value: true);
				foreach (JANPHCABLFB item in list)
				{
					if (item.BOEJKPDMCBH != 0)
					{
						COFJFFCHIMP cOFJFFCHIMP = new COFJFFCHIMP(Object.Instantiate(MEKMODEEJDO.childItem, MEKMODEEJDO.transform));
						cOFJFFCHIMP.PKBKGFGNFBL(item);
						OFJKJKKKONM.Add(cOFJFFCHIMP);
					}
				}
			}
			foreach (COFJFFCHIMP item2 in OFJKJKKKONM)
			{
				item2.OOBMAFNFHCM();
			}
		}

		public KDKBCLNIIGL(RectTransform IIHMKDNGOAA)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			IIHMKDNGOAA.gameObject.SetActive(value: false);
			FLAMEJAMMIM();
		}

		public void BNMIMODLHDJ()
		{
			AnimationState animationState = NGGAGLCLPCC.get_Item("Ani_CanvasGroup");
			animationState.speed = -1f;
			animationState.time = animationState.length;
			NGGAGLCLPCC.Play(animationState.name);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(animationState.time, (object DMLAAAJAFLL) =>
			{
				IIHMKDNGOAA.gameObject.SetActive(value: false);
			});
		}

		private void FLAMEJAMMIM()
		{
			UIBlockHepler uIBlockHepler = IIHMKDNGOAA.gameObject.AddComponent<UIBlockHepler>();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(Singleton<BAOMMGKLFOI>.Instance.EDENJOLENLH);
			if (mCCHHLJGDBF != null)
			{
				uIBlockHepler.MGPCJJANMAI(IIHMKDNGOAA, mCCHHLJGDBF.MLLNNPOCEDM.GetComponent<RectTransform>(), OONPCFFJLGJ);
			}
			FGEANDDHBBM = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpBg/GrpTop/GrpTitlle/Text_SpiralNum");
			FAECLJFBNFK = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpBg/GrpTop/GrpTitlle/Img_Icon");
			DHPKMGAKDNA = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(IIHMKDNGOAA, "GrpSkillInfo/Trans_GrpEmpty");
			KFOAGCLHJKM = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(IIHMKDNGOAA, "GrpSkillInfo/GrpList");
			MEKMODEEJDO = BJELBPNBMGF.HFDJAMHIMAA<ScrollListChild>(IIHMKDNGOAA, "GrpSkillInfo/GrpList/Viewport/Content");
			NGGAGLCLPCC = IIHMKDNGOAA.GetComponent<Animation>();
			NGGAGLCLPCC.playAutomatically = false;
		}

		public void FJCKNDEFDKB()
		{
			IIHMKDNGOAA.gameObject.SetActive(value: true);
			AnimationState animationState = NGGAGLCLPCC.get_Item("Ani_CanvasGroup");
			animationState.speed = 1f;
			animationState.time = 0f;
			NGGAGLCLPCC.Play(animationState.name);
		}
	}

	private class NCPJIHIFIFD
	{
		private Transform CMACGAJECOA;

		private Transform CPIFCCMACOF;

		private List<GameObject> MKPIAELINAN = new List<GameObject>();

		private List<GameObject> NPDLOKCHHNK = new List<GameObject>();

		private List<GameObject> PFPLLJLCBOK = new List<GameObject>();

		public void KEINHEAJLOD(uint MHNEDBJJAJC, int JJDBINEHHEK = 0, int PAPNJOHELJJ = 0)
		{
			HHKDFLPHHAJ hHKDFLPHHAJ = null;
			KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
			if (dataById != null)
			{
				hHKDFLPHHAJ = new FEFOOLPNOHD();
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById, JJDBINEHHEK);
			}
			MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
			if (dataById2 != null)
			{
				hHKDFLPHHAJ = new NEIFOMEECMH();
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById2, JJDBINEHHEK);
			}
			HLNADPBABED dataById3 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
			if (dataById3 != null)
			{
				hHKDFLPHHAJ = new JFACLGBDIKB();
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById3, JJDBINEHHEK);
			}
			if (hHKDFLPHHAJ == null)
			{
				Debug.LogError("enemyUnitData is null");
				return;
			}
			CPIFCCMACOF.gameObject.SetActive(value: true);
			CMACGAJECOA.gameObject.SetActive(value: false);
			int aIGHFDINNGE = Singleton<BAOMMGKLFOI>.Instance?.CEEBKOIEJJH ?? 0;
			List<int> list = hHKDFLPHHAJ.EOKLMPJCMEM(aIGHFDINNGE, JJDBINEHHEK);
			List<int> list2 = FKMFKJHEBJL.IPPGDILDPGC(hHKDFLPHHAJ.PDNOKILHGOI(aIGHFDINNGE, -1, JJDBINEHHEK));
			if (PAPNJOHELJJ > 0)
			{
				HNOIJIAPLAD dataById4 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
				if (dataById4 != null)
				{
					foreach (uint item in HOMJKCMHFCE.JPIBJONFMDH(dataById4.DABMILPHGHA).DOKNOCGBKBP)
					{
						ELCJBMGILCA dataById5 = LKPKEOCIFAI.JAONADGBNCC.GetDataById(item);
						if (dataById5 == null || dataById5.JMMBCAFFMFE != MHNEDBJJAJC)
						{
							continue;
						}
						uint aIGHFDINNGE2 = dataById5.DEGIHLKPONG;
						List<int> list3 = hHKDFLPHHAJ.EOKLMPJCMEM((int)aIGHFDINNGE2, JJDBINEHHEK);
						List<int> list4 = FKMFKJHEBJL.IPPGDILDPGC(hHKDFLPHHAJ.PDNOKILHGOI((int)aIGHFDINNGE2, -1, JJDBINEHHEK));
						foreach (int item2 in list3)
						{
							if (!list.Contains(item2))
							{
								list.Add(item2);
							}
						}
						foreach (int item3 in list4)
						{
							if (!list2.Contains(item3))
							{
								list2.Add(item3);
							}
						}
					}
				}
			}
			EDHBBGOFJJN(list, list2, CPIFCCMACOF.gameObject, PFPLLJLCBOK);
		}

		public void IHAKEHAGHGB(uint GLMHFKJLMDP)
		{
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
			if (pCODPEIDJAH != null)
			{
				CPIFCCMACOF.gameObject.SetActive(value: false);
				CMACGAJECOA.gameObject.SetActive(value: true);
				List<int> bJHPANLDDPJ = FKMFKJHEBJL.IPPGDILDPGC(pCODPEIDJAH.PEMGFIPJFAB);
				MPFFCIHCFII(pCODPEIDJAH.FCMPFBFIEEH, bJHPANLDDPJ, CMACGAJECOA.gameObject, NPDLOKCHHNK);
				EDHBBGOFJJN(pCODPEIDJAH.FCMPFBFIEEH, bJHPANLDDPJ, CMACGAJECOA.gameObject, MKPIAELINAN);
			}
		}

		private void PPPLKNDLHAM(GameObject BPNAMLNEDMJ, int DLLNHEHNJLO)
		{
			LuaBindingNew component = BPNAMLNEDMJ.GetComponent<LuaBindingNew>();
			component.GMBACJEEACH<Text>("mText_Element");
			Image image = component.GMBACJEEACH<Image>("mImg_Element");
			OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(DLLNHEHNJLO);
			if (dataById != null)
			{
				image.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_S");
			}
		}

		public NCPJIHIFIFD(Transform CMAFKBLHNHA, Transform INAGFNMNGNE)
		{
			CMACGAJECOA = CMAFKBLHNHA;
			CPIFCCMACOF = INAGFNMNGNE;
		}

		public void FBJIEIHOEDJ(uint DDABNHJGPMF, uint AOOILNFMBNF)
		{
			int DKEAKCEHBDF = 0;
			int PHKIHNGFFMD = 0;
			if (!DELGOMJCOHO.KIHMJELKGFM(DDABNHJGPMF, AOOILNFMBNF, ref DKEAKCEHBDF, ref PHKIHNGFFMD))
			{
				EDHBBGOFJJN((List<int>)null, (List<int>)null, CPIFCCMACOF.gameObject, PFPLLJLCBOK);
				return;
			}
			List<int> hBKFPLKGPHP = DGAGCDIJHME.EOKLMPJCMEM(DKEAKCEHBDF);
			List<int> bJHPANLDDPJ = FKMFKJHEBJL.IPPGDILDPGC(PHKIHNGFFMD);
			EDHBBGOFJJN(hBKFPLKGPHP, bJHPANLDDPJ, CPIFCCMACOF.gameObject, PFPLLJLCBOK);
		}

		private void EDHBBGOFJJN(List<int> HBKFPLKGPHP, List<int> BJHPANLDDPJ, GameObject IIHMKDNGOAA, List<GameObject> EAMNIMHLGAF)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			Transform transform = component.GMBACJEEACH<Transform>("mTrans_WeakRoot");
			Transform transform2 = component.GMBACJEEACH<Transform>("mTrans_WeakChild");
			if ((HBKFPLKGPHP == null || HBKFPLKGPHP.Count == 0) && (BJHPANLDDPJ == null || BJHPANLDDPJ.Count == 0))
			{
				transform.gameObject.SetActive(value: false);
				return;
			}
			transform.gameObject.SetActive(value: true);
			foreach (GameObject item in EAMNIMHLGAF)
			{
				item.gameObject.SetActive(value: false);
			}
			int num = 0;
			if (BJHPANLDDPJ != null && BJHPANLDDPJ.Count > 0)
			{
				for (int i = 0; i < BJHPANLDDPJ.Count; i++)
				{
					GameObject gameObject;
					if (num < EAMNIMHLGAF.Count)
					{
						gameObject = EAMNIMHLGAF.get_Item(num);
					}
					else
					{
						gameObject = Object.Instantiate(transform2.gameObject, transform);
						EAMNIMHLGAF.Add(gameObject);
					}
					gameObject.gameObject.SetActive(value: true);
					PPPLKNDLHAM(gameObject, BJHPANLDDPJ.get_Item(i));
					num++;
				}
			}
			if (HBKFPLKGPHP == null || HBKFPLKGPHP.Count <= 0)
			{
				return;
			}
			for (int j = 0; j < HBKFPLKGPHP.Count; j++)
			{
				GameObject gameObject2;
				if (num < EAMNIMHLGAF.Count)
				{
					gameObject2 = EAMNIMHLGAF.get_Item(num);
				}
				else
				{
					gameObject2 = Object.Instantiate(transform2.gameObject, transform);
					EAMNIMHLGAF.Add(gameObject2);
				}
				gameObject2.gameObject.SetActive(value: true);
				DEHAKPAMBHB(gameObject2, HBKFPLKGPHP.get_Item(j));
				num++;
			}
		}

		private void EDHBBGOFJJN(string OCKJMDGPFEB, List<int> BJHPANLDDPJ, GameObject IIHMKDNGOAA, List<GameObject> EAMNIMHLGAF)
		{
			List<int> list = null;
			if (!string.IsNullOrWhiteSpace(OCKJMDGPFEB))
			{
				string[] array = OCKJMDGPFEB.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				int num = array.Length;
				list = new List<int>();
				for (int i = 0; i < num; i++)
				{
					list.Add(int.Parse(array[i]));
				}
			}
			EDHBBGOFJJN(list, BJHPANLDDPJ, IIHMKDNGOAA, EAMNIMHLGAF);
		}

		private void DEHAKPAMBHB(GameObject BPNAMLNEDMJ, int DLLNHEHNJLO)
		{
			LuaBindingNew component = BPNAMLNEDMJ.GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Element");
			Image image = component.GMBACJEEACH<Image>("mImg_Element");
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(DLLNHEHNJLO);
			if (dataById != null)
			{
				text.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
				image.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_S");
			}
		}

		public void MHEEICBDOEE()
		{
			foreach (GameObject item in MKPIAELINAN)
			{
				Object.Destroy(item);
			}
			foreach (GameObject item2 in PFPLLJLCBOK)
			{
				Object.Destroy(item2);
			}
			foreach (GameObject item3 in NPDLOKCHHNK)
			{
				Object.Destroy(item3);
			}
		}

		private void MPFFCIHCFII(string OCKJMDGPFEB, List<int> BJHPANLDDPJ, GameObject IIHMKDNGOAA, List<GameObject> EAMNIMHLGAF)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			Transform transform = component.GMBACJEEACH<Transform>("mTrans_WeakBattleRoot");
			component.GMBACJEEACH<Transform>("mTrans_WeakBattleContent");
			Transform transform2 = component.GMBACJEEACH<Transform>("mTrans_WeakBattleChild");
			if (string.IsNullOrWhiteSpace(OCKJMDGPFEB) && (BJHPANLDDPJ == null || BJHPANLDDPJ.Count == 0))
			{
				transform.gameObject.SetActive(value: false);
				return;
			}
			foreach (GameObject item in EAMNIMHLGAF)
			{
				item.gameObject.SetActive(value: false);
			}
			int num = 0;
			if (BJHPANLDDPJ != null && BJHPANLDDPJ.Count > 0)
			{
				transform.gameObject.SetActive(value: true);
				for (int i = 0; i < BJHPANLDDPJ.Count; i++)
				{
					GameObject gameObject;
					if (num < EAMNIMHLGAF.Count)
					{
						gameObject = EAMNIMHLGAF.get_Item(num);
					}
					else
					{
						gameObject = Object.Instantiate(transform2.gameObject, transform);
						EAMNIMHLGAF.Add(gameObject);
					}
					gameObject.gameObject.SetActive(value: true);
					PPPLKNDLHAM(gameObject, BJHPANLDDPJ.get_Item(i));
					num++;
				}
			}
			if (string.IsNullOrWhiteSpace(OCKJMDGPFEB))
			{
				return;
			}
			string[] array = OCKJMDGPFEB.Split(',');
			transform.gameObject.SetActive(value: true);
			for (int j = 0; j < array.Length; j++)
			{
				GameObject gameObject2;
				if (num < EAMNIMHLGAF.Count)
				{
					gameObject2 = EAMNIMHLGAF.get_Item(num);
				}
				else
				{
					gameObject2 = Object.Instantiate(transform2.gameObject, transform);
					EAMNIMHLGAF.Add(gameObject2);
				}
				gameObject2.gameObject.SetActive(value: true);
				DEHAKPAMBHB(gameObject2, int.Parse(array[j]));
				num++;
			}
		}
	}

	public static class DELGOMJCOHO
	{
		public static bool KIHMJELKGFM(uint DDABNHJGPMF, uint AOOILNFMBNF, ref int DKEAKCEHBDF, ref int PHKIHNGFFMD)
		{
			DDFBCBCFPEC dataById = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(AOOILNFMBNF);
			if (dataById == null)
			{
				return false;
			}
			KILFIHGDDBN dataById2 = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(DDABNHJGPMF);
			if (dataById2 == null)
			{
				return false;
			}
			uint num = dataById.ENDIAEJLCGL[0];
			if (LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(num) == null)
			{
				return false;
			}
			uint cBLHHMLLKCE = dataById.MGGLMBMIOLE + dataById2.JAIKEODLIDN;
			uint dEGIHLKPONG = ICHEICDKADB(dataById, dataById2);
			DGAGCDIJHME.AOLHCJJKHBA(new DGAGCDIJHME.ONJMADNODMM
			{
				CBLHHMLLKCE = (int)cBLHHMLLKCE,
				MPNPDDJICHI = (int)num,
				DEGIHLKPONG = (int)dEGIHLKPONG
			}, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out var _);
			return true;
		}

		public static uint ICHEICDKADB(DDFBCBCFPEC DJNJNOJJDFF, KILFIHGDDBN HGEOIBPELEA)
		{
			if (DJNJNOJJDFF.AIGHFDINNGE != 0)
			{
				return DJNJNOJJDFF.AIGHFDINNGE;
			}
			return HGEOIBPELEA.FLAJPNPHHJE;
		}
	}

	public class LPBBJDAGFIL
	{
		public DOJMNCEFIOO FHMAHPLLGCK;

		public int IMBDBDFDNLH;

		public LPBBJDAGFIL(DOJMNCEFIOO FHMAHPLLGCK, int IMBDBDFDNLH)
		{
			this.FHMAHPLLGCK = FHMAHPLLGCK;
			this.IMBDBDFDNLH = IMBDBDFDNLH;
		}
	}

	public class PMIECOOIPCJ
	{
		private Transform DEIBLCFILNP;

		private LuaBindingNew KNBLGJIEIEO;

		private CCLIEPEBJPB GCJKPDLBMCJ;

		public List<GameObject> CECACHEBJJF = new List<GameObject>();

		private uint DAMDDNBNJMP;

		public void CEGHADGLAIN()
		{
			if (GCJKPDLBMCJ.ABEEGMLFIFM == null)
			{
				KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_ExclusiveEffect").gameObject.SetActive(value: false);
				return;
			}
			KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_ExclusiveEffect").gameObject.SetActive(value: true);
			KNBLGJIEIEO.GMBACJEEACH<Text>("mText_Name1").text = GCJKPDLBMCJ.ABEEGMLFIFM.LOFOELMBDBM.EFBNCCHMFCE;
			string text = GCJKPDLBMCJ.AGIJELEGHFM(GCJKPDLBMCJ.ABEEGMLFIFM.IHCHOJFOAAJ);
			KNBLGJIEIEO.GMBACJEEACH<Text>("mTextFit_Describe1").text = text;
			bool flag = Singleton<JPNCPBHPNLA>.Instance.AEHJFOBNOHA(DAMDDNBNJMP, GCJKPDLBMCJ.CMJCEJMNODO, OEKIKHICBGH: false);
			KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_Activated").gameObject.SetActive(flag);
			KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_NotActivated").gameObject.SetActive(!flag);
		}

		public void IKKLAJMJNFA()
		{
			HOOKCBGHHLC hOOKCBGHHLC = GCJKPDLBMCJ.AMOOGBFOCCJ;
			KNBLGJIEIEO.GMBACJEEACH<Text>("mText_SkillName").text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE;
			string text = GCJKPDLBMCJ.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
			KNBLGJIEIEO.GMBACJEEACH<Text>("mTextFit_Describe").text = text;
			Text text2 = KNBLGJIEIEO.GMBACJEEACH<Text>("mTextFit_Introduction");
			if ((bool)text2)
			{
				text2.text = GCJKPDLBMCJ.HLBEMDFFEFE.HPIFBBHAPHL.EFBNCCHMFCE;
			}
		}

		public void CFODCDNFINB()
		{
			bool flag = OEEJAAFBBLD();
			bool flag2 = JFMJBOAIAMP() > 0;
			KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_PartsSkill").gameObject.SetActive(flag | flag2);
		}

		public PMIECOOIPCJ(Transform IIHMKDNGOAA, bool INMEABIJNIM = true)
		{
			if (INMEABIJNIM)
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				DEIBLCFILNP = component.GMBACJEEACH<Transform>("mTrans_WeaponSkillInfo");
			}
			else
			{
				DEIBLCFILNP = IIHMKDNGOAA;
			}
		}

		public void MHEEICBDOEE()
		{
			foreach (GameObject item in CECACHEBJJF)
			{
				Object.Destroy(item);
			}
		}

		public void PKBKGFGNFBL(CCLIEPEBJPB GCJKPDLBMCJ, uint GLMHFKJLMDP = 0u)
		{
			DAMDDNBNJMP = ((GLMHFKJLMDP == 0) ? Singleton<BAOMMGKLFOI>.Instance.PPNGODFBGID : GLMHFKJLMDP);
			DEIBLCFILNP.gameObject.SetActive(value: true);
			KNBLGJIEIEO = DEIBLCFILNP.GetComponent<LuaBindingNew>();
			this.GCJKPDLBMCJ = GCJKPDLBMCJ;
			IKKLAJMJNFA();
			CEGHADGLAIN();
			CEKIJBMBCPL();
			CFODCDNFINB();
		}

		public bool OEEJAAFBBLD()
		{
			bool result = false;
			List<PACDLCIAFCK> list = GCJKPDLBMCJ.GDKHHJGGEKA();
			if (list == null || list.Count == 0)
			{
				KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_GroupSkill").gameObject.SetActive(value: false);
			}
			else
			{
				result = true;
				PACDLCIAFCK pACDLCIAFCK = list.get_Item(0);
				MNBCNOONEKO mNBCNOONEKO = pACDLCIAFCK.CDLJAPOLIKM;
				KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_GroupSkill").gameObject.SetActive(value: true);
				CCLIEPEBJPB.DKGCGHDLDOM(KNBLGJIEIEO.GMBACJEEACH<Text>("mText_Skill"), mNBCNOONEKO, GCJKPDLBMCJ);
				KNBLGJIEIEO.GMBACJEEACH<Image>("mImg_SuitIcon").sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
				string text = pACDLCIAFCK.LNABHCKBNJK();
				KNBLGJIEIEO.GMBACJEEACH<Text>("mTextFit_GroupDescribe").text = text;
			}
			return result;
		}

		public int JFMJBOAIAMP()
		{
			KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_OtherPartsSkillDescribe1").KJKHOEOBEPE(JLDANEKNAAH: false);
			return 0;
		}

		public void CEKIJBMBCPL()
		{
			_ = GCJKPDLBMCJ.AMOOGBFOCCJ;
			Transform transform = KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_SpecificSkill");
			transform.gameObject.SetActive(value: false);
			if (GCJKPDLBMCJ.CEPNDKMJNJP == null)
			{
				return;
			}
			transform.gameObject.SetActive(GCJKPDLBMCJ.CEPNDKMJNJP.Count > 0);
			Transform transform2 = KNBLGJIEIEO.GMBACJEEACH<Transform>("mTrans_SpecificSkillDesItem");
			for (int i = 0; i < GCJKPDLBMCJ.CEPNDKMJNJP.Count; i++)
			{
				HOOKCBGHHLC hOOKCBGHHLC = GCJKPDLBMCJ.CEPNDKMJNJP.get_Item(i);
				Transform transform3;
				if (transform.childCount > i + 1)
				{
					transform3 = transform.GetChild(i + 1);
				}
				else
				{
					transform3 = Object.Instantiate(transform2.transform, transform.transform);
					CECACHEBJJF.Add(transform3.gameObject);
				}
				LuaBindingNew component = transform3.GetComponent<LuaBindingNew>();
				string text = GCJKPDLBMCJ.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
				component.GMBACJEEACH<Text>("mTextFit_Describe").text = text;
			}
		}
	}

	public enum CKLMGEBLGBE
	{
		Reduce = -1,
		NoChange,
		Add
	}

	private enum LAJGLDOBIEM
	{
		Panel,
		EnemyCamp,
		Skill
	}

	[CompilerGenerated]
	private sealed class EPCLAAKAMGE
	{
		public DKNLBJLDEBP core;

		public OEDHFKOHAFO _003C_003E4__this;

		internal void LCNPGFFHMNP()
		{
			if (core == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL((!_003C_003E4__this.KDEJOBGCKGP.JFCJJOCOLOD) ? HOMJKCMHFCE.OEFJKLGKDEC(398052) : HOMJKCMHFCE.OEFJKLGKDEC(398066));
				return;
			}
			_003C_003E4__this.GLKINBBJDDK.ELENPDOMPDI(core);
			_003C_003E4__this.KHPHKEFOMJM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public EPCLAAKAMGE()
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
	private sealed class JKJFACHFBFM
	{
		public OIJFLKHENML talentItemData;

		internal void LBMGGFGLIEJ(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(talentItemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 1001uL, null, LEOJMAMPPDH: true);
		}

		public JKJFACHFBFM()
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
	private sealed class IOPEBDMLGAB
	{
		public OIJFLKHENML talentItemData;

		public IOPEBDMLGAB()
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

		internal void OBGIBBFGGOE(GameObject go)
		{
			NLMJDPDDGON.JLKLAKGIIAK(talentItemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 1001uL, null, LEOJMAMPPDH: true);
		}
	}

	private LCHCIMGPDLE GLKINBBJDDK;

	private CDPJHFLJLIL GJDIJGGLPAO;

	private Transform JJFMEOFAKBH;

	private Transform DOGEAHKILJP;

	private Transform OLJPABCANJJ;

	private Transform AADDBOCDBCL;

	private Transform LGLHLLPLCGL;

	private Transform BFFNDIBINJA;

	private Transform CJJFGGOPGAJ;

	private Image LOKCDINHACO;

	private Image NKAJAHBHPPA;

	private Image BNPJNIPFHIL;

	private Image FEMDPOAOMOD;

	private Text PBHJPJLFMJP;

	private Text ELLOOIEGFHH;

	private Text DFDLJBDPMOD;

	private Text NIAMNMKNFIM;

	private Transform JCMFKEBHJDC;

	private Transform KJCHLIAMLOB;

	private Transform LLPPBHAGCDH;

	private Image PGPAHPODFBG;

	private Image NCINBJCAICL;

	private Text PNBCJBMMNAC;

	private RectTransform DMBKKODLOCB;

	private RectTransform FJEELAOKEDK;

	private RectTransform MIHBMDAIEFE;

	private RectTransform NBPDKAEGLHH;

	private ScrollRect FGMEHKFNJNC;

	private ScrollRect CLLIBIDKIOJ;

	private ScrollRect HBOEJAHCHBP;

	private ScrollRect JAFGBMIIHEK;

	private RectTransform FPEJENOOLMF;

	private RectTransform PMBLAADJHPO;

	private Text JMFGAJCDLJM;

	private Text HFFPNKOFIFF;

	private ILCKKKHKFNM HDCNGNJNNNK;

	public static bool DJAMJFNIMCG;

	private GameObject ECHGGMBBBJH;

	private GameObject LJAHGGFKJHH;

	private Transform GNIENPGJPHB;

	private Image IFNOMJCNEDL;

	private Transform LHLCAJLKGBM;

	private FOPHFLKLKBN[] BKKEKIMJGKJ;

	private FOPHFLKLKBN[] HEHFLKGCLME;

	private int[] JMNHGCGAOAE;

	private List<GKEFFGMGNHM> DHCJMIMGHOL = new List<GKEFFGMGNHM>(5);

	private List<JKHEDKLIMPE> GBOAAMGEMOE = new List<JKHEDKLIMPE>(5);

	private Transform IGPEMLAHCIK;

	private Transform BOHODMLEFPA;

	private Transform GLIJAJLNNFE;

	private Transform MOMNMHPDDNF;

	private GameObject IKGHAFJDHCJ;

	private List<GameObject> IHMMCBLEDBG = new List<GameObject>();

	private Transform LILELCCEFOK;

	private Button PPCCLHPFJHI;

	private Button BOGFODKPCDC;

	private Button NBLKPHEHOEI;

	private GFButton BGILANBOOAJ;

	private GFButton HFCGEAHAOKC;

	private Transform KHPHKEFOMJM;

	private Transform GMBCBBFGBJB;

	private Text LCICALDFPMN;

	private Text DCEHDDHOKCA;

	private Text BLHEBGGAHIK;

	private Image DOEGOMJMIHC;

	private Image CEBAMOOIFFH;

	private Text IDFFMPGFIDB;

	private Text OGKBJMMIBGO;

	private Transform JCNDDBMBKDN;

	private Image BJCPHCIIIGH;

	private Transform ENOMINJJLNB;

	private Image OOECHJMIHNI;

	private Image OLFJKPNDPEC;

	private Image PEEBMJMKCNH;

	private Transform HLKDNJHBLDM;

	private Image FHNMAGOKJAI;

	private Transform JKDCEELHDFN;

	private Transform KAIEBCAHMMK;

	private Text BDHGENFLMOF;

	private Image ENACOOKCMKG;

	private Text OOAMDEDABII;

	private Transform NPNGNNGABKA;

	private GFPSScrollInput CCOIKBDEMLP;

	private GFPSScrollInput AMBPNBJHAJC;

	private GFPSScrollInput NCJOHLMMJLG;

	private GFPSNavigableGrid KGIPOHNFFLE;

	private HHKDFLPHHAJ LNPMKHJONMF;

	private int CAECOLBHEME;

	private uint JCLKFHGJBNI;

	private static long PPNGODFBGID;

	public static bool CHIKBNGLJJG;

	private GameObject NMGPCCCJHCE;

	public static uint GKEEJACLPKF;

	private PMIALALGPDJ FMFJLNHPMFO;

	private GFButton IJINPOMMAJP;

	private GFButton PFALNADCPHA;

	private Image OFDDBCDPPDE;

	private Image CIFFHIKCCIJ;

	private Transform OLCDBDCGGCK;

	private Text CJKEPPBLBGN;

	private Transform LKIOGOLDHNA;

	private NCPJIHIFIFD JEENCEDMGHJ;

	private PMIECOOIPCJ DEIBLCFILNP;

	private IPJEBGDPLAL CECJHNFPEKF;

	private List<uint> EGJBONAMMPH = new List<uint>();

	private DevelopProperty[] KBDJDFOGLBG = new DevelopProperty[8]
	{
		DevelopProperty.Hp,
		DevelopProperty.Pow,
		DevelopProperty.ShieldArmor,
		DevelopProperty.MaxWillValue,
		DevelopProperty.Crit,
		DevelopProperty.CritMult,
		DevelopProperty.MaxAp,
		DevelopProperty.MaxShieldHp
	};

	private HIDInputBindPage NDKCJEMFABN;

	private HIDInputBindPage DEPGBKAJFPP;

	private HIDInputBindPage HNBHGJLBJEI;

	private LuaBindingNew LEMNPHKOGLE;

	private UIBlockHepler KNNDMCKLLHL;

	private UIBlockHepler KFAPFCLIPOH;

	private GFPSNavigableGrid GJGEMLGHLKG;

	private EOICOPLMKAL KDEJOBGCKGP;

	public static bool LHCIBKEBMLM;

	private CCLIEPEBJPB JPEAMCBKFNF;

	private List<GameObject> JJBMLDJDHBK = new List<GameObject>();

	private List<GameObject> IBDBJJBPAJE = new List<GameObject>();

	private UIContainer FGGBPKAHCOG;

	private GameObject FEIFHIPBBOO;

	private GameObject PCCNPMBOMCN;

	private GameObject JAKNKDJIIOF;

	private GameObject JDDAACHCGNH;

	private HIDInputActionBinding MCDBNPLDDBA;

	private HIDInputActionBinding HGOOOBMDDCL;

	public void HFOAJBCBECL(bool PGMLOMPILPP, uint HJLIHJHLABC, uint NALPLMBNOEO)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(HJLIHJHLABC);
		if (dataById == null)
		{
			return;
		}
		NKAJAHBHPPA.sprite = APCFNMEIDEM.BFPDFLJOIIE("Monster", dataById.GECJANICDID);
		_ = dataById.FEEFMPNHIOM;
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.FEEFMPNHIOM);
		FEMDPOAOMOD.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
		ELLOOIEGFHH.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), NALPLMBNOEO);
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		JMFGAJCDLJM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JNKJGPLPKNN);
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		EGJBONAMMPH.Clear();
		if (dataById.KOPGIMBDJJB != 0)
		{
			GCBBGFMLILF(dataById.KOPGIMBDJJB);
		}
		if (dataById.ODPBAFHHPOP != 0)
		{
			GCBBGFMLILF(dataById.ODPBAFHHPOP);
		}
		if (dataById.FKNJFMALPBJ != 0)
		{
			GCBBGFMLILF(dataById.FKNJFMALPBJ);
		}
		if (dataById.CJLMGGHBLBA != 0)
		{
			GCBBGFMLILF(dataById.CJLMGGHBLBA);
		}
		if (dataById.CGGEECAOBGO != 0)
		{
			GCBBGFMLILF(dataById.CGGEECAOBGO);
		}
		if (dataById.GCPLFFLKGMH != 0)
		{
			GCBBGFMLILF(dataById.GCPLFFLKGMH);
		}
		foreach (uint item in dataById.ODBKPMEJLCO)
		{
			GCBBGFMLILF(item);
		}
		foreach (JKHEDKLIMPE item2 in GBOAAMGEMOE)
		{
			item2.OCJHPGDFPFE(IMBDBDFDNLH: false);
			item2.LLJMDMEOLKJ.SetActive(value: false);
		}
		int num = 0;
		foreach (uint item3 in EGJBONAMMPH)
		{
			JKHEDKLIMPE jKHEDKLIMPE = BMCPBBEPGLC(num++);
			jKHEDKLIMPE.LLJMDMEOLKJ.SetActive(value: true);
			jKHEDKLIMPE.NMDMDCJBLIN(item3);
		}
		NAGIOBDKLMH(HMBABJLDMLO: false);
	}

	private void FLHMAFECGBD()
	{
		if (HGOOOBMDDCL != null)
		{
			LEMNPHKOGLE.JPHOEGPCOOL(HGOOOBMDDCL);
		}
		HGOOOBMDDCL = LEMNPHKOGLE.PCADGMCDCHB(HNBHGJLBJEI, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, KFAPFCLIPOH.LCCOHDGFPLE(), LEMNPHKOGLE.GMBACJEEACH<GFButton>("mBtnCloseDes_PS").transform.parent.GetComponent<RectTransform>());
		GJGEMLGHLKG.enabled = false;
	}

	private void NAGIOBDKLMH(bool HMBABJLDMLO)
	{
		if ((bool)LLPPBHAGCDH)
		{
			LLPPBHAGCDH.gameObject.SetActive(!HMBABJLDMLO);
		}
	}

	public void PPDEDLHNEIA()
	{
		LILELCCEFOK.gameObject.SetActive(value: true);
		IGPEMLAHCIK.gameObject.SetActive(value: false);
		DPINMHIGJBG(JPEAMCBKFNF.AMOOGBFOCCJ);
		int num = 0;
		for (int i = 0; i < KAIEBCAHMMK.childCount; i++)
		{
			KAIEBCAHMMK.GetChild(i).gameObject.SetActive(i < JPEAMCBKFNF.HONDMKDLIFG.Count);
		}
		foreach (uint item in JPEAMCBKFNF.HONDMKDLIFG)
		{
			_ = item;
			Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(KAIEBCAHMMK.GetChild(num).gameObject.transform, "Img_QualityColor");
			image.color = Color.gray;
			image.gameObject.SetActive(value: false);
			KAIEBCAHMMK.gameObject.SetActive(value: true);
			PACDLCIAFCK pACDLCIAFCK = JPEAMCBKFNF.JLMDPNLJOCM(num);
			if (pACDLCIAFCK != null)
			{
				image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL);
				image.gameObject.SetActive(value: true);
			}
			num++;
		}
		KAIEBCAHMMK.gameObject.SetActive(JPEAMCBKFNF.HONDMKDLIFG.Count > 0);
		if (JPEAMCBKFNF.ABNCCEFKMDP != 0 && JPEAMCBKFNF.IILPPJKCLIO >= 4)
		{
			_ = !JPEAMCBKFNF.OCPCPAPOHFG;
		}
		else
			_ = 0;
		FHNMAGOKJAI.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + JPEAMCBKFNF.ABNCCEFKMDP + "_S");
	}

	private void EGBJFJGCLAB(CCLIEPEBJPB JPEAMCBKFNF)
	{
		FGGBPKAHCOG.transform.parent.gameObject.SetActive(JPEAMCBKFNF != null);
		if (JPEAMCBKFNF == null)
		{
			return;
		}
		ENOMINJJLNB.gameObject.SetActive(value: false);
		DOEGOMJMIHC.sprite = APCFNMEIDEM.LHBOAKNAHIG(JPEAMCBKFNF.IJAPOAHAAJM);
		CEBAMOOIFFH.sprite = APCFNMEIDEM.DFDJADKKMKI(JPEAMCBKFNF.IJAPOAHAAJM);
		OLFJKPNDPEC.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JPEAMCBKFNF.IILPPJKCLIO, OLFJKPNDPEC.color.a);
		PEEBMJMKCNH.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JPEAMCBKFNF.IILPPJKCLIO);
		if (JPEAMCBKFNF.ABNCCEFKMDP != 0)
		{
			BJCPHCIIIGH.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + JPEAMCBKFNF.ABNCCEFKMDP + "_S");
		}
		BJCPHCIIIGH.transform.parent.gameObject.SetActive(JPEAMCBKFNF.ABNCCEFKMDP != 0);
		OOECHJMIHNI.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JPEAMCBKFNF.IILPPJKCLIO);
		DCEHDDHOKCA.text = JPEAMCBKFNF.MOLMKCBPIAH;
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(JPEAMCBKFNF.NLCEOGLCJCH);
		if (dataById != null)
		{
			OGKBJMMIBGO.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		IDFFMPGFIDB.text = JPEAMCBKFNF.MDBLJLPALOK.MOLMKCBPIAH.EFBNCCHMFCE;
		string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), JPEAMCBKFNF.CBLHHMLLKCE.ToString());
		string arg2 = JPEAMCBKFNF.BFDIEKBOAAL.ToString();
		BLHEBGGAHIK.text = $"<color=#efefef>{arg}</color>/{arg2}";
		LCICALDFPMN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), JPEAMCBKFNF.CBLHHMLLKCE.ToString());
		LCICALDFPMN.transform.parent.gameObject.SetActive(value: true);
		List<LPBBJDAGFIL> list = new List<LPBBJDAGFIL>();
		foreach (DOJMNCEFIOO item2 in HOMJKCMHFCE.PJINIDGHPHA())
		{
			int num = JPEAMCBKFNF.DCAFDCDJAIG(item2.MGAHHAMNLIM, (int)JPEAMCBKFNF.CBLHHMLLKCE, (int)JPEAMCBKFNF.ABNCCEFKMDP);
			if (num > 0)
			{
				LPBBJDAGFIL item = new LPBBJDAGFIL(item2, num);
				list.Add(item);
			}
		}
		list.Sort((LPBBJDAGFIL x, LPBBJDAGFIL y) => (int)(x.FHMAHPLLGCK.CJNEODFGAGP - y.FHMAHPLLGCK.CJNEODFGAGP));
		foreach (GameObject item3 in JJBMLDJDHBK)
		{
			item3.SetActive(value: false);
		}
		List<DOJMNCEFIOO> list2 = FDGHCFBLJGJ();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			LPBBJDAGFIL lPBBJDAGFIL = list.get_Item(num2);
			bool flag = false;
			DevelopProperty nKDPKJDDACC = DevelopProperty.None;
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				if (list2.get_Item(num3).MGAHHAMNLIM == lPBBJDAGFIL.FHMAHPLLGCK.MGAHHAMNLIM)
				{
					flag = true;
					nKDPKJDDACC = list2.get_Item(num3).MGAHHAMNLIM.FGGNFGFHFCG();
					break;
				}
			}
			if (flag)
			{
				GameObject gameObject = null;
				if (num2 < JJBMLDJDHBK.Count)
				{
					gameObject = JJBMLDJDHBK.get_Item(num2);
				}
				else
				{
					gameObject = Object.Instantiate(LJAHGGFKJHH, JKDCEELHDFN);
					JJBMLDJDHBK.Add(gameObject);
				}
				new FOPHFLKLKBN(gameObject.transform, nKDPKJDDACC, lPBBJDAGFIL.FHMAHPLLGCK.ONPPIBBFNDF == 2).HEFNMPNECFI(num2, lPBBJDAGFIL.IMBDBDFDNLH, 0, 0);
				gameObject.SetActive(value: true);
			}
		}
		for (int num4 = 0; num4 < IHMMCBLEDBG.Count; num4++)
		{
			GameObject gameObject2 = IHMMCBLEDBG.get_Item(num4);
			Transform transform = gameObject2.transform.Find("Trans_On");
			Transform transform2 = gameObject2.transform.Find("Trans_Off");
			if (JPEAMCBKFNF.ABNCCEFKMDP <= num4)
			{
				transform.gameObject.SetActive(value: false);
				transform2.gameObject.SetActive(value: true);
			}
			else
			{
				transform.gameObject.SetActive(value: true);
				transform2.gameObject.SetActive(value: true);
			}
		}
	}

	public void MPCNKJNKGOL(bool PGMLOMPILPP, HPHKNEEAIHA IOJPEFJHEJM, int JJDBINEHHEK)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		HHKDFLPHHAJ hHKDFLPHHAJ = (LNPMKHJONMF = IOJPEFJHEJM.HHKDFLPHHAJ);
		GKEEJACLPKF = LNPMKHJONMF.HFGLBPFJAHK;
		NKAJAHBHPPA.sprite = APCFNMEIDEM.EGJBNPIIMNB(hHKDFLPHHAJ.NBAJHIOHHID, LNPMKHJONMF.OMBMBNHHFID);
		_ = hHKDFLPHHAJ.BGNGHDPGLFL;
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(hHKDFLPHHAJ.BGNGHDPGLFL);
		FEMDPOAOMOD.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById.HJANMMINPGN);
		ELLOOIEGFHH.text = hHKDFLPHHAJ.MOLMKCBPIAH;
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), JJDBINEHHEK);
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		BJDMBPPFJHO bJDMBPPFJHO = ((GEDOJPFMCMG)IOJPEFJHEJM)?.MDOEPDEILIN;
		for (int i = 0; i < HEHFLKGCLME.Length; i++)
		{
			if (HEHFLKGCLME[i].GKOMBKJDDLB)
			{
				if (HEHFLKGCLME[i].HDCHGNJBKCA == DevelopProperty.MaxWillValue && bJDMBPPFJHO != null)
				{
					int iMBDBDFDNLH = bJDMBPPFJHO.JOKJKBCBJAG(DevelopProperty.WillValue, false);
					int num = bJDMBPPFJHO.JOKJKBCBJAG(DevelopProperty.MaxWillValue, false);
					HEHFLKGCLME[i].HEFNMPNECFI(i, iMBDBDFDNLH, num, num);
					continue;
				}
				int num2 = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
				DevelopProperty developProperty = HEHFLKGCLME[i].HDCHGNJBKCA.EOAAEMDGJDP();
				int iLDEBEKHMED = num2;
				int eMGOLGOGIHC = num2;
				if (developProperty != DevelopProperty.None)
				{
					iLDEBEKHMED = bJDMBPPFJHO.JOKJKBCBJAG(developProperty, false);
					eMGOLGOGIHC = bJDMBPPFJHO.JOKJKBCBJAG(developProperty, true);
				}
				HEHFLKGCLME[i].HEFNMPNECFI(i, num2, iLDEBEKHMED, eMGOLGOGIHC);
			}
			else
			{
				int iMBDBDFDNLH2 = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
				HEHFLKGCLME[i].HEFNMPNECFI(i, iMBDBDFDNLH2, 0, 0);
			}
		}
		HDCNGNJNNNK.NJJGCEIPKMG(hHKDFLPHHAJ.AENAHKGIEBP);
		JMFGAJCDLJM.text = hHKDFLPHHAJ.CBKAMNBKFLA;
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.FJOOHIGDMOB, BMFPEGIEJLN: true);
		for (int j = 0; j < hHKDFLPHHAJ.LCOIOMAKEDO.Count; j++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.LCOIOMAKEDO.get_Item(j));
		}
		JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.DNMLOLFKAHF);
		for (int k = 0; k < hHKDFLPHHAJ.HEENKKEOHHD.Count; k++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.HEENKKEOHHD.get_Item(k));
		}
		JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.PPDNNMDMBMH);
		JJPGNMNLICG(DHCJMIMGHOL, hHKDFLPHHAJ.IDBEOJLBKAG);
		MKADFMJNHOI(DHCJMIMGHOL);
		NAGIOBDKLMH(HMBABJLDMLO: false);
	}

	private void DEHAKPAMBHB()
	{
		FGMEHKFNJNC.verticalNormalizedPosition = 1f;
		CLLIBIDKIOJ.verticalNormalizedPosition = 1f;
		HBOEJAHCHBP.horizontalNormalizedPosition = 1f;
		JAFGBMIIHEK.horizontalNormalizedPosition = 1f;
		OLJPABCANJJ.gameObject.SetActive(value: false);
		AADDBOCDBCL.gameObject.SetActive(value: false);
		LGLHLLPLCGL.gameObject.SetActive(value: false);
		BFFNDIBINJA.gameObject.SetActive(value: false);
	}

	public void NBPIFFMOFEF(EOICOPLMKAL GOIGHHDIENL, Dictionary<uint, GBCMAJFDKEH.DOMPOBKPHAB> BGEGMMKCLPL = null)
	{
		LHCIBKEBMLM = false;
		DEHAKPAMBHB();
		LHCIBKEBMLM = false;
		OLJPABCANJJ.gameObject.SetActive(value: true);
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		CHIKBNGLJJG = true;
		KDEJOBGCKGP = GOIGHHDIENL;
		GKEEJACLPKF = KDEJOBGCKGP.HFGLBPFJAHK;
		int dFEOLOMNKLF = GOIGHHDIENL.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
		BNKCMCOAKNM(GOIGHHDIENL, GOIGHHDIENL.JJDBINEHHEK, dFEOLOMNKLF, null, LDDIMLHHKIC: false, BGEGMMKCLPL);
		FGMEHKFNJNC.transform.parent.gameObject.SetActive(value: true);
		IIJHIEDAOBF(KDEJOBGCKGP.ABJMLBBDLJF, KDEJOBGCKGP.JONOLPJOCKG);
	}

	public void AOFFCGLAPLA(uint HJLIHJHLABC, uint NALPLMBNOEO)
	{
		LHCIBKEBMLM = false;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = Vector3.zero;
		DEHAKPAMBHB();
		BFFNDIBINJA.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		HFOAJBCBECL(PGMLOMPILPP: false, HJLIHJHLABC, NALPLMBNOEO);
	}

	private void KICEGALJALD(PCODPEIDJAH KHPNDKKKENF, ref List<GKEFFGMGNHM> AMFFBEFFJDH, uint MFEDIPDEJIO)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(KHPNDKKKENF.AGOHCPGMALE);
		JJPGNMNLICG(AMFFBEFFJDH, dataById, BMFPEGIEJLN: true);
		for (int i = 0; i <= MFEDIPDEJIO; i++)
		{
			if (i > KHPNDKKKENF.MFEDIPDEJIO)
			{
				continue;
			}
			uint num = (uint)(KHPNDKKKENF.MFEDIPDEJIO * 100 + i + 1);
			INANBOKMMBD dataById2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item in dataById2.DOBLPHAOLEE)
			{
				HOOKCBGHHLC dataById3 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
				if (dataById3 != null)
				{
					int num2 = NGHAKMHBNEA(AMFFBEFFJDH, item);
					if (num2 < 0)
					{
						JJPGNMNLICG(AMFFBEFFJDH, dataById3, BMFPEGIEJLN: false);
					}
					else
					{
						AMFFBEFFJDH.set_Item(num2, new GKEFFGMGNHM(dataById3, BPLAIKECKJD: false));
					}
				}
			}
		}
		AMFFBEFFJDH.Sort((GKEFFGMGNHM a, GKEFFGMGNHM b) =>
		{
			int num3 = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
			return (num3 != 0) ? num3 : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
		});
	}

	public static void KICEGALJALD(EOICOPLMKAL HFFBNOLPGEK, ref List<GKEFFGMGNHM> FJOOBPFCDKN)
	{
		FJOOBPFCDKN.Clear();
		foreach (uint item in HFFBNOLPGEK.OLMGEKNINHE)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			FJOOBPFCDKN.Add(new GKEFFGMGNHM(dataById, HFFBNOLPGEK.DMJJIOJFMPI.BJHIGAPDGBP == item));
		}
		FJOOBPFCDKN.Sort((GKEFFGMGNHM a, GKEFFGMGNHM b) =>
		{
			int num = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
			return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
		});
	}

	private void CFHCJHFGPCO(uint GLMHFKJLMDP)
	{
		JKJFACHFBFM CS_0024_003C_003E8__locals3 = new JKJFACHFBFM();
		if (GLMHFKJLMDP == 0)
		{
			return;
		}
		uint num = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP).FJDJDGKLNGK;
		CS_0024_003C_003E8__locals3.talentItemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (CS_0024_003C_003E8__locals3.talentItemData != null)
		{
			OFDDBCDPPDE.sprite = APCFNMEIDEM.JDOODAFMHIC((int)num);
			MHCKECCEIAH.DCCGIKDBLPO(IJINPOMMAJP.gameObject).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals3.talentItemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 1001uL, null, LEOJMAMPPDH: true);
			};
		}
	}

	private void IIMCOCEMPFO(EOICOPLMKAL HFFBNOLPGEK)
	{
		IOPEBDMLGAB CS_0024_003C_003E8__locals3 = new IOPEBDMLGAB();
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		uint num = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(HFFBNOLPGEK.ABJMLBBDLJF).FJDJDGKLNGK;
		CS_0024_003C_003E8__locals3.talentItemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (CS_0024_003C_003E8__locals3.talentItemData != null)
		{
			OFDDBCDPPDE.sprite = APCFNMEIDEM.JDOODAFMHIC((int)num);
			MHCKECCEIAH.DCCGIKDBLPO(IJINPOMMAJP.gameObject).onClick = (GameObject go) =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals3.talentItemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 1001uL, null, LEOJMAMPPDH: true);
			};
		}
	}

	private void BGEOHDGJPOC()
	{
		if (ECHGGMBBBJH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ECHGGMBBBJH);
			ECHGGMBBBJH = null;
		}
		if (LJAHGGFKJHH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LJAHGGFKJHH);
			LJAHGGFKJHH = null;
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FEIFHIPBBOO?.gameObject);
		FEIFHIPBBOO = null;
		Object.Destroy(OLCDBDCGGCK?.gameObject);
		foreach (GameObject item in IBDBJJBPAJE)
		{
			Object.Destroy(item);
		}
		foreach (GameObject item2 in IHMMCBLEDBG)
		{
			Object.Destroy(item2);
		}
		FOPHFLKLKBN[] bKKEKIMJGKJ = BKKEKIMJGKJ;
		foreach (FOPHFLKLKBN obj in bKKEKIMJGKJ)
		{
			obj.GGDJNBLADFD();
			Object.Destroy(obj.CGALHNDBCOK.gameObject);
		}
		foreach (GameObject item3 in JJBMLDJDHBK)
		{
			Object.Destroy(item3.gameObject);
		}
		bKKEKIMJGKJ = HEHFLKGCLME;
		for (int i = 0; i < bKKEKIMJGKJ.Length; i++)
		{
			Object.Destroy(bKKEKIMJGKJ[i].CGALHNDBCOK.gameObject);
		}
		foreach (JKHEDKLIMPE item4 in GBOAAMGEMOE)
		{
			Object.Destroy(item4.LLJMDMEOLKJ);
		}
		Object.Destroy(GLIJAJLNNFE?.gameObject);
		Object.Destroy(MOMNMHPDDNF?.gameObject);
		if (PCCNPMBOMCN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PCCNPMBOMCN);
		}
		if (JAKNKDJIIOF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JAKNKDJIIOF);
		}
		if (JDDAACHCGNH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JDDAACHCGNH);
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IKGHAFJDHCJ);
		FMFJLNHPMFO.GCOIBHGFMOC();
		FMFJLNHPMFO.GCOIBHGFMOC();
		HDCNGNJNNNK.GCOIBHGFMOC();
		JEENCEDMGHJ?.MHEEICBDOEE();
	}

	public void MPCNKJNKGOL(bool CHBOGBJFMKI, EOICOPLMKAL HFFBNOLPGEK, int JJDBINEHHEK, int DFEOLOMNKLF, ulong FJLPDJOIEAI, bool CKMLDMLGOAH = false, bool LDDIMLHHKIC = false)
	{
		LHCIBKEBMLM = CHBOGBJFMKI;
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		DEHAKPAMBHB();
		OLJPABCANJJ.gameObject.SetActive(value: true);
		CHIKBNGLJJG = true;
		KDEJOBGCKGP = HFFBNOLPGEK;
		GKEEJACLPKF = KDEJOBGCKGP.HFGLBPFJAHK;
		BNKCMCOAKNM(HFFBNOLPGEK, JJDBINEHHEK, DFEOLOMNKLF, null, LDDIMLHHKIC);
	}

	public void KJLPAKOMAAN(bool PGMLOMPILPP, uint GLMHFKJLMDP, GEDOJPFMCMG MJCGECFOFLP, int JJDBINEHHEK, int PAPNJOHELJJ = 0)
	{
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		LHCIBKEBMLM = PGMLOMPILPP;
		PPNGODFBGID = GLMHFKJLMDP;
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(PPNGODFBGID);
		NKAJAHBHPPA.sprite = APCFNMEIDEM.EGJBNPIIMNB(dataById.GECJANICDID, dataById.OMBMBNHHFID());
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), JJDBINEHHEK);
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.FEEFMPNHIOM);
		FEMDPOAOMOD.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		BJDMBPPFJHO bJDMBPPFJHO = MJCGECFOFLP.MDOEPDEILIN;
		for (int i = 0; i < HEHFLKGCLME.Length; i++)
		{
			if (HEHFLKGCLME[i].GKOMBKJDDLB)
			{
				DevelopProperty jJHIEGJDPCP = HEHFLKGCLME[i].HDCHGNJBKCA.EOAAEMDGJDP();
				int iMBDBDFDNLH = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
				HEHFLKGCLME[i].HEFNMPNECFI(i, iMBDBDFDNLH, MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, false), MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, true));
			}
			else
			{
				int iMBDBDFDNLH2 = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
				HEHFLKGCLME[i].HEFNMPNECFI(i, iMBDBDFDNLH2, 0, 0);
			}
		}
		HDCNGNJNNNK.NJJGCEIPKMG(dataById.AENAHKGIEBP);
		JMFGAJCDLJM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JNKJGPLPKNN);
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		JJPGNMNLICG(DHCJMIMGHOL, dataById.AGOHCPGMALE, BMFPEGIEJLN: true);
		JJPGNMNLICG(DHCJMIMGHOL, dataById.IPDBNGPEPGA);
		for (int j = 0; j < dataById.FLJPPJJNHMC.Length; j++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, dataById.FLJPPJJNHMC[j]);
		}
		JJPGNMNLICG(DHCJMIMGHOL, dataById.DNMLOLFKAHF);
		JJPGNMNLICG(DHCJMIMGHOL, dataById.HEENKKEOHHD);
		for (int k = 0; k < dataById.CEOEGBGOGGB.Length; k++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, dataById.CEOEGBGOGGB[k]);
		}
		JJPGNMNLICG(DHCJMIMGHOL, dataById.CGGEECAOBGO);
		JJPGNMNLICG(DHCJMIMGHOL, dataById.GCPLFFLKGMH);
		MKADFMJNHOI(DHCJMIMGHOL);
		EGBJFJGCLAB(JPEAMCBKFNF);
		NAGIOBDKLMH(MJCGECFOFLP is BALGKLDJEIK);
		JEENCEDMGHJ.KEINHEAJLOD(dataById.IHCHOJFOAAJ, JJDBINEHHEK, PAPNJOHELJJ);
	}

	private void OBOMFKOOLGK()
	{
		FMFJLNHPMFO.FJCKNDEFDKB();
	}

	public void MPCNKJNKGOL(bool PGMLOMPILPP, GEDOJPFMCMG IOJPEFJHEJM, HPHKNEEAIHA LMCLLHKLKJH)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		DEHAKPAMBHB();
		LGLHLLPLCGL.gameObject.SetActive(value: true);
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		CHIKBNGLJJG = false;
		LNPMKHJONMF = LMCLLHKLKJH.HHKDFLPHHAJ;
		GKEEJACLPKF = LNPMKHJONMF.HFGLBPFJAHK;
		NKAJAHBHPPA.sprite = APCFNMEIDEM.EGJBNPIIMNB(IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI, LNPMKHJONMF.OMBMBNHHFID);
		ELLOOIEGFHH.text = IOJPEFJHEJM.BOJNNPENBGF.HEAKDELLBPK;
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), IOJPEFJHEJM.CBLHHMLLKCE);
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		BJDMBPPFJHO bJDMBPPFJHO = IOJPEFJHEJM.MDOEPDEILIN;
		for (int i = 0; i < HEHFLKGCLME.Length; i++)
		{
			int num = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, true);
			int num2 = bJDMBPPFJHO.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
			CKLMGEBLGBE lAJJNFHNLGF = CKLMGEBLGBE.NoChange;
			if (num > num2)
			{
				lAJJNFHNLGF = CKLMGEBLGBE.Reduce;
			}
			else if (num < num2)
			{
				lAJJNFHNLGF = CKLMGEBLGBE.Add;
			}
			if (HEHFLKGCLME[i].GKOMBKJDDLB)
			{
				DevelopProperty jJHIEGJDPCP = HEHFLKGCLME[i].HDCHGNJBKCA.EOAAEMDGJDP();
				HEHFLKGCLME[i].HEFNMPNECFI(i, num2, bJDMBPPFJHO.JOKJKBCBJAG(jJHIEGJDPCP, false), bJDMBPPFJHO.JOKJKBCBJAG(jJHIEGJDPCP, true), lAJJNFHNLGF);
			}
			else
			{
				HEHFLKGCLME[i].HEFNMPNECFI(i, num2, 0, 0, lAJJNFHNLGF);
			}
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		foreach (HKGPJAKNMDP item in IOJPEFJHEJM.OCJLCBGAEFH())
		{
			if (FKMFKJHEBJL.OKHOICOHOCK(IOJPEFJHEJM, item.OHJJNCNJCCN.BJHIGAPDGBP))
			{
				JJPGNMNLICG(DHCJMIMGHOL, item.OHJJNCNJCCN, BMFPEGIEJLN: false);
			}
		}
		MKADFMJNHOI(DHCJMIMGHOL);
		NAGIOBDKLMH(HMBABJLDMLO: false);
	}

	private void BNKCMCOAKNM(EOICOPLMKAL HFFBNOLPGEK, int JJDBINEHHEK, int DFEOLOMNKLF, GEDOJPFMCMG MJCGECFOFLP = null, bool LDDIMLHHKIC = false, Dictionary<uint, GBCMAJFDKEH.DOMPOBKPHAB> BGEGMMKCLPL = null)
	{
		PPNGODFBGID = HFFBNOLPGEK.IHCHOJFOAAJ;
		if (Singleton<BAOMMGKLFOI>.Instance.OFDDANOOCGO == KGMNBKDBELI.RoguePreset)
		{
			LOKCDINHACO.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Bust", HFFBNOLPGEK.GOPBIHCCKAD.IHCHOJFOAAJ, HFFBNOLPGEK.BOHJCMEPBHO);
		}
		else if (HFFBNOLPGEK.BDFCKFKNCJN)
		{
			LOKCDINHACO.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", HFFBNOLPGEK.GOPBIHCCKAD.CLPIBAHMDDP);
		}
		else
		{
			LOKCDINHACO.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Bust", HFFBNOLPGEK.GOPBIHCCKAD.IHCHOJFOAAJ, HFFBNOLPGEK.BOHJCMEPBHO);
		}
		PBHJPJLFMJP.text = JPKBLHJDOAI.MEKONCAOKFG(HFFBNOLPGEK.GOPBIHCCKAD.LOFOELMBDBM);
		CAECOLBHEME = JJDBINEHHEK;
		JCLKFHGJBNI = (HFFBNOLPGEK.BDFCKFKNCJN ? ((uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM) : HFFBNOLPGEK.LNAPAONAFNB);
		DFDLJBDPMOD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), JJDBINEHHEK);
		DFDLJBDPMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NMGPCCCJHCE.SetActive(value: true);
		if (HFFBNOLPGEK.BDFCKFKNCJN)
		{
			PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HFFBNOLPGEK.IHCHOJFOAAJ).ToString();
		}
		else
		{
			PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(HFFBNOLPGEK).ToString();
		}
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(HFFBNOLPGEK.GOPBIHCCKAD.NLICOIEBJDC);
		if (dataById != null)
		{
			IFNOMJCNEDL = BJELBPNBMGF.HFDJAMHIMAA<Image>(FEIFHIPBBOO.transform, "Img_DutyIcon");
			IFNOMJCNEDL.gameObject.SetActive(value: true);
			IFNOMJCNEDL.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
		}
		CJKEPPBLBGN.text = HFFBNOLPGEK.LLAAIHEOMDD.ToString();
		LKIOGOLDHNA.gameObject.SetActive(value: false);
		if (HFFBNOLPGEK.LLAAIHEOMDD == 0)
		{
			CJKEPPBLBGN.gameObject.SetActive(value: false);
			LKIOGOLDHNA.gameObject.SetActive(value: true);
		}
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(HFFBNOLPGEK.GOPBIHCCKAD.FEEFMPNHIOM);
		BNPJNIPFHIL.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
		PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(HFFBNOLPGEK.GOPBIHCCKAD.LLHOLOLDGHL);
		List<KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE> list = new List<KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE>();
		if (BGEGMMKCLPL != null)
		{
			foreach (KeyValuePair<uint, GBCMAJFDKEH.DOMPOBKPHAB> item in BGEGMMKCLPL)
			{
				if (!item.Value.LAFACBHMNLE.Equals(null))
				{
					list.Add(item.Value.LAFACBHMNLE);
				}
				if (!item.Value.EOKPMGMDBOD.Equals(null))
				{
					for (int i = 0; i < item.Value.EOKPMGMDBOD.Count; i++)
					{
						list.Add(item.Value.EOKPMGMDBOD.get_Item(i));
					}
				}
			}
		}
		for (int j = 0; j < BKKEKIMJGKJ.Length; j++)
		{
			FOPHFLKLKBN fOPHFLKLKBN = BKKEKIMJGKJ[j];
			JMNHGCGAOAE[j] = 0;
			bool flag = false;
			int jFDBEBMJNEE = 0;
			if (j > 0)
			{
				jFDBEBMJNEE = JMNHGCGAOAE[j - 1];
			}
			bool flag2 = false;
			HAGAKAADOFL hAGAKAADOFL = null;
			if (HFFBNOLPGEK.BDFCKFKNCJN)
			{
				hAGAKAADOFL = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HFFBNOLPGEK.OMPKIALFHKL);
				flag2 = hAGAKAADOFL.MMFPJEKNFAE != 0;
			}
			if (flag2)
			{
				int iMBDBDFDNLH = KJPIAEMBNHH.FDAKBOHHNLM(hAGAKAADOFL.MMFPJEKNFAE, 0u, fOPHFLKLKBN.HDCHGNJBKCA, IJHECKOLGMO: true);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, iMBDBDFDNLH, 0, 0);
			}
			else if (fOPHFLKLKBN.HDCHGNJBKCA == DevelopProperty.Hp)
			{
				int num = HFFBNOLPGEK.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				int num2 = HFFBNOLPGEK.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				foreach (KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE item2 in list)
				{
					if (LKPKEOCIFAI.BKGNMDKGFED.GetDataById(item2.BJHIGAPDGBP).OEHBJHOIKDN == DevelopProperty.MaxHp.OCIGKCMKFJN())
					{
						num += item2.DNKINNAGKKE;
						DFEOLOMNKLF += item2.DNKINNAGKKE;
					}
				}
				CKLMGEBLGBE lAJJNFHNLGF = CKLMGEBLGBE.NoChange;
				if (num > num2)
				{
					lAJJNFHNLGF = CKLMGEBLGBE.Add;
				}
				else if (num < num2)
				{
					lAJJNFHNLGF = CKLMGEBLGBE.Reduce;
				}
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, DFEOLOMNKLF, num, num2, lAJJNFHNLGF, list.Count > 0);
			}
			else if (fOPHFLKLKBN.GKOMBKJDDLB)
			{
				int num3 = HFFBNOLPGEK.PPABBJACPFG(fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN());
				int num4 = HFFBNOLPGEK.PPABBJACPFG(fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN());
				foreach (KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE item3 in list)
				{
					if (LKPKEOCIFAI.BKGNMDKGFED.GetDataById(item3.BJHIGAPDGBP).OEHBJHOIKDN == fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN())
					{
						num3 += item3.DNKINNAGKKE;
					}
				}
				CKLMGEBLGBE lAJJNFHNLGF2 = CKLMGEBLGBE.NoChange;
				if (num3 > num4)
				{
					lAJJNFHNLGF2 = CKLMGEBLGBE.Add;
				}
				else if (num3 < num4)
				{
					lAJJNFHNLGF2 = CKLMGEBLGBE.Reduce;
				}
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, num3, num3, num4, lAJJNFHNLGF2, list.Count > 0);
			}
			else
			{
				int num5 = HFFBNOLPGEK.PPABBJACPFG(fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN());
				int num6 = HFFBNOLPGEK.PPABBJACPFG(fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN());
				foreach (KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE item4 in list)
				{
					if (LKPKEOCIFAI.BKGNMDKGFED.GetDataById(item4.BJHIGAPDGBP).OEHBJHOIKDN == fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN())
					{
						num5 += item4.DNKINNAGKKE;
					}
				}
				CKLMGEBLGBE lAJJNFHNLGF3 = CKLMGEBLGBE.NoChange;
				if (num5 > num6)
				{
					lAJJNFHNLGF3 = CKLMGEBLGBE.Add;
				}
				else if (num5 < num6)
				{
					lAJJNFHNLGF3 = CKLMGEBLGBE.Reduce;
				}
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, num5, 0, 0, lAJJNFHNLGF3, list.Count > 0);
			}
			if (j > 0)
			{
				JMNHGCGAOAE[j] = (flag ? (JMNHGCGAOAE[j - 1] + 1) : JMNHGCGAOAE[j - 1]);
			}
			else
			{
				JMNHGCGAOAE[j] = (flag ? 1 : 0);
			}
		}
		CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(HFFBNOLPGEK.GOPBIHCCKAD.DGPPOOEPCPP);
		if (cALCBGMAOGP != null)
		{
			HDCNGNJNNNK.NJJGCEIPKMG((uint)cALCBGMAOGP.AENAHKGIEBP);
		}
		else
		{
			HDCNGNJNNNK.NJJGCEIPKMG(1u);
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		KICEGALJALD(HFFBNOLPGEK, ref DHCJMIMGHOL);
		JPEAMCBKFNF = HFFBNOLPGEK.GOOJKACKHMK;
		if (JPEAMCBKFNF == null)
		{
			JPEAMCBKFNF = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(HFFBNOLPGEK.HOHEFNPLCLH);
		}
		if (JPEAMCBKFNF == null)
		{
			JPEAMCBKFNF = new CCLIEPEBJPB(HFFBNOLPGEK.DHANAGEHHOM.JPDMBBLKAOK);
		}
		MKADFMJNHOI(DHCJMIMGHOL, (uint)HFFBNOLPGEK.HBOMEDFIFIM);
		EGBJFJGCLAB(JPEAMCBKFNF);
		LILELCCEFOK.gameObject.SetActive(value: false);
		JEENCEDMGHJ.IHAKEHAGHGB(HFFBNOLPGEK.GOPBIHCCKAD.IHCHOJFOAAJ);
		DEIBLCFILNP.PKBKGFGNFBL(HFFBNOLPGEK.GOOJKACKHMK);
	}

	private void NLDOADIGHNG()
	{
		if (IGPEMLAHCIK.gameObject.activeSelf)
		{
			IGPEMLAHCIK.gameObject.SetActive(value: false);
			return;
		}
		if (FMFJLNHPMFO != null && FMFJLNHPMFO.IIHMKDNGOAA.gameObject.activeSelf)
		{
			FMFJLNHPMFO.IIHMKDNGOAA.gameObject.SetActive(value: false);
			return;
		}
		if (LILELCCEFOK != null && LILELCCEFOK.gameObject.activeSelf)
		{
			LILELCCEFOK.gameObject.SetActive(value: false);
			return;
		}
		if (KHPHKEFOMJM != null && KHPHKEFOMJM.gameObject.activeSelf)
		{
			KHPHKEFOMJM.gameObject.SetActive(value: false);
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1134u, this);
		PBOAMOEIEOM();
	}

	private void OMMNKOHDIAK(EOICOPLMKAL HFFBNOLPGEK, KGMNBKDBELI GDAFPKDLPKB)
	{
		if (HFFBNOLPGEK != null)
		{
			FMFJLNHPMFO.PKBKGFGNFBL(HFFBNOLPGEK.DHANAGEHHOM);
			FMFJLNHPMFO.OOBMAFNFHCM();
			IJINPOMMAJP.gameObject.SetActive(value: true);
		}
	}

	private void AMEKDJPGMHJ()
	{
		if (MCDBNPLDDBA != null)
		{
			LEMNPHKOGLE.JPHOEGPCOOL(MCDBNPLDDBA);
		}
		MCDBNPLDDBA = LEMNPHKOGLE.PCADGMCDCHB(DEPGBKAJFPP, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, KNNDMCKLLHL.LCCOHDGFPLE(), LEMNPHKOGLE.GMBACJEEACH<GFButton>("mBtnCloseDes2_PS").transform.parent.GetComponent<RectTransform>());
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NHFDPKHLADN();
	}

	public void GCBBGFMLILF(uint DFPCKPOIFBK)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(DFPCKPOIFBK, ignoreEmpty: true);
		if (dataById != null && dataById.LFPJDEMLLCC && dataById.KJJBJIMBILB > 0)
		{
			EGJBONAMMPH.Add(DFPCKPOIFBK);
		}
	}

	public void NHFDPKHLADN()
	{
		BAOMMGKLFOI bAOMMGKLFOI = Singleton<BAOMMGKLFOI>.Instance;
		BOGFODKPCDC.gameObject.SetActive(value: false);
		switch (bAOMMGKLFOI.OFDDANOOCGO)
		{
		case KGMNBKDBELI.SystemEnemy:
			JLMDGLKMKFO(bAOMMGKLFOI.LNPMKHJONMF, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.CECJHNFPEKF, bAOMMGKLFOI.GICFPAGICGE, bAOMMGKLFOI.FJMPLGLOGCG, bAOMMGKLFOI.HBJKONLGGAC);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.DzEthnicEnemy:
			JFNBKKGGHEP(bAOMMGKLFOI.LNPMKHJONMF, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.CECJHNFPEKF);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.SystemPlayerAttr:
			NBPIFFMOFEF(bAOMMGKLFOI.KDEJOBGCKGP);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.SystemPlayerById:
			NFGAIENEODE(bAOMMGKLFOI.PPNGODFBGID);
			CFHCJHFGPCO(bAOMMGKLFOI.PPNGODFBGID);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.SystemPresetById:
			ONAKLIMPADO(bAOMMGKLFOI.PPNGODFBGID);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.EmbattleEnemy:
			CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
			DEHAKPAMBHB();
			LGLHLLPLCGL.gameObject.SetActive(value: true);
			MMKHGKPCIOK(PGMLOMPILPP: false, bAOMMGKLFOI.PAOFGEILMNF, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.LNPMKHJONMF, bAOMMGKLFOI.CEEBKOIEJJH, bAOMMGKLFOI.GICFPAGICGE);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.EmbattlePlayer:
			KCNOGBNKOHD(PGMLOMPILPP: false, bAOMMGKLFOI.KDEJOBGCKGP as PMLJBCEJODO);
			IIMCOCEMPFO(bAOMMGKLFOI.KDEJOBGCKGP);
			break;
		case KGMNBKDBELI.EmbattlePlayerLevelUp:
			MPCNKJNKGOL(CHBOGBJFMKI: false, bAOMMGKLFOI.KDEJOBGCKGP, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.OPFIOHGHBMC, bAOMMGKLFOI.PMJAFBFNBLJ, bAOMMGKLFOI.NIKNEICGOLH, bAOMMGKLFOI.AOLPFELBKJO);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.BattlePreset:
			JLGMBFIGKKA(PGMLOMPILPP: true, bAOMMGKLFOI.PPNGODFBGID, bAOMMGKLFOI.OPFIOHGHBMC);
			if (HFAKLOGEFPC == KOOODOBOGBA.OFPKOLFGBEM.Default)
			{
				BOGFODKPCDC.gameObject.SetActive(value: true);
			}
			break;
		case KGMNBKDBELI.BattleEnemy:
			MPCNKJNKGOL(PGMLOMPILPP: true, (GEDOJPFMCMG)bAOMMGKLFOI.PAOFGEILMNF, bAOMMGKLFOI.PAOFGEILMNF);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.BattlePlayer:
			MPCNKJNKGOL(PGMLOMPILPP: true, bAOMMGKLFOI.IOGFBKLIEBA, bAOMMGKLFOI.KDEJOBGCKGP, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.OPFIOHGHBMC);
			IIMCOCEMPFO(bAOMMGKLFOI.KDEJOBGCKGP);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.BattleSummon:
			MPCNKJNKGOL(PGMLOMPILPP: true, bAOMMGKLFOI.MJFLNIHGMDH);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.BattlePresetEnemy:
			KJLPAKOMAAN(PGMLOMPILPP: true, bAOMMGKLFOI.PPNGODFBGID, bAOMMGKLFOI.IOGFBKLIEBA, bAOMMGKLFOI.CAECOLBHEME, bAOMMGKLFOI.GICFPAGICGE);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.DZTeam:
			NBPIFFMOFEF(bAOMMGKLFOI.KDEJOBGCKGP, bAOMMGKLFOI.HDODLMDBACH);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.DZInGameWorld:
			NBPIFFMOFEF(bAOMMGKLFOI.CIGLJELFCJL);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.EnemyRobot:
			AOFFCGLAPLA(bAOMMGKLFOI.LNCBGGGAHKB, bAOMMGKLFOI.PCNDENOGFPD);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		case KGMNBKDBELI.RoguePreset:
			NBPIFFMOFEF(bAOMMGKLFOI.KDEJOBGCKGP);
			BOGFODKPCDC.gameObject.SetActive(value: true);
			break;
		}
		OMMNKOHDIAK(bAOMMGKLFOI.KDEJOBGCKGP, bAOMMGKLFOI.OFDDANOOCGO);
		Singleton<MessageSystemEx>.Instance.SendMessage(11350u, this);
	}

	public void NFGAIENEODE(uint GLMHFKJLMDP)
	{
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		DEHAKPAMBHB();
		CHIKBNGLJJG = true;
		AADDBOCDBCL.gameObject.SetActive(value: true);
		FGMEHKFNJNC.transform.parent.gameObject.SetActive(value: false);
		LHLCAJLKGBM.gameObject.SetActive(value: false);
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		PPNGODFBGID = GLMHFKJLMDP;
		LOKCDINHACO.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		PBHJPJLFMJP.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		CAECOLBHEME = 1;
		JCLKFHGJBNI = dataById.BDNKGEOOIHO;
		DFDLJBDPMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PNBCJBMMNAC.text = "";
		NMGPCCCJHCE.SetActive(value: false);
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLICOIEBJDC);
		if (dataById2 != null)
		{
			IFNOMJCNEDL = BJELBPNBMGF.HFDJAMHIMAA<Image>(FEIFHIPBBOO.transform, "Img_DutyIcon");
			IFNOMJCNEDL.gameObject.SetActive(value: true);
			IFNOMJCNEDL.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN);
		}
		CJKEPPBLBGN.gameObject.SetActive(value: false);
		LKIOGOLDHNA.gameObject.SetActive(value: true);
		PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(dataById.DGPPOOEPCPP);
		if (cALCBGMAOGP != null)
		{
			HDCNGNJNNNK.NJJGCEIPKMG((uint)cALCBGMAOGP.AENAHKGIEBP);
		}
		else
		{
			HDCNGNJNNNK.NJJGCEIPKMG(1u);
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		KICEGALJALD(dataById, ref DHCJMIMGHOL, dataById.JCNMFBDICCF);
		JPEAMCBKFNF = null;
		MKADFMJNHOI(DHCJMIMGHOL);
		EGBJFJGCLAB(JPEAMCBKFNF);
		LILELCCEFOK.gameObject.SetActive(value: false);
		HFFPNKOFIFF.text = dataById.FNHHONGLOAE.EFBNCCHMFCE;
		JEENCEDMGHJ.IHAKEHAGHGB(dataById.IHCHOJFOAAJ);
	}

	private List<DOJMNCEFIOO> FDGHCFBLJGJ()
	{
		List<DOJMNCEFIOO> list = new List<DOJMNCEFIOO>();
		foreach (DOJMNCEFIOO item in LKPKEOCIFAI.GFJAIFMDLKN.GetList())
		{
			if (item.LEPCMJNGGOL != 0)
			{
				list.Add(item);
			}
		}
		list.Sort((DOJMNCEFIOO a, DOJMNCEFIOO b) => (a.LEPCMJNGGOL > b.LEPCMJNGGOL) ? 1 : (-1));
		return list;
	}

	[CompilerGenerated]
	private void AANAIGCJDCG()
	{
		OELEHLEDCPF(LFKBMKFDGGJ: false);
	}

	private void OELEHLEDCPF()
	{
		OELEHLEDCPF(!JCMFKEBHJDC.gameObject.activeSelf);
	}

	public void JLGMBFIGKKA(bool PGMLOMPILPP, uint HIHOPLBLHGM, int DFEOLOMNKLF)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		CHIKBNGLJJG = true;
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
		PPNGODFBGID = dataById.PLGPDIPMBIF;
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
		LOKCDINHACO.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", pCODPEIDJAH.CLPIBAHMDDP);
		PBHJPJLFMJP.text = JPKBLHJDOAI.MEKONCAOKFG(pCODPEIDJAH.LOFOELMBDBM);
		CAECOLBHEME = (int)dataById.JJDBINEHHEK;
		JCLKFHGJBNI = (uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM;
		DFDLJBDPMOD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), CAECOLBHEME + "/" + JCLKFHGJBNI);
		DFDLJBDPMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NMGPCCCJHCE.SetActive(value: true);
		PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM).ToString();
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(pCODPEIDJAH.NLICOIEBJDC);
		if (dataById2 != null)
		{
			IFNOMJCNEDL = BJELBPNBMGF.HFDJAMHIMAA<Image>(FEIFHIPBBOO.transform, "Img_DutyIcon");
			IFNOMJCNEDL.gameObject.SetActive(value: true);
			IFNOMJCNEDL.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN);
		}
		MDMJDHJHNHF dataById3 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(pCODPEIDJAH.FEEFMPNHIOM);
		BNPJNIPFHIL.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById3.HJANMMINPGN);
		PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(pCODPEIDJAH.LLHOLOLDGHL);
		for (int i = 0; i < BKKEKIMJGKJ.Length; i++)
		{
			FOPHFLKLKBN fOPHFLKLKBN = BKKEKIMJGKJ[i];
			JMNHGCGAOAE[i] = 0;
			bool flag = false;
			int jFDBEBMJNEE = 0;
			if (i > 0)
			{
				jFDBEBMJNEE = JMNHGCGAOAE[i - 1];
			}
			if (dataById.MMFPJEKNFAE != 0)
			{
				int iMBDBDFDNLH = KJPIAEMBNHH.FDAKBOHHNLM(dataById.MMFPJEKNFAE, 0u, fOPHFLKLKBN.HDCHGNJBKCA, IJHECKOLGMO: true);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, iMBDBDFDNLH, 0, 0);
			}
			else if (fOPHFLKLKBN.GKOMBKJDDLB)
			{
				int num = KJPIAEMBNHH.FFIDHACCMIF((int)PPNGODFBGID, CAECOLBHEME, fOPHFLKLKBN.HDCHGNJBKCA);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, num, num, num);
			}
			else
			{
				int iMBDBDFDNLH2 = KJPIAEMBNHH.FFIDHACCMIF((int)PPNGODFBGID, CAECOLBHEME, fOPHFLKLKBN.HDCHGNJBKCA);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, iMBDBDFDNLH2, 0, 0);
			}
			if (i > 0)
			{
				JMNHGCGAOAE[i] = (flag ? (JMNHGCGAOAE[i - 1] + 1) : JMNHGCGAOAE[i - 1]);
			}
			else
			{
				JMNHGCGAOAE[i] = (flag ? 1 : 0);
			}
		}
		CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(pCODPEIDJAH.DGPPOOEPCPP);
		if (cALCBGMAOGP != null)
		{
			HDCNGNJNNNK.NJJGCEIPKMG((uint)cALCBGMAOGP.AENAHKGIEBP);
		}
		else
		{
			HDCNGNJNNNK.NJJGCEIPKMG(1u);
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		KICEGALJALD(pCODPEIDJAH, ref DHCJMIMGHOL, dataById.MFEDIPDEJIO);
		MKADFMJNHOI(DHCJMIMGHOL, dataById.FBCJAAKEGHB);
		JEENCEDMGHJ.IHAKEHAGHGB(pCODPEIDJAH.IHCHOJFOAAJ);
		JPEAMCBKFNF = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.GNENGMCHKGN);
		EGBJFJGCLAB(JPEAMCBKFNF);
		LILELCCEFOK.gameObject.SetActive(value: false);
	}

	public void JLMDGLKMKFO(HHKDFLPHHAJ LMCLLHKLKJH, int JJDBINEHHEK, IPJEBGDPLAL FHHHHHIMABG, int PAPNJOHELJJ, List<int> JICMMJIOLNO, int AINPKHLOLNM)
	{
		LHCIBKEBMLM = false;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = Vector3.zero;
		DEHAKPAMBHB();
		BFFNDIBINJA.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		GKEEJACLPKF = LMCLLHKLKJH.HFGLBPFJAHK;
		LNPMKHJONMF = LMCLLHKLKJH;
		MPCNKJNKGOL(PGMLOMPILPP: false, LMCLLHKLKJH, JJDBINEHHEK, 0, FHHHHHIMABG, PAPNJOHELJJ, JICMMJIOLNO, AINPKHLOLNM);
	}

	private void MMKHGKPCIOK(bool PGMLOMPILPP, HPHKNEEAIHA IOJPEFJHEJM, int JJDBINEHHEK, HHKDFLPHHAJ MDOEPDEILIN, int AIGHFDINNGE, int PAPNJOHELJJ = 0)
	{
		if (((GEDOJPFMCMG)IOJPEFJHEJM).MDOEPDEILIN != null)
		{
			MPCNKJNKGOL(PGMLOMPILPP, IOJPEFJHEJM, JJDBINEHHEK);
		}
		else
		{
			MPCNKJNKGOL(PGMLOMPILPP, IOJPEFJHEJM.HHKDFLPHHAJ, JJDBINEHHEK, AIGHFDINNGE, IPJEBGDPLAL.BlankStage, PAPNJOHELJJ);
		}
	}

	protected override void FALCDMCOLAO()
	{
		BOGFODKPCDC.onClick.RemoveListener(NLDOADIGHNG);
		NBLKPHEHOEI.onClick.RemoveListener(NLDOADIGHNG);
		PPCCLHPFJHI.onClick.RemoveListener(PPDEDLHNEIA);
		Singleton<BAOMMGKLFOI>.Instance.NBNJKIGIPCA();
		BGEOHDGJPOC();
		base.FALCDMCOLAO();
		BGILANBOOAJ.onClick.RemoveListener(OELEHLEDCPF);
		HFCGEAHAOKC.onClick.RemoveListener(OELEHLEDCPF);
	}

	private void OHGKCEDOMFA(LAJGLDOBIEM NCKJEFLCKJB)
	{
		NDKCJEMFABN.enabled = NCKJEFLCKJB == LAJGLDOBIEM.Panel;
		CCOIKBDEMLP.enabled = NCKJEFLCKJB == LAJGLDOBIEM.Panel;
		KGIPOHNFFLE.enabled = NCKJEFLCKJB == LAJGLDOBIEM.Panel;
		DEPGBKAJFPP.enabled = NCKJEFLCKJB == LAJGLDOBIEM.EnemyCamp;
		AMBPNBJHAJC.enabled = NCKJEFLCKJB == LAJGLDOBIEM.EnemyCamp;
		HNBHGJLBJEI.enabled = NCKJEFLCKJB == LAJGLDOBIEM.Skill;
		NCJOHLMMJLG.enabled = NCKJEFLCKJB == LAJGLDOBIEM.Skill;
	}

	public void JFNBKKGGHEP(HHKDFLPHHAJ LMCLLHKLKJH, int JJDBINEHHEK, IPJEBGDPLAL FHHHHHIMABG)
	{
		LHCIBKEBMLM = false;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = Vector3.zero;
		DEHAKPAMBHB();
		BFFNDIBINJA.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		GKEEJACLPKF = LMCLLHKLKJH.HFGLBPFJAHK;
		LNPMKHJONMF = LMCLLHKLKJH;
		MPCNKJNKGOL(PGMLOMPILPP: false, LMCLLHKLKJH, JJDBINEHHEK, 0, FHHHHHIMABG);
	}

	public void GAFICLJDAFO(GKEFFGMGNHM OAMIKBIBJNA, CCLIEPEBJPB JPEAMCBKFNF)
	{
		HDCNGNJNNNK.GAFICLJDAFO(OAMIKBIBJNA, JPEAMCBKFNF, FLGPCCDCBPD: false, PAKENBFMBAL: true, CECJHNFPEKF);
		foreach (JKHEDKLIMPE item in GBOAAMGEMOE)
		{
			item.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
	}

	public void MPCNKJNKGOL(bool PGMLOMPILPP, HHKDFLPHHAJ LMCLLHKLKJH, int JJDBINEHHEK, int AIGHFDINNGE = 0, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.BlankStage, int PAPNJOHELJJ = 0, List<int> HFEFEINFMKI = null, int AINPKHLOLNM = 0)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CHIKBNGLJJG = false;
		LNPMKHJONMF = LMCLLHKLKJH;
		GKEEJACLPKF = LNPMKHJONMF.HFGLBPFJAHK;
		NKAJAHBHPPA.sprite = APCFNMEIDEM.EGJBNPIIMNB(LNPMKHJONMF.NBAJHIOHHID, LNPMKHJONMF.OMBMBNHHFID);
		_ = LNPMKHJONMF.BGNGHDPGLFL;
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(LNPMKHJONMF.BGNGHDPGLFL);
		FEMDPOAOMOD.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById.HJANMMINPGN);
		ELLOOIEGFHH.text = LNPMKHJONMF.MOLMKCBPIAH;
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), JJDBINEHHEK);
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		HCIIFJJBBEH hCIIFJJBBEH = null;
		if (LMCLLHKLKJH is FEFOOLPNOHD && LMCLLHKLKJH.MDOEPDEILIN is KIGIFPPMDJM kIGIFPPMDJM)
		{
			hCIIFJJBBEH = new HCIIFJJBBEH(kIGIFPPMDJM.EOOJNLOIJMP, (uint)JJDBINEHHEK);
		}
		if (LMCLLHKLKJH is NEIFOMEECMH && LMCLLHKLKJH.MDOEPDEILIN is MODJOHAABAE mODJOHAABAE)
		{
			hCIIFJJBBEH = new HCIIFJJBBEH(mODJOHAABAE.EOOJNLOIJMP, (uint)JJDBINEHHEK);
		}
		if (LMCLLHKLKJH is JFACLGBDIKB && LMCLLHKLKJH.MDOEPDEILIN is HLNADPBABED hLNADPBABED)
		{
			if (hLNADPBABED.OHCBCPOILPO == -1)
			{
				hCIIFJJBBEH = new HCIIFJJBBEH(hLNADPBABED.EOOJNLOIJMP, (uint)JJDBINEHHEK);
			}
			else if (AINPKHLOLNM != 0)
			{
				HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
				MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(AINPKHLOLNM);
				HCIIFJJBBEH hCIIFJJBBEH2 = new HCIIFJJBBEH(JJDBINEHHEK: (uint)(dataById3.DNODFMAFGGN + dataById2.DEEHHMGDHMB), MJEBCJIFIGA: dataById3.EOOJNLOIJMP);
				hCIIFJJBBEH = new HCIIFJJBBEH();
				DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
				foreach (DevelopProperty jJHIEGJDPCP in array)
				{
					int iMBDBDFDNLH = (hCIIFJJBBEH2.JOKJKBCBJAG(jJHIEGJDPCP, false) * hLNADPBABED.OHCBCPOILPO + 99) / 100;
					hCIIFJJBBEH.HPBNKJPDKIC(jJHIEGJDPCP, false, iMBDBDFDNLH);
				}
			}
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OONHNGBFGMI != 0)
		{
			EnemyBalanceData dataById4 = LKPKEOCIFAI.IHPAIPBHKBE.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OONHNGBFGMI);
			if (dataById4 != null)
			{
				hCIIFJJBBEH.EIPBEKLBCHN(dataById4);
			}
		}
		if (AIGHFDINNGE != 0)
		{
			hCIIFJJBBEH.BGGDEANBEIC(AIGHFDINNGE);
		}
		for (int j = 0; j < HEHFLKGCLME.Length; j++)
		{
			if (HEHFLKGCLME[j].GKOMBKJDDLB)
			{
				int num = hCIIFJJBBEH.JOKJKBCBJAG(HEHFLKGCLME[j].HDCHGNJBKCA, false);
				DevelopProperty developProperty = HEHFLKGCLME[j].HDCHGNJBKCA.EOAAEMDGJDP();
				int iLDEBEKHMED = num;
				int eMGOLGOGIHC = num;
				if (developProperty != DevelopProperty.None)
				{
					iLDEBEKHMED = hCIIFJJBBEH.JOKJKBCBJAG(developProperty, false);
					eMGOLGOGIHC = hCIIFJJBBEH.JOKJKBCBJAG(developProperty, true);
				}
				HEHFLKGCLME[j].HEFNMPNECFI(j, num, iLDEBEKHMED, eMGOLGOGIHC);
			}
			else
			{
				int iMBDBDFDNLH2 = hCIIFJJBBEH.JOKJKBCBJAG(HEHFLKGCLME[j].HDCHGNJBKCA, false);
				HEHFLKGCLME[j].HEFNMPNECFI(j, iMBDBDFDNLH2, 0, 0);
			}
		}
		HDCNGNJNNNK.NJJGCEIPKMG(LNPMKHJONMF.AENAHKGIEBP);
		JMFGAJCDLJM.text = LNPMKHJONMF.CBKAMNBKFLA;
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		BAOMMGKLFOI bAOMMGKLFOI = Singleton<BAOMMGKLFOI>.Instance;
		foreach (uint item in bAOMMGKLFOI.FADELLDMFDB(bAOMMGKLFOI.NEHJAMLLBGM))
		{
			JJPGNMNLICG(DHCJMIMGHOL, item, BMFPEGIEJLN: false, OEJGDMDLELF: true);
		}
		JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.FJOOHIGDMOB, BMFPEGIEJLN: true);
		for (int k = 0; k < LNPMKHJONMF.LCOIOMAKEDO.Count; k++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.LCOIOMAKEDO.get_Item(k));
		}
		JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.DNMLOLFKAHF);
		for (int l = 0; l < LNPMKHJONMF.HEENKKEOHHD.Count; l++)
		{
			JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.HEENKKEOHHD.get_Item(l));
		}
		JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.PPDNNMDMBMH);
		JJPGNMNLICG(DHCJMIMGHOL, LNPMKHJONMF.IDBEOJLBKAG);
		MKADFMJNHOI(DHCJMIMGHOL, 0u, BIOFNCIAKDI: false, FHHHHHIMABG, HFEFEINFMKI);
		NAGIOBDKLMH(HMBABJLDMLO: false);
		BAOMMGKLFOI bAOMMGKLFOI2 = Singleton<BAOMMGKLFOI>.Instance;
		if (bAOMMGKLFOI2.OFDDANOOCGO == KGMNBKDBELI.DzEthnicEnemy)
		{
			JEENCEDMGHJ.FBJIEIHOEDJ(bAOMMGKLFOI2.KCDFBEBAMDK, bAOMMGKLFOI2.KOHHPOAAGGL);
		}
		else
		{
			JEENCEDMGHJ.KEINHEAJLOD(LNPMKHJONMF.BJHIGAPDGBP, JJDBINEHHEK, PAPNJOHELJJ);
		}
	}

	private void JJPGNMNLICG(List<GKEFFGMGNHM> JPFCMHEDDEJ, uint KDLOGDNAJHF, bool BMFPEGIEJLN = false, bool OEJGDMDLELF = false)
	{
		if (KDLOGDNAJHF != 0)
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(KDLOGDNAJHF);
			if (hOOKCBGHHLC != null)
			{
				JPFCMHEDDEJ.Add(new GKEFFGMGNHM(hOOKCBGHHLC, BMFPEGIEJLN, OEJGDMDLELF));
			}
		}
	}

	private void IIJHIEDAOBF(int GLMHFKJLMDP, uint JONOLPJOCKG)
	{
		EPCLAAKAMGE CS_0024_003C_003E8__locals10 = new EPCLAAKAMGE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (GLKINBBJDDK == null)
		{
			GLKINBBJDDK = new LCHCIMGPDLE(KHPHKEFOMJM);
		}
		if (GJDIJGGLPAO == null)
		{
			GJDIJGGLPAO = new CDPJHFLJLIL(GMBCBBFGBJB);
		}
		CS_0024_003C_003E8__locals10.core = KDEJOBGCKGP.DKNLBJLDEBP;
		if (JONOLPJOCKG != 0 && !CS_0024_003C_003E8__locals10.core.KOEJFACHADG)
		{
			NDHMMAOAIGH mCMOABFFIMA = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(JONOLPJOCKG - 1));
			CS_0024_003C_003E8__locals10.core = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE((uint)PPNGODFBGID, mCMOABFFIMA);
		}
		GJDIJGGLPAO.MBKJMCHIMMD((uint)GLMHFKJLMDP, CS_0024_003C_003E8__locals10.core, () =>
		{
			if (CS_0024_003C_003E8__locals10.core == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL((!CS_0024_003C_003E8__locals10._003C_003E4__this.KDEJOBGCKGP.JFCJJOCOLOD) ? HOMJKCMHFCE.OEFJKLGKDEC(398052) : HOMJKCMHFCE.OEFJKLGKDEC(398066));
			}
			else
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.GLKINBBJDDK.ELENPDOMPDI(CS_0024_003C_003E8__locals10.core);
				CS_0024_003C_003E8__locals10._003C_003E4__this.KHPHKEFOMJM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		});
	}

	private void JJPGNMNLICG(List<GKEFFGMGNHM> JPFCMHEDDEJ, HOOKCBGHHLC IMBDBDFDNLH, bool BMFPEGIEJLN)
	{
		if (IMBDBDFDNLH != null)
		{
			JPFCMHEDDEJ.Add(new GKEFFGMGNHM(IMBDBDFDNLH, BMFPEGIEJLN));
		}
	}

	private int NGHAKMHBNEA(List<GKEFFGMGNHM> AMFFBEFFJDH, uint CMIJCFHPPEM)
	{
		for (int i = 0; i < AMFFBEFFJDH.Count; i++)
		{
			if (AMFFBEFFJDH.get_Item(i).MDOEPDEILIN.BJHIGAPDGBP / 10 == CMIJCFHPPEM / 10)
			{
				return i;
			}
		}
		return -1;
	}

	[CompilerGenerated]
	private void NLDDFBJNPAK()
	{
		LILELCCEFOK.gameObject.SetActive(value: false);
	}

	public void KCNOGBNKOHD(bool PGMLOMPILPP, PMLJBCEJODO MHEBKDINMKJ)
	{
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		DEHAKPAMBHB();
		OLJPABCANJJ.gameObject.SetActive(value: true);
		BNKCMCOAKNM(MHEBKDINMKJ, MHEBKDINMKJ.JJDBINEHHEK, MHEBKDINMKJ.FEPEPHPEMFG);
	}

	[CompilerGenerated]
	private void FCBHDMIBNGD()
	{
		GJGEMLGHLKG.enabled = true;
		IGPEMLAHCIK.gameObject.SetActive(value: false);
		OHGKCEDOMFA(LAJGLDOBIEM.Panel);
	}

	public void OOFIBEJPEAN(EOICOPLMKAL HFFBNOLPGEK)
	{
		LHCIBKEBMLM = false;
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = Vector3.zero;
		DEHAKPAMBHB();
		AADDBOCDBCL.gameObject.SetActive(value: true);
		CHIKBNGLJJG = true;
		KDEJOBGCKGP = HFFBNOLPGEK;
		GKEEJACLPKF = KDEJOBGCKGP.HFGLBPFJAHK;
		int dFEOLOMNKLF = HFFBNOLPGEK.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
		BNKCMCOAKNM(HFFBNOLPGEK, HFFBNOLPGEK.JJDBINEHHEK, dFEOLOMNKLF);
		HFFPNKOFIFF.text = HFFBNOLPGEK.KHPNDKKKENF.FNHHONGLOAE.EFBNCCHMFCE;
	}

	private void DPINMHIGJBG(HOOKCBGHHLC LKALAAJENMF)
	{
		if (LKALAAJENMF != null)
		{
			BDHGENFLMOF.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.LOFOELMBDBM);
			OOAMDEDABII.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.JNKJGPLPKNN);
			ENACOOKCMKG.sprite = APCFNMEIDEM.FJJMIHIFIEA(LKALAAJENMF.HJANMMINPGN);
		}
	}

	private void MKADFMJNHOI(List<GKEFFGMGNHM> AMFFBEFFJDH, uint EICKOKPLAJM = 0u, bool BIOFNCIAKDI = true, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.BlankStage, List<int> HFEFEINFMKI = null)
	{
		CECJHNFPEKF = FHHHHHIMABG;
		foreach (JKHEDKLIMPE item in GBOAAMGEMOE)
		{
			item.OCJHPGDFPFE(IMBDBDFDNLH: false);
			item.LLJMDMEOLKJ.SetActive(value: false);
		}
		if (BIOFNCIAKDI)
		{
			AMFFBEFFJDH.Sort((GKEFFGMGNHM a, GKEFFGMGNHM b) => a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP);
		}
		int num = 0;
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list.Clear();
		foreach (GKEFFGMGNHM item2 in AMFFBEFFJDH)
		{
			list.Add((int)item2.MDOEPDEILIN.IHCHOJFOAAJ);
		}
		foreach (GKEFFGMGNHM item3 in AMFFBEFFJDH)
		{
			if (FKMFKJHEBJL.OKHOICOHOCK(list, item3.MDOEPDEILIN.IHCHOJFOAAJ, HFEFEINFMKI))
			{
				JKHEDKLIMPE jKHEDKLIMPE = BMCPBBEPGLC(num++);
				jKHEDKLIMPE.LLJMDMEOLKJ.SetActive(value: true);
				jKHEDKLIMPE.MPCNKJNKGOL(item3, JPEAMCBKFNF, CECJHNFPEKF);
			}
		}
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
	}

	public void MPCNKJNKGOL(bool PGMLOMPILPP, BALGKLDJEIK IOJPEFJHEJM)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		DEHAKPAMBHB();
		LGLHLLPLCGL.gameObject.SetActive(value: true);
		JJFMEOFAKBH.gameObject.SetActive(value: false);
		DOGEAHKILJP.gameObject.SetActive(value: true);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		GKEEJACLPKF = IOJPEFJHEJM.HNOBDDMAMNP.APFFONCBFJO;
		NKAJAHBHPPA.sprite = APCFNMEIDEM.BFPDFLJOIIE("Summon", IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI);
		ELLOOIEGFHH.text = IOJPEFJHEJM.BOJNNPENBGF.HEAKDELLBPK;
		NIAMNMKNFIM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), IOJPEFJHEJM.CBLHHMLLKCE);
		CHIKBNGLJJG = false;
		NCINBJCAICL.color = HOMJKCMHFCE.BNKHNBLJLLJ(1);
		for (int i = 0; i < HEHFLKGCLME.Length; i++)
		{
			int num = IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, true);
			int num2 = IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(HEHFLKGCLME[i].HDCHGNJBKCA, false);
			CKLMGEBLGBE lAJJNFHNLGF = CKLMGEBLGBE.NoChange;
			if (num > num2)
			{
				lAJJNFHNLGF = CKLMGEBLGBE.Reduce;
			}
			else if (num < num2)
			{
				lAJJNFHNLGF = CKLMGEBLGBE.Add;
			}
			if (HEHFLKGCLME[i].GKOMBKJDDLB)
			{
				DevelopProperty jJHIEGJDPCP = HEHFLKGCLME[i].HDCHGNJBKCA.EOAAEMDGJDP();
				HEHFLKGCLME[i].HEFNMPNECFI(i, num2, IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, false), IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, true), lAJJNFHNLGF);
			}
			else
			{
				HEHFLKGCLME[i].HEFNMPNECFI(i, num2, 0, 0, lAJJNFHNLGF);
			}
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		foreach (HKGPJAKNMDP item in IOJPEFJHEJM.OCJLCBGAEFH())
		{
			if (FKMFKJHEBJL.OKHOICOHOCK(IOJPEFJHEJM, item.OHJJNCNJCCN.BJHIGAPDGBP))
			{
				JJPGNMNLICG(DHCJMIMGHOL, item.OHJJNCNJCCN, BMFPEGIEJLN: false);
			}
		}
		MKADFMJNHOI(DHCJMIMGHOL);
		if ((bool)BGILANBOOAJ)
		{
			BGILANBOOAJ.gameObject.SetActive(value: false);
		}
		if ((bool)HFCGEAHAOKC)
		{
			HFCGEAHAOKC.gameObject.SetActive(value: false);
		}
		NAGIOBDKLMH(HMBABJLDMLO: true);
	}

	protected override void FAGHHFMMNLH()
	{
		DJAMJFNIMCG = false;
		LuaBindingNew luaBindingNew = (LEMNPHKOGLE = MLLNNPOCEDM.transform.GetComponent<LuaBindingNew>());
		NDKCJEMFABN = luaBindingNew.GetComponent<HIDInputBindPage>();
		JJFMEOFAKBH = luaBindingNew.GMBACJEEACH<Transform>("m_PlayerTrans");
		DOGEAHKILJP = luaBindingNew.GMBACJEEACH<Transform>("m_EnemyTrans");
		GJGEMLGHLKG = luaBindingNew.GMBACJEEACH<GFPSNavigableGrid>("mVirtualListEx_GrpSkill");
		OLJPABCANJJ = luaBindingNew.GMBACJEEACH<Transform>("m_PlayerBattleTrans");
		AADDBOCDBCL = luaBindingNew.GMBACJEEACH<Transform>("m_PlayerSysTrans");
		LGLHLLPLCGL = luaBindingNew.GMBACJEEACH<Transform>("m_EnemyBattleTrans");
		BFFNDIBINJA = luaBindingNew.GMBACJEEACH<Transform>("m_EnemySysTrans");
		LHLCAJLKGBM = luaBindingNew.GMBACJEEACH<Transform>("m_PlayerLineTrans");
		ECHGGMBBBJH = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/Btn_ComChrEnemySkillItem.prefab", MOAEJIFDJCF: false);
		LJAHGGFKJHH = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/CombatAttributeListItem.prefab", MOAEJIFDJCF: false);
		CJJFGGOPGAJ = luaBindingNew.GMBACJEEACH<Transform>("m_TransDialog");
		HFFPNKOFIFF = luaBindingNew.GMBACJEEACH<Text>("m_SysPlayerSkillDes");
		JMFGAJCDLJM = luaBindingNew.GMBACJEEACH<Text>("m_SysEnemySkillDes");
		PGPAHPODFBG = luaBindingNew.GMBACJEEACH<Image>("m_GunQualityImage");
		NCINBJCAICL = luaBindingNew.GMBACJEEACH<Image>("m_EnemyQualityImage");
		LOKCDINHACO = luaBindingNew.GMBACJEEACH<Image>("m_PlayerAvatarImage");
		NKAJAHBHPPA = luaBindingNew.GMBACJEEACH<Image>("m_EnemyAvatarImage");
		CCOIKBDEMLP = luaBindingNew.GMBACJEEACH<GFPSScrollInput>("mGrpDescription_ScrollInput");
		AMBPNBJHAJC = luaBindingNew.GMBACJEEACH<GFPSScrollInput>("mGrpList_ScrollInput");
		NCJOHLMMJLG = luaBindingNew.GMBACJEEACH<GFPSScrollInput>("mGrpDescribe_ScrollInput");
		KGIPOHNFFLE = luaBindingNew.GMBACJEEACH<GFPSNavigableGrid>("mGrpSkill_NavGrid");
		Transform transform = luaBindingNew.GMBACJEEACH<Transform>("playerGrpElement");
		transform.gameObject.SetActive(value: false);
		Transform transform2 = luaBindingNew.GMBACJEEACH<Transform>("enemyGrpElement");
		IKGHAFJDHCJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComElementItemV2.prefab", MOAEJIFDJCF: false);
		if (GLIJAJLNNFE == null)
		{
			GLIJAJLNNFE = Object.Instantiate(IKGHAFJDHCJ, transform, worldPositionStays: false).transform;
		}
		transform2.gameObject.SetActive(value: false);
		BNPJNIPFHIL = BJELBPNBMGF.HFDJAMHIMAA<Image>(GLIJAJLNNFE.transform, "Image_ElementIcon");
		if (MOMNMHPDDNF == null)
		{
			MOMNMHPDDNF = Object.Instantiate(IKGHAFJDHCJ, transform2, worldPositionStays: false).transform;
		}
		FEMDPOAOMOD = BJELBPNBMGF.HFDJAMHIMAA<Image>(MOMNMHPDDNF.transform, "Image_ElementIcon");
		PBHJPJLFMJP = luaBindingNew.GMBACJEEACH<Text>("m_PlayerNameText");
		ELLOOIEGFHH = luaBindingNew.GMBACJEEACH<Text>("m_EnemyNameText");
		DFDLJBDPMOD = luaBindingNew.GMBACJEEACH<Text>("m_PlayerLevelText");
		NIAMNMKNFIM = luaBindingNew.GMBACJEEACH<Text>("m_EnemyLevelText");
		PNBCJBMMNAC = luaBindingNew.GMBACJEEACH<Text>("m_PlayerEffectText");
		NMGPCCCJHCE = PNBCJBMMNAC.transform.parent.gameObject;
		DMBKKODLOCB = luaBindingNew.GMBACJEEACH<RectTransform>("m_PlayerBattleSkillRoot");
		FJEELAOKEDK = luaBindingNew.GMBACJEEACH<RectTransform>("m_PlayerSysSkillRoot");
		MIHBMDAIEFE = luaBindingNew.GMBACJEEACH<RectTransform>("m_EnemyBattleSkillRoot");
		NBPDKAEGLHH = luaBindingNew.GMBACJEEACH<RectTransform>("m_EnemySysSkillRoot");
		FPEJENOOLMF = luaBindingNew.GMBACJEEACH<RectTransform>("m_PlayerAttributeListRect");
		PMBLAADJHPO = luaBindingNew.GMBACJEEACH<RectTransform>("m_EnemyAttributeListRect");
		FGMEHKFNJNC = luaBindingNew.GMBACJEEACH<ScrollRect>("m_PlayerAttributeScroll");
		CLLIBIDKIOJ = luaBindingNew.GMBACJEEACH<ScrollRect>("m_EnemyAttributeScroll");
		HBOEJAHCHBP = luaBindingNew.GMBACJEEACH<ScrollRect>("m_EnemySysSkillScroll");
		JAFGBMIIHEK = luaBindingNew.GMBACJEEACH<ScrollRect>("m_EnemyBattleSkillScroll");
		JCMFKEBHJDC = luaBindingNew.GMBACJEEACH<Transform>("m_EnemyCampTrans");
		KJCHLIAMLOB = luaBindingNew.GMBACJEEACH<Transform>("m_EnemyCampContent");
		LLPPBHAGCDH = luaBindingNew.GMBACJEEACH<Transform>("m_CombatEnemyCampTrans");
		GNIENPGJPHB = luaBindingNew.GMBACJEEACH<Transform>("m_PlayerDutyTrans");
		FEIFHIPBBOO = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComDutyItemV2.prefab");
		FEIFHIPBBOO.transform.SetParent(GNIENPGJPHB, worldPositionStays: false);
		BOGFODKPCDC = luaBindingNew.GMBACJEEACH<Button>("m_CloseBtn");
		NBLKPHEHOEI = MHCKECCEIAH.LAHMENLJLNI(luaBindingNew.GMBACJEEACH<Transform>("m_ExitBtn"));
		KNNDMCKLLHL = MHCKECCEIAH.KHEEFADOJEE(MLLNNPOCEDM.transform.GetComponent<RectTransform>(), JCMFKEBHJDC.GetComponent<RectTransform>(), () =>
		{
			OELEHLEDCPF(LFKBMKFDGGJ: false);
		});
		JCMFKEBHJDC.gameObject.SetActive(value: false);
		DEPGBKAJFPP = JCMFKEBHJDC.GetComponent<HIDInputBindPage>();
		BOGFODKPCDC.onClick.RemoveListener(NLDOADIGHNG);
		NBLKPHEHOEI.onClick.RemoveListener(NLDOADIGHNG);
		BOGFODKPCDC.onClick.AddListener(NLDOADIGHNG);
		NBLKPHEHOEI.onClick.AddListener(NLDOADIGHNG);
		IGPEMLAHCIK = luaBindingNew.GMBACJEEACH<Transform>("m_SkillInfoRoot");
		KFAPFCLIPOH = MHCKECCEIAH.KHEEFADOJEE(MLLNNPOCEDM.transform.GetComponent<RectTransform>(), IGPEMLAHCIK.GetComponent<RectTransform>(), () =>
		{
			GJGEMLGHLKG.enabled = true;
			IGPEMLAHCIK.gameObject.SetActive(value: false);
			OHGKCEDOMFA(LAJGLDOBIEM.Panel);
		});
		HNBHGJLBJEI = IGPEMLAHCIK.GetComponent<HIDInputBindPage>();
		HDCNGNJNNNK = new ILCKKKHKFNM(IGPEMLAHCIK);
		List<DOJMNCEFIOO> list = FDGHCFBLJGJ();
		BKKEKIMJGKJ = new FOPHFLKLKBN[list.Count];
		JMNHGCGAOAE = new int[list.Count];
		for (int num = 0; num < list.Count; num++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list.get_Item(num);
			DevelopProperty nKDPKJDDACC = dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG();
			GameObject gameObject = Object.Instantiate(LJAHGGFKJHH, FPEJENOOLMF);
			BKKEKIMJGKJ[num] = new FOPHFLKLKBN(gameObject.transform, nKDPKJDDACC, dOJMNCEFIOO.KIHALKHPMCB);
		}
		HEHFLKGCLME = new FOPHFLKLKBN[list.Count];
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			DOJMNCEFIOO dOJMNCEFIOO2 = list.get_Item(num2);
			DevelopProperty nKDPKJDDACC2 = dOJMNCEFIOO2.MGAHHAMNLIM.FGGNFGFHFCG();
			GameObject gameObject2 = Object.Instantiate(LJAHGGFKJHH, PMBLAADJHPO);
			HEHFLKGCLME[num2] = new FOPHFLKLKBN(gameObject2.transform, nKDPKJDDACC2, dOJMNCEFIOO2.KIHALKHPMCB);
		}
		LILELCCEFOK = luaBindingNew.GMBACJEEACH<Transform>("m_WeaponTrans");
		MHCKECCEIAH.KHEEFADOJEE(MLLNNPOCEDM.transform.GetComponent<RectTransform>(), LILELCCEFOK.GetComponent<RectTransform>(), () =>
		{
			LILELCCEFOK.gameObject.SetActive(value: false);
		});
		FGGBPKAHCOG = luaBindingNew.GMBACJEEACH<Transform>("m_WeaponItemContainer").GetComponent<UIContainer>();
		PPCCLHPFJHI = FGGBPKAHCOG.BAELAHFIHKD();
		PPCCLHPFJHI.onClick.RemoveListener(PPDEDLHNEIA);
		PPCCLHPFJHI.onClick.AddListener(PPDEDLHNEIA);
		LuaBindingNew component = FGGBPKAHCOG.HFMJBAMEBMN.transform.GetComponent<LuaBindingNew>();
		LCICALDFPMN = component.JOKJKBCBJAG("mText_Num") as Text;
		CEBAMOOIFFH = component.JOKJKBCBJAG("mImage_Icon") as Image;
		ENOMINJJLNB = component.JOKJKBCBJAG("mTrans_Num") as Transform;
		OOECHJMIHNI = component.JOKJKBCBJAG("mImage_Rank") as Image;
		OLFJKPNDPEC = component.JOKJKBCBJAG("mImage_Rank2") as Image;
		JCNDDBMBKDN = component.JOKJKBCBJAG("mTrans_BreakNum") as Transform;
		BJCPHCIIIGH = component.JOKJKBCBJAG("mImg_BreakNum") as Image;
		LuaBindingNew component2 = LILELCCEFOK.GetComponent<LuaBindingNew>();
		PEEBMJMKCNH = component2.GMBACJEEACH<Image>("m_WeaponRank2");
		BLHEBGGAHIK = component2.GMBACJEEACH<Text>("m_WeaponLv");
		DCEHDDHOKCA = component2.GMBACJEEACH<Text>("m_WeaponName");
		OGKBJMMIBGO = component2.GMBACJEEACH<Text>("m_TextWeaponType");
		IDFFMPGFIDB = component2.GMBACJEEACH<Text>("m_TextWeaponWeakpoint");
		DOEGOMJMIHC = component2.GMBACJEEACH<Image>("m_WeaponIcon");
		HLKDNJHBLDM = component2.GMBACJEEACH<Transform>("m_WeaponBreakTrans");
		FHNMAGOKJAI = component2.GMBACJEEACH<Image>("m_WeaponBreakNum");
		KAIEBCAHMMK = component2.GMBACJEEACH<Transform>("m_WeaponAffixContent");
		BDHGENFLMOF = component2.GMBACJEEACH<Text>("m_WeaponSkillName");
		ENACOOKCMKG = component2.GMBACJEEACH<Image>("m_ImgWeaponSkill");
		OOAMDEDABII = component2.GMBACJEEACH<Text>("m_WeaponSkillDes");
		NPNGNNGABKA = component2.GMBACJEEACH<Transform>("m_WeaponStageTrans");
		JAKNKDJIIOF = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComStageItem_W.prefab", MOAEJIFDJCF: false);
		for (int num3 = 0; num3 < 5; num3++)
		{
			GameObject item = Object.Instantiate(JAKNKDJIIOF, NPNGNNGABKA, worldPositionStays: false);
			IHMMCBLEDBG.Add(item);
		}
		RectTransform iIHMKDNGOAA = luaBindingNew.GMBACJEEACH<RectTransform>("talentDescRoot");
		IJINPOMMAJP = luaBindingNew.GMBACJEEACH<GFButton>("m_SysBtnChrTalent");
		PFALNADCPHA = luaBindingNew.GMBACJEEACH<GFButton>("m_BattleBtnChrTalent");
		OFDDBCDPPDE = luaBindingNew.GMBACJEEACH<Image>("m_SysImageChrTalent");
		CIFFHIKCCIJ = luaBindingNew.GMBACJEEACH<Image>("m_BattleImageChrTalent");
		IJINPOMMAJP.onClick.RemoveListener(OBOMFKOOLGK);
		PFALNADCPHA.onClick.RemoveListener(OBOMFKOOLGK);
		PFALNADCPHA.onClick.AddListener(OBOMFKOOLGK);
		FMFJLNHPMFO = new PMIALALGPDJ(iIHMKDNGOAA);
		Transform parent = JJFMEOFAKBH.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Stage");
		PCCNPMBOMCN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComStageItemV2.prefab", MOAEJIFDJCF: false);
		OLCDBDCGGCK = Object.Instantiate(PCCNPMBOMCN, parent, worldPositionStays: false).transform;
		CJKEPPBLBGN = OLCDBDCGGCK.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
		LKIOGOLDHNA = OLCDBDCGGCK.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_None");
		JEENCEDMGHJ = new NCPJIHIFIFD(JJFMEOFAKBH, DOGEAHKILJP);
		DEIBLCFILNP = new PMIECOOIPCJ(JJFMEOFAKBH);
		HFCGEAHAOKC = luaBindingNew.GMBACJEEACH<GFButton>("m_BattleEnemyCampBtn");
		HFCGEAHAOKC.onClick.AddListener(OELEHLEDCPF);
		BGILANBOOAJ = luaBindingNew.GMBACJEEACH<GFButton>("m_SysEnemyCampBtn");
		BGILANBOOAJ.onClick.AddListener(OELEHLEDCPF);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, BOGFODKPCDC);
		KHPHKEFOMJM = luaBindingNew.GMBACJEEACH<Transform>("mTrans_Pattern");
		GMBCBBFGBJB = luaBindingNew.GMBACJEEACH<Transform>("Btn_Pattern");
		GMBCBBFGBJB.KJKHOEOBEPE(KBEBLHEANKM.INDIGNBMJMP());
		OHGKCEDOMFA(LAJGLDOBIEM.Panel);
	}

	private JKHEDKLIMPE BMCPBBEPGLC(int JFDBEBMJNEE)
	{
		if (GBOAAMGEMOE.Count == JFDBEBMJNEE)
		{
			KGMNBKDBELI oFDDANOOCGO = Singleton<BAOMMGKLFOI>.Instance.OFDDANOOCGO;
			RectTransform dMBKKODLOCB = DMBKKODLOCB;
			switch (oFDDANOOCGO)
			{
			case KGMNBKDBELI.EmbattleEnemy:
			case KGMNBKDBELI.BattleEnemy:
			case KGMNBKDBELI.BattleSummon:
			case KGMNBKDBELI.BattlePresetEnemy:
				dMBKKODLOCB = MIHBMDAIEFE;
				break;
			case KGMNBKDBELI.SystemEnemy:
			case KGMNBKDBELI.EnemyRobot:
			case KGMNBKDBELI.DzEthnicEnemy:
				dMBKKODLOCB = NBPDKAEGLHH;
				break;
			case KGMNBKDBELI.SystemPlayerById:
			case KGMNBKDBELI.SystemPresetById:
				dMBKKODLOCB = FJEELAOKEDK;
				break;
			default:
				dMBKKODLOCB = DMBKKODLOCB;
				break;
			}
			JKHEDKLIMPE item = new JKHEDKLIMPE(Object.Instantiate(ECHGGMBBBJH, dMBKKODLOCB, worldPositionStays: false).transform, this);
			GBOAAMGEMOE.Add(item);
		}
		return GBOAAMGEMOE.get_Item(JFDBEBMJNEE);
	}

	private void BNKCMCOAKNM(JFDMGCFOLLO AIJGINJBKJK, int JJDBINEHHEK, HCMEGELGGDA MJCGECFOFLP = null, bool LDDIMLHHKIC = false)
	{
		EOICOPLMKAL eOICOPLMKAL = AIJGINJBKJK.GOIGHHDIENL;
		PPNGODFBGID = eOICOPLMKAL.IHCHOJFOAAJ;
		LOKCDINHACO.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", eOICOPLMKAL.GOPBIHCCKAD.CLPIBAHMDDP);
		PBHJPJLFMJP.text = JPKBLHJDOAI.MEKONCAOKFG(eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM);
		CAECOLBHEME = JJDBINEHHEK;
		JCLKFHGJBNI = (eOICOPLMKAL.BDFCKFKNCJN ? ((uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM) : eOICOPLMKAL.LNAPAONAFNB);
		DFDLJBDPMOD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), JJDBINEHHEK + "/" + JCLKFHGJBNI);
		DFDLJBDPMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NMGPCCCJHCE.SetActive(value: true);
		if (eOICOPLMKAL.BDFCKFKNCJN)
		{
			PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)eOICOPLMKAL.IHCHOJFOAAJ).ToString();
		}
		else
		{
			PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(eOICOPLMKAL.IHCHOJFOAAJ, 0uL).ToString();
		}
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(eOICOPLMKAL.GOPBIHCCKAD.NLICOIEBJDC);
		if (dataById != null)
		{
			IFNOMJCNEDL = BJELBPNBMGF.HFDJAMHIMAA<Image>(FEIFHIPBBOO.transform, "Img_DutyIcon");
			IFNOMJCNEDL.gameObject.SetActive(value: true);
			IFNOMJCNEDL.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
		}
		CJKEPPBLBGN.text = eOICOPLMKAL.LLAAIHEOMDD.ToString();
		LKIOGOLDHNA.gameObject.SetActive(value: false);
		if (eOICOPLMKAL.LLAAIHEOMDD == 0)
		{
			CJKEPPBLBGN.gameObject.SetActive(value: false);
			LKIOGOLDHNA.gameObject.SetActive(value: true);
		}
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(eOICOPLMKAL.GOPBIHCCKAD.FEEFMPNHIOM);
		BNPJNIPFHIL.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
		PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(eOICOPLMKAL.GOPBIHCCKAD.LLHOLOLDGHL);
		for (int i = 0; i < BKKEKIMJGKJ.Length; i++)
		{
			FOPHFLKLKBN fOPHFLKLKBN = BKKEKIMJGKJ[i];
			JMNHGCGAOAE[i] = 0;
			bool flag = false;
			int jFDBEBMJNEE = 0;
			if (i > 0)
			{
				jFDBEBMJNEE = JMNHGCGAOAE[i - 1];
			}
			if (fOPHFLKLKBN.GKOMBKJDDLB)
			{
				int num = KJPIAEMBNHH.FFIDHACCMIF((int)PPNGODFBGID, CAECOLBHEME, fOPHFLKLKBN.HDCHGNJBKCA);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, num, num, num);
			}
			else
			{
				int iMBDBDFDNLH = eOICOPLMKAL.PPABBJACPFG(fOPHFLKLKBN.HDCHGNJBKCA.OCIGKCMKFJN());
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, iMBDBDFDNLH, 0, 0);
			}
			if (i > 0)
			{
				JMNHGCGAOAE[i] = (flag ? (JMNHGCGAOAE[i - 1] + 1) : JMNHGCGAOAE[i - 1]);
			}
			else
			{
				JMNHGCGAOAE[i] = (flag ? 1 : 0);
			}
		}
		CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(eOICOPLMKAL.GOPBIHCCKAD.DGPPOOEPCPP);
		if (cALCBGMAOGP != null)
		{
			HDCNGNJNNNK.NJJGCEIPKMG((uint)cALCBGMAOGP.AENAHKGIEBP);
		}
		else
		{
			HDCNGNJNNNK.NJJGCEIPKMG(1u);
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		KICEGALJALD(eOICOPLMKAL, ref DHCJMIMGHOL);
		JPEAMCBKFNF = null;
		if (MJCGECFOFLP != null)
		{
			JPEAMCBKFNF = new CCLIEPEBJPB(eOICOPLMKAL.DHANAGEHHOM.JPDMBBLKAOK.CNJPLDLMLKO);
		}
		else
		{
			JPEAMCBKFNF = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(eOICOPLMKAL.HOHEFNPLCLH);
		}
		MKADFMJNHOI(DHCJMIMGHOL, (uint)eOICOPLMKAL.HBOMEDFIFIM);
		EGBJFJGCLAB(JPEAMCBKFNF);
		LILELCCEFOK.gameObject.SetActive(value: false);
		JEENCEDMGHJ.IHAKEHAGHGB(eOICOPLMKAL.GOPBIHCCKAD.IHCHOJFOAAJ);
	}

	public void PBOAMOEIEOM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public void ONAKLIMPADO(uint HIHOPLBLHGM)
	{
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		DEHAKPAMBHB();
		CHIKBNGLJJG = true;
		AADDBOCDBCL.gameObject.SetActive(value: true);
		FGMEHKFNJNC.transform.parent.gameObject.SetActive(value: false);
		LHLCAJLKGBM.gameObject.SetActive(value: false);
		PPNGODFBGID = dataById.PLGPDIPMBIF;
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(PPNGODFBGID);
		bool flag = dataById.MFEDIPDEJIO != 0;
		OLCDBDCGGCK.KJKHOEOBEPE(JLDANEKNAAH: true);
		CJKEPPBLBGN.KJKHOEOBEPE(flag);
		LKIOGOLDHNA.KJKHOEOBEPE(!flag);
		CJKEPPBLBGN.text = dataById.MFEDIPDEJIO.ToString();
		LOKCDINHACO.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById2.CLPIBAHMDDP);
		PBHJPJLFMJP.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
		CAECOLBHEME = (int)dataById.JJDBINEHHEK;
		JCLKFHGJBNI = (uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM;
		NMGPCCCJHCE.SetActive(value: true);
		DFDLJBDPMOD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), CAECOLBHEME);
		DFDLJBDPMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PNBCJBMMNAC.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM).ToString();
		NJEACMNLNFB dataById3 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById2.NLICOIEBJDC);
		if (dataById3 != null)
		{
			IFNOMJCNEDL = BJELBPNBMGF.HFDJAMHIMAA<Image>(FEIFHIPBBOO.transform, "Img_DutyIcon");
			IFNOMJCNEDL.gameObject.SetActive(value: true);
			IFNOMJCNEDL.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById3.HJANMMINPGN);
		}
		MDMJDHJHNHF dataById4 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById2.FEEFMPNHIOM);
		BNPJNIPFHIL.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById4.HJANMMINPGN);
		PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById2.LLHOLOLDGHL);
		CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(dataById2.DGPPOOEPCPP);
		if (cALCBGMAOGP != null)
		{
			HDCNGNJNNNK.NJJGCEIPKMG((uint)cALCBGMAOGP.AENAHKGIEBP);
		}
		else
		{
			HDCNGNJNNNK.NJJGCEIPKMG(1u);
		}
		HDCNGNJNNNK.LLJMDMEOLKJ.SetActive(value: false);
		DHCJMIMGHOL.Clear();
		KICEGALJALD(dataById2, ref DHCJMIMGHOL, dataById.MFEDIPDEJIO);
		JPEAMCBKFNF = null;
		MKADFMJNHOI(DHCJMIMGHOL);
		EGBJFJGCLAB(JPEAMCBKFNF);
		LILELCCEFOK.gameObject.SetActive(value: false);
		HFFPNKOFIFF.text = dataById2.FNHHONGLOAE.EFBNCCHMFCE;
		JEENCEDMGHJ.IHAKEHAGHGB(dataById2.IHCHOJFOAAJ);
	}

	private void OELEHLEDCPF(bool LFKBMKFDGGJ)
	{
		JCMFKEBHJDC.gameObject.SetActive(LFKBMKFDGGJ);
		OHGKCEDOMFA(LFKBMKFDGGJ ? LAJGLDOBIEM.EnemyCamp : LAJGLDOBIEM.Panel);
		if (LFKBMKFDGGJ)
		{
			AMEKDJPGMHJ();
		}
		if (LFKBMKFDGGJ)
		{
			JDDAACHCGNH = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComEnemyCampInfoTextItem.prefab", MOAEJIFDJCF: false);
			MMJCJHGDHGJ.CFNPGNKOOJG(KJCHLIAMLOB);
			for (int i = 0; i < LNPMKHJONMF.EMEHIDIAAOD.Count; i++)
			{
				LBJPEKAOIOD dataById = LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(LNPMKHJONMF.EMEHIDIAAOD.get_Item(i));
				LuaBindingNew component = Object.Instantiate(JDDAACHCGNH, KJCHLIAMLOB, worldPositionStays: false).transform.GetComponent<LuaBindingNew>();
				component.GMBACJEEACH<Text>("Text_SkillName").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BJCDJCJFPNF);
				component.GMBACJEEACH<Text>("Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.DINPPPAHJCF);
			}
		}
	}

	public OEDHFKOHAFO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	public void MPCNKJNKGOL(bool PGMLOMPILPP, GEDOJPFMCMG MJCGECFOFLP, EOICOPLMKAL HFFBNOLPGEK, int JJDBINEHHEK, int DFEOLOMNKLF)
	{
		LHCIBKEBMLM = PGMLOMPILPP;
		KDEJOBGCKGP = HFFBNOLPGEK;
		JJFMEOFAKBH.gameObject.SetActive(value: true);
		DOGEAHKILJP.gameObject.SetActive(value: false);
		CJJFGGOPGAJ.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		DEHAKPAMBHB();
		OLJPABCANJJ.gameObject.SetActive(value: true);
		GKEEJACLPKF = KDEJOBGCKGP.HFGLBPFJAHK;
		CHIKBNGLJJG = true;
		BNKCMCOAKNM(HFFBNOLPGEK, JJDBINEHHEK, DFEOLOMNKLF, MJCGECFOFLP);
		for (int i = 0; i < BKKEKIMJGKJ.Length; i++)
		{
			FOPHFLKLKBN fOPHFLKLKBN = BKKEKIMJGKJ[i];
			JMNHGCGAOAE[i] = 0;
			bool flag = false;
			int jFDBEBMJNEE = 0;
			if (i > 0)
			{
				jFDBEBMJNEE = JMNHGCGAOAE[i - 1];
			}
			if (fOPHFLKLKBN.GKOMBKJDDLB)
			{
				DevelopProperty jJHIEGJDPCP = fOPHFLKLKBN.HDCHGNJBKCA.EOAAEMDGJDP();
				int iMBDBDFDNLH = MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(fOPHFLKLKBN.HDCHGNJBKCA, false);
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, iMBDBDFDNLH, MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, false), MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(jJHIEGJDPCP, true));
			}
			else
			{
				int num = MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(fOPHFLKLKBN.HDCHGNJBKCA, true);
				int num2 = MJCGECFOFLP.MDOEPDEILIN.JOKJKBCBJAG(fOPHFLKLKBN.HDCHGNJBKCA, false);
				CKLMGEBLGBE lAJJNFHNLGF = CKLMGEBLGBE.NoChange;
				if (num > num2)
				{
					lAJJNFHNLGF = CKLMGEBLGBE.Reduce;
				}
				else if (num < num2)
				{
					lAJJNFHNLGF = CKLMGEBLGBE.Add;
				}
				flag = fOPHFLKLKBN.HEFNMPNECFI(jFDBEBMJNEE, num2, 0, 0, lAJJNFHNLGF);
			}
			if (i > 0)
			{
				JMNHGCGAOAE[i] = (flag ? (JMNHGCGAOAE[i - 1] + 1) : JMNHGCGAOAE[i - 1]);
			}
			else
			{
				JMNHGCGAOAE[i] = (flag ? 1 : 0);
			}
		}
		DHCJMIMGHOL.Clear();
		HKGPJAKNMDP hKGPJAKNMDP = MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill);
		if (hKGPJAKNMDP != null)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hKGPJAKNMDP.IMMLAELBCLA);
		}
		HKGPJAKNMDP hKGPJAKNMDP2 = MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill);
		if (hKGPJAKNMDP2 != null)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hKGPJAKNMDP2.IMMLAELBCLA);
		}
		HKGPJAKNMDP hKGPJAKNMDP3 = MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2);
		if (hKGPJAKNMDP3 != null)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hKGPJAKNMDP3.IMMLAELBCLA);
		}
		HKGPJAKNMDP hKGPJAKNMDP4 = MJCGECFOFLP.PMLGOPCMMLM(JBIKOJNGKIP.Passive);
		if (hKGPJAKNMDP4 != null)
		{
			JJPGNMNLICG(DHCJMIMGHOL, hKGPJAKNMDP4.IMMLAELBCLA);
		}
		DHCJMIMGHOL.Sort((GKEFFGMGNHM a, GKEFFGMGNHM b) =>
		{
			int num3 = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
			return (num3 != 0) ? num3 : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
		});
		MKADFMJNHOI(DHCJMIMGHOL);
	}

	public void NBPIFFMOFEF(JFDMGCFOLLO GOIGHHDIENL)
	{
		DEHAKPAMBHB();
		OLJPABCANJJ.gameObject.SetActive(value: true);
		CHIKBNGLJJG = true;
		KDEJOBGCKGP = GOIGHHDIENL.GOIGHHDIENL;
		GKEEJACLPKF = KDEJOBGCKGP.HFGLBPFJAHK;
		GOIGHHDIENL.GOIGHHDIENL.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
		BNKCMCOAKNM(GOIGHHDIENL, GOIGHHDIENL.GOIGHHDIENL.JJDBINEHHEK);
	}
}
