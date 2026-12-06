using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBBFIEDCCGO
{
	public int JFDBEBMJNEE;

	public EBOKHIFNPPP GBABMABCIOM;

	public EOICOPLMKAL HFFBNOLPGEK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Text ALECGJNLLNK;

	private Text CACFOENHGOB;

	private RectTransform ALNGOPFLMAD;

	private RectTransform NCHBMDOMGEG;

	public GFButton IKCABEANHLO => FFMKONOGMHJ;

	public BBBFIEDCCGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(EBOKHIFNPPP GBABMABCIOM, EOICOPLMKAL HFFBNOLPGEK, int JFDBEBMJNEE)
	{
		this.GBABMABCIOM = GBABMABCIOM;
		this.HFFBNOLPGEK = HFFBNOLPGEK;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		if (GBABMABCIOM.BGFEOLEEFFE > 9)
		{
			ALECGJNLLNK.text = GBABMABCIOM.IKFEJIEOGIP.ToString();
			CACFOENHGOB.text = GBABMABCIOM.IKFEJIEOGIP.ToString();
		}
		else
		{
			ALECGJNLLNK.text = $"{0}{GBABMABCIOM.BGFEOLEEFFE}";
			CACFOENHGOB.text = $"{0}{GBABMABCIOM.BGFEOLEEFFE}";
		}
		if (GBABMABCIOM.BGFEOLEEFFE > LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM)
		{
			ALNGOPFLMAD.gameObject.SetActive(value: false);
			NCHBMDOMGEG.gameObject.SetActive(value: true);
		}
		else
		{
			ALNGOPFLMAD.gameObject.SetActive(value: true);
			NCHBMDOMGEG.gameObject.SetActive(value: false);
		}
	}

	public void HCBMGOFIGLH()
	{
		if (HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP >= GBABMABCIOM.BGFEOLEEFFE)
		{
			KNLOEPNJDIK.SetBool("UnLock", value: true);
		}
		else
		{
			KNLOEPNJDIK.SetBool("UnLock", value: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		ALNGOPFLMAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Love");
		NCHBMDOMGEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vow");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void HPLJKFPDDLE(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}
}
