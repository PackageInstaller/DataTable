using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NICOPDCKAGF
{
	[CompilerGenerated]
	private sealed class HMGLGEHLFJK
	{
		public FAKAOGGEFPN user;

		public HMGLGEHLFJK()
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

		internal void IONALCKIEOG()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(user);
		}
	}

	private OLDEEANKNNL INBPDFMKKHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KHGHOLHKKCM;

	private ScrollListChild NPOKMAKLLFI;

	private Text JDHONFBEKIM;

	private Image FFDOOFADBAL;

	private Text EJOAKGLBFIL;

	private Text OCDDFDJGLAI;

	private Image NALGFEGIOJM;

	private Text MJMIPKLNPOA;

	public NICOPDCKAGF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		FFDOOFADBAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorBg");
		EJOAKGLBFIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Job");
		OCDDFDJGLAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Area");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
	}

	public void GCOIBHGFMOC()
	{
		INBPDFMKKHA?.MHEEICBDOEE();
		INBPDFMKKHA = null;
	}

	public void PKBKGFGNFBL(NBCLEJGIAPP DMLAAAJAFLL)
	{
		HMGLGEHLFJK CS_0024_003C_003E8__locals7 = new HMGLGEHLFJK();
		CS_0024_003C_003E8__locals7.user = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(DMLAAAJAFLL.JBGLLFEKJMH.MDOEPDEILIN);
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
		EJOAKGLBFIL.IADCEMBKBHK(dataById?.BFMLOLHOLPC?.EFBNCCHMFCE ?? "");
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
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DMLAAAJAFLL.CFAGEAGKLIM.KBHCBAHHAOO);
		OCDDFDJGLAI.IADCEMBKBHK(dateTime.ToString("yyyy/MM/dd HH:mm:ss"));
		int lLHOLOLDGHL = EFBEMALADAI.PPLMNKKBOBJ(DMLAAAJAFLL.CFAGEAGKLIM.IFAGJBMDIEC, DMLAAAJAFLL.CFAGEAGKLIM.LKMLHPECNHI);
		NALGFEGIOJM.NOKAKOLECDM(BJMENJHCOMK.GIOCNLPHDAA(lLHOLOLDGHL));
		MJMIPKLNPOA.IADCEMBKBHK(DMLAAAJAFLL.CFAGEAGKLIM.LKMLHPECNHI.ToString());
	}
}
