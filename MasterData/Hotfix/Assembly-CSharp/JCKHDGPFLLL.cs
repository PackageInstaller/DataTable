using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JCKHDGPFLLL
{
	public int MDBMCIMKNMK;

	public string NBHANCLADBI;

	private Text HEKKHOILICA;

	private GFButton NIALENCKBPJ;

	private Animator GIPKBFKCNHN;

	private RectTransform HNOBEDCPHDN;

	private RectTransform KHLMLCGFHPH;

	private Transform BDPENFDOCPE;

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		NIALENCKBPJ.interactable = !AEGBDPPNNHC;
	}

	public void HOOAGHDCDJE(ButtonEventTriggerListener.KLCLKGNOJHB JJKNCOLEFOO)
	{
		ButtonEventTriggerListener.GMBACJEEACH(NIALENCKBPJ.gameObject).onClick = JJKNCOLEFOO;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE)
	{
		MDBMCIMKNMK = JFDBEBMJNEE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HEKKHOILICA = component.GMBACJEEACH<Text>("mText_Name");
		NIALENCKBPJ = component.GMBACJEEACH<GFButton>("mBtn_Root");
		GIPKBFKCNHN = component.GMBACJEEACH<Animator>("mAnimator_Root");
		HNOBEDCPHDN = component.GMBACJEEACH<RectTransform>("mTrans_ImgMain");
		KHLMLCGFHPH = component.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
	}

	public void PPFLFFGMGJO(bool EAAKFGMPOPE)
	{
		KHLMLCGFHPH.gameObject.SetActive(EAAKFGMPOPE);
		HNOBEDCPHDN.gameObject.SetActive(EAAKFGMPOPE);
	}

	public void ELDCEBMDABP(int KFHKDLHKMLC)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		HEKKHOILICA.text = text;
		NBHANCLADBI = text;
	}

	public JCKHDGPFLLL(ScrollListChild FPOBJFHKGJI, Transform IIHMKDNGOAA = null)
	{
		if (null == IIHMKDNGOAA)
		{
			IIHMKDNGOAA = FPOBJFHKGJI.GHHMGPGKEBD();
		}
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
