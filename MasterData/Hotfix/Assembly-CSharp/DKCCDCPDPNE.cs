using UnityEngine;
using XLua.LuaUiBind;

public class DKCCDCPDPNE : LOFICFMMPPC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DKCCDCPDPNE(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
		: base(IIHMKDNGOAA, ECPOKAPOICN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
