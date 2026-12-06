using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKJMHLGFAPP
{
	[CompilerGenerated]
	private sealed class IGKNOPHKNIF
	{
		public KeyValuePair<uint, uint> rewardItem;

		internal void IONALCKIEOG(int paramIndex)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA.TryGetValue(rewardItem.Key, out var value))
			{
				Singleton<KOOODOBOGBA>.Instance.BPGCBALMHED(rewardItem.Key, 0u, value.DLNMMODBIIJ, Singleton<DJPFBGFCPHG>.Instance.MOABHGIONJM(value));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.BPGCBALMHED(rewardItem.Key);
			}
		}

		public IGKNOPHKNIF()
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

	private List<COCAFHBMANJ> LOMIOLHHOKK = new List<COCAFHBMANJ>();

	private FAKAOGGEFPN OOOGHJHIOOK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KHGHOLHKKCM;

	private ScrollListChild NPOKMAKLLFI;

	private Text JDHONFBEKIM;

	private Image FFDOOFADBAL;

	private Text EJOAKGLBFIL;

	private Text OCDDFDJGLAI;

	private ScrollListChild FAALMOIFKAC;

	private Image NALGFEGIOJM;

	private Text ALECGJNLLNK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HHMIHELLKCN MNLGKLLCONC)
	{
		if (MNLGKLLCONC.JBGLLFEKJMH == null)
		{
			OOOGHJHIOOK = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		}
		else
		{
			OOOGHJHIOOK = AccountNetCmdHandler.MBOFIKPHPBM(MNLGKLLCONC.JBGLLFEKJMH);
		}
		KHGHOLHKKCM.text = OOOGHJHIOOK.MOLMKCBPIAH;
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		}
		KAPPPNFJGGM.PKBKGFGNFBL(OOOGHJHIOOK);
		KAPPPNFJGGM.NHICJPKDHFC(CLPBAHLDDKC);
		if (OOOGHJHIOOK.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			KAPPPNFJGGM.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
		else
		{
			KAPPPNFJGGM.AEODKCAPBCM(NMBFAHLNFFF: true);
		}
		JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390068), OOOGHJHIOOK.CBLHHMLLKCE.ToString());
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(MNLGKLLCONC.NMDEIGADJOP.EEKPIJAHOFK);
			if (kFJCEKBMONE == null)
			{
				kFJCEKBMONE = new KFJCEKBMONE();
				kFJCEKBMONE.AHPPPHNPKEJ = LIPACBGJBON.JobNormal;
			}
			CGACJINAGBD dataById = LKPKEOCIFAI.GEODLGPNOHM.GetDataById((uint)kFJCEKBMONE.AHPPPHNPKEJ);
			if (dataById != null)
			{
				EJOAKGLBFIL.text = dataById.LFGKLDPELDJ.EFBNCCHMFCE;
			}
			switch (kFJCEKBMONE.AHPPPHNPKEJ)
			{
			case LIPACBGJBON.JobLeader:
				FFDOOFADBAL.color = OGHFECDKBND.CMJAPAJLDLC;
				break;
			case LIPACBGJBON.JobManager:
				FFDOOFADBAL.color = OGHFECDKBND.HMENDGEDJOH;
				break;
			case LIPACBGJBON.JobNormal:
				FFDOOFADBAL.color = OGHFECDKBND.OPMBDFODFDH;
				break;
			}
		}
		else
		{
			FFDOOFADBAL.color = OGHFECDKBND.OPMBDFODFDH;
			EJOAKGLBFIL.text = HOMJKCMHFCE.OEFJKLGKDEC(399359);
		}
		KFKOHHDIAKG dataById2 = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(MNLGKLLCONC.NMDEIGADJOP.IFAGJBMDIEC);
		OCDDFDJGLAI.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		for (int i = 0; i < LOMIOLHHOKK.Count; i++)
		{
			LOMIOLHHOKK.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num = 0;
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = MNLGKLLCONC.NMDEIGADJOP.CDLGLPAMBLK.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IGKNOPHKNIF CS_0024_003C_003E8__locals6 = new IGKNOPHKNIF();
				CS_0024_003C_003E8__locals6.rewardItem = enumerator.Current;
				if (num >= LOMIOLHHOKK.Count)
				{
					COCAFHBMANJ item = new COCAFHBMANJ(FAALMOIFKAC.GHHMGPGKEBD());
					LOMIOLHHOKK.Add(item);
				}
				LOMIOLHHOKK.get_Item(num).PBGMGGFDEEJ(CS_0024_003C_003E8__locals6.rewardItem.Key);
				LOMIOLHHOKK.get_Item(num).HDMHBMDFMPL(CS_0024_003C_003E8__locals6.rewardItem.Value);
				LOMIOLHHOKK.get_Item(num).GGHHALOKJPF(IDJOLHPECMD: false);
				LOMIOLHHOKK.get_Item(num).BBHKCMPPLOE(num, (int paramIndex) =>
				{
					if (Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA.TryGetValue(CS_0024_003C_003E8__locals6.rewardItem.Key, out var value2))
					{
						Singleton<KOOODOBOGBA>.Instance.BPGCBALMHED(CS_0024_003C_003E8__locals6.rewardItem.Key, 0u, value2.DLNMMODBIIJ, Singleton<DJPFBGFCPHG>.Instance.MOABHGIONJM(value2));
					}
					else
					{
						Singleton<KOOODOBOGBA>.Instance.BPGCBALMHED(CS_0024_003C_003E8__locals6.rewardItem.Key);
					}
				});
				LOMIOLHHOKK.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: true);
				num++;
			}
		}
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item2 in MNLGKLLCONC.NMDEIGADJOP.FCFNMMLHOJA)
		{
			num2 += item2.Value;
		}
		ALECGJNLLNK.text = num2.ToString();
		int key = EFBEMALADAI.PPLMNKKBOBJ(MNLGKLLCONC.NMDEIGADJOP.IFAGJBMDIEC, num2);
		if (EFBEMALADAI.GBLGHJAGGFC.TryGetValue(key, out var value))
		{
			NALGFEGIOJM.sprite = APCFNMEIDEM.EIPHBBANMOD(value);
		}
		else
		{
			NALGFEGIOJM.sprite = null;
		}
	}

	public JKJMHLGFAPP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CLPBAHLDDKC()
	{
		Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(OOOGHJHIOOK);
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
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void MHEEICBDOEE()
	{
	}
}
