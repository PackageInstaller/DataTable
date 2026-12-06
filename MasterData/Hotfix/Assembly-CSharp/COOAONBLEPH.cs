using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COOAONBLEPH
{
	[CompilerGenerated]
	private sealed class OIIKBLOKDHD
	{
		public FAKAOGGEFPN user;

		public JKEGHMGGLNJ endlessTowerInfo;

		public OIIKBLOKDHD()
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
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(user, endlessTowerInfo);
		}
	}

	private static string[] KKLKAGIGJMA = new string[4] { "deb126", "67a4b8", "847970", "414c50" };

	private OLDEEANKNNL KAPPPNFJGGM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KCDGAIEEALN;

	private ScrollListChild HGOGOGLIAAA;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Image JACADCHOLAN;

	private Image EMLEILCDEAP;

	private RectTransform LGEFAPBNHFD;

	private RectTransform OBOEPKHJEBJ;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, DEPHOBFOHLE HFBLEJMAMDL, DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH JBMEBNKDADL)
	{
		OIIKBLOKDHD CS_0024_003C_003E8__locals12 = new OIIKBLOKDHD();
		CS_0024_003C_003E8__locals12.user = null;
		CS_0024_003C_003E8__locals12.endlessTowerInfo = null;
		if (HFBLEJMAMDL == null || HFBLEJMAMDL.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			CS_0024_003C_003E8__locals12.user = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		}
		else
		{
			switch (JBMEBNKDADL)
			{
			case DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankFriend:
			{
				RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(HFBLEJMAMDL.EEKPIJAHOFK);
				if (rolePublicCmdData != null)
				{
					CS_0024_003C_003E8__locals12.user = rolePublicCmdData.OJMMBKNFBDC;
					CS_0024_003C_003E8__locals12.endlessTowerInfo = rolePublicCmdData.ILFMAOACBAK;
				}
				break;
			}
			case DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild:
			{
				KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(HFBLEJMAMDL.EEKPIJAHOFK);
				if (kFJCEKBMONE != null)
				{
					CS_0024_003C_003E8__locals12.user = AccountNetCmdHandler.MBOFIKPHPBM(kFJCEKBMONE.JBGLLFEKJMH);
					CS_0024_003C_003E8__locals12.endlessTowerInfo = kFJCEKBMONE.JBGLLFEKJMH.ILFMAOACBAK;
				}
				break;
			}
			}
		}
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(HGOGOGLIAAA.GHHMGPGKEBD());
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
		}
		if (JFDBEBMJNEE < 0)
		{
			KCDGAIEEALN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			OBOEPKHJEBJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			uint num = Singleton<BDFHNBHCONP>.Instance.LHMGHKEBGDK();
			if (num != 0)
			{
				ALECGJNLLNK.text = num.ToString();
			}
			else
			{
				ALECGJNLLNK.text = "-";
			}
			return;
		}
		OBOEPKHJEBJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KCDGAIEEALN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		KCDGAIEEALN.text = (JFDBEBMJNEE + 1).ToString("D2");
		if (JFDBEBMJNEE <= 2)
		{
			Color color = BJELBPNBMGF.JPDCCPKBBJJ(KKLKAGIGJMA[JFDBEBMJNEE]);
			JACADCHOLAN.color = color;
			EMLEILCDEAP.color = color;
		}
		else
		{
			Color color2 = BJELBPNBMGF.JPDCCPKBBJJ(KKLKAGIGJMA[KKLKAGIGJMA.Length - 1]);
			JACADCHOLAN.color = color2;
			EMLEILCDEAP.color = color2;
		}
		ALECGJNLLNK.text = HFBLEJMAMDL.OOPCDMFNNIE.ToString();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public COOAONBLEPH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		HGOGOGLIAAA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Avatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		EMLEILCDEAP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankLine");
		LGEFAPBNHFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBg");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
	}

	public void LBOBEJDLEMI(bool IDJOLHPECMD)
	{
		LGEFAPBNHFD.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
