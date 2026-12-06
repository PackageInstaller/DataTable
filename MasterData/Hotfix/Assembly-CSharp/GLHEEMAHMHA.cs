using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLHEEMAHMHA
{
	[CompilerGenerated]
	private sealed class CKLPFCNNKOA
	{
		public Action<int> onClickTab;

		public GLHEEMAHMHA _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			onClickTab?.Invoke(_003C_003E4__this.GBFDGLCHEBG);
		}

		public CKLPFCNNKOA()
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

	private Text DCLHIBHKHKB;

	private GFButton AAEGMFMCFME;

	private RectTransform HCCCMKBBEIF;

	public void LIECKMJFODD(bool HAGLNLAFGNA)
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void LIFGEAPPCNK(bool HAGLNLAFGNA)
	{
		AAEGMFMCFME.interactable = HAGLNLAFGNA;
	}

	public void PKBKGFGNFBL(string GJIIOODDIFH, Action<int> BMFCNNGCNIO, int LMOJOLOLOCJ)
	{
		CKLPFCNNKOA CS_0024_003C_003E8__locals4 = new CKLPFCNNKOA();
		CS_0024_003C_003E8__locals4.onClickTab = BMFCNNGCNIO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		GBFDGLCHEBG = LMOJOLOLOCJ;
		DCLHIBHKHKB.text = GJIIOODDIFH;
		AAEGMFMCFME.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals4.onClickTab?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this.GBFDGLCHEBG);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AAEGMFMCFME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomResLeftItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public GLHEEMAHMHA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
