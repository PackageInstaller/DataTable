using UnityEngine;
using XLua.LuaUiBind;

public class OFIEJEIAOFI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform AKAPCBHCGEO;

	private RectTransform EAKMIDEBFMN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AKAPCBHCGEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnSelect");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
	}

	public OFIEJEIAOFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		EAKMIDEBFMN.KJKHOEOBEPE(JGOFOKFGDKI);
		AKAPCBHCGEO.KJKHOEOBEPE(!JGOFOKFGDKI);
	}
}
