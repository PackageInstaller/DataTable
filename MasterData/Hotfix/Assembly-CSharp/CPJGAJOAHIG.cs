using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPJGAJOAHIG
{
	[CompilerGenerated]
	private sealed class GKFHPPALDAA
	{
		public Action<int> onClickCallback;

		public int tabIndex;

		internal void PIKCDPOFPPM(GameObject go)
		{
			onClickCallback.OIGDDKFNLFK(tabIndex);
		}

		public GKFHPPALDAA()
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
	private bool IHOJKLBLJML__BackingField;

	private GlobalTab LALOIALOBAN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private GFButton NILJJOGEGOD;

	private RectTransform HDNOCBKKKCH;

	private Animator OAAMMLGBMBH;

	private RectTransform NGAHDLCHJLE;

	private GFButton GAMOAANHCFP;

	private RectTransform CEACJAMMAJJ;

	private Text MDPHBEDHNFI;

	public bool CJDBGAAANPA
	{
		[CompilerGenerated]
		get
		{
			return IHOJKLBLJML__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHOJKLBLJML__BackingField = value;
		}
	}

	public void LINKDLNDCCP(int OFIODIIEEBC, string FGEANDDHBBM, Action<int> DALNIJFAHFB)
	{
		GKFHPPALDAA CS_0024_003C_003E8__locals4 = new GKFHPPALDAA();
		CS_0024_003C_003E8__locals4.onClickCallback = DALNIJFAHFB;
		CS_0024_003C_003E8__locals4.tabIndex = OFIODIIEEBC;
		MDPHBEDHNFI.text = FGEANDDHBBM;
		GAMOAANHCFP.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickCallback.OIGDDKFNLFK(CS_0024_003C_003E8__locals4.tabIndex);
		});
	}

	public CPJGAJOAHIG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		if (HDNOCBKKKCH != null)
		{
			UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JOKMLKMJMFD);
		}
	}

	public void OHCIPMJEGKO(bool MDILLKKOJDO)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(MDILLKKOJDO);
	}

	public void LDHOJBIGGDF(GlobalTab GDLKJFPIGPK)
	{
		LALOIALOBAN = GDLKJFPIGPK;
	}

	public void MHEEICBDOEE()
	{
		LALOIALOBAN = null;
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		GAMOAANHCFP.interactable = !GFDABLKFBKG;
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return LALOIALOBAN;
	}

	public void ILNKJDLPCLL(bool INKLLJLDMCA)
	{
		CJDBGAAANPA = INKLLJLDMCA;
		NGAHDLCHJLE.gameObject.JMHGAPHAOEO(INKLLJLDMCA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OAAMMLGBMBH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterRecordTopItemV2");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		GAMOAANHCFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tab");
		CEACJAMMAJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockIcon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}
}
