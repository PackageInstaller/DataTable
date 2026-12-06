using UnityEngine;
using XLua.LuaUiBind;

public class LJALEHOJJMN
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public LJALEHOJJMN(Transform IIHMKDNGOAA)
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

	public void MHEEICBDOEE()
	{
	}
}
