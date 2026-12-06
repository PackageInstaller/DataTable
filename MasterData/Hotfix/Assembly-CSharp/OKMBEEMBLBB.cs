using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKMBEEMBLBB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private ScrollListChild PNKPEMJINNA;

	private GFButton FFMKONOGMHJ;

	public OKMBEEMBLBB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PNKPEMJINNA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProfessionalList");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void MHEEICBDOEE()
	{
	}
}
