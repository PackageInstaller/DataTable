using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPMJOEBOMPE
{
	public GFButton FHBMLPBCDAH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HOHMFLLFMPA;

	private RectTransform HDNOCBKKKCH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HOHMFLLFMPA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafePutArrowItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void MOHBELIKALD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public PPMJOEBOMPE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FHBMLPBCDAH = HOHMFLLFMPA;
	}
}
