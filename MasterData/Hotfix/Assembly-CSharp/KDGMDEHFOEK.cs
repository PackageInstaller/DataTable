using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDGMDEHFOEK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private LayoutElement GKNHJJAMIND;

	private RectTransform KEGAJKOINIM;

	public void HJELLJMHDDG(int HKBKMKOIBMD)
	{
		GKNHJJAMIND.flexibleWidth = HKBKMKOIBMD;
	}

	public void MHEEICBDOEE()
	{
	}

	public void OCJHPGDFPFE(bool BBIDFCCAKMM)
	{
		KEGAJKOINIM.KJKHOEOBEPE(BBIDFCCAKMM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GKNHJJAMIND = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_Content");
		KEGAJKOINIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectMark");
	}

	public KDGMDEHFOEK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
