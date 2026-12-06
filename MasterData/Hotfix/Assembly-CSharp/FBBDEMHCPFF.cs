using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBBDEMHCPFF
{
	[CompilerGenerated]
	private sealed class IGCHNLLAAIE
	{
		public FAKAOGGEFPN user;

		public JKEGHMGGLNJ endlessTowerInfo;

		internal void IONALCKIEOG()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(user, endlessTowerInfo);
		}

		public IGCHNLLAAIE()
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

	private OLDEEANKNNL KAPPPNFJGGM;

	private List<MaskableGraphic> DDFIMDELCPB = new List<MaskableGraphic>();

	private List<MaskableGraphic> BBINMNFNICE = new List<MaskableGraphic>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text MJMIPKLNPOA;

	private ScrollListChild NPOKMAKLLFI;

	private Image IBHCEFLAIKB;

	private Image FEJMBAECOIB;

	private Image OKKOGPIOIJM;

	private Image LAKLHAIELEM;

	private Image BDKOPHMGJDD;

	private Image IEKODENGMCM;

	private Image JGNCHPIHHLH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		IBHCEFLAIKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco1");
		FEJMBAECOIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco1_2");
		OKKOGPIOIJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco2");
		LAKLHAIELEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco3");
		BDKOPHMGJDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco5");
		IEKODENGMCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco6");
		JGNCHPIHHLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco7");
	}

	private void JPMGGLICMPB(List<MaskableGraphic> DDFIMDELCPB, int LLHOLOLDGHL)
	{
		Color color = LLHOLOLDGHL switch
		{
			1 => "ffeb61".AHNBGHIEPGF(), 
			2 => "9ae9ec".AHNBGHIEPGF(), 
			3 => "c7a37d".AHNBGHIEPGF(), 
			_ => "288d57".AHNBGHIEPGF(), 
		};
		foreach (MaskableGraphic item in DDFIMDELCPB)
		{
			item.color = new Color(color.r, color.g, color.b, item.color.a);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (KAPPPNFJGGM != null)
		{
			KAPPPNFJGGM.MHEEICBDOEE();
		}
	}

	public FBBDEMHCPFF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DDFIMDELCPB.Add(IBHCEFLAIKB);
		DDFIMDELCPB.Add(FEJMBAECOIB);
		DDFIMDELCPB.Add(OKKOGPIOIJM);
		DDFIMDELCPB.Add(LAKLHAIELEM);
		DDFIMDELCPB.Add(BDKOPHMGJDD);
		DDFIMDELCPB.Add(IEKODENGMCM);
		DDFIMDELCPB.Add(JGNCHPIHHLH);
		BBINMNFNICE.Add(ALECGJNLLNK);
	}

	private void PNEEPLALPDA(List<MaskableGraphic> DDFIMDELCPB, int LLHOLOLDGHL)
	{
		Color color = LLHOLOLDGHL switch
		{
			1 => "fffada".AHNBGHIEPGF(), 
			2 => "d7feff".AHNBGHIEPGF(), 
			3 => "dab996".AHNBGHIEPGF(), 
			_ => "58c38a".AHNBGHIEPGF(), 
		};
		foreach (MaskableGraphic item in DDFIMDELCPB)
		{
			item.color = new Color(color.r, color.g, color.b, item.color.a);
		}
	}

	public void PKBKGFGNFBL(uint JBMEBNKDADL, DEPHOBFOHLE MFOIFFNKLPH, int LLHOLOLDGHL)
	{
		ALECGJNLLNK.text = ((LLHOLOLDGHL > 0) ? LLHOLOLDGHL.ToString("D2") : HOMJKCMHFCE.OEFJKLGKDEC(530017));
		JPMGGLICMPB(DDFIMDELCPB, LLHOLOLDGHL);
		PNEEPLALPDA(BBINMNFNICE, LLHOLOLDGHL);
		if (MFOIFFNKLPH == null)
		{
			return;
		}
		MJMIPKLNPOA.text = MFOIFFNKLPH.OOPCDMFNNIE.ToString();
		if (MFOIFFNKLPH.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			if (KAPPPNFJGGM == null)
			{
				KAPPPNFJGGM = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
			}
			KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
			KAPPPNFJGGM.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
			DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
			return;
		}
		IGCHNLLAAIE CS_0024_003C_003E8__locals12 = new IGCHNLLAAIE();
		CS_0024_003C_003E8__locals12.user = null;
		CS_0024_003C_003E8__locals12.endlessTowerInfo = null;
		switch (JBMEBNKDADL)
		{
		case 0u:
		{
			RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(MFOIFFNKLPH.EEKPIJAHOFK);
			if (rolePublicCmdData != null)
			{
				CS_0024_003C_003E8__locals12.user = rolePublicCmdData.OJMMBKNFBDC;
				CS_0024_003C_003E8__locals12.endlessTowerInfo = rolePublicCmdData.ILFMAOACBAK;
			}
			break;
		}
		case 1u:
		{
			KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(MFOIFFNKLPH.EEKPIJAHOFK);
			if (kFJCEKBMONE != null)
			{
				CS_0024_003C_003E8__locals12.user = AccountNetCmdHandler.MBOFIKPHPBM(kFJCEKBMONE.JBGLLFEKJMH);
				CS_0024_003C_003E8__locals12.endlessTowerInfo = kFJCEKBMONE.JBGLLFEKJMH.ILFMAOACBAK;
			}
			break;
		}
		}
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		}
		if (CS_0024_003C_003E8__locals12.user != null)
		{
			KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: true);
			KAPPPNFJGGM.PKBKGFGNFBL(CS_0024_003C_003E8__locals12.user);
			KAPPPNFJGGM.NHICJPKDHFC(() =>
			{
				Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals12.user, CS_0024_003C_003E8__locals12.endlessTowerInfo);
			});
			DCLHIBHKHKB.text = CS_0024_003C_003E8__locals12.user.MOLMKCBPIAH;
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CS_0024_003C_003E8__locals12.user.CBLHHMLLKCE);
		}
	}
}
