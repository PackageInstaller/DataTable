using UnityEngine;
using XLua.LuaUiBind;

public class IOICAMMBJGL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ELOACBFFLGO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public IOICAMMBJGL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MEFAHDKAHJM(bool IDJOLHPECMD)
	{
		ELOACBFFLGO.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
	}
}
