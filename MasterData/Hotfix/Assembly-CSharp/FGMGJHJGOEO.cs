using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGMGJHJGOEO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BDOHHLOOFPP;

	private Image IBBILLHEIBG;

	public void PKBKGFGNFBL(LPDBNHAGLGO FGOBOFOCAMJ)
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public FGMGJHJGOEO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		IBBILLHEIBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBullet");
	}
}
