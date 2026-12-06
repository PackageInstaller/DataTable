using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIFLFGHHHDA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Text BGCFPCMGGNE;

	public MIFLFGHHHDA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NLIODEOLIOF(string EFAOABPGIJN)
	{
		BGCFPCMGGNE.text = EFAOABPGIJN;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BGCFPCMGGNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FinishReason");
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
}
