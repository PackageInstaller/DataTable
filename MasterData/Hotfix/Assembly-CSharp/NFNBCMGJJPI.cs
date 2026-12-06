using System;
using UnityEngine;
using XLua.LuaUiBind;

public class NFNBCMGJJPI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public NFNBCMGJJPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KDDFGHGBFJK(Action HACNIEJPKGJ)
	{
		if (IIELBLPBLKC != null)
		{
			AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, HACNIEJPKGJ);
		}
		else
		{
			HACNIEJPKGJ?.Invoke();
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
