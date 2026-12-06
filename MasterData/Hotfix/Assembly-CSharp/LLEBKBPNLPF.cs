using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLEBKBPNLPF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton KHLJLAAKCNI;

	private RectTransform PONGOOGJECF;

	private ScrollListChild GNOFHLAEMOA;

	private RectTransform PFIMMIGAKMG;

	private RectTransform KJOFMFKOGPA;

	public ScrollListChild ECLBIJGOLOD()
	{
		return GNOFHLAEMOA;
	}

	public LLEBKBPNLPF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KJOFMFKOGPA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		PONGOOGJECF.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	public void MHEEICBDOEE()
	{
	}

	public void MHDODOIAKEJ()
	{
		foreach (Transform item in GNOFHLAEMOA.transform)
		{
			if (item.gameObject.activeSelf)
			{
				Object.Destroy(item.gameObject);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KHLJLAAKCNI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Discard");
		PONGOOGJECF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnDiscard");
		GNOFHLAEMOA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBtnList");
		PFIMMIGAKMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnFixed");
		KJOFMFKOGPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fixed");
	}
}
