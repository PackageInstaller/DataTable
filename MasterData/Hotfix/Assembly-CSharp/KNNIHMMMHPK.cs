using UnityEngine;
using XLua.LuaUiBind;

public class KNNIHMMMHPK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform FOAMHCANCNA;

	private RectTransform GNKBEFFADIE;

	public KNNIHMMMHPK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
	}

	public void PKBKGFGNFBL(bool IDJOLHPECMD)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		FOAMHCANCNA.KJKHOEOBEPE(!IDJOLHPECMD);
		GNKBEFFADIE.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
