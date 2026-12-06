using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNIFHNPOHHN
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EJMEFCCOIKD;

	private Image CAFICHEALHB;

	private Text GAPBBEOBNKF;

	private UIRichText DCMBJCNLOPN;

	private Component GJFEGDJDJON;

	private Component MPCLPLKPDGE;

	private Component HDHCLAHMPLB;

	private Animator BDOHHLOOFPP;

	private void ADDKEFPBMFL(bool NMBFAHLNFFF)
	{
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetBool("Bool", NMBFAHLNFFF);
		}
		float a = (NMBFAHLNFFF ? 1f : 0.47f);
		if (CAFICHEALHB != null)
		{
			Color color = CAFICHEALHB.color;
			color.a = a;
			CAFICHEALHB.color = color;
		}
		if (DCMBJCNLOPN != null)
		{
			Color color2 = DCMBJCNLOPN.color;
			color2.a = a;
			DCMBJCNLOPN.color = color2;
		}
		if (GAPBBEOBNKF != null)
		{
			Color color3 = GAPBBEOBNKF.color;
			color3.a = a;
			GAPBBEOBNKF.color = color3;
		}
	}

	public NNIFHNPOHHN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint DFAPJMAHEKF, uint ENGBDFFLKKI, string KJABOMKKMID)
	{
		if (GAPBBEOBNKF != null)
		{
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(102111), DFAPJMAHEKF);
		}
		if (DCMBJCNLOPN != null)
		{
			DCMBJCNLOPN.IPFGMDLKIFA(KJABOMKKMID ?? string.Empty);
		}
		ADDKEFPBMFL(DFAPJMAHEKF <= ENGBDFFLKKI);
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EJMEFCCOIKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Level");
		CAFICHEALHB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Statue");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Desc");
		GJFEGDJDJON = EBPOFLJGDIC.GMBACJEEACH<Component>("mTextImgColorList_Statue");
		MPCLPLKPDGE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTextImgColorList_Level");
		HDHCLAHMPLB = EBPOFLJGDIC.GMBACJEEACH<Component>("mTextImgColorList_Desc");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
