using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFHLEGCHCKD
{
	private List<EJPCIKBDEMA> KDJHCIOOCHA = new List<EJPCIKBDEMA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private ScrollListChild APGGLADKJIH;

	private ScrollListChild FAALMOIFKAC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		APGGLADKJIH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GuildBattleReportInfoItem");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void NFKDEIMLLGM()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(string LMPKNNDBFFF, List<MCBDBHMHNGB> DMLAAAJAFLL)
	{
		AEAEMNGPIFA.text = LMPKNNDBFFF;
		for (int i = 0; i < DMLAAAJAFLL.Count; i++)
		{
			EJPCIKBDEMA eJPCIKBDEMA = null;
			if (i >= KDJHCIOOCHA.Count)
			{
				eJPCIKBDEMA = new EJPCIKBDEMA(FAALMOIFKAC.GHHMGPGKEBD());
				KDJHCIOOCHA.Add(eJPCIKBDEMA);
			}
			else
			{
				eJPCIKBDEMA = KDJHCIOOCHA.get_Item(i);
			}
			eJPCIKBDEMA.PKBKGFGNFBL(DMLAAAJAFLL.get_Item(i));
			eJPCIKBDEMA.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int j = DMLAAAJAFLL.Count; j < KDJHCIOOCHA.Count; j++)
		{
			KDJHCIOOCHA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < KDJHCIOOCHA.Count; i++)
		{
			KDJHCIOOCHA.get_Item(i).MHEEICBDOEE();
		}
		KDJHCIOOCHA.Clear();
	}

	public IFHLEGCHCKD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
