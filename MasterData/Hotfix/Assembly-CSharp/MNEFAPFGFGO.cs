using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNEFAPFGFGO : NMLFELCLBME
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

	private uint FOFPPHMBPKC;

	private bool CPALKGOHLLH;

	public uint JLDPHPGPKNG => FOFPPHMBPKC;

	public void EKPALGJNNIE()
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
	}

	public MNEFAPFGFGO(RectTransform IIHMKDNGOAA)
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

	public void PKBKGFGNFBL(uint GHKDJNCLKLF, bool LPCOOACOLCL = false)
	{
		FOFPPHMBPKC = GHKDJNCLKLF;
		CPALKGOHLLH = LPCOOACOLCL;
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
		GHFBIPNAGJM(NMBFAHLNFFF: true);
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

	public override void OOBMAFNFHCM()
	{
		LAEFHPMJHHL dataById = LKPKEOCIFAI.DBFILOAEMBI.GetDataById(FOFPPHMBPKC);
		GLAEOGBHDCN dataById2 = LKPKEOCIFAI.JOLCLIENINI.GetDataById(dataById.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById2 != null)
		{
			CKGMOEGALKN.NOKAKOLECDM(MCMDOCNFDEG.MAGIBKAAEHC(dataById2.HJANMMINPGN));
			BENCIODCELI.text = dataById2.JKHLOJHBMDD.EFBNCCHMFCE;
			POLLHGLNHMB.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCLHIBHKHKB.text = dataById2.OCOOAOBGNGM.EFBNCCHMFCE;
			MBONKMDDAOK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}
}
