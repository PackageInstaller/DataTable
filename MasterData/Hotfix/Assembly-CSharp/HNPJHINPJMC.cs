using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HNPJHINPJMC
{
	public int BJHIGAPDGBP;

	private Action<HNPJHINPJMC> AKGEKNHBLAG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public HNPJHINPJMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, int IHCHOJFOAAJ, Action<HNPJHINPJMC> FAPMMFAGJFE)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		BJHIGAPDGBP = IHCHOJFOAAJ;
		AKGEKNHBLAG = FAPMMFAGJFE;
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}
}
