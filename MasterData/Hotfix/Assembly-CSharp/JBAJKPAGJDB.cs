using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class JBAJKPAGJDB
{
	[CompilerGenerated]
	private sealed class DGLDOMNCPLH
	{
		public Action<uint, LCBANOFJPJE, RectTransform> onClick;

		public LEANIKHENJN data;

		public JBAJKPAGJDB _003C_003E4__this;

		public uint needStar;

		internal void IONALCKIEOG(uint itemId)
		{
			onClick(itemId, data.MHKODMDMAPH, _003C_003E4__this.JKGCGJEILDL as RectTransform);
		}

		internal void AHJGIHDPLNG()
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028037, needStar));
		}

		public DGLDOMNCPLH()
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

	private readonly Transform JKGCGJEILDL;

	private readonly DBOBBPFKBFN AJEIKDPGGEK;

	private readonly GFButton GKALHOKINIG;

	private readonly RectTransform IKDCKHKFJJH;

	private readonly Image IFPDPCEGCJM;

	private uint PJKJJMPGAJL;

	public uint HFECNFHCGGM => PJKJJMPGAJL;

	public void PKBKGFGNFBL(uint EICKOKPLAJM, LEANIKHENJN DMLAAAJAFLL, Action<uint, LCBANOFJPJE, RectTransform> FAPMMFAGJFE)
	{
		DGLDOMNCPLH CS_0024_003C_003E8__locals16 = new DGLDOMNCPLH();
		CS_0024_003C_003E8__locals16.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals16.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		GFButton gKALHOKINIG = GKALHOKINIG;
		if ((object)gKALHOKINIG != null)
		{
			gKALHOKINIG.ABKMCKCGHPF(null);
		}
		PJKJJMPGAJL = (CS_0024_003C_003E8__locals16.data.FNLGCMJABCJ ? CS_0024_003C_003E8__locals16.data.ABIBHIOHHEL : 0u);
		if (PJKJJMPGAJL == 0)
		{
			AJEIKDPGGEK.PKBKGFGNFBL(0u);
			AJEIKDPGGEK.DBFJPDMOJFB((int)CS_0024_003C_003E8__locals16.data.MHKODMDMAPH, EICKOKPLAJM);
		}
		else
		{
			AJEIKDPGGEK.DBFJPDMOJFB((int)CS_0024_003C_003E8__locals16.data.MHKODMDMAPH, EICKOKPLAJM);
			AJEIKDPGGEK.PKBKGFGNFBL(PJKJJMPGAJL, (CS_0024_003C_003E8__locals16.onClick != null) ? ((Action<uint>)((uint itemId) =>
			{
				CS_0024_003C_003E8__locals16.onClick(itemId, CS_0024_003C_003E8__locals16.data.MHKODMDMAPH, CS_0024_003C_003E8__locals16._003C_003E4__this.JKGCGJEILDL as RectTransform);
			})) : null);
		}
		MHJIIPMGNOD.LMPKJCMNIEN(EICKOKPLAJM, (int)CS_0024_003C_003E8__locals16.data.MHKODMDMAPH, out CS_0024_003C_003E8__locals16.needStar);
		AJEIKDPGGEK.ILNKJDLPCLL(!CS_0024_003C_003E8__locals16.data.FNLGCMJABCJ, () =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028037, CS_0024_003C_003E8__locals16.needStar));
		});
		IFPDPCEGCJM?.KJKHOEOBEPE(CS_0024_003C_003E8__locals16.data.FNLGCMJABCJ);
	}

	public void MHEEICBDOEE()
	{
		GFButton gKALHOKINIG = GKALHOKINIG;
		if ((object)gKALHOKINIG != null)
		{
			gKALHOKINIG.ABKMCKCGHPF(null);
		}
		if (GKALHOKINIG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GKALHOKINIG).onClick = null;
		}
		AJEIKDPGGEK.MHEEICBDOEE();
		PJKJJMPGAJL = 0u;
		RectTransform iKDCKHKFJJH = IKDCKHKFJJH;
		if ((object)iKDCKHKFJJH != null)
		{
			iKDCKHKFJJH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public JBAJKPAGJDB(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		AJEIKDPGGEK = new DBOBBPFKBFN(IIHMKDNGOAA);
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		GKALHOKINIG = luaBindingNew?.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		IKDCKHKFJJH = luaBindingNew?.GMBACJEEACH<RectTransform>("mTrans_Select");
		IFPDPCEGCJM = luaBindingNew?.GMBACJEEACH<Image>("mImg_None");
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		IKDCKHKFJJH?.KJKHOEOBEPE(AEGBDPPNNHC && PJKJJMPGAJL != 0);
	}
}
