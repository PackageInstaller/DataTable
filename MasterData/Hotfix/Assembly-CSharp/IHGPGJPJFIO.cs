using UnityEngine;
using XLua.LuaUiBind;

public class IHGPGJPJFIO : LOFICFMMPPC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public IHGPGJPJFIO(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
		: base(IIHMKDNGOAA, ECPOKAPOICN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
