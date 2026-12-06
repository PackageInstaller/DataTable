using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDDAGEDEKII
{
	private List<PCDAJMKKOAH> GFCBGPNJHJP = new List<PCDAJMKKOAH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private ScrollListChild FAALMOIFKAC;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, string LMPKNNDBFFF, List<JMPDKMGJHGP> DMLAAAJAFLL)
	{
		AEAEMNGPIFA.text = LMPKNNDBFFF;
		for (int i = 0; i < DMLAAAJAFLL.Count; i++)
		{
			PCDAJMKKOAH pCDAJMKKOAH = null;
			if (i >= GFCBGPNJHJP.Count)
			{
				pCDAJMKKOAH = new PCDAJMKKOAH(FAALMOIFKAC.GHHMGPGKEBD());
				GFCBGPNJHJP.Add(pCDAJMKKOAH);
			}
			else
			{
				pCDAJMKKOAH = GFCBGPNJHJP.get_Item(i);
			}
			pCDAJMKKOAH.PKBKGFGNFBL(DMLAAAJAFLL.get_Item(i));
			pCDAJMKKOAH.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int j = DMLAAAJAFLL.Count; j < GFCBGPNJHJP.Count; j++)
		{
			GFCBGPNJHJP.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NDDAGEDEKII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
