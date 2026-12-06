using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHOMAPABBJH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Text EGGFMCMCMOK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
	}

	public void IOPNCOGOOBK(string EFAOABPGIJN)
	{
		EGGFMCMCMOK.text = EFAOABPGIJN;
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

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CHOMAPABBJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
