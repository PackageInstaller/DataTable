using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PIBFOCBPLEL
{
	[CompilerGenerated]
	private sealed class AJDBLPHCCLM
	{
		public Action<FAKAOGGEFPN, GBFPBLJIDCP, uint> clickCall;

		public PIBFOCBPLEL _003C_003E4__this;

		public AJDBLPHCCLM()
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
	private sealed class ICHJGJMCILJ
	{
		public GBFPBLJIDCP gunAvatar;

		public uint usedBuffId;

		public AJDBLPHCCLM CS_0024_003C_003E8__locals1;

		public ICHJGJMCILJ()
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

		internal void EJEEOMPHNCO()
		{
			CS_0024_003C_003E8__locals1.clickCall(CS_0024_003C_003E8__locals1._003C_003E4__this.OJMMBKNFBDC, gunAvatar, usedBuffId);
		}
	}

	private const int ENPGNJGALOD = 5;

	private OLDEEANKNNL AFMGAJCPLGL;

	private List<PJNPACGBAKN> JGIGFPJHFDB = new List<PJNPACGBAKN>();

	private FAKAOGGEFPN OJMMBKNFBDC;

	private Action<ulong, uint> PPGHAHCPMLH;

	private NDHJDEMHDLC BDNINDIIGHA;

	private uint JDIOPLGDMBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text MODBLOFFABC;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild NPOKMAKLLFI;

	private ScrollListChild EFJLFCOFBCC;

	private ScrollListChild KPDDLFHECEI;

	private GFButton AGELHEBFLLD;

	private Image JACADCHOLAN;

	private RectTransform IGNCAGGJNFN;

	private ScrollListChild MIEBBOOLCDA;

	private Image GCLAMIDCKEG;

	private RectTransform JEBCEHIOMLB;

	private RectTransform ICNPIAEKMDK;

	public void MHEEICBDOEE()
	{
	}

	private void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		KHGHOLHKKCM.text = LOFOELMBDBM;
	}

	public void NEKNJFDNGGJ(uint OCHPJOOGPJG)
	{
		JDIOPLGDMBD = OCHPJOOGPJG;
		if (OCHPJOOGPJG != 0)
		{
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: true);
			BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(OCHPJOOGPJG);
			BDNINDIIGHA.PKBKGFGNFBL(dataById, 0, LFOBCGNGCPB, HJEDLAKFEPN: true);
			bool eAAKFGMPOPE = Singleton<BGOLELMCJCK>.Instance.KKGFFJOEOHA(OCHPJOOGPJG);
			BDNINDIIGHA.PPFLFFGMGJO(eAAKFGMPOPE);
			BDNINDIIGHA.IFKACCNOIGI(eAAKFGMPOPE);
		}
		else
		{
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void LKBCLKEOJPG(GameObject BPNAMLNEDMJ)
	{
		if (OJMMBKNFBDC != null && !OJMMBKNFBDC.GMDCNGCFFBD())
		{
			PPGHAHCPMLH?.Invoke(OJMMBKNFBDC.EEKPIJAHOFK, JDIOPLGDMBD);
		}
	}

	private void DOGBPDFCNEO()
	{
		if (OJMMBKNFBDC != null && !OJMMBKNFBDC.GMDCNGCFFBD())
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(OJMMBKNFBDC);
		}
	}

	public void ILPPGLBPLAA(RepeatedField<GBFPBLJIDCP> LNDNJDHPFKK, Action<FAKAOGGEFPN, GBFPBLJIDCP, uint> DFILELMJJCB, Action<ulong, uint> PPGHAHCPMLH)
	{
		AJDBLPHCCLM aJDBLPHCCLM = new AJDBLPHCCLM();
		aJDBLPHCCLM.clickCall = DFILELMJJCB;
		aJDBLPHCCLM._003C_003E4__this = this;
		bool flag = LNDNJDHPFKK == null;
		for (int i = 0; i < 5; i++)
		{
			ICHJGJMCILJ CS_0024_003C_003E8__locals12 = new ICHJGJMCILJ();
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = aJDBLPHCCLM;
			PJNPACGBAKN pJNPACGBAKN = null;
			if (i < JGIGFPJHFDB.Count)
			{
				pJNPACGBAKN = JGIGFPJHFDB.get_Item(i);
			}
			else
			{
				pJNPACGBAKN = new PJNPACGBAKN(EFJLFCOFBCC.JBJILGPFMHJ());
				JGIGFPJHFDB.Add(pJNPACGBAKN);
			}
			if (flag)
			{
				pJNPACGBAKN.FKMOPLFDHKC(null);
				pJNPACGBAKN.BFFCFPMEHDI(JCKLKPMBLED: true);
				continue;
			}
			if (i >= LNDNJDHPFKK.Count)
			{
				pJNPACGBAKN.FKMOPLFDHKC(null);
				pJNPACGBAKN.BFFCFPMEHDI(JCKLKPMBLED: true);
				continue;
			}
			pJNPACGBAKN.BFFCFPMEHDI(JCKLKPMBLED: false);
			CS_0024_003C_003E8__locals12.gunAvatar = LNDNJDHPFKK[i];
			pJNPACGBAKN.PKBKGFGNFBL(CS_0024_003C_003E8__locals12.gunAvatar.BJHIGAPDGBP, CS_0024_003C_003E8__locals12.gunAvatar.CBLHHMLLKCE, CS_0024_003C_003E8__locals12.gunAvatar.OKKOOLHAJIJ);
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals12.gunAvatar.BJHIGAPDGBP);
			pJNPACGBAKN.LFFDGKJDOLF(eOICOPLMKAL == null);
			if (eOICOPLMKAL != null)
			{
				bool eCACABAAFDJ = Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO(CS_0024_003C_003E8__locals12.gunAvatar.BJHIGAPDGBP);
				pJNPACGBAKN.PPFLFFGMGJO(eCACABAAFDJ);
			}
			else
			{
				pJNPACGBAKN.PPFLFFGMGJO(ECACABAAFDJ: false);
			}
			CS_0024_003C_003E8__locals12.usedBuffId = JDIOPLGDMBD;
			pJNPACGBAKN.FKMOPLFDHKC(() =>
			{
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.clickCall(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.OJMMBKNFBDC, CS_0024_003C_003E8__locals12.gunAvatar, CS_0024_003C_003E8__locals12.usedBuffId);
			});
		}
		this.PPGHAHCPMLH = PPGHAHCPMLH;
		MODBLOFFABC.text = "";
	}

	public void LFNCHMAJOPH(uint INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		KCNFHMGJJHM.NNIMKCEIGBM key = KCNFHMGJJHM.HFDGCIINBIM(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.NFCDDCGBLKM, INBEPFFJIJG);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.LDJNKBDOOPN.get_Item(key));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NBOILJEKBNC(bool ENGBAPFCJIJ)
	{
		ICNPIAEKMDK.KJKHOEOBEPE(!ENGBAPFCJIJ);
		IGNCAGGJNFN.KJKHOEOBEPE(ENGBAPFCJIJ);
	}

	private void LFOBCGNGCPB(int IHCHOJFOAAJ)
	{
		BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(JDIOPLGDMBD);
		OCMHIFBHOMD.IIIFEDDCEPK iIIFEDDCEPK = new OCMHIFBHOMD.IIIFEDDCEPK();
		iIIFEDDCEPK.HAMLNLPHDEN = new List<OCMHIFBHOMD.CDOFBNAEOPG>();
		iIIFEDDCEPK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(390180);
		OCMHIFBHOMD.CDOFBNAEOPG item = new OCMHIFBHOMD.CDOFBNAEOPG
		{
			NFFKJPBFJEF = OCMHIFBHOMD.ACELKAKFCMK.GuildBoss,
			EPHODNLCHGK = true,
			CEGOMBCLFEM = new OCMHIFBHOMD.CDOFBNAEOPG.BHNKNDMLJFO
			{
				IHFGDHGIMHD = true,
				LNACJKKBFCK = new List<OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA>
				{
					new OCMHIFBHOMD.CDOFBNAEOPG.ENMALGDEHBA
					{
						MCECGOJNAPA = dataById.CPDJOLKJDGL
					}
				}
			}
		};
		iIIFEDDCEPK.HAMLNLPHDEN.Add(item);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatBuffDialog, iIIFEDDCEPK);
	}

	private Sprite LADCGGHHNHJ(uint LLHOLOLDGHL)
	{
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Guild/Img_GuildRank_" + ((LLHOLOLDGHL > 3) ? "4" : (4 - LLHOLOLDGHL).ToString()) + ".png");
	}

	private Sprite LEIGELMHODE(uint LLHOLOLDGHL)
	{
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Guild/Icon_Guild_Rated_" + ((LLHOLOLDGHL > 3) ? "1" : (5 - LLHOLOLDGHL).ToString()) + ".png");
	}

	public PIBFOCBPLEL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BDNINDIIGHA = new NDHJDEMHDLC(KPDDLFHECEI.JBJILGPFMHJ());
		MHCKECCEIAH.DCCGIKDBLPO(AGELHEBFLLD).onClick = LKBCLKEOJPG;
	}

	public void MMBIDCEALEK(FAKAOGGEFPN OJMMBKNFBDC)
	{
		this.OJMMBKNFBDC = OJMMBKNFBDC;
		if (OJMMBKNFBDC != null)
		{
			if (AFMGAJCPLGL == null)
			{
				Transform iIHMKDNGOAA = NPOKMAKLLFI.JBJILGPFMHJ();
				AFMGAJCPLGL = new OLDEEANKNNL(iIHMKDNGOAA);
				AFMGAJCPLGL.NHICJPKDHFC(DOGBPDFCNEO);
			}
			bool flag = OJMMBKNFBDC.GMDCNGCFFBD();
			AGELHEBFLLD.KJKHOEOBEPE(!flag);
			AFMGAJCPLGL.PKBKGFGNFBL(OJMMBKNFBDC);
			MHCBHMHCEJC(OJMMBKNFBDC.MOLMKCBPIAH);
			GBBOKHHMDPN(OJMMBKNFBDC.CBLHHMLLKCE);
			AFMGAJCPLGL.HGLGGKOKINM(!flag);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		MODBLOFFABC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankPercent");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		EFJLFCOFBCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChrList");
		KPDDLFHECEI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpGuildFleetBuff");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		IGNCAGGJNFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankEmpty");
		MIEBBOOLCDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpGuildFleetBuff_1");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		ICNPIAEKMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank");
	}

	private void GBBOKHHMDPN(uint JJDBINEHHEK)
	{
		string text = $"{HOMJKCMHFCE.OEFJKLGKDEC(100017)}{JJDBINEHHEK}";
		JDHONFBEKIM.text = text;
	}

	public void BEMAMNEMKBJ(uint LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL > 100 || LLHOLOLDGHL == 0)
		{
			NBOILJEKBNC(ENGBAPFCJIJ: true);
		}
		else
		{
			NBOILJEKBNC(ENGBAPFCJIJ: false);
			GNKBGIIPLIC.text = LLHOLOLDGHL.ToString();
		}
		JACADCHOLAN.sprite = LADCGGHHNHJ(LLHOLOLDGHL);
	}
}
