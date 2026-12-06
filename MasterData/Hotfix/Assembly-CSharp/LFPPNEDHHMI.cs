using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LFPPNEDHHMI
{
	[CompilerGenerated]
	private sealed class EHBOPCJCGMJ
	{
		public Action<LFPPNEDHHMI> onClick;

		public LFPPNEDHHMI _003C_003E4__this;

		internal void BJMLBENHHKF(GameObject o)
		{
			onClick?.Invoke(_003C_003E4__this);
			_003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		}

		public EHBOPCJCGMJ()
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

	public GDFEHAAFFIP HHJBEPNMICG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform CMKLGAFEKJI;

	private RectTransform ENMINDNPMPG;

	private Image MCLCEDOAKLC;

	private RectTransform GHKALPAAAAH;

	private RectTransform MEMFEGDEDOG;

	private RectTransform HDNOCBKKKCH;

	public LFPPNEDHHMI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		FFMKONOGMHJ.interactable = !BBIDFCCAKMM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		MCLCEDOAKLC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_State");
		GHKALPAAAAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Loop");
		MEMFEGDEDOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeLimit_1");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JNPFJAPAJIL(GDFEHAAFFIP JKEBBKJMGHG, Action<LFPPNEDHHMI> FAPMMFAGJFE = null)
	{
		EHBOPCJCGMJ CS_0024_003C_003E8__locals5 = new EHBOPCJCGMJ();
		CS_0024_003C_003E8__locals5.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		HHJBEPNMICG = JKEBBKJMGHG;
		BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(JKEBBKJMGHG.HNOBDDMAMNP.LOFOELMBDBM);
		MEMFEGDEDOG.KJKHOEOBEPE(JLDANEKNAAH: false);
		GHKALPAAAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MCLCEDOAKLC.KJKHOEOBEPE(JLDANEKNAAH: false);
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH.parent, DIMDDAKHCEB.AFPGKDHOLML(HHJBEPNMICG.BJHIGAPDGBP));
		Sprite sprite = GDFEHAAFFIP.AECBCEFGCJB(JKEBBKJMGHG);
		if (sprite != null)
		{
			MCLCEDOAKLC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MCLCEDOAKLC.sprite = sprite;
		}
		else
		{
			MCLCEDOAKLC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5.onClick?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
			CS_0024_003C_003E8__locals5._003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		};
	}
}
