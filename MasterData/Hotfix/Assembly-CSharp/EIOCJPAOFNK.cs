using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIOCJPAOFNK
{
	private int JFDBEBMJNEE;

	private Action<uint, EIOCJPAOFNK> LFOBCGNGCPB;

	private static int IDHNLKIIHLM = Animator.StringToHash("Finish");

	private bool CEDIIINDDMP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton MGDPAACMLME;

	private Animator KNLOEPNJDIK;

	public int JGHOMMNALCB => JFDBEBMJNEE;

	public void PKBKGFGNFBL(int FBLOLLOFEGM, bool DEFDKNHGHEM)
	{
		JFDBEBMJNEE = FBLOLLOFEGM;
		CEDIIINDDMP = DEFDKNHGHEM;
		KNLOEPNJDIK.SetBool(IDHNLKIIHLM, CEDIIINDDMP);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MGDPAACMLME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafeOperationsGuideDateItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public EIOCJPAOFNK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		CEDIIINDDMP = false;
	}

	public void BIAOPJMJOEO(Action<uint, EIOCJPAOFNK> DALNIJFAHFB)
	{
		LFOBCGNGCPB = DALNIJFAHFB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MNCDGGGKNPH()
	{
	}
}
