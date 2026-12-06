using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOAHLABHACH
{
	[CompilerGenerated]
	private sealed class HGNJHNDADDE
	{
		public Action callback;

		public HOAHLABHACH _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			callback?.Invoke();
			_003C_003E4__this.GPPPBJDKKGC();
		}

		public HGNJHNDADDE()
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
	private NOIEPNFADMM DOAKMDMIKAH__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton PKGGHELKPNM;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild LHNMKBPDLMK;

	private RectTransform OJOGHOOAEBM;

	private RectTransform FLCJLKDFMEP;

	public NOIEPNFADMM COCHMNAMING
	{
		[CompilerGenerated]
		get
		{
			return DOAKMDMIKAH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DOAKMDMIKAH__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKGGHELKPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LHNMKBPDLMK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpIcon");
		OJOGHOOAEBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnActivate");
		FLCJLKDFMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activate");
	}

	private void GPPPBJDKKGC()
	{
		bool flag = false;
		bool flag2 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(COCHMNAMING.NONLFBHJEGI);
		uint num = (uint)HOMJKCMHFCE.OMFPOKKFHHO(COCHMNAMING.PKKACPLBJDE).FJOHFBDLKDH[0];
		bool flag3 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(num);
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(COCHMNAMING.PFGFLECNPJF);
		if ((flag2 & flag3) && bIEKJCNGBCH != null && bIEKJCNGBCH.ODIOMGCMBHK.DJJLILLNKDF == num)
		{
			flag = true;
		}
		OJOGHOOAEBM.KJKHOEOBEPE(!flag);
		FLCJLKDFMEP.KJKHOEOBEPE(flag);
	}

	public void NKKEJDKGIKJ(bool IDFFHLDMBCL)
	{
		PKGGHELKPNM.interactable = !IDFFHLDMBCL;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(NOIEPNFADMM MJJDLJOKAIP, Action JJKNCOLEFOO)
	{
		HGNJHNDADDE CS_0024_003C_003E8__locals4 = new HGNJHNDADDE();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		COCHMNAMING = MJJDLJOKAIP;
		DCLHIBHKHKB.text = MJJDLJOKAIP.JIKLFKMPINJ.EFBNCCHMFCE;
		PKGGHELKPNM.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke();
			CS_0024_003C_003E8__locals4._003C_003E4__this.GPPPBJDKKGC();
		});
	}

	public HOAHLABHACH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
