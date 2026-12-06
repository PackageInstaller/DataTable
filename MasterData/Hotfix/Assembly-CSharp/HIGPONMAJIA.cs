using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIGPONMAJIA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HNCHJHBFGHA;

	private RectTransform HCCCMKBBEIF;

	private RectTransform KMGAHJNBELK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HNCHJHBFGHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrGuildItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KMGAHJNBELK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointRoot");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public HIGPONMAJIA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KMGAHJNBELK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void MHEEICBDOEE()
	{
	}

	public void LNOLELKHBPE(ButtonEventTriggerListener.KLCLKGNOJHB MKDIJGDAPFM)
	{
		MHCKECCEIAH.DCCGIKDBLPO(HNCHJHBFGHA).onClick = MKDIJGDAPFM;
	}

	public Transform IBJLGPDJCPN()
	{
		return KMGAHJNBELK;
	}
}
