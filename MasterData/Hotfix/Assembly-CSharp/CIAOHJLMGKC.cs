using UnityEngine;
using XLua.LuaUiBind;

public class CIAOHJLMGKC : LOFICFMMPPC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CIAOHJLMGKC(Transform IIHMKDNGOAA, bool ECPOKAPOICN)
		: base(IIHMKDNGOAA, ECPOKAPOICN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}
}
