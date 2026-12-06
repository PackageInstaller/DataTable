using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDMOKKIIIOE
{
	[CompilerGenerated]
	private sealed class DMEFKHCHJLJ
	{
		public Action<FDMOKKIIIOE> onClickMainType;

		public FDMOKKIIIOE _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClickMainType?.Invoke(_003C_003E4__this);
		}

		public DMEFKHCHJLJ()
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
	private sealed class FMPJBGKDFFD
	{
		public Action<FDMOKKIIIOE> onClickMainType;

		public FDMOKKIIIOE _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClickMainType?.Invoke(_003C_003E4__this);
		}

		public FMPJBGKDFFD()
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

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton PKGGHELKPNM;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private Animator IEJHNPIKDGI;

	private RectTransform HCCCMKBBEIF;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NGAHDLCHJLE;

	private GFButton BHMBNPHKLKN;

	private GFButton NILJJOGEGOD;

	private RectTransform CPGCFLLBDBD;

	private Text LDIMAGLOLCN;

	private RectTransform DLABECIBKKA;

	private Image GCLAMIDCKEG;

	public FDMOKKIIIOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string DMLAAAJAFLL, Action<FDMOKKIIIOE> JFBFEILCMOF, int JFDBEBMJNEE)
	{
		FMPJBGKDFFD CS_0024_003C_003E8__locals4 = new FMPJBGKDFFD();
		CS_0024_003C_003E8__locals4.onClickMainType = JFBFEILCMOF;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DCLHIBHKHKB.text = DMLAAAJAFLL;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		CLGANFMOIKE();
		MHCKECCEIAH.DCCGIKDBLPO(PKGGHELKPNM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickMainType?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void CFKFBFGBCJP(string JJHIEGJDPCP)
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JJHIEGJDPCP);
	}

	public void PKBKGFGNFBL(IOFINNGBLAP DMLAAAJAFLL, Action<FDMOKKIIIOE> JFBFEILCMOF, int JFDBEBMJNEE)
	{
		DMEFKHCHJLJ CS_0024_003C_003E8__locals4 = new DMEFKHCHJLJ();
		CS_0024_003C_003E8__locals4.onClickMainType = JFBFEILCMOF;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.FKDOGBNBAPM);
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		CLGANFMOIKE();
		MHCKECCEIAH.DCCGIKDBLPO(PKGGHELKPNM).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickMainType?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void CLGANFMOIKE()
	{
		UIRedPointWatcher component = HDNOCBKKKCH.GetComponent<UIRedPointWatcher>();
		if (component != null)
		{
			component.BKAIBGKHOGG();
		}
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void GHFBIPNAGJM(bool LHAKAMMMCHM)
	{
		PKGGHELKPNM.interactable = LHAKAMMMCHM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PKGGHELKPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		IEJHNPIKDGI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_B");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
