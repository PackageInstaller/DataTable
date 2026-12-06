using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNAHFFELAJO
{
	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PNDCIAEAIHM;

	private Animator IIELBLPBLKC;

	public void MHEEICBDOEE()
	{
	}

	public DNAHFFELAJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		PNDCIAEAIHM.text = EFAOABPGIJN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void BAPPNNGKENH()
	{
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 1);
	}

	public void KEHJGJBOMNA()
	{
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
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
