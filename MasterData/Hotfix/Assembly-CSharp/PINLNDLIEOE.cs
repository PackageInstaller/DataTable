using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PINLNDLIEOE
{
	private Action OFIKAJLEBIA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild BAMBFKHDJBE;

	private Text MDPHBEDHNFI;

	public void PKBKGFGNFBL(GOHMINAOAOF BMDNJIBFPHD, List<APMCKIFEEMM.GIJNEECDFKB> PPMNMDNIOPO, Action GHKGJHNFLKJ = null)
	{
		if (BMDNJIBFPHD == null)
		{
			return;
		}
		OFIKAJLEBIA = GHKGJHNFLKJ;
		MDPHBEDHNFI.text = BMDNJIBFPHD.MOLMKCBPIAH.EFBNCCHMFCE;
		foreach (Transform item in BAMBFKHDJBE.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		if (PPMNMDNIOPO == null)
		{
			return;
		}
		foreach (APMCKIFEEMM.GIJNEECDFKB item2 in PPMNMDNIOPO)
		{
			if (item2.LIIAEDJDEMG.LIIAEDJDEMG != null && item2.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && item2.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				new FLPKGEHDLHN(BAMBFKHDJBE.GHHMGPGKEBD()).PKBKGFGNFBL(item2, OFIKAJLEBIA);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PINLNDLIEOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BAMBFKHDJBE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLayout");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}
}
