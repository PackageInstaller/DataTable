using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJLJILONIPI
{
	[CompilerGenerated]
	private sealed class EFMABCNAPJD
	{
		public Action<int> onClickCallback;

		public int tabIndex;

		internal void PIKCDPOFPPM(GameObject go)
		{
			onClickCallback.OIGDDKFNLFK(tabIndex);
		}

		public EFMABCNAPJD()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton AKIEJHMGMNG;

	private Text DCLHIBHKHKB;

	private RectTransform HCCCMKBBEIF;

	private Animator JLCHHEBJILJ;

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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AKIEJHMGMNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DormArchivesCenterTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		JLCHHEBJILJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DormArchivesCenterTabItem");
	}

	public void OHCIPMJEGKO(bool MDILLKKOJDO)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(MDILLKKOJDO);
	}

	public EJLJILONIPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OHCIPMJEGKO(MDILLKKOJDO: false);
	}

	public void LINKDLNDCCP(int OFIODIIEEBC, string FGEANDDHBBM, Action<int> DALNIJFAHFB)
	{
		EFMABCNAPJD CS_0024_003C_003E8__locals4 = new EFMABCNAPJD();
		CS_0024_003C_003E8__locals4.onClickCallback = DALNIJFAHFB;
		CS_0024_003C_003E8__locals4.tabIndex = OFIODIIEEBC;
		DCLHIBHKHKB.text = FGEANDDHBBM;
		AKIEJHMGMNG.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickCallback.OIGDDKFNLFK(CS_0024_003C_003E8__locals4.tabIndex);
		});
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		AKIEJHMGMNG.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
