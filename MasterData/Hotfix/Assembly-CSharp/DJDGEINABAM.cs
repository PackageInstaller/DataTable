using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJDGEINABAM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton ANKMANNBNFD;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private Image GCLAMIDCKEG;

	protected GFButton CMKFLNLEABM => ANKMANNBNFD;

	protected Text MJLOJFKOEED => DCLHIBHKHKB;

	protected Image JBELKOJLNIH => GCLAMIDCKEG;

	protected Transform HILDGJDMOAA => HDNOCBKKKCH;

	public DJDGEINABAM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ANKMANNBNFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafeOperationsGuideTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
