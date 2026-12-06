using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJENKPBHELM
{
	public uint HHIGMHJBDFC;

	private Action<HJENKPBHELM> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image FOBCCEGPHCE;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<HJENKPBHELM> JJKNCOLEFOO)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		BBOLIGLOAOC = JJKNCOLEFOO;
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(IHCHOJFOAAJ);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.PCLPIGFBFFL("520", dataById.HJANMMINPGN);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HJENKPBHELM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}
}
