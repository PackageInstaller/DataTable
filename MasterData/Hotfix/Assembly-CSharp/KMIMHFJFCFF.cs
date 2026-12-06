using UnityEngine;
using XLua.LuaUiBind;

public class KMIMHFJFCFF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KEHGLNKGCKO;

	private RectTransform BDCMIKLIDHI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CFHCDPHLFGL(bool IDHNLKIIHLM)
	{
		BDCMIKLIDHI.gameObject.JMHGAPHAOEO(IDHNLKIIHLM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		BDCMIKLIDHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Circle");
	}

	public void MHEEICBDOEE()
	{
	}

	public KMIMHFJFCFF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
