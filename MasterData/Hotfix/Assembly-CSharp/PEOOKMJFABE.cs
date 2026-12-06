using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class PEOOKMJFABE
{
	private readonly Transform JKGCGJEILDL;

	private readonly Text CANLNAKPCAN;

	private readonly Text CDIDOLGIGED;

	public PEOOKMJFABE(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		CANLNAKPCAN = luaBindingNew?.GMBACJEEACH<Text>("mText_Name");
		CDIDOLGIGED = luaBindingNew?.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(PCLOBKKPDMP MBGNAOPMGKG)
	{
		if (!(JKGCGJEILDL == null) && MBGNAOPMGKG != null)
		{
			JKGCGJEILDL.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (CANLNAKPCAN != null)
			{
				CANLNAKPCAN.text = MBGNAOPMGKG.BHPCKKBDJKE ?? string.Empty;
			}
			if (CDIDOLGIGED != null)
			{
				CDIDOLGIGED.text = MBGNAOPMGKG.KCPECHFCGDA ?? "--";
			}
		}
	}
}
