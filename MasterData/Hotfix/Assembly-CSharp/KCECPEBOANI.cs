using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCECPEBOANI
{
	[CompilerGenerated]
	private sealed class JMJAMJBPIIA
	{
		public KCECPEBOANI _003C_003E4__this;

		public Action<int, bool> onClickCallback;

		public int tabIndex;

		internal void FMHAGBNHNPI()
		{
			_003C_003E4__this.OHCIPMJEGKO(KGLHBNLBMMA: false);
			onClickCallback?.Invoke(tabIndex, arg2: true);
		}

		public JMJAMJBPIIA()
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

	private int OFIODIIEEBC;

	private Action<int> DALNIJFAHFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	public void MPCNKJNKGOL(int OFIODIIEEBC, Action<int, bool> DALNIJFAHFB)
	{
		JMJAMJBPIIA CS_0024_003C_003E8__locals7 = new JMJAMJBPIIA();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.onClickCallback = DALNIJFAHFB;
		CS_0024_003C_003E8__locals7.tabIndex = OFIODIIEEBC;
		this.OFIODIIEEBC = CS_0024_003C_003E8__locals7.tabIndex;
		FFMKONOGMHJ.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.OHCIPMJEGKO(KGLHBNLBMMA: false);
			CS_0024_003C_003E8__locals7.onClickCallback?.Invoke(CS_0024_003C_003E8__locals7.tabIndex, arg2: true);
		});
	}

	public KCECPEBOANI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MLOGMAKDOEA()
	{
		FFMKONOGMHJ.interactable = false;
	}

	public void IGHBHNGFACP()
	{
		FFMKONOGMHJ.interactable = true;
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public void OHCIPMJEGKO(bool KGLHBNLBMMA)
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		LDIMAGLOLCN.text = EFAOABPGIJN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}
}
