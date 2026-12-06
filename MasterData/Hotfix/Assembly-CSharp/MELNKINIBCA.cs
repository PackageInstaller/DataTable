using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MELNKINIBCA : NMLFELCLBME
{
	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Text BENCIODCELI;

	private Text MBONKMDDAOK;

	private GFButton FFMKONOGMHJ;

	private RectTransform BLDJJFDKDJN;

	private Image CKGMOEGALKN;

	private RectTransform CJMBOLCNIMN;

	private Image LDHIACNLDGC;

	private Text GGOPNHMJMMN;

	private RectTransform EOJOLOPCIED;

	private Image LCBAJBJJBLL;

	private Text NAMBNAJMKMG;

	private Animator EOBHELMIIEL;

	private uint GNJBJFIDANB;

	private bool CPALKGOHLLH;

	public uint FEGIEMGEEII => GNJBJFIDANB;

	public override void OOBMAFNFHCM()
	{
		uint gNJBJFIDANB = GNJBJFIDANB;
		BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(gNJBJFIDANB);
		if (dataById == null)
		{
			return;
		}
		CJMBOLCNIMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		EOJOLOPCIED.KJKHOEOBEPE(JLDANEKNAAH: true);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DCLHIBHKHKB.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.LLHOLOLDGHL);
		BENCIODCELI.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
		CKGMOEGALKN.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(dataById));
		BAKDEEOMEOF dataById2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.PAPJDGEPNMB);
		if (dataById2 != null)
		{
			GGOPNHMJMMN.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			LDHIACNLDGC.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById2.DBCFOPGIJNN);
			PJAOPECDDME dataById3 = LKPKEOCIFAI.PBBNBGCENLF.GetDataById(dataById.LCHEENAAGGA);
			if (dataById3 != null)
			{
				NAMBNAJMKMG.text = dataById3.HFPBKKEMBMI.EFBNCCHMFCE;
				LCBAJBJJBLL.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById3.HJANMMINPGN);
			}
			uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(dataById.PAPJDGEPNMB);
			MBONKMDDAOK.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381058L).NHIJNFCHPLL.EFBNCCHMFCE, num);
			MBONKMDDAOK.transform.parent.parent.KJKHOEOBEPE(CPALKGOHLLH);
			POLLHGLNHMB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	public MELNKINIBCA(RectTransform IIHMKDNGOAA)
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
		LDHIACNLDGC = componentInChildren.GMBACJEEACH<Image>("mImg_TypeOneIcon");
		GGOPNHMJMMN = componentInChildren.GMBACJEEACH<Text>("mText_TypeOneName");
		EOJOLOPCIED = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TypeTwo");
		LCBAJBJJBLL = componentInChildren.GMBACJEEACH<Image>("mImg_TypeTwoIcon");
		NAMBNAJMKMG = componentInChildren.GMBACJEEACH<Text>("mText_TypeTwoName");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	public void EKPALGJNNIE()
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("FadeIn");
		}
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

	public void PKBKGFGNFBL(uint IMLAGEILNJN, bool LPCOOACOLCL = false)
	{
		GNJBJFIDANB = IMLAGEILNJN;
		CPALKGOHLLH = LPCOOACOLCL;
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}
}
