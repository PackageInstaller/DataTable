using UnityEngine;
using XLua.LuaUiBind;

public class INEJALCMBBA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EMNIJOIJAMK;

	private RectTransform JBFJONIBGJI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public INEJALCMBBA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EMNIJOIJAMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpActived");
		JBFJONIBGJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpUnActived");
	}

	public void MHEEICBDOEE()
	{
	}
}
