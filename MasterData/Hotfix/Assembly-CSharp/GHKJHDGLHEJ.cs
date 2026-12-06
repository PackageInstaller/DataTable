using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHKJHDGLHEJ
{
	[CompilerGenerated]
	private sealed class OMFCBJHKOHO
	{
		public Action callback;

		internal void NICCGDLNHCD()
		{
			callback?.Invoke();
		}

		public OMFCBJHKOHO()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FGLDNDLBIAI;

	public void JAKDCOHMPND(string EFAOABPGIJN)
	{
		if (null != DCLHIBHKHKB)
		{
			DCLHIBHKHKB.text = EFAOABPGIJN;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FGLDNDLBIAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomMainInfoItem");
	}

	public void EKDCJGBHGNM(string EFAOABPGIJN, Action JJKNCOLEFOO)
	{
		OMFCBJHKOHO CS_0024_003C_003E8__locals2 = new OMFCBJHKOHO();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		if (null != DCLHIBHKHKB)
		{
			DCLHIBHKHKB.text = EFAOABPGIJN;
		}
		FGLDNDLBIAI.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	public GHKJHDGLHEJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
