using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGGOFJIEHFL
{
	[CompilerGenerated]
	private sealed class OHPBAEBENBM
	{
		public FAKAOGGEFPN user;

		public OHPBAEBENBM()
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
	private sealed class KGGMMBHDIID
	{
		public JKEGHMGGLNJ endlessTowerInfo;

		public OHPBAEBENBM CS_0024_003C_003E8__locals1;

		public KGGMMBHDIID()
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

		internal void IGOPHKBOKFO()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals1.user, endlessTowerInfo);
		}
	}

	public const string ABOCEAIIELJ = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_{0}.png";

	public const string HIDGNNMJFMP = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_Deco_{0}.png";

	private OLDEEANKNNL AFMGAJCPLGL;

	private static List<string> AHCJHKOEANF = new List<string> { "none", "us", "jp", "kr", "intl", "tw", "vn" };

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private Text AMFPGGLMNAH;

	private Text NMFNPOAKPLE;

	private ScrollListChild NPOKMAKLLFI;

	private Image AAKHFIJKDCB;

	private Image BMFFGJPLFMM;

	private Image CFFOIOGHJHI;

	public void FMLEGEDNPPI(EFEPLNMFCBB.MDFLMKNINIG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			GNKBGIIPLIC.text = DMLAAAJAFLL.IILPPJKCLIO.ToString();
			NMFNPOAKPLE.text = DMLAAAJAFLL.HIMCENGDGKE.ToString();
			AMFPGGLMNAH.text = DMLAAAJAFLL.NAEJIDJEDKH + "%";
			MKHOKJHBHIC(AAKHFIJKDCB, FNNHFCFOEDK(DMLAAAJAFLL.MJIMGKGBCKN));
			KHGHOLHKKCM.text = DMLAAAJAFLL.MOLMKCBPIAH;
			JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(102111, DMLAAAJAFLL.CBLHHMLLKCE);
			uint num = ((DMLAAAJAFLL.IILPPJKCLIO >= 4) ? 4u : DMLAAAJAFLL.IILPPJKCLIO);
			bool flag = DMLAAAJAFLL.IILPPJKCLIO <= 3;
			BMFFGJPLFMM.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_{num}.png");
			if (flag)
			{
				CFFOIOGHJHI.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_Deco_{num}.png");
			}
			CFFOIOGHJHI.KJKHOEOBEPE(flag);
			if (AFMGAJCPLGL == null)
			{
				AFMGAJCPLGL = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
			}
			AFMGAJCPLGL.ILIHPGHBMPM(DMLAAAJAFLL.FJFJHNBDGDA, DMLAAAJAFLL.FNECFFMCLPM != 0);
			AFMGAJCPLGL.LPIAEEAFBBO(DMLAAAJAFLL.JINPGLHPHIN);
			AFMGAJCPLGL.HGLGGKOKINM(DOPNDNCHIAB: false);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public static string FNNHFCFOEDK(uint DFLIAOLCMKP)
	{
		return EFEPLNMFCBB.AACBELDIEIP((AHCJHKOEANF.Count > DFLIAOLCMKP) ? AHCJHKOEANF.get_Item((int)DFLIAOLCMKP) : AHCJHKOEANF.get_Item(0));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		NMFNPOAKPLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Highest");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		AAKHFIJKDCB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Country");
		BMFFGJPLFMM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankPic");
		CFFOIOGHJHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankBg");
	}

	public static void MKHOKJHBHIC(Image DBKIDAEJCOM, string FGHFOIAEKAC)
	{
		if (!(DBKIDAEJCOM == null))
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(FGHFOIAEKAC))
			{
				DBKIDAEJCOM.EJIOKCJNFOL(JMIBAFKJDJF: false);
				return;
			}
			DBKIDAEJCOM.EJIOKCJNFOL(JMIBAFKJDJF: true);
			string oICLNGFHCKK = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTower_Sever_" + FGHFOIAEKAC;
			DBKIDAEJCOM.NOKAKOLECDM(APCFNMEIDEM.JKJJINICGJN(oICLNGFHCKK));
		}
	}

	public HGGOFJIEHFL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void KMIKMAGMCLE(JOLHHPKIEIJ DMLAAAJAFLL)
	{
		OHPBAEBENBM oHPBAEBENBM = new OHPBAEBENBM();
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		GNKBGIIPLIC.text = DMLAAAJAFLL.IILPPJKCLIO.ToString();
		NMFNPOAKPLE.text = DMLAAAJAFLL.PENDNGNNJIG.ToString();
		AMFPGGLMNAH.text = DMLAAAJAFLL.HJPFEANHMPM + "%";
		AAKHFIJKDCB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		uint num = ((DMLAAAJAFLL.IILPPJKCLIO >= 4) ? 4u : DMLAAAJAFLL.IILPPJKCLIO);
		bool flag = DMLAAAJAFLL.IILPPJKCLIO <= 3;
		BMFFGJPLFMM.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_{num}.png");
		if (flag)
		{
			CFFOIOGHJHI.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerRank_Deco_{num}.png");
		}
		CFFOIOGHJHI.KJKHOEOBEPE(flag);
		oHPBAEBENBM.user = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(DMLAAAJAFLL.ELNACDAMPEL.MDOEPDEILIN);
		if (oHPBAEBENBM.user != null)
		{
			KGGMMBHDIID CS_0024_003C_003E8__locals8 = new KGGMMBHDIID();
			CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = oHPBAEBENBM;
			KHGHOLHKKCM.text = CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.user.MOLMKCBPIAH;
			JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(102111, CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.user.CBLHHMLLKCE);
			if (AFMGAJCPLGL == null)
			{
				AFMGAJCPLGL = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
			}
			AFMGAJCPLGL.PKBKGFGNFBL(CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.user);
			CS_0024_003C_003E8__locals8.endlessTowerInfo = null;
			AFMGAJCPLGL.NHICJPKDHFC(() =>
			{
				Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.user, CS_0024_003C_003E8__locals8.endlessTowerInfo);
			});
			AFMGAJCPLGL.HGLGGKOKINM(CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.user.EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID());
		}
	}
}
