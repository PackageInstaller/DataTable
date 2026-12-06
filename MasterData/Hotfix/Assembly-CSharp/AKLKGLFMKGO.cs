using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKLKGLFMKGO
{
	private const string GCIGPOPMFLL = "FadeIn";

	private const string PFBHJHMPDFK = "FadeOut";

	private ScrollListChild HLMIFMJGCMM;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private RectTransform DLKGNKNFGEA;

	private RectTransform FEPNNFHEHDF;

	private RectTransform BDJJHOEHKGM;

	private Image PDABGPNKNJC;

	private Text EKGBLKIFPMA;

	private Button AKAINPFLAEN;

	private Animator EOBHELMIIEL;

	private Image FDICMEEPPGO;

	private CanvasGroup CPMMMMNKJNL;

	private AnimationKeyFrameEvent MNENDGFFANH;

	private NodeTree.Node HGPODEEDBEF;

	private APGPALLHILI BLFOEJILJML;

	private Dictionary<uint, int> ICBHLCBFNBM = new Dictionary<uint, int>(1);

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool NCAAHOAFGOM;

	private static bool FKLHLBJCFDH;

	private static int BGPBHLNMGEL;

	private int FFEKBIMOLKK;

	public AKLKGLFMKGO()
	{
		FFEKBIMOLKK = BGPBHLNMGEL;
		BGPBHLNMGEL++;
	}

	private void HLLBDJJOOKD(GameObject PJIBLJBPEAO)
	{
		if (HGPODEEDBEF == null)
		{
			return;
		}
		if (ICBHLCBFNBM.Count > 0)
		{
			foreach (uint key in ICBHLCBFNBM.Keys)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) < ICBHLCBFNBM.get_Item(key))
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381118), HOMJKCMHFCE.OMFPOKKFHHO(key).LOFOELMBDBM.EFBNCCHMFCE));
					return;
				}
			}
		}
		if (!NCAAHOAFGOM)
		{
			PBHNNFLPLEH.OBICCKGBJEI(HGPODEEDBEF.Id);
			DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(15f, LGDHHIKONKA);
			NCAAHOAFGOM = true;
		}
	}

	private void FJCKNDEFDKB(bool JMIBAFKJDJF)
	{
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
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.LLLONELJNAG)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
		NCAAHOAFGOM = false;
		HGPODEEDBEF = NMHIDLMLBHE;
		BLFOEJILJML = PBHNNFLPLEH.GMBACJEEACH().NJJMPIFMEFB(HGPODEEDBEF.Id);
		DCLHIBHKHKB.text = BLFOEJILJML.NEPIAEBJNJE.EFBNCCHMFCE;
		JLANDIPLNBF.text = BLFOEJILJML.HKOPECDCAHK.EFBNCCHMFCE;
		ICBHLCBFNBM.Clear();
		foreach (KeyValuePair<uint, uint> item in BLFOEJILJML.KPLBBCMGMKJ)
		{
			uint key = item.Key;
			int value = (int)item.Value;
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L);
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

	public void LPGHBBNLIFA(LuaBindingNew NFOHEPHCHGM)
	{
		HLMIFMJGCMM = NFOHEPHCHGM.GMBACJEEACH<ScrollListChild>("mTrans_TalentInfo");
		LuaBindingNew component = HLMIFMJGCMM.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		LHAAHEHOKFO(component);
		MNENDGFFANH.onAnimationEvent = OMGEODKGJFJ;
		FJCKNDEFDKB(JMIBAFKJDJF: false);
	}

	public void OOBMAFNFHCM()
	{
		if (HGPODEEDBEF != null)
		{
			DAICJNFOHJJ(HGPODEEDBEF.State);
		}
	}

	public void FALCDMCOLAO()
	{
		HGPODEEDBEF = null;
		MNENDGFFANH.onAnimationEvent = null;
		HLMIFMJGCMM.PNIJEOPHBEE();
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.LLLONELJNAG)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
	}

	private void DAICJNFOHJJ(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.Lock:
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			FEPNNFHEHDF.gameObject.SetActive(value: false);
			break;
		case NodeTree.FEOOLECBNMD.NodeRequire:
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			FEPNNFHEHDF.gameObject.SetActive(value: false);
			break;
		case NodeTree.FEOOLECBNMD.CostRequire:
		case NodeTree.FEOOLECBNMD.Activatable:
			BDJJHOEHKGM.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			FEPNNFHEHDF.gameObject.SetActive(value: true);
			break;
		default:
			BDJJHOEHKGM.gameObject.SetActive(value: true);
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			FEPNNFHEHDF.gameObject.SetActive(value: false);
			break;
		}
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

	private void LHAAHEHOKFO(LuaBindingNew NFOHEPHCHGM)
	{
		DCLHIBHKHKB = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_Info");
		DLKGNKNFGEA = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_Lock");
		FEPNNFHEHDF = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_Activation");
		BDJJHOEHKGM = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_Activated");
		PDABGPNKNJC = NFOHEPHCHGM.GMBACJEEACH<Image>("mImage_Consume");
		EKGBLKIFPMA = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_Consume");
		AKAINPFLAEN = NFOHEPHCHGM.GMBACJEEACH<Button>("mBtn_Activation");
		EOBHELMIIEL = NFOHEPHCHGM.GMBACJEEACH<Animator>("mAnimator");
		FDICMEEPPGO = NFOHEPHCHGM.GMBACJEEACH<Image>("mImage_Bg");
		CPMMMMNKJNL = NFOHEPHCHGM.GMBACJEEACH<CanvasGroup>("mCanvasRoot");
		MNENDGFFANH = NFOHEPHCHGM.GMBACJEEACH<AnimationKeyFrameEvent>("mAniEvent");
		MHCKECCEIAH.DCCGIKDBLPO(AKAINPFLAEN).onClick = HLLBDJJOOKD;
	}

	public void BNMIMODLHDJ()
	{
		HGPODEEDBEF = null;
		FJCKNDEFDKB(JMIBAFKJDJF: false);
	}

	private void LGDHHIKONKA(object BPHHALPPCME)
	{
		NCAAHOAFGOM = false;
	}
}
