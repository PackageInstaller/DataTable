using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEOICPGHJIG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private UIRichText BENCIODCELI;

	private Component MBONKMDDAOK;

	private GFButton FFMKONOGMHJ;

	private RectTransform BLDJJFDKDJN;

	private Image CKGMOEGALKN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Describe");
		MBONKMDDAOK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Chip");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
	}

	public void MHEEICBDOEE()
	{
	}

	public JEOICPGHJIG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
