using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMPGGNDGGME
{
	[CompilerGenerated]
	private sealed class OOCDCPLFMBM
	{
		public Action<uint, Transform> onClick;

		public uint coinId;

		public BMPGGNDGGME _003C_003E4__this;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(coinId, _003C_003E4__this.KHFNHKIBFEF.transform);
		}

		public OOCDCPLFMBM()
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
	private uint JKJOBNKEIIJ__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton KHFNHKIBFEF;

	private Image GCLAMIDCKEG;

	private Text JHCIEFBJLGH;

	private RectTransform BAJKKGEFGKG;

	private Text IIOKDAPPOEH;

	public uint EKIIACNJKHG
	{
		[CompilerGenerated]
		get
		{
			return JKJOBNKEIIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKJOBNKEIIJ__BackingField = value;
		}
	}

	public BMPGGNDGGME(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PLCJHPDECLE(int LNMBPJHDCHD)
	{
		if (IIOKDAPPOEH != null)
		{
			IIOKDAPPOEH.text = "+" + LNMBPJHDCHD;
		}
		BAJKKGEFGKG.EJIOKCJNFOL(JMIBAFKJDJF: true);
	}

	public void CCABMKCOLBF()
	{
		BAJKKGEFGKG.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KHFNHKIBFEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JHCIEFBJLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNum");
		BAJKKGEFGKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IncreaseTips");
		IIOKDAPPOEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IncreaseNum");
	}

	public void PKBKGFGNFBL(uint LJLDMCJFLKF, int CCFNJIAIHMB, Action<uint, Transform> FAPMMFAGJFE)
	{
		OOCDCPLFMBM CS_0024_003C_003E8__locals8 = new OOCDCPLFMBM();
		CS_0024_003C_003E8__locals8.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals8.coinId = LJLDMCJFLKF;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		EKIIACNJKHG = CS_0024_003C_003E8__locals8.coinId;
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(CS_0024_003C_003E8__locals8.coinId));
		BFIMKEGFBBE(CCFNJIAIHMB);
		CCABMKCOLBF();
		if (!(KHFNHKIBFEF == null))
		{
			MHCKECCEIAH.DCCGIKDBLPO(KHFNHKIBFEF).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals8.onClick?.Invoke(CS_0024_003C_003E8__locals8.coinId, CS_0024_003C_003E8__locals8._003C_003E4__this.KHFNHKIBFEF.transform);
			};
		}
	}

	public void BFIMKEGFBBE(int CCFNJIAIHMB)
	{
		if (JHCIEFBJLGH != null)
		{
			JHCIEFBJLGH.text = CCFNJIAIHMB.ToString();
		}
	}
}
