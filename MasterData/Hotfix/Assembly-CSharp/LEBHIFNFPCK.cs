using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEBHIFNFPCK
{
	[CompilerGenerated]
	private sealed class KAIKBLIOMMK
	{
		public Action<FNIEOLIBBKI> callback;

		public FNIEOLIBBKI avatarType;

		internal void IONALCKIEOG(GameObject go)
		{
			callback?.Invoke(avatarType);
		}

		public KAIKBLIOMMK()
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

	public FNIEOLIBBKI CJJHEKHEBLB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public LEBHIFNFPCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GPKHFHEANKG(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MKHOMKGKKHK(bool CGHGLMCGGEN)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(CGHGLMCGGEN);
	}

	public void PKBKGFGNFBL(FNIEOLIBBKI GFHNAHCPKBN, Action<FNIEOLIBBKI> JJKNCOLEFOO = null)
	{
		KAIKBLIOMMK CS_0024_003C_003E8__locals7 = new KAIKBLIOMMK();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals7.avatarType = GFHNAHCPKBN;
		CJJHEKHEBLB = CS_0024_003C_003E8__locals7.avatarType;
		string text = "";
		if (CS_0024_003C_003E8__locals7.avatarType == FNIEOLIBBKI.SimulateGun)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(801905);
		}
		else if (CS_0024_003C_003E8__locals7.avatarType == FNIEOLIBBKI.ChangeClothes)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(803002);
		}
		DCLHIBHKHKB.text = text;
		MKHOMKGKKHK(CGHGLMCGGEN: false);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke(CS_0024_003C_003E8__locals7.avatarType);
		});
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
