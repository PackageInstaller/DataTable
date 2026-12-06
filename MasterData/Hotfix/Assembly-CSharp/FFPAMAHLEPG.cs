using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFPAMAHLEPG
{
	public uint HHIGMHJBDFC;

	public int COACHGFPJNP;

	private Action<FFPAMAHLEPG> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FOBCCEGPHCE;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, int JFDBEBMJNEE, Action<FFPAMAHLEPG> JJKNCOLEFOO)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(IHCHOJFOAAJ);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.PCLPIGFBFFL("520", dataById.HJANMMINPGN);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public FFPAMAHLEPG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}
}
