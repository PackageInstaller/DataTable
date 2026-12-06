using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKHMDGMFJMB
{
	[CompilerGenerated]
	private sealed class GAINONLAJLF
	{
		public FAKAOGGEFPN user;

		internal void IONALCKIEOG()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(user);
		}

		public GAINONLAJLF()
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

	private OLDEEANKNNL INBPDFMKKHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KCDGAIEEALN;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private ScrollListChild NPOKMAKLLFI;

	private Image FFDOOFADBAL;

	public LKHMDGMFJMB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		FFDOOFADBAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorBg");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(FAKAOGGEFPN OOOGHJHIOOK)
	{
		GAINONLAJLF CS_0024_003C_003E8__locals7 = new GAINONLAJLF();
		CS_0024_003C_003E8__locals7.user = OOOGHJHIOOK;
		if (INBPDFMKKHA == null)
		{
			INBPDFMKKHA = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		}
		INBPDFMKKHA.HGLGGKOKINM(CS_0024_003C_003E8__locals7.user.EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID());
		INBPDFMKKHA.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.user);
		INBPDFMKKHA.NHICJPKDHFC(() =>
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals7.user);
		});
		KHGHOLHKKCM.IADCEMBKBHK(CS_0024_003C_003E8__locals7.user.MOLMKCBPIAH);
		JDHONFBEKIM.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(80057, CS_0024_003C_003E8__locals7.user.CBLHHMLLKCE));
		KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(CS_0024_003C_003E8__locals7.user.EEKPIJAHOFK);
		CGACJINAGBD dataById = LKPKEOCIFAI.GEODLGPNOHM.GetDataById((uint)(kFJCEKBMONE?.AHPPPHNPKEJ ?? LIPACBGJBON.JobNone));
		KCDGAIEEALN.IADCEMBKBHK(dataById?.BFMLOLHOLPC?.EFBNCCHMFCE ?? "");
		switch (kFJCEKBMONE?.AHPPPHNPKEJ)
		{
		case LIPACBGJBON.JobLeader:
			FFDOOFADBAL.color = OGHFECDKBND.CMJAPAJLDLC;
			break;
		case LIPACBGJBON.JobManager:
			FFDOOFADBAL.color = OGHFECDKBND.HMENDGEDJOH;
			break;
		default:
			FFDOOFADBAL.color = OGHFECDKBND.OPMBDFODFDH;
			break;
		}
	}

	public void MHEEICBDOEE()
	{
		INBPDFMKKHA?.MHEEICBDOEE();
		INBPDFMKKHA = null;
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
