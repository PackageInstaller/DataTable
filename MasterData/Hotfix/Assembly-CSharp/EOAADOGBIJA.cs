using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOAADOGBIJA : LCJIEFKDFPH
{
	public class JHAMDELGKEA
	{
		public EGAHAJMOIEO JOAPLIFFOAP;

		public List<IFJCCKIFPHC> KDLGHKPDNJI;

		public List<IFJCCKIFPHC> GADGNCCJGEO;

		public uint MEGPIJINMNA;

		public IFJCCKIFPHC LOJHIFIOECN;

		public Action AJOADDPJDFO;

		public void DNFOEGEJPMP(Action CIDBMICGFGP)
		{
			AJOADDPJDFO = CIDBMICGFGP;
		}

		public JHAMDELGKEA(EGAHAJMOIEO NKNDJACGFIF, List<IFJCCKIFPHC> NJCGAAHNBEN, List<IFJCCKIFPHC> JHBAICJACLH, uint BMJIOAMKCEE, IFJCCKIFPHC CAHIMOCKBDD)
		{
			JOAPLIFFOAP = NKNDJACGFIF;
			KDLGHKPDNJI = NJCGAAHNBEN;
			GADGNCCJGEO = JHBAICJACLH;
			MEGPIJINMNA = BMJIOAMKCEE;
			LOJHIFIOECN = CAHIMOCKBDD;
		}
	}

	[CompilerGenerated]
	private sealed class EIEELBFDNJI
	{
		public EOAADOGBIJA _003C_003E4__this;

		public uint lastBattleTotalScore;

		public uint totalStagePoint;

		public DOSetter<float> _003C_003E9__1;

		public EIEELBFDNJI()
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

		internal void AGBBANACFLN(object o)
		{
			DOTween.To((float value) =>
			{
				_003C_003E4__this.GAFCHFDFMPP.text = Mathf.CeilToInt(value).ToString();
				if (Mathf.Floor(value) != 0f)
				{
					CGBMGEDJEOK.HOJGFFBKCPA(1020073);
				}
			}, lastBattleTotalScore, totalStagePoint, 1f);
		}

		internal void EAEEADJIAPO(float value)
		{
			_003C_003E4__this.GAFCHFDFMPP.text = Mathf.CeilToInt(value).ToString();
			if (Mathf.Floor(value) != 0f)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(1020073);
			}
		}
	}

	public Transform KMJIHGABOMM;

	private HOLDFJCGOMP GBCBNMGENIF;

	private int CIMBLAPKEBL;

	private int PNHHHMCPBBE;

	private bool OJLEIAEELEK;

	private MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB MGIILODNNCP;

	private HOLDFJCGOMP DHFGHDBDDOK;

	private HNOIJIAPLAD MKIAKIDCMOJ;

	private PCOILLAMMGA DJKEJHEMBPF;

	private AJKNCHEJGEA HAGHOLAOMMF;

	public JHAMDELGKEA GIOIAILOHEN;

	private List<IFJCCKIFPHC> KDLGHKPDNJI = new List<IFJCCKIFPHC>();

	private List<IFJCCKIFPHC> GADGNCCJGEO = new List<IFJCCKIFPHC>();

	private uint MEGPIJINMNA;

	private IFJCCKIFPHC LOJHIFIOECN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DKCCNFIDEFK;

	private Text GAFCHFDFMPP;

	private Text BLDLFJGOHMH;

	private Animator BDHIFGCLDFF;

	private Animator HAJHGJGJCOF;

	private Animator BLGCFDBLHKB;

	private LocalizedText HGBENADCCAO;

	private LocalizedText POKDDANGCIP;

	private RectTransform NGLEBGOEGEP;

	private RectTransform DPBAFHFLKCB;

	private RectTransform AEHGIDFAFEL;

	private Text ABHGIMMNPBF;

	private Text LCDPOCCMKMG;

	private Image GAAIGGPHHCM;

	private Button GLEAKNAAGPB;

	private RectTransform GPFJCFGBCEF;

	private void GBAEPPIEHOC(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		EIEELBFDNJI CS_0024_003C_003E8__locals8 = new EIEELBFDNJI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		uint num = DHFGHDBDDOK.DDCIOKLIIGC();
		CS_0024_003C_003E8__locals8.totalStagePoint = DHFGHDBDDOK.HNCIDHFOOEB;
		bool active = CS_0024_003C_003E8__locals8.totalStagePoint > num;
		DKCCNFIDEFK.gameObject.SetActive(active);
		CS_0024_003C_003E8__locals8.lastBattleTotalScore = DHFGHDBDDOK.DEMPAFMLJNN;
		GAFCHFDFMPP.text = CS_0024_003C_003E8__locals8.lastBattleTotalScore.ToString();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
		{
			DOTween.To((float value) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.GAFCHFDFMPP.text = Mathf.CeilToInt(value).ToString();
				if (Mathf.Floor(value) != 0f)
				{
					CGBMGEDJEOK.HOJGFFBKCPA(1020073);
				}
			}, CS_0024_003C_003E8__locals8.lastBattleTotalScore, CS_0024_003C_003E8__locals8.totalStagePoint, 1f);
		});
		BLDLFJGOHMH.text = num.ToString();
	}

	public override void MHEEICBDOEE()
	{
		if (HAGHOLAOMMF != null)
		{
			HAGHOLAOMMF.OFCHJEBIIKP();
		}
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	public EOAADOGBIJA(Transform NMMILDIJDLE, int FHHHHHIMABG = 0)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementWeekInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		MKIAKIDCMOJ = PLIAKPIMEOB;
		DJKEJHEMBPF = OONDKLOOFHB;
		DHFGHDBDDOK = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
		if (DHFGHDBDDOK == null)
		{
			return;
		}
		HAGHOLAOMMF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			MKPFOKIFNKP();
		});
		if ((Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH).OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
		{
			MGIILODNNCP = MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final;
			DPBAFHFLKCB.KJKHOEOBEPE(JLDANEKNAAH: false);
			AEHGIDFAFEL.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLEAKNAAGPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GPFJCFGBCEF.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(GLEAKNAAGPB).onClick = (GameObject PJIBLJBPEAO) =>
			{
				COHDOLBACIH.JFABAMOKFAN lCHDHKPOFMB = new COHDOLBACIH.JFABAMOKFAN
				{
					EEKPJNEHJMF = KDLGHKPDNJI
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyChallengeTargetDialog, lCHDHKPOFMB);
			};
			BMJNKJGMBBD(PLIAKPIMEOB, OONDKLOOFHB);
		}
		else
		{
			MGIILODNNCP = MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB;
			DPBAFHFLKCB.KJKHOEOBEPE(JLDANEKNAAH: true);
			AEHGIDFAFEL.KJKHOEOBEPE(JLDANEKNAAH: false);
			GBAEPPIEHOC(PLIAKPIMEOB, OONDKLOOFHB);
		}
	}

	[CompilerGenerated]
	private void BPHKIAHFDOA(object BPHHALPPCME)
	{
		MKPFOKIFNKP();
	}

	[CompilerGenerated]
	private void BFEJPLALOKK(GameObject PJIBLJBPEAO)
	{
		COHDOLBACIH.JFABAMOKFAN lCHDHKPOFMB = new COHDOLBACIH.JFABAMOKFAN
		{
			EEKPJNEHJMF = KDLGHKPDNJI
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyChallengeTargetDialog, lCHDHKPOFMB);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DKCCNFIDEFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_TranNewRecord");
		GAFCHFDFMPP = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TxtNewRecordScore");
		BLDLFJGOHMH = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TxtTatalScore");
		BDHIFGCLDFF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_GrpTeam1");
		HAJHGJGJCOF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_GrpTeam2");
		BLGCFDBLHKB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_GrpTeam3");
		HGBENADCCAO = EBPOFLJGDIC.GMBACJEEACH<LocalizedText>("mLocalizedText_Text");
		POKDDANGCIP = EBPOFLJGDIC.GMBACJEEACH<LocalizedText>("mLocalizedText_Text_Point");
		NGLEBGOEGEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTeamNum1");
		DPBAFHFLKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target1");
		AEHGIDFAFEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target2");
		ABHGIMMNPBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target2Des");
		LCDPOCCMKMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target2Text");
		GAAIGGPHHCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Targeet2ImgBg");
		GLEAKNAAGPB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Target2Detail");
		GPFJCFGBCEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target2Detail");
	}

	private void BMJNKJGMBBD(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		CIMBLAPKEBL = DHFGHDBDDOK.PLIPDKCFPDD();
		CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		GHKPLONLHHN gHKPLONLHHN = DHFGHDBDDOK.EDAPDGLIPPA(cEGMFEDDFFH.AKNBEFCHJDP);
		KDLGHKPDNJI = Singleton<KILGDGPEMBF>.Instance.EDAEPNMJCCI(gHKPLONLHHN.KABBNFMANJB);
		GADGNCCJGEO = Singleton<KILGDGPEMBF>.Instance.MFHAGAEGOEJ(gHKPLONLHHN.KABBNFMANJB);
		foreach (IFJCCKIFPHC item in KDLGHKPDNJI)
		{
			if (item.JKBFIAPPDKF.LIIDPALFCAF == OONDKLOOFHB.HANLLKICLBO.Weekly.BJHIGAPDGBP)
			{
				MEGPIJINMNA = OONDKLOOFHB.HANLLKICLBO.Weekly.BJHIGAPDGBP;
				LOJHIFIOECN = item;
				break;
			}
		}
		GIOIAILOHEN = new JHAMDELGKEA(OONDKLOOFHB.AKKIOHAPEMJ, KDLGHKPDNJI, GADGNCCJGEO, MEGPIJINMNA, LOJHIFIOECN);
		if (LOJHIFIOECN == null)
		{
			LCDPOCCMKMG.text = HOMJKCMHFCE.OEFJKLGKDEC(180202);
			GAAIGGPHHCM.color = OGHFECDKBND.JPDCCPKBBJJ("c9c8ce", 0.2f);
			ABHGIMMNPBF.text = "";
			return;
		}
		ABHGIMMNPBF.text = LOJHIFIOECN.JNKJGPLPKNN;
		if (LOJHIFIOECN.PNPKGJGDIMB)
		{
			GAAIGGPHHCM.color = OGHFECDKBND.JPDCCPKBBJJ("3F995B", 0.6f);
			LCDPOCCMKMG.text = HOMJKCMHFCE.OEFJKLGKDEC(180204);
		}
		else
		{
			LCDPOCCMKMG.text = HOMJKCMHFCE.OEFJKLGKDEC(180202);
			GAAIGGPHHCM.color = OGHFECDKBND.JPDCCPKBBJJ("c9c8ce", 0.2f);
		}
	}

	private void MKPFOKIFNKP()
	{
		CIMBLAPKEBL = DHFGHDBDDOK.PLIPDKCFPDD();
		if (CIMBLAPKEBL == 0)
		{
			BDHIFGCLDFF.SetInteger("Mode", 1);
			HAJHGJGJCOF.SetInteger("Mode", 0);
			BLGCFDBLHKB.SetInteger("Mode", 0);
		}
		else if (CIMBLAPKEBL == 1)
		{
			BDHIFGCLDFF.SetInteger("Mode", 2);
			HAJHGJGJCOF.SetInteger("Mode", 1);
			BLGCFDBLHKB.SetInteger("Mode", 0);
		}
		else if (CIMBLAPKEBL == 2)
		{
			BDHIFGCLDFF.SetInteger("Mode", 2);
			HAJHGJGJCOF.SetInteger("Mode", 2);
			BLGCFDBLHKB.SetInteger("Mode", 1);
		}
		if (DHFGHDBDDOK.MHFMOCFNFJN().PLDAKKNIMNB.Count == 1)
		{
			HAJHGJGJCOF.gameObject.SetActive(value: false);
			BLGCFDBLHKB.gameObject.SetActive(value: false);
		}
		else if (DHFGHDBDDOK.MHFMOCFNFJN().PLDAKKNIMNB.Count == 2)
		{
			BLGCFDBLHKB.gameObject.SetActive(value: false);
		}
	}
}
