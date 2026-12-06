using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHNGENCJKEL
{
	[CompilerGenerated]
	private sealed class LEHMNDEAGKC
	{
		public FAKAOGGEFPN user;

		public JKEGHMGGLNJ endlessTowerInfo;

		public LEHMNDEAGKC()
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

	private JKCABFFDGJK DOOKDDOEPED;

	private OLDEEANKNNL KAPPPNFJGGM;

	private List<MaskableGraphic> PIKHCINCEBC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NLJCMMAKFEF;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text AEAEMNGPIFA;

	private RectTransform GOFNDIFHDHM;

	private ScrollListChild PKEPNPFENMG;

	private Image HOGCFPHKAKH;

	private Image NALGFEGIOJM;

	private Image GEJDEBKKECA;

	private RectTransform OGLEMLINAKL;

	private Image GBFOHBFDIOM;

	public void PKBKGFGNFBL(JKCABFFDGJK DOOKDDOEPED, int JBMEBNKDADL, DEPHOBFOHLE MFOIFFNKLPH, int LLHOLOLDGHL)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		GNKBGIIPLIC.text = LLHOLOLDGHL.ToString("D2");
		NLJCMMAKFEF.text = LLHOLOLDGHL.ToString("D2");
		DOOKDDOEPED.JEDOLDGHLKB(PIKHCINCEBC, LLHOLOLDGHL);
		GOFNDIFHDHM.KJKHOEOBEPE(LLHOLOLDGHL < 4);
		if (MFOIFFNKLPH.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			if (KAPPPNFJGGM == null)
			{
				KAPPPNFJGGM = new OLDEEANKNNL(PKEPNPFENMG.GHHMGPGKEBD());
			}
			KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
			KAPPPNFJGGM.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
			DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		}
		else
		{
			LEHMNDEAGKC CS_0024_003C_003E8__locals12 = new LEHMNDEAGKC();
			CS_0024_003C_003E8__locals12.user = null;
			CS_0024_003C_003E8__locals12.endlessTowerInfo = null;
			switch (JBMEBNKDADL)
			{
			case 0:
			{
				RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(MFOIFFNKLPH.EEKPIJAHOFK);
				if (rolePublicCmdData != null)
				{
					CS_0024_003C_003E8__locals12.user = rolePublicCmdData.OJMMBKNFBDC;
					CS_0024_003C_003E8__locals12.endlessTowerInfo = rolePublicCmdData.ILFMAOACBAK;
				}
				break;
			}
			case 1:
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
				KAPPPNFJGGM = new OLDEEANKNNL(PKEPNPFENMG.GHHMGPGKEBD());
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
		TimeSpan timeSpan = TimeSpan.FromSeconds(MFOIFFNKLPH.OOPCDMFNNIE);
		string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
		AEAEMNGPIFA.text = text;
		LCEEHEILKCH lCEEHEILKCH = DOOKDDOEPED.AEFKNBEOIDJ(MFOIFFNKLPH.OOPCDMFNNIE);
		if (lCEEHEILKCH != null)
		{
			OGLEMLINAKL.KJKHOEOBEPE(JLDANEKNAAH: true);
			LAAOOEIGHKJ.EGLKJCPBMCJ(NALGFEGIOJM, HOGCFPHKAKH, lCEEHEILKCH.LLHOLOLDGHL);
		}
		else
		{
			OGLEMLINAKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NLJCMMAKFEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankingBg");
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GOFNDIFHDHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLineLeft");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		HOGCFPHKAKH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shadow");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		OGLEMLINAKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRating");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
	}

	public DHNGENCJKEL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PIKHCINCEBC = GOFNDIFHDHM.GetComponentsInChildren<MaskableGraphic>().ToList();
		PIKHCINCEBC.Add(GEJDEBKKECA);
		PIKHCINCEBC.Add(GBFOHBFDIOM);
		PIKHCINCEBC.Add(NLJCMMAKFEF);
	}

	public void MHEEICBDOEE()
	{
		if (KAPPPNFJGGM != null)
		{
			KAPPPNFJGGM.MHEEICBDOEE();
		}
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
