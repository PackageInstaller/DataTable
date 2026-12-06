using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class GBAEGKICLLE
{
	private List<AAJFGDDKMOA> EHNBODICHNO = new List<AAJFGDDKMOA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild BAELEOIGFOD;

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < EHNBODICHNO.Count; i++)
		{
			EHNBODICHNO.get_Item(i).MHEEICBDOEE();
			BAELEOIGFOD.HPHCNHJIOMP(EHNBODICHNO.get_Item(i).IIOABMACGMK);
		}
		EHNBODICHNO.Clear();
	}

	public void LPGHBBNLIFA()
	{
		long count = LKPKEOCIFAI.NALKFNFJDMA.Count;
		for (int i = 0; i < count; i++)
		{
			IONNCKCMKIG dataByIndex = LKPKEOCIFAI.NALKFNFJDMA.GetDataByIndex(i);
			AAJFGDDKMOA aAJFGDDKMOA = new AAJFGDDKMOA(BAELEOIGFOD.JBJILGPFMHJ());
			aAJFGDDKMOA.GMDKKCJACGD(dataByIndex);
			EHNBODICHNO.Add(aAJFGDDKMOA);
		}
	}

	public GBAEGKICLLE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
	}

	public void OCJHPGDFPFE(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < EHNBODICHNO.Count; i++)
		{
			AAJFGDDKMOA aAJFGDDKMOA = EHNBODICHNO.get_Item(i);
			aAJFGDDKMOA.OCJHPGDFPFE(aAJFGDDKMOA.BJHIGAPDGBP == IHCHOJFOAAJ);
		}
	}
}
