using UnityEngine;
using XLua.LuaUiBind;

public class ONLHGHBOKKJ : LOFICFMMPPC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public ONLHGHBOKKJ(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
		: base(IIHMKDNGOAA, ECPOKAPOICN)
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
	}
}
