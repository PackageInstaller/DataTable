using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHBJCPPKNLF
{
	public uint PFDKINCBHEG;

	private Action<BHBJCPPKNLF> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image OLLHFPJANGP;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public BHBJCPPKNLF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void PKBKGFGNFBL(uint MHNEDBJJAJC, Action<BHBJCPPKNLF> OBCBPFPFOEO)
	{
		PFDKINCBHEG = MHNEDBJJAJC;
		BBOLIGLOAOC = OBCBPFPFOEO;
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(MHNEDBJJAJC);
		if (dataById != null)
		{
			OLLHFPJANGP.sprite = DLPLGNHPJKE.EKNGEJOEJBB(dataById.IHCHOJFOAAJ);
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
