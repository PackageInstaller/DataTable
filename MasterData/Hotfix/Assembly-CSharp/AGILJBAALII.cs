using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGILJBAALII
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton CFPDMAAPMMA;

	private ScrollListChild LBMJELGEDIE;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool HJAADDBHFJK)
	{
		LBMJELGEDIE.KJKHOEOBEPE(HJAADDBHFJK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CFPDMAAPMMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComBtn2ItemV2");
		LBMJELGEDIE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_RedPoint");
	}

	public AGILJBAALII(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LBMJELGEDIE.JBJILGPFMHJ();
	}

	public void MHEEICBDOEE()
	{
		LBMJELGEDIE.PNIJEOPHBEE();
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		UIRedPointWatcher.FNHOIPPPNIL(LBMJELGEDIE.transform, JOKMLKMJMFD);
	}
}
