using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class INGELNHCHOC
{
	private const string GCIGPOPMFLL = "FadeIn";

	private const string PFBHJHMPDFK = "FadeOut";

	private static bool FKLHLBJCFDH;

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private NodeTree.Node HGPODEEDBEF;

	private Dictionary<uint, int> ICBHLCBFNBM = new Dictionary<uint, int>(1);

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool NCAAHOAFGOM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private RectTransform DLKGNKNFGEA;

	private RectTransform FEPNNFHEHDF;

	private RectTransform BDJJHOEHKGM;

	private RectTransform HIOPHBGNIJC;

	private Image PDABGPNKNJC;

	private Text EKGBLKIFPMA;

	private GFButton AKAINPFLAEN;

	private Text LFJLGPEGNHM;

	private Animator EOBHELMIIEL;

	private CanvasGroup CPMMMMNKJNL;

	private AnimationKeyFrameEvent HJKFPJCBHKK;

	private Image GCLAMIDCKEG;

	private Image CLLLKFHNCLH;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void HCNACLAIJAB(NodeTree.Node NMHIDLMLBHE)
	{
		if (HGPODEEDBEF == NMHIDLMLBHE)
		{
			if (CPMMMMNKJNL.alpha < 0.1f)
			{
				FJCKNDEFDKB(JMIBAFKJDJF: true);
			}
			return;
		}
		HGPODEEDBEF = NMHIDLMLBHE;
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		OBOENNOBDPO oBOENNOBDPO = iKNJDCOHGPN.CEFEFBPFNEF.NJJMPIFMEFB(HGPODEEDBEF.Id);
		DCLHIBHKHKB.text = oBOENNOBDPO.HMBHHBPCHIP.EFBNCCHMFCE;
		JLANDIPLNBF.text = oBOENNOBDPO.GGLKJNFIDLG.EFBNCCHMFCE;
		GCLAMIDCKEG.gameObject.SetActive(oBOENNOBDPO.PAPJDGEPNMB != 2);
		CLLLKFHNCLH?.gameObject.SetActive(oBOENNOBDPO.PAPJDGEPNMB == 2);
		if (oBOENNOBDPO.PAPJDGEPNMB == 2)
		{
			if (CLLLKFHNCLH != null)
			{
				CLLLKFHNCLH.sprite = APCFNMEIDEM.INFDKHBCLGO(oBOENNOBDPO.AEBKKCMDGII);
			}
		}
		else
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.INFDKHBCLGO(oBOENNOBDPO.AEBKKCMDGII);
		}
		ICBHLCBFNBM.Clear();
		foreach (KeyValuePair<uint, uint> item in HGPODEEDBEF.Cost)
		{
			uint key = item.Key;
			int value = (int)item.Value;
			uint num = iKNJDCOHGPN.HEHJDJENJCG();
			Sprite sprite = APCFNMEIDEM.JDOODAFMHIC(key);
			PDABGPNKNJC.sprite = sprite;
			if (num >= value)
			{
				EKGBLKIFPMA.text = $"{num}/{value}";
			}
			else
			{
				EKGBLKIFPMA.text = $"<color=red>{num}</color>/{value}";
			}
			ICBHLCBFNBM.Add(key, value);
		}
		OOBMAFNFHCM();
		if (CPMMMMNKJNL.alpha < 0.25f)
		{
			FJCKNDEFDKB(JMIBAFKJDJF: true);
		}
	}

	private void CLIHPBNHDFM(GameObject PJIBLJBPEAO)
	{
		if (HGPODEEDBEF == null)
		{
			return;
		}
		if (ICBHLCBFNBM.Count > 0)
		{
			foreach (uint key in ICBHLCBFNBM.Keys)
			{
				if (IKNJDCOHGPN.GMBACJEEACH().HEHJDJENJCG() < ICBHLCBFNBM.get_Item(key))
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381118), HOMJKCMHFCE.OMFPOKKFHHO(key).LOFOELMBDBM.EFBNCCHMFCE));
					return;
				}
			}
		}
		if (!NCAAHOAFGOM)
		{
			DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, LGDHHIKONKA);
			NCAAHOAFGOM = true;
			OKPECGKGFLA.NCJFBCFOGPM(HGPODEEDBEF.Id, (int CLPIBAHMDDP) =>
			{
				DAJCDMAMFBD.OFCHJEBIIKP();
				NCAAHOAFGOM = false;
			});
		}
	}

	private void DAICJNFOHJJ(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.Lock:
			AKAINPFLAEN.interactable = false;
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			FEPNNFHEHDF.gameObject.SetActive(value: true);
			HIOPHBGNIJC.gameObject.SetActive(value: false);
			LFJLGPEGNHM.text = HOMJKCMHFCE.OEFJKLGKDEC(382042);
			break;
		case NodeTree.FEOOLECBNMD.NodeRequire:
			AKAINPFLAEN.interactable = false;
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			FEPNNFHEHDF.gameObject.SetActive(value: true);
			HIOPHBGNIJC.gameObject.SetActive(value: false);
			LFJLGPEGNHM.text = HOMJKCMHFCE.OEFJKLGKDEC(382042);
			break;
		case NodeTree.FEOOLECBNMD.CostRequire:
		case NodeTree.FEOOLECBNMD.Activatable:
			AKAINPFLAEN.interactable = true;
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			FEPNNFHEHDF.gameObject.SetActive(value: true);
			HIOPHBGNIJC.gameObject.SetActive(value: true);
			LFJLGPEGNHM.text = HOMJKCMHFCE.OEFJKLGKDEC(382041);
			break;
		default:
			BDJJHOEHKGM.gameObject.SetActive(value: true);
			FEPNNFHEHDF.gameObject.SetActive(value: false);
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		FEPNNFHEHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activation");
		BDJJHOEHKGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activated");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		PDABGPNKNJC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Consume");
		EKGBLKIFPMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Consume");
		AKAINPFLAEN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Activation");
		LFJLGPEGNHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Button");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		CPMMMMNKJNL = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasRoot");
		HJKFPJCBHKK = EBPOFLJGDIC.GMBACJEEACH<AnimationKeyFrameEvent>("mAniEvent");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		CLLLKFHNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconL");
	}

	private void OMGEODKGJFJ(string JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP == "FadeInFinish")
		{
			if (!FKLHLBJCFDH)
			{
				EOBHELMIIEL.SetTrigger("FadeOut");
			}
		}
		else if (JJHIEGJDPCP == "FadeOutFinish" && FKLHLBJCFDH)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
	}

	public void BNMIMODLHDJ()
	{
		HGPODEEDBEF = null;
		FJCKNDEFDKB(JMIBAFKJDJF: false);
	}

	[CompilerGenerated]
	private void FMHEPEBHKEP(int CLPIBAHMDDP)
	{
		DAJCDMAMFBD.OFCHJEBIIKP();
		NCAAHOAFGOM = false;
	}

	public void OOBMAFNFHCM()
	{
		if (HGPODEEDBEF != null)
		{
			DAICJNFOHJJ(HGPODEEDBEF.State);
		}
	}

	private void FJCKNDEFDKB(bool JMIBAFKJDJF)
	{
		EOBHELMIIEL.ResetTrigger("FadeIn");
		EOBHELMIIEL.ResetTrigger("FadeOut");
		FKLHLBJCFDH = JMIBAFKJDJF;
		if (FKLHLBJCFDH)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
		else
		{
			EOBHELMIIEL.SetTrigger("FadeOut");
		}
	}

	private void LGDHHIKONKA(object BPHHALPPCME)
	{
		NCAAHOAFGOM = false;
	}

	public INGELNHCHOC(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		HJKFPJCBHKK.onAnimationEvent = OMGEODKGJFJ;
		FJCKNDEFDKB(JMIBAFKJDJF: false);
	}

	public void LPGHBBNLIFA()
	{
		MHCKECCEIAH.DCCGIKDBLPO(AKAINPFLAEN).onClick = CLIHPBNHDFM;
	}

	public void FALCDMCOLAO()
	{
		HGPODEEDBEF = null;
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.LLLONELJNAG)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
	}
}
