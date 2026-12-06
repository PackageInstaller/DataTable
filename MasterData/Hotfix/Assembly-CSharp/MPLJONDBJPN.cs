using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPLJONDBJPN
{
	public class FNOJNLNEGFK
	{
		public string JGOFGBGIEGH;

		public string IDBHMFEEAAF;

		public int JGHOMMNALCB;

		public Action<int> LFOBCGNGCPB;

		public FNOJNLNEGFK()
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

	[CompilerGenerated]
	private sealed class DPKOFAINACP
	{
		public Action<MPLJONDBJPN> onClickItem;

		public MPLJONDBJPN _003C_003E4__this;

		public FNOJNLNEGFK setItemData;

		internal void IONALCKIEOG()
		{
			onClickItem?.Invoke(_003C_003E4__this);
			setItemData.LFOBCGNGCPB?.Invoke(setItemData.JGHOMMNALCB);
		}

		public DPKOFAINACP()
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

	private int GBFDGLCHEBG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text POLLHGLNHMB;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	public int JGHOMMNALCB => GBFDGLCHEBG;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(FNOJNLNEGFK OPPOFDHLEAK, Action<MPLJONDBJPN> LFPKAMKDNLC)
	{
		DPKOFAINACP CS_0024_003C_003E8__locals10 = new DPKOFAINACP();
		CS_0024_003C_003E8__locals10.onClickItem = LFPKAMKDNLC;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.setItemData = OPPOFDHLEAK;
		POLLHGLNHMB.text = CS_0024_003C_003E8__locals10.setItemData.JGOFGBGIEGH;
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals10.setItemData.IDBHMFEEAAF;
		GBFDGLCHEBG = CS_0024_003C_003E8__locals10.setItemData.JGHOMMNALCB;
		FFMKONOGMHJ.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals10.onClickItem?.Invoke(CS_0024_003C_003E8__locals10._003C_003E4__this);
			CS_0024_003C_003E8__locals10.setItemData.LFOBCGNGCPB?.Invoke(CS_0024_003C_003E8__locals10.setItemData.JGHOMMNALCB);
		});
	}

	public void GHFBIPNAGJM(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public MPLJONDBJPN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
