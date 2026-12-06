using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDEMEGFODCJ : NMLFELCLBME
{
	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text BENCIODCELI;

	private Text MBONKMDDAOK;

	private GFButton FFMKONOGMHJ;

	private RectTransform BLDJJFDKDJN;

	private Image CKGMOEGALKN;

	private RectTransform CJMBOLCNIMN;

	private Text GGOPNHMJMMN;

	private RectTransform EOJOLOPCIED;

	private Text NAMBNAJMKMG;

	private Animator EOBHELMIIEL;

	private uint GNJBJFIDANB;

	private bool CPALKGOHLLH;

	public uint FEGIEMGEEII => GNJBJFIDANB;

	public void EKPALGJNNIE()
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
	}

	public override void OOBMAFNFHCM()
	{
		uint gNJBJFIDANB = GNJBJFIDANB;
		CFDCFBABLGI dataById = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(gNJBJFIDANB);
		if (dataById == null)
		{
			return;
		}
		CJMBOLCNIMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		EOJOLOPCIED.KJKHOEOBEPE(JLDANEKNAAH: true);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DCLHIBHKHKB.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.LLHOLOLDGHL);
		BENCIODCELI.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
		CKGMOEGALKN.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById.CICBJAGANKJ));
		EBKDDIEBKNH dataById2 = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(dataById.PAPJDGEPNMB.First());
		if (dataById2 != null)
		{
			GGOPNHMJMMN.text = dataById2.FGEANDDHBBM.EFBNCCHMFCE;
			PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
			if (dataById3 != null)
			{
				NAMBNAJMKMG.text = dataById3.HFPBKKEMBMI.EFBNCCHMFCE;
			}
			uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(dataById.PAPJDGEPNMB.First());
			MBONKMDDAOK.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381058L).NHIJNFCHPLL.EFBNCCHMFCE, num);
			MBONKMDDAOK.transform.parent.parent.KJKHOEOBEPE(CPALKGOHLLH);
			POLLHGLNHMB.text = dataById2.FGEANDDHBBM.EFBNCCHMFCE;
		}
	}

	public JDEMEGFODCJ(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = componentInChildren.GMBACJEEACH<Text>("mText_Type");
		BENCIODCELI = componentInChildren.GMBACJEEACH<Text>("mText_Describe");
		MBONKMDDAOK = componentInChildren.GMBACJEEACH<Text>("mText_Chip");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		BLDJJFDKDJN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Sel");
		CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
		CJMBOLCNIMN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TypeOne");
		GGOPNHMJMMN = componentInChildren.GMBACJEEACH<Text>("mText_TypeOneName");
		EOJOLOPCIED = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TypeTwo");
		NAMBNAJMKMG = componentInChildren.GMBACJEEACH<Text>("mText_TypeTwoName");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
	{
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(GFDABLKFBKG);
		FFMKONOGMHJ.GetComponent<Animator>().SetInteger(AMNKFHIODAF.FBPKKOMEGMF, GFDABLKFBKG ? 1 : 0);
		CanvasGroup component = BLDJJFDKDJN.gameObject.GetComponent<CanvasGroup>();
		if ((bool)component)
		{
			component.alpha = (GFDABLKFBKG ? 1 : 0);
		}
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}

	public void PKBKGFGNFBL(uint IMLAGEILNJN, bool LPCOOACOLCL = false)
	{
		GNJBJFIDANB = IMLAGEILNJN;
		CPALKGOHLLH = LPCOOACOLCL;
	}
}
