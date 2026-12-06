using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJOPIJKLMON
{
	[CompilerGenerated]
	private sealed class CKMHENLKNLA
	{
		public Action<MMHMPMJMHHN> onCLick;

		public MMHMPMJMHHN cardData;

		public JJOPIJKLMON _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onCLick?.Invoke(cardData);
			_003C_003E4__this.NKKEJDKGIKJ(GFDABLKFBKG: true);
		}

		public CKMHENLKNLA()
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
	private sealed class JDOGPCKGLGG
	{
		public Action<MMHMPMJMHHN> action;

		public JJOPIJKLMON _003C_003E4__this;

		public JDOGPCKGLGG()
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

		internal void OJNOIAKLBJE(GameObject go)
		{
			action?.Invoke(_003C_003E4__this.NJGENGMECOO);
		}
	}

	public MMHMPMJMHHN NJGENGMECOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BDEFLDLHOBL;

	private RectTransform HECJIPHCEBE;

	private Image IIFOGNJODMD;

	private Image JKOJCJNILPM;

	private Image HJJFKAAPBBD;

	private RectTransform BIADDINIJDP;

	private RectTransform JPHAJKMDFAJ;

	private RectTransform MNIMDPJAEFF;

	private Text ALECGJNLLNK;

	public JJOPIJKLMON(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void BIAOPJMJOEO(Action<MMHMPMJMHHN> EKKHGACDHMG)
	{
		JDOGPCKGLGG CS_0024_003C_003E8__locals4 = new JDOGPCKGLGG();
		CS_0024_003C_003E8__locals4.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(BDEFLDLHOBL).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.action?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this.NJGENGMECOO);
		};
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BDEFLDLHOBL.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BDEFLDLHOBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChessGuideDetailsCardItem_W");
		HECJIPHCEBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpRedPoint");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		JKOJCJNILPM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PropsIcon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		JPHAJKMDFAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRedPoint");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void BGEOHDGJPOC()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		BDEFLDLHOBL.enabled = NMBFAHLNFFF;
	}

	public void PKBKGFGNFBL(MMHMPMJMHHN NJGENGMECOO, Action<MMHMPMJMHHN> HLMCOLGKFCD = null)
	{
		CKMHENLKNLA CS_0024_003C_003E8__locals12 = new CKMHENLKNLA();
		CS_0024_003C_003E8__locals12.onCLick = HLMCOLGKFCD;
		CS_0024_003C_003E8__locals12.cardData = NJGENGMECOO;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		this.NJGENGMECOO = CS_0024_003C_003E8__locals12.cardData;
		IIFOGNJODMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		JKOJCJNILPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (CS_0024_003C_003E8__locals12.cardData.PAPJDGEPNMB == 1)
		{
			IIFOGNJODMD.KJKHOEOBEPE(JLDANEKNAAH: true);
			IIFOGNJODMD.sprite = APCFNMEIDEM.HKAOKHNKAIE(CS_0024_003C_003E8__locals12.cardData.HJANMMINPGN);
		}
		else if (CS_0024_003C_003E8__locals12.cardData.PAPJDGEPNMB == 2)
		{
			JKOJCJNILPM.KJKHOEOBEPE(JLDANEKNAAH: true);
			JKOJCJNILPM.sprite = APCFNMEIDEM.HKAOKHNKAIE(CS_0024_003C_003E8__locals12.cardData.HJANMMINPGN);
		}
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)CS_0024_003C_003E8__locals12.cardData.LLHOLOLDGHL);
		MHCKECCEIAH.DCCGIKDBLPO(BDEFLDLHOBL).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals12.onCLick?.Invoke(CS_0024_003C_003E8__locals12.cardData);
			CS_0024_003C_003E8__locals12._003C_003E4__this.NKKEJDKGIKJ(GFDABLKFBKG: true);
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void CBHNBBGNINH(int INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		MNIMDPJAEFF.KJKHOEOBEPE(INBEPFFJIJG > 0);
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		BIADDINIJDP.KJKHOEOBEPE(OLNJLCGMCGL);
	}
}
