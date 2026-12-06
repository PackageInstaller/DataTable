using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNOJGNPJDFA
{
	[CompilerGenerated]
	private sealed class DKMAJDLMAGM
	{
		public Action<int, KNOJGNPJDFA> action;

		public int index;

		public KNOJGNPJDFA _003C_003E4__this;

		internal void ONHKFFLFHLF()
		{
			action?.Invoke(index, _003C_003E4__this);
		}

		public DKMAJDLMAGM()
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

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private RectTransform MHNJAKMHHGE;

	public void GHFBIPNAGJM(bool HAGLNLAFGNA)
	{
		FFMKONOGMHJ.interactable = HAGLNLAFGNA;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		MHNJAKMHHGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish");
	}

	public KNOJGNPJDFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CBIKBHAMGII(int JFDBEBMJNEE, bool CEDIIINDDMP, Action<int, KNOJGNPJDFA> EKKHGACDHMG)
	{
		DKMAJDLMAGM CS_0024_003C_003E8__locals7 = new DKMAJDLMAGM();
		CS_0024_003C_003E8__locals7.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		ALECGJNLLNK.text = CS_0024_003C_003E8__locals7.index.ToString("D2");
		FFMKONOGMHJ.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals7.action?.Invoke(CS_0024_003C_003E8__locals7.index, CS_0024_003C_003E8__locals7._003C_003E4__this);
		});
		MHNJAKMHHGE.KJKHOEOBEPE(CEDIIINDDMP);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
