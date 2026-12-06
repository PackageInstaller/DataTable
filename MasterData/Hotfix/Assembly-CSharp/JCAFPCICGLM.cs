using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JCAFPCICGLM
{
	public LEHLFIHMDPK PGLMLJODELL;

	private Action<JCAFPCICGLM> DALNIJFAHFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject BPHHALPPCME)
	{
		DALNIJFAHFB?.Invoke(this);
	}

	public JCAFPCICGLM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject BPHHALPPCME) =>
		{
			DALNIJFAHFB?.Invoke(this);
		};
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		KNLOEPNJDIK.SetBool("Now", AEGBDPPNNHC);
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
	}

	public void PKBKGFGNFBL(LEHLFIHMDPK PGLMLJODELL, Action<JCAFPCICGLM> DALNIJFAHFB)
	{
		this.PGLMLJODELL = PGLMLJODELL;
		this.DALNIJFAHFB = DALNIJFAHFB;
		Vector3 vector = Vector3.zero;
		if (PGLMLJODELL.ABGFDLPPOAA != null && PGLMLJODELL.ABGFDLPPOAA.Count >= 3)
		{
			vector = new Vector3((float)PGLMLJODELL.ABGFDLPPOAA[0], (float)PGLMLJODELL.ABGFDLPPOAA[1], (float)PGLMLJODELL.ABGFDLPPOAA[2]);
		}
		Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(PGLMLJODELL.KHIIAHDOGJN + vector);
		IIOABMACGMK.gameObject.transform.localPosition = localPosition;
	}
}
