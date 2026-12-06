using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMOJAFMLIGN
{
	private GMFNPIHCELL CJEGIHOGFNH;

	private Transform HOODHEPCCMM;

	private List<IJEBKCFBCIP> IIHKEDFFOMI = new List<IJEBKCFBCIP>();

	public GFButton OMBLGEKENFA;

	public Button CELCJNLKPAD;

	public Button LHOBHINFLFO;

	public Button NMCOAEOMIOA;

	public Transform AEJKHIPKDNJ;

	public Transform OBOEPKHJEBJ;

	public Transform NGHFEJFPHEP;

	public Transform DDKJEHBNIIB;

	public Transform HDPPNBLHHMN;

	public GFButton OEHJLLOGEEN;

	public Transform HJIOGPKFKNA;

	public Transform FGPPPHHFMNE;

	public Text BDINMGKOCFC;

	public Button KFNECCDOIIK;

	public Transform INKOJINOKNI;

	public Text FPCKHFEHENJ;

	public Text PADFGKGDEJN;

	public GameObject JABNNADCNAA;

	public Animator EOBHELMIIEL;

	public CanvasGroup KPBFJPDCEGC;

	public SuperGridScrollerController AIHNOHMJAKL;

	public VirtualListEx OLKIHNNIILJ;

	public AutoScrollFade DGCBHFJCAIB;

	private RectTransform OCJEDALDHFE;

	private ScrollListChild EPDNBFBLHHM;

	private IJEBKCFBCIP EKFEKPBBOFK;

	private GameObject AOEKDJEGFPJ;

	private Transform GIJFAHGFFGD;

	private ScrollListChild HEPDGOCGBBO;

	private Transform ONIAJGIEILP;

	private ScrollListChild LDIBBJKFJBP;

	private Action<uint> HKBLAPELFKE;

	private DPIGNLIHNPN MDPLDGEEJGJ;

	private IEHOIOBKIHB PPKLJGLDOHA;

	[GFFHCFGPBIM]
	public AALHCCDKAEJ EMKDEDKGNML;

	public LNGBFIJGBGC HNGDJPFIHJI;

	public LNGBFIJGBGC PMPCLDLLJBL;

	public LNGBFIJGBGC LMJAKNFJOAD;

	public void GBEAPHGLLEJ(bool EHKALLCICMF)
	{
		if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
		{
			HJIOGPKFKNA.KJKHOEOBEPE(EHKALLCICMF);
		}
		else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
		{
			OCJEDALDHFE.KJKHOEOBEPE(EHKALLCICMF);
		}
	}

	public void KGKKKNFCOCH()
	{
		OMBLGEKENFA.gameObject.SetActive(value: false);
		NMCOAEOMIOA.gameObject.SetActive(value: false);
	}

	public void LIFJMKJGLOL()
	{
		HNGDJPFIHJI?.Invoke();
	}

	public void FAGHHFMMNLH()
	{
		OOELCLALIBH(HOODHEPCCMM);
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		HOODHEPCCMM?.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void CEDMBJEDOJC()
	{
		MDPLDGEEJGJ.DAIPNOIIEED();
		CGBMGEDJEOK.GIHGGCIHBLK(1020006);
	}

	public void DMJMDDHOFGD(Action<uint> HKBLAPELFKE)
	{
		this.HKBLAPELFKE = HKBLAPELFKE;
		GIJFAHGFFGD.gameObject.SetActive(value: true);
		MDPLDGEEJGJ = new DPIGNLIHNPN(HEPDGOCGBBO.GHHMGPGKEBD(), AACKCOAECML);
		PPKLJGLDOHA = new IEHOIOBKIHB(LDIBBJKFJBP.GHHMGPGKEBD());
		PPKLJGLDOHA.PPCLPDHBEPJ(HGCGEMPDGGP);
		LDIBBJKFJBP.GGIKAPJFCNL<UIBlockHepler>().MGPCJJANMAI(LDIBBJKFJBP.GetComponent<RectTransform>(), HOODHEPCCMM.GetComponent<RectTransform>(), CEDMBJEDOJC);
	}

	private void OOELCLALIBH(Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		HJIOGPKFKNA = component.JOKJKBCBJAG("mTrans_TabBtn") as Transform;
		Transform transform = component.JOKJKBCBJAG("mTrans_BtnScreen") as Transform;
		JABNNADCNAA = transform.gameObject;
		NGHFEJFPHEP = component.JOKJKBCBJAG("mTrans_ScreenList") as Transform;
		DDKJEHBNIIB = component.JOKJKBCBJAG("mTrans_Root") as Transform;
		FGPPPHHFMNE = component.JOKJKBCBJAG("mTrans_Screen") as Transform;
		HDPPNBLHHMN = component.JOKJKBCBJAG("mTrans_TypeInfo") as Transform;
		OEHJLLOGEEN = component.JOKJKBCBJAG("mBtn_Close") as GFButton;
		EOBHELMIIEL = component.JOKJKBCBJAG("mAnimator_Root") as Animator;
		INKOJINOKNI = component.JOKJKBCBJAG("mTrans_ChrNone") as Transform;
		KPBFJPDCEGC = component.JOKJKBCBJAG("mCanvasGroup") as CanvasGroup;
		AIHNOHMJAKL = component.JOKJKBCBJAG("GunList") as SuperGridScrollerController;
		OLKIHNNIILJ = component.JOKJKBCBJAG("mRobotList") as VirtualListEx;
		DGCBHFJCAIB = component.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		OCJEDALDHFE = component.JOKJKBCBJAG("mGrpElementList") as RectTransform;
		EPDNBFBLHHM = component.JOKJKBCBJAG("mGrpElementListContent") as ScrollListChild;
		AOEKDJEGFPJ = Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_ChrChangeDutyTabItem.prefab");
		if (CJEGIHOGFNH == GMFNPIHCELL.Duty)
		{
			OCJEDALDHFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			HJIOGPKFKNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			IJEBKCFBCIP iJEBKCFBCIP = new IJEBKCFBCIP(UnityEngine.Object.Instantiate(AOEKDJEGFPJ, HJIOGPKFKNA).transform);
			IIHKEDFFOMI.Add(iJEBKCFBCIP);
			iJEBKCFBCIP.FHDGJGPNCCG();
			iJEBKCFBCIP.FKMOPLFDHKC(DIDDCPJDHAC);
			for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
			{
				NJEACMNLNFB dMLAAAJAFLL = LKPKEOCIFAI.POFLOCECNIK[i];
				iJEBKCFBCIP = new IJEBKCFBCIP(UnityEngine.Object.Instantiate(AOEKDJEGFPJ, HJIOGPKFKNA).transform);
				iJEBKCFBCIP.MOIOEJPEKHF(dMLAAAJAFLL, i + 1);
				iJEBKCFBCIP.FKMOPLFDHKC(DIDDCPJDHAC);
				IIHKEDFFOMI.Add(iJEBKCFBCIP);
			}
		}
		else if (CJEGIHOGFNH == GMFNPIHCELL.Element)
		{
			OCJEDALDHFE.KJKHOEOBEPE(JLDANEKNAAH: true);
			HJIOGPKFKNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			IJEBKCFBCIP iJEBKCFBCIP2 = new IJEBKCFBCIP(EPDNBFBLHHM.JBJILGPFMHJ().transform);
			iJEBKCFBCIP2.NFBKOCKEALN();
			IIHKEDFFOMI.Add(iJEBKCFBCIP2);
			iJEBKCFBCIP2.FKMOPLFDHKC(DIDDCPJDHAC);
			int num = 0;
			for (int j = 0; j < LKPKEOCIFAI.GJCANLMIECC.Count; j++)
			{
				MDMJDHJHNHF mDMJDHJHNHF = LKPKEOCIFAI.GJCANLMIECC[j];
				if (!mDMJDHJHNHF.AFOMHPCOFPG)
				{
					ICGIBJMKKJL.JDBICMFCDPD($"Skip LanguageElementData, Id:{mDMJDHJHNHF.IHCHOJFOAAJ}, Name:{mDMJDHJHNHF.LOFOELMBDBM.EFBNCCHMFCE}");
					continue;
				}
				iJEBKCFBCIP2 = new IJEBKCFBCIP(EPDNBFBLHHM.JBJILGPFMHJ().transform);
				num++;
				iJEBKCFBCIP2.IHJOKDOPHLD(mDMJDHJHNHF, num);
				iJEBKCFBCIP2.FKMOPLFDHKC(DIDDCPJDHAC);
				IIHKEDFFOMI.Add(iJEBKCFBCIP2);
			}
		}
		CELCJNLKPAD = MHCKECCEIAH.LAHMENLJLNI(component.JOKJKBCBJAG("mTrans_BtnConfirm") as Transform);
		LHOBHINFLFO = MHCKECCEIAH.LAHMENLJLNI(component.JOKJKBCBJAG("mTrans_BtnChange") as Transform);
		NMCOAEOMIOA = MHCKECCEIAH.LAHMENLJLNI(component.JOKJKBCBJAG("mTrans_BtnRemove") as Transform);
		OMBLGEKENFA = MHCKECCEIAH.LAHMENLJLNI(component.JOKJKBCBJAG("mTrans_BtnBack") as Transform) as GFButton;
		AEJKHIPKDNJ = component.JOKJKBCBJAG("mTrans_Action") as Transform;
		OBOEPKHJEBJ = component.JOKJKBCBJAG("mTrans_None") as Transform;
		FPCKHFEHENJ = component.JOKJKBCBJAG("mTxt_Tips") as Text;
		PADFGKGDEJN = component.JOKJKBCBJAG("mTxt_Tittle") as Text;
		GIJFAHGFFGD = component.GMBACJEEACH<Transform>("mTransFormationScreen");
		HEPDGOCGBBO = GIJFAHGFFGD.GetComponent<ScrollListChild>();
		ONIAJGIEILP = component.GMBACJEEACH<Transform>("mTransFormationScreenList");
		LDIBBJKFJBP = ONIAJGIEILP.GetComponent<ScrollListChild>();
		LHOBHINFLFO.onClick.AddListener(LIFJMKJGLOL);
		CELCJNLKPAD.onClick.AddListener(HKAJNGCMGMC);
		NMCOAEOMIOA.onClick.AddListener(ALFIGLNDBKP);
	}

	public void EEFBLNKDAJP(bool LHAKAMMMCHM)
	{
		DGCBHFJCAIB.enabled = LHAKAMMMCHM;
	}

	public void GHHBFJAODKI(uint EKPOIBLAHKO)
	{
		PPKLJGLDOHA?.LJMIBEAMKKG(EKPOIBLAHKO);
		MDPLDGEEJGJ?.ODGIHIMLGOH(EKPOIBLAHKO);
	}

	public bool JMPMDLNJKKJ()
	{
		return KPBFJPDCEGC.blocksRaycasts;
	}

	public void CDGBJPIFIIN(Transform GIANBBJADPH)
	{
		HOODHEPCCMM.SetParent(GIANBBJADPH, worldPositionStays: false);
	}

	public void MHEEICBDOEE()
	{
		HKBLAPELFKE = null;
		MDPLDGEEJGJ?.MHEEICBDOEE();
		PPKLJGLDOHA?.MHEEICBDOEE();
		EPDNBFBLHHM?.PNIJEOPHBEE();
		if (AOEKDJEGFPJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AOEKDJEGFPJ);
		}
		foreach (IJEBKCFBCIP item in IIHKEDFFOMI)
		{
			item.MHEEICBDOEE();
		}
		IIHKEDFFOMI.Clear();
		EMKDEDKGNML = null;
		PMPCLDLLJBL = null;
		HNGDJPFIHJI = null;
		UnityEngine.Object.Destroy(HOODHEPCCMM.gameObject);
	}

	private void HGCGEMPDGGP(uint IHCHOJFOAAJ)
	{
		HKBLAPELFKE?.Invoke(IHCHOJFOAAJ);
		LDIBBJKFJBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MDPLDGEEJGJ.ODGIHIMLGOH(IHCHOJFOAAJ);
	}

	public void FJCKNDEFDKB(bool JLDANEKNAAH)
	{
		FPNPPHIPMGF(JMIBAFKJDJF: true);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeIn);
		KPBFJPDCEGC.blocksRaycasts = true;
	}

	public void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101139u, this);
	}

	public void ALFIGLNDBKP()
	{
		LMJAKNFJOAD?.Invoke();
	}

	public void BNMIMODLHDJ()
	{
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeOut);
		KPBFJPDCEGC.blocksRaycasts = false;
	}

	public void HKAJNGCMGMC()
	{
		PMPCLDLLJBL?.Invoke();
	}

	private void AACKCOAECML(bool ALBOBPKHLJH)
	{
		ONIAJGIEILP.gameObject.JMHGAPHAOEO(ALBOBPKHLJH);
	}

	public DMOJAFMLIGN(Transform PPJGFEAOAKE, GMFNPIHCELL GGFKMNJJDLE = GMFNPIHCELL.Duty)
	{
		CJEGIHOGFNH = GGFKMNJJDLE;
		HOODHEPCCMM = PPJGFEAOAKE;
		FAGHHFMMNLH();
	}

	public void DIDDCPJDHAC(int FBLOLLOFEGM)
	{
		EKFEKPBBOFK?.HDAMEHKPKIH(HJEDLAKFEPN: true);
		EKFEKPBBOFK = IIHKEDFFOMI.get_Item(FBLOLLOFEGM);
		EKFEKPBBOFK.HDAMEHKPKIH(HJEDLAKFEPN: false);
		EMKDEDKGNML?.Invoke(EKFEKPBBOFK.BHPBMJDECFP);
	}
}
