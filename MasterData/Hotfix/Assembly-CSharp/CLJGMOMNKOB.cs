using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLJGMOMNKOB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Component MDPHBEDHNFI;

	private GFButton GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private GFButton JDLNOFKHOFC;

	private Button EKLHLCICAGO;

	private Button LDCNPBDAFHA;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDLNOFKHOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GiveUp");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Refresh");
	}

	public CLJGMOMNKOB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
