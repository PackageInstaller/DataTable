using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GADAKGDMMGJ
{
	[CompilerGenerated]
	private sealed class EHMIJBHBFKE
	{
		public KeyValuePair<int, LuaBindingNew> kv;

		public GADAKGDMMGJ _003C_003E4__this;

		public EHMIJBHBFKE()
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
	private sealed class CPMBGFPOMKP
	{
		public GFButton tab;

		public EHMIJBHBFKE CS_0024_003C_003E8__locals1;

		internal void DENDFPMKPCC()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AGOBNHMKEHJ(CS_0024_003C_003E8__locals1.kv.Key, tab);
		}

		public CPMBGFPOMKP()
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

	private GameObject EANLGNOHIBE;

	private List<KCNALCBOMGF.GCGBHHKAGEM> ILEEINEMFNG = new List<KCNALCBOMGF.GCGBHHKAGEM>(10);

	private List<KCNALCBOMGF.GCGBHHKAGEM> BJHMFBEMLNC = new List<KCNALCBOMGF.GCGBHHKAGEM>(10);

	private ComScreenItemV2EmbattleGun FJBBNMALLMP;

	protected HABCBCNJMKH FCFOFBFAFKK;

	protected static int KOHGIJDNPJI;

	private IINCKNOFMPP EPFBANGMMFO;

	private GMFNPIHCELL CJEGIHOGFNH;

	private bool AKNPGEFDKEB = true;

	private bool JMAEGPAGKIO;

	private Action POHCNDPGHDC;

	public LuaBindingNew LFGBCHKLDHE;

	public Dictionary<int, LuaBindingNew> IIHKEDFFOMI = new Dictionary<int, LuaBindingNew>();

	public GFButton OMBLGEKENFA;

	public Button CELCJNLKPAD;

	public Button LHOBHINFLFO;

	public Button NMCOAEOMIOA;

	public Transform HAOKHINDNBO;

	public Transform EGHJOHCIOIB;

	public Transform JHBFJLAEPIJ;

	public Text EOFGADDMKGN;

	public Text FAHGMLELFJN;

	public Text DGIFPODKJDI;

	public Transform AEJKHIPKDNJ;

	public Transform OBOEPKHJEBJ;

	public Transform NGHFEJFPHEP;

	public Transform DDKJEHBNIIB;

	public GFButton OEHJLLOGEEN;

	public Transform HJIOGPKFKNA;

	public Transform CKBPBFCBIMD;

	public Transform FGPPPHHFMNE;

	public Text BDINMGKOCFC;

	public Transform INKOJINOKNI;

	public Text GEDNALDJBBI;

	public Text PADFGKGDEJN;

	public Text FPCKHFEHENJ;

	public Transform PNGLEIBHGGJ;

	public GFButton FPGOGFFPMGL;

	public GFButton HCDGCNGGGNP;

	public Animator EOBHELMIIEL;

	public CanvasGroup KPBFJPDCEGC;

	public Transform IONJDJPDNKG;

	public SuperGridScrollerController BHDBKPANMFL;

	public BAIOGFPBCKB DGAFFKNNKAC;

	private GameObject HPFLIABHJOP;

	private RectTransform OCJEDALDHFE;

	private ScrollListChild EPDNBFBLHHM;

	public virtual HABCBCNJMKH NMIAKKDMMJK => FCFOFBFAFKK;

	public IINCKNOFMPP MKEOJELDMHD => EPFBANGMMFO;

	public List<KCNALCBOMGF.GCGBHHKAGEM> NAAAPOHFHMB => ILEEINEMFNG;

	private void PPLKOFGEIFD()
	{
		KCNALCBOMGF.HCMHFFBNNNK.PGDLMKBBNJK = (ECELNMCINFH)FJBBNMALLMP.SortId;
		if (JMAEGPAGKIO)
		{
			bool aKNPGEFDKEB = AKNPGEFDKEB;
			AKNPGEFDKEB = FJBBNMALLMP.FilterId == 0;
			if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
			{
				HJIOGPKFKNA.KJKHOEOBEPE(AKNPGEFDKEB);
			}
			else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
			{
				OCJEDALDHFE.KJKHOEOBEPE(AKNPGEFDKEB);
			}
			if (AKNPGEFDKEB)
			{
				GFButton iEILGMKCPBD = IIHKEDFFOMI.get_Item(0).gameObject.GetComponent<GFButton>();
				foreach (KeyValuePair<int, LuaBindingNew> item in IIHKEDFFOMI)
				{
					GFButton component = item.Value.gameObject.GetComponent<GFButton>();
					if (item.Key == KOHGIJDNPJI)
					{
						iEILGMKCPBD = component;
					}
				}
				AGOBNHMKEHJ(KOHGIJDNPJI, iEILGMKCPBD);
			}
			else if (aKNPGEFDKEB && !AKNPGEFDKEB)
			{
				FJBBNMALLMP.ELJBEGGFCNM(NAAAPOHFHMB);
				FJBBNMALLMP.HJGEEPHJFBJ();
			}
			else
			{
				PAEFGKNMGNH();
			}
		}
		else
		{
			PAEFGKNMGNH();
		}
	}

	public void AAFOCABGHEK(bool NMBFAHLNFFF)
	{
		OMBLGEKENFA?.gameObject.SetActive(NMBFAHLNFFF);
	}

	public void GCOIBHGFMOC()
	{
		DGAFFKNNKAC?.MHEEICBDOEE();
		if (FJBBNMALLMP != null)
		{
			FJBBNMALLMP.MHEEICBDOEE();
			FJBBNMALLMP = null;
		}
		if (HPFLIABHJOP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HPFLIABHJOP);
			HPFLIABHJOP = null;
		}
	}

	public void MJPACGPPOOI()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		AEJKHIPKDNJ.gameObject.SetActive(value: true);
		HAOKHINDNBO.gameObject.SetActive(value: false);
		EGHJOHCIOIB.gameObject.SetActive(value: true);
		JHBFJLAEPIJ.gameObject.SetActive(value: false);
	}

	public void FJCKNDEFDKB(bool JLDANEKNAAH)
	{
		EOBHELMIIEL.gameObject.SetActive(value: true);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		if (!JLDANEKNAAH)
		{
			EOBHELMIIEL.Play(UIFadeOutHelper.FadeIn, 0, 0f);
		}
		else
		{
			EOBHELMIIEL.Play(UIFadeOutHelper.FadeIn, 0, 1f);
		}
	}

	public bool JMPMDLNJKKJ()
	{
		return KPBFJPDCEGC.blocksRaycasts;
	}

	private void IPNFKGMIGKJ()
	{
		FJBBNMALLMP = Singleton<NNHAJKKJGGJ>.Instance.EMGIGOAJONI<KCNALCBOMGF.GCGBHHKAGEM>(CKBPBFCBIMD.gameObject, BJHMFBEMLNC, PPLKOFGEIFD, null, MJFOEKIIKNI: true);
		KCNALCBOMGF.HCMHFFBNNNK.PGDLMKBBNJK = (ECELNMCINFH)FJBBNMALLMP.SortId;
		AAFOCABGHEK(NMBFAHLNFFF: false);
		PGCDAOHKLNO();
		DBGJMNPGJIL();
	}

	private void DBGJMNPGJIL()
	{
		AEJKHIPKDNJ.gameObject.SetActive(value: false);
		OBOEPKHJEBJ.gameObject.SetActive(value: true);
	}

	public void PAEFGKNMGNH(bool FPLGJCPHIKK = false, bool DOONCNOGFAM = true)
	{
		if (FPLGJCPHIKK)
		{
			FJBBNMALLMP.LGCNDICBEGJ();
		}
		List<KCNALCBOMGF.GCGBHHKAGEM> list = FJBBNMALLMP.DABAMHNAPLF();
		EPFBANGMMFO.IAAJBGKGNOI(list);
		DGAFFKNNKAC.OOBMAFNFHCM(list, NGGAGLCLPCC: false, DOONCNOGFAM);
		POHCNDPGHDC?.Invoke();
	}

	public static KCNALCBOMGF.GCGBHHKAGEM LIGGMEKICPK(HAGAKAADOFL JBBEPGIGPLF, bool NEKLDPPKGEA)
	{
		uint num = JBBEPGIGPLF.PLGPDIPMBIF;
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(num);
		return new KCNALCBOMGF.GCGBHHKAGEM
		{
			IHCHOJFOAAJ = (int)num,
			GLMHFKJLMDP = (int)num,
			EGPCDADEGAM = new CCLIEPEBJPB(JBBEPGIGPLF.GNENGMCHKGN).HGMCBKNLAEM,
			OHOBGIGFMNL = pCODPEIDJAH,
			EFKLPICPEEE = null,
			FJLPDJOIEAI = 0uL,
			LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(pCODPEIDJAH.LOFOELMBDBM),
			BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)JBBEPGIGPLF.IHCHOJFOAAJ),
			BOHJCMEPBHO = ((JBBEPGIGPLF.NFNNCOGKONI != 0) ? JBBEPGIGPLF.NFNNCOGKONI : pCODPEIDJAH.LOOJIMMPAKK),
			JJDBINEHHEK = (int)JBBEPGIGPLF.JJDBINEHHEK,
			GEHDGIPELJC = JBBEPGIGPLF.MFEDIPDEJIO,
			DFEOLOMNKLF = 1,
			FEPEPHPEMFG = 1,
			PAIJGOBEIGO = NEKLDPPKGEA
		};
	}

	private void OOELCLALIBH()
	{
		IPNFKGMIGKJ();
	}

	private void PGCDAOHKLNO()
	{
		using (Dictionary<int, LuaBindingNew>.Enumerator enumerator = IIHKEDFFOMI.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EHMIJBHBFKE eHMIJBHBFKE = new EHMIJBHBFKE();
				eHMIJBHBFKE._003C_003E4__this = this;
				eHMIJBHBFKE.kv = enumerator.Current;
				CPMBGFPOMKP CS_0024_003C_003E8__locals7 = new CPMBGFPOMKP();
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = eHMIJBHBFKE;
				CS_0024_003C_003E8__locals7.tab = CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.kv.Value.gameObject.GetComponent<GFButton>();
				CS_0024_003C_003E8__locals7.tab.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.AGOBNHMKEHJ(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.kv.Key, CS_0024_003C_003E8__locals7.tab);
				});
			}
		}
		KOHGIJDNPJI = ((CJEGIHOGFNH == GMFNPIHCELL.Element) ? (-1) : 0);
		GFButton component = IIHKEDFFOMI.get_Item(KOHGIJDNPJI).gameObject.GetComponent<GFButton>();
		AGOBNHMKEHJ(KOHGIJDNPJI, component);
	}

	private void PEKFHBPKKHO(Transform KMJIHGABOMM)
	{
		LFGBCHKLDHE = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		HJIOGPKFKNA = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_TabBtn");
		CKBPBFCBIMD = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnScreen");
		OCJEDALDHFE = LFGBCHKLDHE.GMBACJEEACH<RectTransform>("mGrpElementList");
		EPDNBFBLHHM = LFGBCHKLDHE.GMBACJEEACH<ScrollListChild>("mGrpElementListContent");
		NGHFEJFPHEP = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_ScreenList");
		DDKJEHBNIIB = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Root");
		FGPPPHHFMNE = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Screen");
		OEHJLLOGEEN = LFGBCHKLDHE.GMBACJEEACH<GFButton>("mBtn_Close");
		EOBHELMIIEL = LFGBCHKLDHE.GMBACJEEACH<Animator>("mAnimator_Root");
		INKOJINOKNI = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_ChrNone");
		GEDNALDJBBI = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_ChrNone");
		PADFGKGDEJN = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_Tittle");
		PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC(80324);
		KPBFJPDCEGC = LFGBCHKLDHE.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
		{
			HJIOGPKFKNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			OCJEDALDHFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			HPFLIABHJOP = Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_ChrChangeDutyTabItem.prefab");
			GameObject gameObject = UnityEngine.Object.Instantiate(HPFLIABHJOP, HJIOGPKFKNA);
			if (gameObject != null)
			{
				LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
				IIHKEDFFOMI.Add(0, component);
			}
			for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
			{
				NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
				if (nJEACMNLNFB == null)
				{
					continue;
				}
				gameObject = UnityEngine.Object.Instantiate(HPFLIABHJOP, HJIOGPKFKNA);
				LuaBindingNew component2 = gameObject.GetComponent<LuaBindingNew>();
				if (component2 != null)
				{
					Image image = component2.GMBACJEEACH<Image>("mTrans_Icon");
					if (image != null)
					{
						image.sprite = APCFNMEIDEM.NICJEEFJIAD(nJEACMNLNFB.HJANMMINPGN);
					}
					IIHKEDFFOMI.Add((int)nJEACMNLNFB.IHCHOJFOAAJ, component2);
				}
			}
		}
		else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
		{
			HJIOGPKFKNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			OCJEDALDHFE.KJKHOEOBEPE(JLDANEKNAAH: true);
			Transform transform = EPDNBFBLHHM.JBJILGPFMHJ();
			new IJEBKCFBCIP(transform.transform).NFBKOCKEALN();
			IIHKEDFFOMI.Add(-1, transform.GetComponent<LuaBindingNew>());
			for (int j = 0; j < LKPKEOCIFAI.GJCANLMIECC.Count; j++)
			{
				MDMJDHJHNHF mDMJDHJHNHF = LKPKEOCIFAI.GJCANLMIECC[j];
				if (mDMJDHJHNHF.AFOMHPCOFPG)
				{
					transform = EPDNBFBLHHM.JBJILGPFMHJ();
					new IJEBKCFBCIP(transform.transform).IHJOKDOPHLD(mDMJDHJHNHF, j + 1);
					IIHKEDFFOMI.Add((int)mDMJDHJHNHF.IHCHOJFOAAJ, transform.GetComponent<LuaBindingNew>());
				}
			}
		}
		else
		{
			LoggerHelper.Error("Error Case...");
		}
		HAOKHINDNBO = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnConfirm");
		EGHJOHCIOIB = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnChange");
		JHBFJLAEPIJ = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnRemove");
		CELCJNLKPAD = MHCKECCEIAH.LAHMENLJLNI(HAOKHINDNBO);
		LHOBHINFLFO = MHCKECCEIAH.LAHMENLJLNI(EGHJOHCIOIB);
		NMCOAEOMIOA = MHCKECCEIAH.LAHMENLJLNI(JHBFJLAEPIJ);
		Transform transform2 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnConfirm");
		Transform transform3 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnChange");
		Transform transform4 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnRemove");
		LuaBindingNew componentInChildren = transform2.GetComponentInChildren<LuaBindingNew>();
		LuaBindingNew componentInChildren2 = transform3.GetComponentInChildren<LuaBindingNew>();
		LuaBindingNew componentInChildren3 = transform4.GetComponentInChildren<LuaBindingNew>();
		EOFGADDMKGN = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		FAHGMLELFJN = componentInChildren2.GMBACJEEACH<Text>("mText_Name");
		DGIFPODKJDI = componentInChildren3.GMBACJEEACH<Text>("mText_Name");
		OMBLGEKENFA = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnBack")) as GFButton;
		AEJKHIPKDNJ = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Action");
		OBOEPKHJEBJ = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_None");
		FPCKHFEHENJ = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_Tips");
		BHDBKPANMFL = LFGBCHKLDHE.GMBACJEEACH<SuperGridScrollerController>("GunList");
		IONJDJPDNKG = LFGBCHKLDHE.GMBACJEEACH<Transform>("m_NoGunBGTrans");
	}

	public List<KCNALCBOMGF.GCGBHHKAGEM> AJABAGOCGFE()
	{
		return FJBBNMALLMP.DABAMHNAPLF();
	}

	public void KOLGLOJIOLF()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: true);
		AEJKHIPKDNJ.gameObject.SetActive(value: false);
	}

	public void MHGNDKJJNGL()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		AEJKHIPKDNJ.gameObject.SetActive(value: true);
		HAOKHINDNBO.gameObject.SetActive(value: false);
		EGHJOHCIOIB.gameObject.SetActive(value: false);
		JHBFJLAEPIJ.gameObject.SetActive(value: true);
	}

	private void LPGHBBNLIFA()
	{
		ILEEINEMFNG.Clear();
		if (EPFBANGMMFO != null)
		{
			EPFBANGMMFO.GOIDKFCGCHJ(ILEEINEMFNG);
			FCFOFBFAFKK = EPFBANGMMFO.IBJOGEJDIEO();
		}
		else
		{
			List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
			for (int i = 0; i < list.Count; i++)
			{
				ILEEINEMFNG.Add(COPJIMEPDEO(list.get_Item(i)));
			}
		}
		PEKFHBPKKHO(EANLGNOHIBE.transform);
		DGAFFKNNKAC = new BAIOGFPBCKB(this);
		KOHGIJDNPJI = ((CJEGIHOGFNH == GMFNPIHCELL.Element) ? (-1) : 0);
		OOELCLALIBH();
	}

	private void AGOBNHMKEHJ(int JJHIEGJDPCP, GFButton IEILGMKCPBD)
	{
		foreach (KeyValuePair<int, LuaBindingNew> item in IIHKEDFFOMI)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		IEILGMKCPBD.interactable = false;
		KOHGIJDNPJI = JJHIEGJDPCP;
		BJHMFBEMLNC.Clear();
		for (int i = 0; i < ILEEINEMFNG.Count; i++)
		{
			KCNALCBOMGF.GCGBHHKAGEM gCGBHHKAGEM = ILEEINEMFNG.get_Item(i);
			if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
			{
				if (KOHGIJDNPJI == 0 || gCGBHHKAGEM.OHOBGIGFMNL.NLICOIEBJDC == KOHGIJDNPJI)
				{
					BJHMFBEMLNC.Add(gCGBHHKAGEM);
				}
			}
			else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
			{
				if (KOHGIJDNPJI == -1 || EOICOPLMKAL.OMGACANCKJM(gCGBHHKAGEM.OHOBGIGFMNL.FEEFMPNHIOM, (uint)KOHGIJDNPJI))
				{
					BJHMFBEMLNC.Add(gCGBHHKAGEM);
				}
			}
			else
			{
				LoggerHelper.Error("Error Case...");
			}
		}
		FJBBNMALLMP.ELJBEGGFCNM(BJHMFBEMLNC);
		PAEFGKNMGNH();
	}

	public void IFHJOAAHADM()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		AEJKHIPKDNJ.gameObject.SetActive(value: true);
		HAOKHINDNBO.gameObject.SetActive(value: true);
		EGHJOHCIOIB.gameObject.SetActive(value: false);
		JHBFJLAEPIJ.gameObject.SetActive(value: false);
	}

	public void AAACHPDBNJO(bool ECACABAAFDJ)
	{
		JMAEGPAGKIO = ECACABAAFDJ;
	}

	public bool LFHIHPKCHPM(long PAKJNBLLJEJ)
	{
		if (ILEEINEMFNG == null)
		{
			return false;
		}
		for (int i = 0; i < ILEEINEMFNG.Count; i++)
		{
			if (ILEEINEMFNG.get_Item(i).IHCHOJFOAAJ == PAKJNBLLJEJ)
			{
				return true;
			}
		}
		return false;
	}

	public static KCNALCBOMGF.GCGBHHKAGEM COPJIMEPDEO(EOICOPLMKAL KHPNDKKKENF)
	{
		return new KCNALCBOMGF.GCGBHHKAGEM
		{
			IHCHOJFOAAJ = (int)KHPNDKKKENF.IHCHOJFOAAJ,
			GLMHFKJLMDP = (int)KHPNDKKKENF.IHCHOJFOAAJ,
			EGPCDADEGAM = KHPNDKKKENF.GOOJKACKHMK.HGMCBKNLAEM,
			OHOBGIGFMNL = KHPNDKKKENF.GOPBIHCCKAD,
			EFKLPICPEEE = KHPNDKKKENF,
			FJLPDJOIEAI = 0uL,
			LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(KHPNDKKKENF.GOPBIHCCKAD.LOFOELMBDBM),
			BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(KHPNDKKKENF),
			BOHJCMEPBHO = KHPNDKKKENF.BOHJCMEPBHO,
			JJDBINEHHEK = KHPNDKKKENF.JJDBINEHHEK,
			GEHDGIPELJC = KHPNDKKKENF.GEHDGIPELJC,
			DFEOLOMNKLF = KHPNDKKKENF.FEPEPHPEMFG,
			FEPEPHPEMFG = KHPNDKKKENF.FEPEPHPEMFG
		};
	}

	public void BNMIMODLHDJ()
	{
		EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeOut);
	}

	public void FAPDLODGGLL()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		AEJKHIPKDNJ.gameObject.SetActive(value: false);
	}

	public bool CDGIMFGEJFK(int PAKJNBLLJEJ)
	{
		if (EPFBANGMMFO != null)
		{
			return EPFBANGMMFO.GAJPMGIJFEK(PAKJNBLLJEJ);
		}
		return false;
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			KPBFJPDCEGC.alpha = 1f;
			KPBFJPDCEGC.blocksRaycasts = true;
		}
		else
		{
			KPBFJPDCEGC.alpha = 0f;
			KPBFJPDCEGC.blocksRaycasts = false;
		}
	}

	public void BICAGFDJPOD()
	{
		if (EPFBANGMMFO == null)
		{
			LoggerHelper.Error("需要m_Provider的逻辑更新列表");
			return;
		}
		EPFBANGMMFO.GOIDKFCGCHJ(ILEEINEMFNG);
		BJHMFBEMLNC.Clear();
		for (int i = 0; i < ILEEINEMFNG.Count; i++)
		{
			KCNALCBOMGF.GCGBHHKAGEM gCGBHHKAGEM = ILEEINEMFNG.get_Item(i);
			if (!AKNPGEFDKEB)
			{
				BJHMFBEMLNC.Add(gCGBHHKAGEM);
			}
			else if (KOHGIJDNPJI == 0 || gCGBHHKAGEM.OHOBGIGFMNL.NLICOIEBJDC == KOHGIJDNPJI)
			{
				BJHMFBEMLNC.Add(gCGBHHKAGEM);
			}
		}
		FJBBNMALLMP.ELJBEGGFCNM(BJHMFBEMLNC);
		FJBBNMALLMP.HJGEEPHJFBJ();
	}

	public GADAKGDMMGJ(object LCHDHKPOFMB, GameObject IIHMKDNGOAA, GMFNPIHCELL PAPJDGEPNMB = GMFNPIHCELL.Element)
	{
		CJEGIHOGFNH = PAPJDGEPNMB;
		EANLGNOHIBE = IIHMKDNGOAA;
		if (LCHDHKPOFMB != null)
		{
			if (LCHDHKPOFMB is IINCKNOFMPP ePFBANGMMFO)
			{
				EPFBANGMMFO = ePFBANGMMFO;
			}
			else if (LCHDHKPOFMB is LACJHPEEBJD lACJHPEEBJD)
			{
				EPFBANGMMFO = lACJHPEEBJD.AAHLMJMJLOG<IINCKNOFMPP>();
			}
		}
		LPGHBBNLIFA();
	}

	public void LAMKPACNNBJ(Action POHCNDPGHDC)
	{
		this.POHCNDPGHDC = POHCNDPGHDC;
	}
}
