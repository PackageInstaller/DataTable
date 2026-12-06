using System;
using UnityEngine;
using XLua.LuaUiBind;

public class IBPKHMKJDBH
{
	private CJNEAOIJNMH EKFEKPBBOFK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MCBGGHGCJMB;

	private RectTransform ABDALNLHEPI;

	public void PKBKGFGNFBL(EOICOPLMKAL AHIMLLJCLLP, uint DOCHGPKIEIH, Action<CJNEAOIJNMH> JJKNCOLEFOO)
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MCBGGHGCJMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LobbyRosterChrInfoItem");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public IBPKHMKJDBH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
