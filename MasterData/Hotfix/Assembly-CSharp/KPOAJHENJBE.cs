using System;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPOAJHENJBE
{
	private uint GLMHFKJLMDP;

	private Action<uint> GPMDPCKNAIP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private UIRichText BENCIODCELI;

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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Describe");
		MBONKMDDAOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chip");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		CJMBOLCNIMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TypeOne");
		LDHIACNLDGC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeOneIcon");
		GGOPNHMJMMN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TypeOneName");
		EOJOLOPCIED = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TypeTwo");
		LCBAJBJJBLL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeTwoIcon");
		NAMBNAJMKMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TypeTwoName");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public void LPGHBBNLIFA(uint GLMHFKJLMDP, Action<uint> GPMDPCKNAIP)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		this.GPMDPCKNAIP = GPMDPCKNAIP;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void MNFLAECJMLD()
	{
		GPMDPCKNAIP?.Invoke(GLMHFKJLMDP);
	}

	public KPOAJHENJBE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(FFMKONOGMHJ, MNFLAECJMLD);
	}

	public void MHEEICBDOEE()
	{
		GPMDPCKNAIP = null;
		AGAKLCLLJEN.IHDPIKDLLLP(FFMKONOGMHJ, MNFLAECJMLD);
	}
}
