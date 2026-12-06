using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class EJDACJPAMML
{
	[CompilerGenerated]
	private sealed class LIKPLHEIBOM
	{
		public Action clickCallback;

		internal void IONALCKIEOG()
		{
			clickCallback();
		}

		public LIKPLHEIBOM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private UnityAction IDJEEPIACBN;

	private readonly Transform JKGCGJEILDL;

	private readonly GFButton GKALHOKINIG;

	private readonly Text CANLNAKPCAN;

	private readonly Image OJGHHCGOMCF;

	private readonly RectTransform MCCBKPIIIJO;

	public EJDACJPAMML(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		GKALHOKINIG = luaBindingNew?.GMBACJEEACH<GFButton>("mBtn_Interactive");
		CANLNAKPCAN = luaBindingNew?.GMBACJEEACH<Text>("mText_Name");
		OJGHHCGOMCF = luaBindingNew?.GMBACJEEACH<Image>("mImg_Icon");
		MCCBKPIIIJO = luaBindingNew?.GMBACJEEACH<RectTransform>("mTrans_Key");
	}

	public void PKBKGFGNFBL(string CDDHFHBBCMD, Sprite HJANMMINPGN, Action OBCBPFPFOEO)
	{
		LIKPLHEIBOM CS_0024_003C_003E8__locals3 = new LIKPLHEIBOM();
		CS_0024_003C_003E8__locals3.clickCallback = OBCBPFPFOEO;
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.text = CDDHFHBBCMD ?? string.Empty;
		}
		if (OJGHHCGOMCF != null)
		{
			OJGHHCGOMCF.sprite = HJANMMINPGN;
			OJGHHCGOMCF.color = Color.white;
			OJGHHCGOMCF.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
		RectTransform mCCBKPIIIJO = MCCBKPIIIJO;
		if ((object)mCCBKPIIIJO != null)
		{
			mCCBKPIIIJO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		if (!(GKALHOKINIG != null))
		{
			return;
		}
		MHEEICBDOEE();
		if (CS_0024_003C_003E8__locals3.clickCallback != null)
		{
			IDJEEPIACBN = () =>
			{
				CS_0024_003C_003E8__locals3.clickCallback();
			};
			GKALHOKINIG.onClick.AddListener(IDJEEPIACBN);
		}
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IDJEEPIACBN != null)
		{
			GKALHOKINIG?.onClick.RemoveListener(IDJEEPIACBN);
		}
		IDJEEPIACBN = null;
	}
}
