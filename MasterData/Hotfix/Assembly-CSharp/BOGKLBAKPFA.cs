using System;
using UnityEngine;
using XLua.LuaUiBind;

public class BOGKLBAKPFA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void MHEEICBDOEE()
	{
	}

	public BOGKLBAKPFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
