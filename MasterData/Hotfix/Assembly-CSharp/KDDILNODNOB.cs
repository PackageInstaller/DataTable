using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDDILNODNOB
{
	[CompilerGenerated]
	private sealed class EEGJCHPBJFK
	{
		public RolePublicCmdData rolePublicCmdData;

		internal void IONALCKIEOG()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(rolePublicCmdData.OJMMBKNFBDC);
		}

		public EEGJCHPBJFK()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild HCHOLFAPAKC;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private Text PGNJGOFEKHH;

	private Image GNFGNIFLLDD;

	private RectTransform MKLLFHOCHEB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(DEPHOBFOHLE DMLAAAJAFLL, int LLHOLOLDGHL)
	{
		ALECGJNLLNK.text = LLHOLOLDGHL.ToString();
		switch (LLHOLOLDGHL)
		{
		case 1:
			GNFGNIFLLDD.color = "EDBB03".AHNBGHIEPGF();
			break;
		case 2:
			GNFGNIFLLDD.color = "93C1D2".AHNBGHIEPGF();
			break;
		case 3:
			GNFGNIFLLDD.color = "C38969".AHNBGHIEPGF();
			break;
		default:
			GNFGNIFLLDD.color = "CFDBEC".AHNBGHIEPGF();
			break;
		}
		MKLLFHOCHEB.gameObject.JMHGAPHAOEO(LLHOLOLDGHL < 4);
		if (DMLAAAJAFLL.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			if (KAPPPNFJGGM == null)
			{
				KAPPPNFJGGM = new OLDEEANKNNL(HCHOLFAPAKC.GHHMGPGKEBD());
			}
			KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
			KAPPPNFJGGM.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
			KHGHOLHKKCM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
			JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
			PGNJGOFEKHH.text = DMLAAAJAFLL.OOPCDMFNNIE.ToString();
			return;
		}
		EEGJCHPBJFK CS_0024_003C_003E8__locals6 = new EEGJCHPBJFK();
		CS_0024_003C_003E8__locals6.rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(DMLAAAJAFLL.EEKPIJAHOFK);
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(HCHOLFAPAKC.GHHMGPGKEBD());
		}
		if (CS_0024_003C_003E8__locals6.rolePublicCmdData != null)
		{
			KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: true);
			KAPPPNFJGGM.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.rolePublicCmdData.OJMMBKNFBDC);
			KAPPPNFJGGM.NHICJPKDHFC(() =>
			{
				Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals6.rolePublicCmdData.OJMMBKNFBDC);
			});
			KHGHOLHKKCM.text = CS_0024_003C_003E8__locals6.rolePublicCmdData.MOLMKCBPIAH;
			JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CS_0024_003C_003E8__locals6.rolePublicCmdData.CBLHHMLLKCE);
			PGNJGOFEKHH.text = DMLAAAJAFLL.OOPCDMFNNIE.ToString();
		}
	}

	public KDDILNODNOB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if (KAPPPNFJGGM != null)
		{
			KAPPPNFJGGM.MHEEICBDOEE();
		}
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HCHOLFAPAKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PlayerAvatar");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}
}
