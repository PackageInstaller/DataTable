using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Hocold;
using TarodevController;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCOBGBCGLMG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Camera MGKHHCLFKHN;

	private HocoldPlayerController FOKCCMBPPMC;

	private Transform GMGLCNMNLPD;

	private bool MDMIPMFIJIO;

	private List<Transform> GENOFKMJMDH;

	private bool IHODFFPEPLG;

	private Sprite[] LEFPKGKGHBI = new Sprite[3];

	private bool GEFAPAACCBH;

	private bool ANNBHBHHJCP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DEBGMDEMENJ;

	private Text EFHMEEJGJKH;

	private Text AONAAGHPGOM;

	private Text PNPJIOEIIJD;

	private GFButton EGGKIIMNKMC;

	private HocoldJoyStick ICJGEPPEPEL;

	private Button KLAPEKMAPDB;

	private Button JJMIPALEIGO;

	private Button GFCOJNEHEOH;

	private ScrollListChild NFMGPOCIGOF;

	private ScrollListChild BIJEGFPKCGO;

	private RectTransform DKPNPLFDDOH;

	private RectTransform MPNGHJLJCAD;

	private Image LGKJNOAKIDA;

	private Image GNGFFACDNHL;

	private RectTransform BAGOIOEKHDC;

	private RectTransform GPMEMLJHIKB;

	private RectTransform CLJACDDAPPF;

	private RectTransform DNBAHCNIENK;

	private RectTransform LHIDHDCADOC;

	private GFButton AIMMLCELLEJ;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private string NFFHEBFHABD(int MKLGCENPBKL, int CHBGFJICCJB)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, MKLGCENPBKL);
		string text = "";
		if (timeSpan.Minutes > 0 || timeSpan.Hours > 0)
		{
			text = ((timeSpan.Hours * 60 + timeSpan.Minutes <= 99) ? ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{timeSpan.Seconds:00}") : ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{59:00}"));
		}
		if (timeSpan.Hours == 0 && timeSpan.Minutes == 0)
		{
			text = "00:" + $"{timeSpan.Seconds:00}";
		}
		if (timeSpan.Hours * 60 + timeSpan.Minutes > 99)
		{
			CHBGFJICCJB = 99;
		}
		return text + "." + $"{CHBGFJICCJB:00}";
	}

	protected override void IAADGMJOODK()
	{
	}

	private void KBCMHCNIDKD()
	{
	}

	protected override void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldShowTips, IHFGDHGIMHD);
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldHideTips, HMNPJGGCJKO);
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldCollectItem, JOEGOBJCAHE);
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldForceRelease, BEJHFDKDBIN);
		MPNGHJLJCAD.gameObject.SetActive(value: false);
		DKPNPLFDDOH.gameObject.SetActive(value: false);
		JOEGOBJCAHE(null);
	}

	private Sprite GMMHPJJJPID(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => LEFPKGKGHBI[0], 
			2 => LEFPKGKGHBI[1], 
			3 => LEFPKGKGHBI[2], 
			_ => null, 
		};
	}

	private void GNCICJNBPIE(GameObject PJIBLJBPEAO)
	{
		Singleton<PDKHHKAIFPJ>.Instance.BAAHENFHNPK(3);
	}

	private void HMNPJGGCJKO(DNJBEJGCEKM GGJHPICOAOI)
	{
		MPNGHJLJCAD.gameObject.SetActive(value: false);
		DKPNPLFDDOH.gameObject.SetActive(value: false);
		GMGLCNMNLPD = null;
	}

	private void MMLJKLFOFPA(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldFinishLevel, false, null);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (FOKCCMBPPMC == null)
		{
			FOKCCMBPPMC = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		}
		if (FOKCCMBPPMC != null)
		{
			CIGJPKHLNPF();
			if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isGameFinish)
			{
				NMKEHOLDLMF();
			}
		}
		if (GMGLCNMNLPD != null)
		{
			Vector2 screenPoint = MGKHHCLFKHN.WorldToScreenPoint(GMGLCNMNLPD.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(MJNHLHOIFMD, screenPoint, NPDMJDHNAMK, out var localPoint);
			if (MDMIPMFIJIO)
			{
				MPNGHJLJCAD.localPosition = localPoint;
			}
			else
			{
				DKPNPLFDDOH.localPosition = localPoint;
			}
		}
	}

	private string PDCHEALNOFD(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => Singleton<PDKHHKAIFPJ>.Instance.INJKPGNAKHP, 
			2 => Singleton<PDKHHKAIFPJ>.Instance.KNCPFLEOPEG, 
			3 => Singleton<PDKHHKAIFPJ>.Instance.INNFBGNKKNB, 
			_ => string.Empty, 
		};
	}

	private void GJECCPJNHEI(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldRebirth, null, null);
	}

	private void OBOMHECNNND()
	{
	}

	private void OKDCPDFMDKC(Vector2 ACCPPFCJFKG)
	{
		Singleton<PDKHHKAIFPJ>.Instance.ONPEEKEDNDL(Vector2.zero);
	}

	private void NMKEHOLDLMF()
	{
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.OADHCIKPGID(out var GNBNPIEHJCC, out var CHBGFJICCJB);
		DEBGMDEMENJ.text = NFFHEBFHABD(GNBNPIEHJCC, CHBGFJICCJB);
	}

	private void PNNPKJHNLDO(GameObject PJIBLJBPEAO)
	{
		Singleton<PDKHHKAIFPJ>.Instance.BAAHENFHNPK(4);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DEBGMDEMENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Timer");
		EFHMEEJGJKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipSmall");
		AONAAGHPGOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipBig");
		PNPJIOEIIJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TipContent");
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		ICJGEPPEPEL = EBPOFLJGDIC.GMBACJEEACH<HocoldJoyStick>("mJoystick_MoveArea");
		KLAPEKMAPDB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReverse");
		JJMIPALEIGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDash");
		GFCOJNEHEOH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJump");
		NFMGPOCIGOF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProp");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		DKPNPLFDDOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipSmall");
		MPNGHJLJCAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipBig");
		LGKJNOAKIDA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgTipSmall");
		GNGFFACDNHL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgTipBig");
		BAGOIOEKHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransMobileBtn");
		GPMEMLJHIKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipSmallMobile");
		CLJACDDAPPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipSmallPC");
		DNBAHCNIENK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipBigMobile");
		LHIDHDCADOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransTipBigPC");
		AIMMLCELLEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rebirth");
	}

	private void NBFPIDJHHGA(GameObject PJIBLJBPEAO)
	{
		Singleton<PDKHHKAIFPJ>.Instance.BAAHENFHNPK(1);
	}

	private void CIGJPKHLNPF()
	{
		if (FOKCCMBPPMC.NLOFGLDMHNG())
		{
			JJMIPALEIGO.interactable = true;
		}
		else
		{
			JJMIPALEIGO.interactable = false;
		}
		if (FOKCCMBPPMC.ECFPPLGJPHD())
		{
			KLAPEKMAPDB.interactable = true;
		}
		else
		{
			KLAPEKMAPDB.interactable = false;
		}
		if (FOKCCMBPPMC.MNMLEFDFBNM())
		{
			GFCOJNEHEOH.interactable = true;
		}
		else
		{
			GFCOJNEHEOH.interactable = false;
		}
	}

	private void LFMEFJJIJMP(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldPause, false, null);
	}

	private void IHFGDHGIMHD(DNJBEJGCEKM GGJHPICOAOI)
	{
		GMGLCNMNLPD = GGJHPICOAOI.PGLIFEADPLM as Transform;
		TipBoard.ACEDJNKDFHD aCEDJNKDFHD = (TipBoard.ACEDJNKDFHD)GGJHPICOAOI.NGKDJOAJPGD;
		if (aCEDJNKDFHD.FCMKJABEDAA > 0)
		{
			MDMIPMFIJIO = true;
			MPNGHJLJCAD.gameObject.SetActive(value: true);
			DKPNPLFDDOH.gameObject.SetActive(value: false);
			if (aCEDJNKDFHD.FGEANDDHBBM > 0)
			{
				AONAAGHPGOM.text = HOMJKCMHFCE.OEFJKLGKDEC(aCEDJNKDFHD.FGEANDDHBBM);
			}
			PNPJIOEIIJD.text = HOMJKCMHFCE.OEFJKLGKDEC(aCEDJNKDFHD.FCMKJABEDAA);
			if (aCEDJNKDFHD.BIEFEBJEBLA > 0)
			{
				DNBAHCNIENK.gameObject.SetActive(!IHODFFPEPLG);
				LHIDHDCADOC.gameObject.SetActive(IHODFFPEPLG);
				if (IHODFFPEPLG)
				{
					MHCKECCEIAH.HHLHDJKKDAG(LHIDHDCADOC.GetChild(0)).text = PDCHEALNOFD(aCEDJNKDFHD.BIEFEBJEBLA);
				}
				else
				{
					GNGFFACDNHL.sprite = GMMHPJJJPID(aCEDJNKDFHD.BIEFEBJEBLA);
				}
			}
			else
			{
				DNBAHCNIENK.gameObject.SetActive(value: false);
				LHIDHDCADOC.gameObject.SetActive(value: false);
			}
			return;
		}
		MDMIPMFIJIO = false;
		MPNGHJLJCAD.gameObject.SetActive(value: false);
		DKPNPLFDDOH.gameObject.SetActive(value: true);
		if (aCEDJNKDFHD.FGEANDDHBBM > 0)
		{
			EFHMEEJGJKH.text = HOMJKCMHFCE.OEFJKLGKDEC(aCEDJNKDFHD.FGEANDDHBBM);
		}
		if (aCEDJNKDFHD.BIEFEBJEBLA > 0)
		{
			GPMEMLJHIKB.gameObject.SetActive(!IHODFFPEPLG);
			CLJACDDAPPF.gameObject.SetActive(IHODFFPEPLG);
			if (IHODFFPEPLG)
			{
				MHCKECCEIAH.HHLHDJKKDAG(CLJACDDAPPF.GetChild(0)).text = PDCHEALNOFD(aCEDJNKDFHD.BIEFEBJEBLA);
			}
			else
			{
				LGKJNOAKIDA.sprite = GMMHPJJJPID(aCEDJNKDFHD.BIEFEBJEBLA);
			}
		}
		else
		{
			GPMEMLJHIKB.gameObject.SetActive(value: false);
			CLJACDDAPPF.gameObject.SetActive(value: false);
		}
	}

	private void INJCLGPMLPG(Vector2 ACCPPFCJFKG)
	{
		Singleton<PDKHHKAIFPJ>.Instance.ONPEEKEDNDL(ACCPPFCJFKG);
	}

	private void DPMHNBEJMCI(GameObject PJIBLJBPEAO)
	{
		Singleton<PDKHHKAIFPJ>.Instance.BAAHENFHNPK(2);
	}

	public void FMBECOGEAMO(DNJBEJGCEKM GGJHPICOAOI)
	{
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldPause, true, null);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(3210018), HOMJKCMHFCE.OEFJKLGKDEC(3210019), MessageBox.MNHIMMPCGOE.eMidBtn, MMLJKLFOFPA, LFMEFJJIJMP, KOOODOBOGBA.OFPKOLFGBEM.Default, BOGGAFBDAMH: false, LODPNJFOIBN.UIGravityJumpMessageBox);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldShowTips, IHFGDHGIMHD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldHideTips, HMNPJGGCJKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldCollectItem, JOEGOBJCAHE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldForceRelease, BEJHFDKDBIN);
		for (int i = 0; i < GENOFKMJMDH.Count; i++)
		{
			UnityEngine.Object.Destroy(GENOFKMJMDH.get_Item(i).gameObject);
		}
		GENOFKMJMDH.Clear();
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(KLAPEKMAPDB).onDown = GNCICJNBPIE;
		ButtonEventTriggerListener.GMBACJEEACH(JJMIPALEIGO).onDown = PNNPKJHNLDO;
		ButtonEventTriggerListener.GMBACJEEACH(GFCOJNEHEOH).onDown = NBFPIDJHHGA;
		ButtonEventTriggerListener.GMBACJEEACH(GFCOJNEHEOH).onUp = DPMHNBEJMCI;
		ButtonEventTriggerListener.GMBACJEEACH(EGGKIIMNKMC).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(AIMMLCELLEJ).onClick = GJECCPJNHEI;
		ICJGEPPEPEL.OnValueChanged.AddListener(INJCLGPMLPG);
		ICJGEPPEPEL.OnPointerUp.AddListener(OKDCPDFMDKC);
		GENOFKMJMDH = new List<Transform>();
		IBCNELFNJCB();
		LEFPKGKGHBI[0] = GFCOJNEHEOH.GetComponent<UITemplate>().Images[0].sprite;
		LEFPKGKGHBI[1] = JJMIPALEIGO.GetComponent<UITemplate>().Images[0].sprite;
		LEFPKGKGHBI[2] = KLAPEKMAPDB.GetComponent<UITemplate>().Images[0].sprite;
		IHODFFPEPLG = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		if (IHODFFPEPLG)
		{
			BAGOIOEKHDC.gameObject.SetActive(value: false);
			BIJEGFPKCGO.gameObject.SetActive(value: true);
			Transform oFMKLHPPIGG = BIJEGFPKCGO.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG, PDCHEALNOFD(1), HOMJKCMHFCE.OEFJKLGKDEC(3210015));
			Transform oFMKLHPPIGG2 = BIJEGFPKCGO.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG2, PDCHEALNOFD(2), HOMJKCMHFCE.OEFJKLGKDEC(3210016));
			Transform oFMKLHPPIGG3 = BIJEGFPKCGO.GHHMGPGKEBD();
			LIBLJCNFOAD(oFMKLHPPIGG3, PDCHEALNOFD(3), HOMJKCMHFCE.OEFJKLGKDEC(3210017));
		}
		else
		{
			BAGOIOEKHDC.gameObject.SetActive(value: true);
		}
	}

	public void BEJHFDKDBIN(DNJBEJGCEKM GGJHPICOAOI)
	{
		ICJGEPPEPEL.Reset();
	}

	public KCOBGBCGLMG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	public void IBCNELFNJCB()
	{
		MGKHHCLFKHN = Camera.main;
	}

	public void JOEGOBJCAHE(DNJBEJGCEKM GGJHPICOAOI)
	{
		int num = Singleton<JIMGANIOJPP>.Instance.DEIOGOEADEL(out var NDFDOOJLPEO);
		if (GENOFKMJMDH.Count == 0)
		{
			for (int i = 0; i < NDFDOOJLPEO; i++)
			{
				Transform transform = NFMGPOCIGOF.GHHMGPGKEBD();
				transform.GetChild(0).gameObject.SetActive(value: false);
				transform.GetChild(1).gameObject.SetActive(value: true);
				transform.GetChild(2).gameObject.SetActive(i < num);
				GENOFKMJMDH.Add(transform);
			}
		}
		else
		{
			for (int j = 0; j < NDFDOOJLPEO; j++)
			{
				Transform transform2 = GENOFKMJMDH.get_Item(j);
				transform2.GetChild(0).gameObject.SetActive(value: false);
				transform2.GetChild(1).gameObject.SetActive(value: true);
				transform2.GetChild(2).gameObject.SetActive(j < num);
			}
		}
	}

	private void LIBLJCNFOAD(Transform OFMKLHPPIGG, string CEMJENOOJFB, string LOFOELMBDBM)
	{
		LuaBindingNew component = OFMKLHPPIGG.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<PCKeyComponent>("mPCKey").LPGHBBNLIFA().text = CEMJENOOJFB;
		component.GMBACJEEACH<Text>("mText_Show").text = LOFOELMBDBM;
	}
}
