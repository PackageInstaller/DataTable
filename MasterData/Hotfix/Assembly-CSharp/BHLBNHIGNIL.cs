using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHLBNHIGNIL
{
	private List<JKJMHLGFAPP> KDJHCIOOCHA = new List<JKJMHLGFAPP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private ScrollListChild FAALMOIFKAC;

	public BHLBNHIGNIL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < KDJHCIOOCHA.Count; i++)
		{
			KDJHCIOOCHA.get_Item(i).MHEEICBDOEE();
		}
		KDJHCIOOCHA.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NFKDEIMLLGM()
	{
	}

	public void PKBKGFGNFBL(string LMPKNNDBFFF, List<HHMIHELLKCN> DMLAAAJAFLL)
	{
		AEAEMNGPIFA.text = LMPKNNDBFFF;
		for (int i = 0; i < DMLAAAJAFLL.Count; i++)
		{
			JKJMHLGFAPP jKJMHLGFAPP = null;
			if (i >= KDJHCIOOCHA.Count)
			{
				jKJMHLGFAPP = new JKJMHLGFAPP(FAALMOIFKAC.GHHMGPGKEBD());
				KDJHCIOOCHA.Add(jKJMHLGFAPP);
			}
			else
			{
				jKJMHLGFAPP = KDJHCIOOCHA.get_Item(i);
			}
			jKJMHLGFAPP.PKBKGFGNFBL(DMLAAAJAFLL.get_Item(i));
			jKJMHLGFAPP.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int j = DMLAAAJAFLL.Count; j < KDJHCIOOCHA.Count; j++)
		{
			KDJHCIOOCHA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
