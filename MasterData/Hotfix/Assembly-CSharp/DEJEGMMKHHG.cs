using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEJEGMMKHHG
{
	public int IHGDNGKAEBP;

	private Action<DEJEGMMKHHG> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public void MHEEICBDOEE()
	{
		BBOLIGLOAOC = null;
	}

	public void PKBKGFGNFBL(int IHCHOJFOAAJ, Action<DEJEGMMKHHG> JJKNCOLEFOO = null)
	{
		IHGDNGKAEBP = IHCHOJFOAAJ;
		BBOLIGLOAOC = JJKNCOLEFOO;
		NKKEJDKGIKJ(GFDABLKFBKG: false);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		}
	}

	public void LIECKMJFODD(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public DEJEGMMKHHG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				BBOLIGLOAOC?.Invoke(this);
			});
		}
	}
}
