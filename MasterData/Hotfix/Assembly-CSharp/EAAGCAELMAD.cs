using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EAAGCAELMAD
{
	public Transform ABMAKPJEMPC;

	private GFButton FHAMHJLOFPI;

	private Transform JINIPMPIMEA;

	private Transform FOLCKIPHIKG;

	private Transform GNEJKGGLLFH;

	private Text OJEAMNBLNJG;

	private Transform CIJIGIFAEKA;

	private Image IOOMGMNBAMJ;

	private Image PKPDMBIMAOA;

	private RectTransform PNICPAIABME;

	private KHGMBJADFOE JCEIECIHNLE;

	private KHGMBJADFOE.NBAMADGPGFK IHCHOJFOAAJ;

	private int JFDBEBMJNEE;

	private string LCLNIBLHHNK = "0";

	private GFButton GHAACGBGJMM;

	private GameObject CBPOEDJLPLI;

	private NCFCOIONJIO PCCOADKMDPB;

	private bool INHCIODIHGC;

	private bool AGPAGCKGKOO;

	private LuaBindingNew NEAEMHLNFBI;

	private HIDInputBindPage MGPKEEIADCF;

	private HIDInputActionBinding NJJBBCOOGKN;

	private Image FBAJLIBBGID;

	private RectTransform CODMEOOODAG;

	private RectTransform FIFMIGANGKM;

	public void OHLLHOPBMBI()
	{
		if (IHCHOJFOAAJ == null)
		{
			return;
		}
		NEAEMHLNFBI.MBCEAGGPGOL(FHAMHJLOFPI.GetComponent<RectTransform>());
		NEAEMHLNFBI.JPHOEGPCOOL(NJJBBCOOGKN);
		NJJBBCOOGKN = null;
		if (MGPKEEIADCF != null)
		{
			MGPKEEIADCF.enabled = true;
		}
		if (JCEIECIHNLE.BFNMHCFDELN == KHGMBJADFOE.HCAJJLCEHKN.none)
		{
			NEAEMHLNFBI.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, FHAMHJLOFPI.GetComponent<RectTransform>(), JCEIECIHNLE.EILNJNIFNFC);
			JINIPMPIMEA.gameObject.SetActive(value: false);
			GNEJKGGLLFH.gameObject.SetActive(value: false);
		}
		if (JCEIECIHNLE.BFNMHCFDELN == KHGMBJADFOE.HCAJJLCEHKN.choose)
		{
			if (JCEIECIHNLE.BPPBKMMECAM.OMPKIALFHKL == IHCHOJFOAAJ.OMPKIALFHKL && JCEIECIHNLE.BPPBKMMECAM.JOEHCBDOCIB == IHCHOJFOAAJ.JOEHCBDOCIB)
			{
				NEAEMHLNFBI.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, FHAMHJLOFPI.GetComponent<RectTransform>(), JCEIECIHNLE.OIKINHCANAE);
				JINIPMPIMEA.gameObject.SetActive(value: true);
				GNEJKGGLLFH.gameObject.SetActive(value: false);
			}
			else
			{
				NEAEMHLNFBI.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, FHAMHJLOFPI.GetComponent<RectTransform>(), JCEIECIHNLE.OJIONKNLLFK);
				NJJBBCOOGKN = NEAEMHLNFBI.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JCEIECIHNLE.OIKINHCANAE, JCEIECIHNLE.GDODPDOILKC);
				JINIPMPIMEA.gameObject.SetActive(value: false);
				GNEJKGGLLFH.gameObject.SetActive(value: true);
			}
		}
	}

	public void KCICKABIJBJ()
	{
		NEAEMHLNFBI.MBCEAGGPGOL(FHAMHJLOFPI.GetComponent<RectTransform>());
		NEAEMHLNFBI.JPHOEGPCOOL(NJJBBCOOGKN);
		NJJBBCOOGKN = null;
		Object.Destroy(ABMAKPJEMPC.gameObject);
		if (CBPOEDJLPLI != null)
		{
			Object.Destroy(CBPOEDJLPLI.gameObject);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(101215u, DAOFHAAOEHN);
		AGPAGCKGKOO = false;
	}

	private void AICCAHAOGFL()
	{
		if (PCCOADKMDPB.EOICOPLMKAL != null)
		{
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = false;
			MGBILBPFPJF.PNEEKJLPBCF(PCCOADKMDPB.EOICOPLMKAL, PCCOADKMDPB.FEKJBCPAJJK, Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE, MFMKGKBINAF, () =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xF9*/;
			}, JOLABLNNLPK);
			AGPAGCKGKOO = true;
		}
	}

	private void MFMKGKBINAF(IICHMKNFKGC LHLNGPHLMOB)
	{
		PCCOADKMDPB.FEKJBCPAJJK = LHLNGPHLMOB;
		JABKANNGELA jABKANNGELA = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH?.DEHPDKDDMCN((uint)PCCOADKMDPB.OMPKIALFHKL);
		if (jABKANNGELA == null)
		{
			Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + PCCOADKMDPB.OMPKIALFHKL);
		}
		else
		{
			jABKANNGELA.NCCLKIHCLEC(LHLNGPHLMOB);
			Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
		}
	}

	public EAAGCAELMAD(Transform PPJGFEAOAKE, KHGMBJADFOE JCEIECIHNLE, int JFDBEBMJNEE, GameObject JBLBGFICNKO)
	{
		ABMAKPJEMPC = PPJGFEAOAKE;
		LuaBindingNew component = ABMAKPJEMPC.GetComponent<LuaBindingNew>();
		MGPKEEIADCF = ABMAKPJEMPC.GetComponent<HIDInputBindPage>();
		NEAEMHLNFBI = component;
		this.JCEIECIHNLE = JCEIECIHNLE;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		FHAMHJLOFPI = component.GMBACJEEACH<GFButton>("m_Btn");
		JINIPMPIMEA = component.GMBACJEEACH<Transform>("m_Choose");
		FOLCKIPHIKG = component.GMBACJEEACH<Transform>("m_None");
		GNEJKGGLLFH = component.GMBACJEEACH<Transform>("m_Change");
		OJEAMNBLNJG = component.GMBACJEEACH<Text>("m_TextNum");
		CIJIGIFAEKA = component.GMBACJEEACH<Transform>("m_GrpContent");
		IOOMGMNBAMJ = component.GMBACJEEACH<Image>("m_ImgIcon");
		FBAJLIBBGID = component.GMBACJEEACH<Image>("mImg_Support");
		CODMEOOODAG = component.GMBACJEEACH<RectTransform>("mGrpChrIcon");
		FIFMIGANGKM = component.GMBACJEEACH<RectTransform>("mGrpSupportIcon");
		UIContainer component2 = component.GMBACJEEACH<Transform>("mGrpElement").GetComponent<UIContainer>();
		component2.BAELAHFIHKD();
		PKPDMBIMAOA = component2.HFMJBAMEBMN.GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImage_Element");
		PNICPAIABME = component.GMBACJEEACH<RectTransform>("mTrans_Death");
		FHAMHJLOFPI.onClick.RemoveAllListeners();
		FHAMHJLOFPI.onClick.AddListener(OBOONDNMPED);
		IHCHOJFOAAJ = null;
		INHCIODIHGC = this.JCEIECIHNLE.MFCDDHHAEFD;
		CBPOEDJLPLI = JBLBGFICNKO;
		if (CBPOEDJLPLI != null && INHCIODIHGC)
		{
			GHAACGBGJMM = CBPOEDJLPLI.GetComponent<GFButton>();
			GHAACGBGJMM.onClick.RemoveAllListeners();
			GHAACGBGJMM.onClick.AddListener(AICCAHAOGFL);
		}
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			FHAMHJLOFPI.interactable = false;
			MGPKEEIADCF.enabled = false;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(101215u, DAOFHAAOEHN);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		ABMAKPJEMPC.parent?.parent.KJKHOEOBEPE(JLDANEKNAAH);
		IHCHOJFOAAJ = null;
	}

	public void LPGHBBNLIFA()
	{
		FOLCKIPHIKG.gameObject.SetActive(value: true);
		JINIPMPIMEA.gameObject.SetActive(value: false);
		GNEJKGGLLFH.gameObject.SetActive(value: false);
		CIJIGIFAEKA.gameObject.SetActive(value: false);
		OJEAMNBLNJG.gameObject.SetActive(value: false);
		if (CBPOEDJLPLI != null)
		{
			CBPOEDJLPLI.transform.parent.KJKHOEOBEPE(INHCIODIHGC);
		}
		if (GHAACGBGJMM != null)
		{
			GHAACGBGJMM.interactable = false;
		}
		IHCHOJFOAAJ = null;
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			CBPOEDJLPLI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void JOLABLNNLPK()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	public void OHLLHOPBMBI(NCFCOIONJIO DMLAAAJAFLL)
	{
		if (MGPKEEIADCF != null)
		{
			MGPKEEIADCF.enabled = true;
		}
		NEAEMHLNFBI.MBCEAGGPGOL(FHAMHJLOFPI.GetComponent<RectTransform>());
		NEAEMHLNFBI.JPHOEGPCOOL(NJJBBCOOGKN);
		NJJBBCOOGKN = null;
		PNICPAIABME.KJKHOEOBEPE(DMLAAAJAFLL.LMKHGDBNAJN);
		OJEAMNBLNJG.gameObject.SetActive(value: true);
		CIJIGIFAEKA.gameObject.SetActive(value: true);
		IOOMGMNBAMJ.gameObject.SetActive(value: true);
		if (!DMLAAAJAFLL.JOEHCBDOCIB)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DMLAAAJAFLL.LMDNLBCMGBO);
			IOOMGMNBAMJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
		}
		PKPDMBIMAOA.sprite = APCFNMEIDEM.FAOMBHHIHNA(DMLAAAJAFLL.BGNGHDPGLFL);
		OJEAMNBLNJG.text = LCLNIBLHHNK + JFDBEBMJNEE;
		IHCHOJFOAAJ = new KHGMBJADFOE.NBAMADGPGFK
		{
			OMPKIALFHKL = DMLAAAJAFLL.OMPKIALFHKL,
			JOEHCBDOCIB = DMLAAAJAFLL.JOEHCBDOCIB
		};
		PCCOADKMDPB = DMLAAAJAFLL;
		if (CBPOEDJLPLI != null)
		{
			CBPOEDJLPLI.transform.parent.KJKHOEOBEPE(INHCIODIHGC);
		}
		if (GHAACGBGJMM != null)
		{
			GHAACGBGJMM.interactable = PCCOADKMDPB.AJNCDMFBGCB;
		}
		CODMEOOODAG.KJKHOEOBEPE(!DMLAAAJAFLL.JOEHCBDOCIB);
		FIFMIGANGKM.KJKHOEOBEPE(DMLAAAJAFLL.JOEHCBDOCIB);
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			FHAMHJLOFPI.interactable = true;
			CBPOEDJLPLI.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			NEAEMHLNFBI.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, FHAMHJLOFPI.GetComponent<RectTransform>(), JCEIECIHNLE.EILNJNIFNFC);
		}
	}

	private void OBOONDNMPED()
	{
		if (IHCHOJFOAAJ != null)
		{
			JCEIECIHNLE.NACEDOMCGAA(IHCHOJFOAAJ);
		}
	}

	private void DAOFHAAOEHN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (AGPAGCKGKOO)
		{
			JCKIOLHOAJA();
			AGPAGCKGKOO = false;
		}
	}

	private void JCKIOLHOAJA()
	{
		Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = true;
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.MNMDFEKCDNE != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MNMDFEKCDNE.enabled = true;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101214u, false);
		Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
	}
}
