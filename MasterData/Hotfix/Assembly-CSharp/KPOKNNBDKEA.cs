using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using XLua.LuaUiBind;

public class KPOKNNBDKEA
{
	private UIRichText BALPIFAECBK;

	public KPOKNNBDKEA(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = component.GMBACJEEACH<UIRichText>("mText_Des");
	}

	public void PKBKGFGNFBL(string BFMLOLHOLPC)
	{
		BALPIFAECBK.text = BFMLOLHOLPC;
	}
}
