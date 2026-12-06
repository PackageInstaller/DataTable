using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIEGNPNOLHM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IEHFCBKLMGL;

	private RectTransform HCCCMKBBEIF;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IEHFCBKLMGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrRecommendItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public GIEGNPNOLHM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public void LNOLELKHBPE(ButtonEventTriggerListener.KLCLKGNOJHB MKDIJGDAPFM)
	{
		MHCKECCEIAH.DCCGIKDBLPO(IEHFCBKLMGL).onClick = MKDIJGDAPFM;
	}
}
