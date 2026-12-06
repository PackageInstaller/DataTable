using UnityEngine;
using XLua.LuaUiBind;

public class GPBNCJOPLCL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform AKAPCBHCGEO;

	private RectTransform EAKMIDEBFMN;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AKAPCBHCGEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnSelect");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, bool JGOFOKFGDKI)
	{
		EAKMIDEBFMN.KJKHOEOBEPE(JGOFOKFGDKI);
		AKAPCBHCGEO.KJKHOEOBEPE(!JGOFOKFGDKI);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public GPBNCJOPLCL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
