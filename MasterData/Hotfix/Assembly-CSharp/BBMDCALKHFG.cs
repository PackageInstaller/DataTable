using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBMDCALKHFG
{
	public uint HHIGMHJBDFC;

	private Action<BBMDCALKHFG> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FOBCCEGPHCE;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public BBMDCALKHFG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<BBMDCALKHFG> JJKNCOLEFOO)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		BBOLIGLOAOC = JJKNCOLEFOO;
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(IHCHOJFOAAJ);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.PCLPIGFBFFL("520", dataById.HJANMMINPGN);
	}
}
