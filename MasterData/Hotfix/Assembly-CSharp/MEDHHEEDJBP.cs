using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEDHHEEDJBP
{
	[CompilerGenerated]
	private sealed class ELGPNJIIMBL
	{
		public Action<FAKAOGGEFPN, GBFPBLJIDCP> clickCall;

		public MEDHHEEDJBP _003C_003E4__this;

		public ELGPNJIIMBL()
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
	private sealed class MIEKMNCNINN
	{
		public GBFPBLJIDCP gunAvatar;

		public ELGPNJIIMBL CS_0024_003C_003E8__locals1;

		public MIEKMNCNINN()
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
			CS_0024_003C_003E8__locals1.clickCall(CS_0024_003C_003E8__locals1._003C_003E4__this.OJMMBKNFBDC, gunAvatar);
		}
	}

	private const int ENPGNJGALOD = 5;

	private OLDEEANKNNL AFMGAJCPLGL;

	private List<PJNPACGBAKN> JGIGFPJHFDB = new List<PJNPACGBAKN>();

	private FAKAOGGEFPN OJMMBKNFBDC;

	private Action<ulong> PPGHAHCPMLH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GBPKIOJKBPO;

	private Image GEJDEBKKECA;

	private Text GNKBGIIPLIC;

	private ScrollListChild PKEPNPFENMG;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private ScrollListChild EFJLFCOFBCC;

	private Text MJMIPKLNPOA;

	private Image LENOLNKADJA;

	private Image GCLAMIDCKEG;

	private GFButton IMMJGMBKNAO;

	private RectTransform ACIAKOBJLMO;

	private RectTransform MKGKOFGBIHF;

	private Image GICNEIJBONM;

	private Color CJDGBBHNCJJ(uint LLHOLOLDGHL)
	{
		return LLHOLOLDGHL switch
		{
			1u => OGHFECDKBND.JPDCCPKBBJJ("1a2c33"), 
			2u => OGHFECDKBND.JPDCCPKBBJJ("daebff"), 
			3u => OGHFECDKBND.JPDCCPKBBJJ("f3d6b7"), 
			_ => OGHFECDKBND.JPDCCPKBBJJ("cfd9e4"), 
		};
	}

	public void MHEEICBDOEE()
	{
		if (AFMGAJCPLGL != null)
		{
			AFMGAJCPLGL.NHICJPKDHFC(null);
			AFMGAJCPLGL = null;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i < JGIGFPJHFDB.Count)
			{
				JGIGFPJHFDB.get_Item(i).FKMOPLFDHKC(null);
				JGIGFPJHFDB.set_Item(i, (PJNPACGBAKN)null);
			}
		}
		JGIGFPJHFDB.Clear();
		EFJLFCOFBCC.PNIJEOPHBEE();
	}

	private void LKBCLKEOJPG()
	{
		if (OJMMBKNFBDC != null && !OJMMBKNFBDC.GMDCNGCFFBD())
		{
			PPGHAHCPMLH?.Invoke(OJMMBKNFBDC.EEKPIJAHOFK);
		}
	}

	private void DOGBPDFCNEO()
	{
		if (OJMMBKNFBDC != null && !OJMMBKNFBDC.GMDCNGCFFBD())
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(OJMMBKNFBDC);
		}
	}

	private Color PEIKDPIAGNA(uint LLHOLOLDGHL)
	{
		return LLHOLOLDGHL switch
		{
			1u => OGHFECDKBND.JPDCCPKBBJJ("fef1c7"), 
			2u => OGHFECDKBND.JPDCCPKBBJJ("93c0f7"), 
			3u => OGHFECDKBND.JPDCCPKBBJJ("e4a465"), 
			_ => OGHFECDKBND.JPDCCPKBBJJ("b7c4d3"), 
		};
	}

	private void GBBOKHHMDPN(uint JJDBINEHHEK)
	{
		string iHIJNGMLPPK = $"{HOMJKCMHFCE.OEFJKLGKDEC(100017)}{JJDBINEHHEK}";
		AGAKLCLLJEN.MEGBENKDIPG(GAPBBEOBNKF, iHIJNGMLPPK);
	}

	public void ILPPGLBPLAA(RepeatedField<GBFPBLJIDCP> LNDNJDHPFKK, Action<FAKAOGGEFPN, GBFPBLJIDCP> DFILELMJJCB, Action<ulong> PPGHAHCPMLH)
	{
		ELGPNJIIMBL eLGPNJIIMBL = new ELGPNJIIMBL();
		eLGPNJIIMBL.clickCall = DFILELMJJCB;
		eLGPNJIIMBL._003C_003E4__this = this;
		bool flag = LNDNJDHPFKK == null;
		for (int i = 0; i < 5; i++)
		{
			MIEKMNCNINN CS_0024_003C_003E8__locals9 = new MIEKMNCNINN();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = eLGPNJIIMBL;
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
			CS_0024_003C_003E8__locals9.gunAvatar = LNDNJDHPFKK[i];
			pJNPACGBAKN.PKBKGFGNFBL(CS_0024_003C_003E8__locals9.gunAvatar.BJHIGAPDGBP, CS_0024_003C_003E8__locals9.gunAvatar.CBLHHMLLKCE, CS_0024_003C_003E8__locals9.gunAvatar.OKKOOLHAJIJ);
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals9.gunAvatar.BJHIGAPDGBP);
			pJNPACGBAKN.LFFDGKJDOLF(eOICOPLMKAL == null);
			pJNPACGBAKN.FKMOPLFDHKC(() =>
			{
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.clickCall(CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.OJMMBKNFBDC, CS_0024_003C_003E8__locals9.gunAvatar);
			});
		}
		this.PPGHAHCPMLH = PPGHAHCPMLH;
	}

	private void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, LOFOELMBDBM);
	}

	public void BEMAMNEMKBJ(uint LLHOLOLDGHL)
	{
		AGAKLCLLJEN.GPAHFGCPCKK(GBPKIOJKBPO, HGPJBHKKDAK(LLHOLOLDGHL));
		AGAKLCLLJEN.GPAHFGCPCKK(GEJDEBKKECA, HGPJBHKKDAK(LLHOLOLDGHL));
		AGAKLCLLJEN.GPAHFGCPCKK(GNKBGIIPLIC, CJDGBBHNCJJ(LLHOLOLDGHL));
		AGAKLCLLJEN.GPAHFGCPCKK(LENOLNKADJA, PEIKDPIAGNA(LLHOLOLDGHL));
		if (LLHOLOLDGHL > 100 || LLHOLOLDGHL == 0)
		{
			AGAKLCLLJEN.MEGBENKDIPG(GNKBGIIPLIC, HOMJKCMHFCE.OEFJKLGKDEC(397016));
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(GNKBGIIPLIC, LLHOLOLDGHL.ToString());
		}
	}

	public MEDHHEEDJBP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.IBMAIAPBOFM(IMMJGMBKNAO, LKBCLKEOJPG);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		EFJLFCOFBCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChrList");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		LENOLNKADJA = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_Deco");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Copy");
		ACIAKOBJLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UserAvatar");
		MKGKOFGBIHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Theme");
		GICNEIJBONM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ThemeBg");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private Color HGPJBHKKDAK(uint LLHOLOLDGHL)
	{
		return LLHOLOLDGHL switch
		{
			1u => OGHFECDKBND.JPDCCPKBBJJ("f3c75b"), 
			2u => OGHFECDKBND.JPDCCPKBBJJ("5b7ba7"), 
			3u => OGHFECDKBND.JPDCCPKBBJJ("a77866"), 
			_ => OGHFECDKBND.JPDCCPKBBJJ("7C8A9B"), 
		};
	}

	public void EGLJGOFGGEE(int HGPEGKKJKDC)
	{
		Sprite iFECOKPIPNB = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/TargetPractice/Icon_TargetPractice_Rated_{HGPEGKKJKDC}_S");
		AGAKLCLLJEN.JCDBOJLIDBB(GCLAMIDCKEG, iFECOKPIPNB);
	}

	public void MMBIDCEALEK(FAKAOGGEFPN OJMMBKNFBDC)
	{
		this.OJMMBKNFBDC = OJMMBKNFBDC;
		if (AFMGAJCPLGL == null)
		{
			RectTransform aCIAKOBJLMO = ACIAKOBJLMO;
			AFMGAJCPLGL = new OLDEEANKNNL(aCIAKOBJLMO);
			AFMGAJCPLGL.NHICJPKDHFC(DOGBPDFCNEO);
		}
		bool flag = OJMMBKNFBDC.GMDCNGCFFBD();
		AGAKLCLLJEN.FPNPPHIPMGF(IMMJGMBKNAO.transform.parent, !flag);
		AFMGAJCPLGL.PKBKGFGNFBL(OJMMBKNFBDC);
		MHCBHMHCEJC(OJMMBKNFBDC.MOLMKCBPIAH);
		GBBOKHHMDPN(OJMMBKNFBDC.CBLHHMLLKCE);
		AFMGAJCPLGL.HGLGGKOKINM(!flag);
		AKCGLEODELE();
	}

	public void LFNCHMAJOPH(uint CFPDINLKEEA)
	{
		AGAKLCLLJEN.MEGBENKDIPG(MJMIPKLNPOA, CFPDINLKEEA.ToString());
	}

	private void AKCGLEODELE()
	{
		if (OJMMBKNFBDC == null || OJMMBKNFBDC.FHIJJKLFAHG == 0)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(OJMMBKNFBDC.FHIJJKLFAHG);
		if (dataById == null)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (string.IsNullOrEmpty(dataById.GMMOMGEMNBG))
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: true);
		GICNEIJBONM.sprite = dataById.JCECKOKCBHN();
	}
}
