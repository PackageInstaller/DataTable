using UnityEngine;
using XLua.LuaUiBind;

public class ADIIOHAKKEH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform PDNJDKHPAAD;

	private RectTransform EPEMIFILEJE;

	private Animator KNLOEPNJDIK;

	public void EKPALGJNNIE()
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.SetTrigger("FadeIn");
		if (EPEMIFILEJE != null && EPEMIFILEJE.gameObject != null)
		{
			if (EPEMIFILEJE.gameObject.activeSelf)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020580);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020584);
			}
		}
	}

	public void PKBKGFGNFBL(IGGDOFFBCIN MOCNOCHBIGD)
	{
		EPEMIFILEJE.KJKHOEOBEPE(MOCNOCHBIGD == IGGDOFFBCIN.LifeOver);
		PDNJDKHPAAD.KJKHOEOBEPE(MOCNOCHBIGD == IGGDOFFBCIN.TimeOver);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JFDGPGHLCKL()
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	public ADIIOHAKKEH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PDNJDKHPAAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimeEnd");
		EPEMIFILEJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHPEnd");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
