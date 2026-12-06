using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class GFJIOAACBDE
{
	private List<ALGLEMGKJKP> BDMCCHOFCJP = new List<ALGLEMGKJKP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild NLKLHGOOPHG;

	public void IPPHGLHMOEI()
	{
		for (int i = 0; i < AEHEKFDGHAJ.CBBFCDFFNLJ.Count; i++)
		{
			if (BDMCCHOFCJP.Count <= i)
			{
				BDMCCHOFCJP.Add(new ALGLEMGKJKP(NLKLHGOOPHG.GHHMGPGKEBD()));
			}
			BDMCCHOFCJP.get_Item(i).PKBKGFGNFBL(i, AEHEKFDGHAJ.CBBFCDFFNLJ.get_Item(i));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NLKLHGOOPHG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent");
	}

	public void MHEEICBDOEE()
	{
	}

	public GFJIOAACBDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
