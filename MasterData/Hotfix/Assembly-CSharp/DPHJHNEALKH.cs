using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPHJHNEALKH
{
	[CompilerGenerated]
	private sealed class ECMINICIGCE
	{
		public Action onClick;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.OIGDDKFNLFK();
		}

		public ECMINICIGCE()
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

	private HOLDFJCGOMP MCEGGJKLJOE;

	public Transform IIOABMACGMK;

	protected LuaBindingNew EBPOFLJGDIC;

	protected Text DCLHIBHKHKB;

	protected RectTransform GKDDENBLEGI;

	protected Image CKGMOEGALKN;

	protected GFButton BHMBNPHKLKN;

	protected RectTransform HDNOCBKKKCH;

	public void PKBKGFGNFBL(HOLDFJCGOMP IBNPHOPHKLC, uint LDEIFJGBJKL, Action FAPMMFAGJFE)
	{
		ECMINICIGCE CS_0024_003C_003E8__locals2 = new ECMINICIGCE();
		CS_0024_003C_003E8__locals2.onClick = FAPMMFAGJFE;
		MCEGGJKLJOE = IBNPHOPHKLC;
		GHKPLONLHHN gHKPLONLHHN = IBNPHOPHKLC.EDAPDGLIPPA(LDEIFJGBJKL);
		if (gHKPLONLHHN != null)
		{
			DCLHIBHKHKB.text = gHKPLONLHHN.LFHANFJHLEF.EFBNCCHMFCE;
			Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(IBNPHOPHKLC.EDAPDGLIPPA(LDEIFJGBJKL).KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
			GKDDENBLEGI.KJKHOEOBEPE(AKDGLKNCPEE >= CKOJMDAONBB);
			CKGMOEGALKN.sprite = APCFNMEIDEM.LACOLGMKKAJ(gHKPLONLHHN.OFLDBBDCFCC);
			BHMBNPHKLKN.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals2.onClick?.OIGDDKFNLFK();
			});
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool HJAADDBHFJK)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(HJAADDBHFJK);
	}

	public void AEODKCAPBCM(bool NMBFAHLNFFF)
	{
		BHMBNPHKLKN.interactable = NMBFAHLNFFF;
	}

	public void MHEEICBDOEE()
	{
	}

	public DPHJHNEALKH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
