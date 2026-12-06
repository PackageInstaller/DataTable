using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IOKLOFLNFLC : EAMGCCLCLIE, INCBEOJPKHJ
{
	[CompilerGenerated]
	private sealed class CNKFAHEEFMP
	{
		public IOKLOFLNFLC _003C_003E4__this;

		public KDICHLANMMG dragInfo;

		public CNKFAHEEFMP()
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
	private sealed class IKFGDDHAKLL
	{
		public bool replaceFastTip;

		public CNKFAHEEFMP CS_0024_003C_003E8__locals1;

		public IKFGDDHAKLL()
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
	private sealed class HABJPECNIPD
	{
		public int bagIndex;

		public IKFGDDHAKLL CS_0024_003C_003E8__locals2;

		internal void FAHJJEPDOGA(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)bagIndex, HJIDLMLOJGF.Bag, (uint)CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.JFDBEBMJNEE, HJIDLMLOJGF.Fast, 0u, 0u, null, 0uL, 0uL);
				OMNKJEGBDFA.FMFFKNCGGLH(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE, CS_0024_003C_003E8__locals2.replaceFastTip);
			}
		}

		public HABJPECNIPD()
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

	private JLAOALIBKFD ICHGIPJLLOM;

	public int JFDBEBMJNEE;

	private readonly JOHBJLDBAFE EEAOMFOBOPO;

	private static readonly int[] GHOPNHMDOLI = new int[6] { 11, 12, 13, 38, 39, 40 };

	private static string BNIKGEOPJOE = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ES_Use_Color_{0}.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private RectTransform FDMHEGIFCFM;

	private PCKeyComponent BGAHBEODJDA;

	private GFButton APHEJNDHGII;

	private Button HLKMGIMCGGN;

	private Image HHHPJBJJAAH;

	private Image OFJCCNOKLIE;

	public void LKOLLIOIEBI()
	{
		bool flag = ANKHKMGHHOB.BDHCINAJDOI(IIOABMACGMK.GetComponent<RectTransform>());
		if (flag)
		{
			OMNKJEGBDFA.LAHPNPALPDP = this;
		}
		if (flag && OMNKJEGBDFA.MCNIPAJHLGL != null)
		{
			bool flag2 = NNAKGMKKPLH(OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE);
			EEAOMFOBOPO.LPPAJJGAGKC(flag2 ? JOHBJLDBAFE.INNEMLMMAOL.Valid : JOHBJLDBAFE.INNEMLMMAOL.Invalid);
		}
		else if (OMNKJEGBDFA.MCNIPAJHLGL != null)
		{
			bool flag3 = NNAKGMKKPLH(OMNKJEGBDFA.MCNIPAJHLGL.FEGHKMHMHPE);
			EEAOMFOBOPO.LPPAJJGAGKC(flag3 ? JOHBJLDBAFE.INNEMLMMAOL.CanIn : JOHBJLDBAFE.INNEMLMMAOL.None);
		}
		else if (OMNKJEGBDFA.IKMKPKJLMMA)
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.Disable);
		}
		else
		{
			EEAOMFOBOPO.LPPAJJGAGKC(JOHBJLDBAFE.INNEMLMMAOL.None);
		}
	}

	private void HPOMOPFMMLA(GameObject PJIBLJBPEAO)
	{
		NJEDNGHNLKB nJEDNGHNLKB = HECIANNKDEB();
		if (nJEDNGHNLKB == null)
		{
			ANKHKMGHHOB.HAMFMEHIKFN lNEOFMABEAM = ANKHKMGHHOB.LNEOFMABEAM;
			HJIDLMLOJGF hJIDLMLOJGF = lNEOFMABEAM?.BLPHELPGJIA ?? HJIDLMLOJGF.None;
			if (lNEOFMABEAM != null && lNEOFMABEAM.ICEEOKIEEPA != null && (hJIDLMLOJGF == HJIDLMLOJGF.Repo || hJIDLMLOJGF == HJIDLMLOJGF.Bag || hJIDLMLOJGF == HJIDLMLOJGF.Safe || hJIDLMLOJGF == HJIDLMLOJGF.Season) && OMNKJEGBDFA.PLDFIPDGECC(lNEOFMABEAM.ICEEOKIEEPA, HJIDLMLOJGF.Fast))
			{
				OMNKJEGBDFA.AGFKKOCPICG((uint)JFDBEBMJNEE, lNEOFMABEAM);
			}
		}
		else
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = IIOABMACGMK.transform,
				ICEEOKIEEPA = nJEDNGHNLKB,
				FNABKCDNAAD = JFDBEBMJNEE,
				BLPHELPGJIA = HJIDLMLOJGF.Fast
			});
		}
	}

	public KDICHLANMMG MDHEGGPINOH()
	{
		return new KDICHLANMMG
		{
			KMGKMBGJOCK = HJIDLMLOJGF.Fast,
			MFKPKHGPOCK = (uint)JFDBEBMJNEE,
			FEGHKMHMHPE = HECIANNKDEB()
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void EDJFACODOML(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	public NJEDNGHNLKB HECIANNKDEB()
	{
		RepeatedField<uint> fPGCLNKFNBB = Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= fPGCLNKFNBB.Count)
		{
			return null;
		}
		uint num = fPGCLNKFNBB[JFDBEBMJNEE];
		if (num == 0)
		{
			return null;
		}
		return new NJEDNGHNLKB
		{
			LPPNHNIELOA = num,
			PLOJGEPEHHL = Singleton<MHJIIPMGNOD>.Instance.ICKOGBCPFMG(num)
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public bool NNAKGMKKPLH(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (!OMNKJEGBDFA.PLDFIPDGECC(OIAPNLFMIFI, HJIDLMLOJGF.Fast))
		{
			return false;
		}
		KDICHLANMMG mCNIPAJHLGL = OMNKJEGBDFA.MCNIPAJHLGL;
		if (mCNIPAJHLGL != null && mCNIPAJHLGL.KMGKMBGJOCK == HJIDLMLOJGF.Fast)
		{
			return true;
		}
		if (mCNIPAJHLGL != null && mCNIPAJHLGL.KMGKMBGJOCK != HJIDLMLOJGF.Bag && !Singleton<MHJIIPMGNOD>.Instance.KHJMCCNEHPD(HJIDLMLOJGF.Bag, 1))
		{
			return false;
		}
		return true;
	}

	public bool LENOGEGJKPG(KDICHLANMMG JIFMALDDMLP)
	{
		CNKFAHEEFMP cNKFAHEEFMP = new CNKFAHEEFMP();
		cNKFAHEEFMP._003C_003E4__this = this;
		cNKFAHEEFMP.dragInfo = JIFMALDDMLP;
		ANKHKMGHHOB.ILNFJEDMEOL(cNKFAHEEFMP.dragInfo.FEGHKMHMHPE.LPPNHNIELOA);
		if (NNAKGMKKPLH(cNKFAHEEFMP.dragInfo.FEGHKMHMHPE))
		{
			IKFGDDHAKLL iKFGDDHAKLL = new IKFGDDHAKLL();
			iKFGDDHAKLL.CS_0024_003C_003E8__locals1 = cNKFAHEEFMP;
			NJEDNGHNLKB nJEDNGHNLKB = HECIANNKDEB();
			iKFGDDHAKLL.replaceFastTip = nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.LPPNHNIELOA != iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE.LPPNHNIELOA;
			if (iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.KMGKMBGJOCK == HJIDLMLOJGF.Fast)
			{
				if (iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.MFKPKHGPOCK == JFDBEBMJNEE)
				{
					return true;
				}
				ANKHKMGHHOB.MLBDIJOEAFN(iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE.LPPNHNIELOA);
				Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF(iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.MFKPKHGPOCK, HJIDLMLOJGF.Fast, (uint)JFDBEBMJNEE, HJIDLMLOJGF.Fast, 0u, 0u, null, 0uL, 0uL);
				return true;
			}
			if (iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.KMGKMBGJOCK != HJIDLMLOJGF.Bag)
			{
				HABJPECNIPD CS_0024_003C_003E8__locals12 = new HABJPECNIPD();
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2 = iKFGDDHAKLL;
				ANKHKMGHHOB.MLBDIJOEAFN(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE.LPPNHNIELOA);
				CS_0024_003C_003E8__locals12.bagIndex = 0;
				CS_0024_003C_003E8__locals12.bagIndex = Singleton<MHJIIPMGNOD>.Instance.CFCAHOGICMM(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE, CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.MFKPKHGPOCK, CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.KMGKMBGJOCK, HJIDLMLOJGF.Bag, HBGEGBEDIFP: true, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF((uint)CS_0024_003C_003E8__locals12.bagIndex, HJIDLMLOJGF.Bag, (uint)CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.JFDBEBMJNEE, HJIDLMLOJGF.Fast, 0u, 0u, null, 0uL, 0uL);
						OMNKJEGBDFA.FMFFKNCGGLH(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE, CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals2.replaceFastTip);
					}
				}, 0uL, FACMABGMPMI: false);
				return CS_0024_003C_003E8__locals12.bagIndex >= 0;
			}
			Singleton<MHJIIPMGNOD>.Instance.CKADFGECACF(iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.MFKPKHGPOCK, iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.KMGKMBGJOCK, (uint)JFDBEBMJNEE, HJIDLMLOJGF.Fast, 0u, 0u, null, 0uL, 0uL);
			OMNKJEGBDFA.FMFFKNCGGLH(iKFGDDHAKLL.CS_0024_003C_003E8__locals1.dragInfo.FEGHKMHMHPE, iKFGDDHAKLL.replaceFastTip);
			return true;
		}
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC((cNKFAHEEFMP.dragInfo.KMGKMBGJOCK != HJIDLMLOJGF.Bag && OMNKJEGBDFA.PLDFIPDGECC(cNKFAHEEFMP.dragInfo.FEGHKMHMHPE, HJIDLMLOJGF.Fast) && !Singleton<MHJIIPMGNOD>.Instance.KHJMCCNEHPD(HJIDLMLOJGF.Bag, 1)) ? 2001033 : 2002007));
		return false;
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		RepeatedField<uint> fPGCLNKFNBB = Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB;
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < fPGCLNKFNBB.Count)
		{
			uint num = fPGCLNKFNBB[JFDBEBMJNEE];
			if (num != 0)
			{
				GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(num);
				OFJCCNOKLIE.KJKHOEOBEPE(JLDANEKNAAH: true);
				OFJCCNOKLIE.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(string.Format(BNIKGEOPJOE, HOMJKCMHFCE.OMFPOKKFHHO(num)?.LLHOLOLDGHL ?? 1)));
				if (BMPCFFFHKGM.MFIMCODOLFO)
				{
					ALECGJNLLNK.text = "";
				}
				else
				{
					int num2 = Singleton<MHJIIPMGNOD>.Instance.ICKOGBCPFMG(num);
					ALECGJNLLNK.text = ((num2 == 0) ? "<color=#ca280d>0</color>" : num2.ToString());
				}
			}
			else
			{
				GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
				OFJCCNOKLIE.KJKHOEOBEPE(JLDANEKNAAH: false);
				ALECGJNLLNK.text = "";
			}
		}
		else
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OFJCCNOKLIE.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALECGJNLLNK.text = "";
		}
		int hPKGCLIPCCO = ((JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GHOPNHMDOLI.Length) ? GHOPNHMDOLI[JFDBEBMJNEE] : (JFDBEBMJNEE + 11));
		List<uint> list = Singleton<MHJIIPMGNOD>.Instance.APDFNBMHHLJ((uint)hPKGCLIPCCO);
		if (list.Count <= 0)
		{
			ICHGIPJLLOM.MHCBHMHCEJC("");
			return;
		}
		GJHMGFHCJNA dataById = LKPKEOCIFAI.LEIACMPBMJO.GetDataById(list.get_Item(0));
		ICHGIPJLLOM.MHCBHMHCEJC(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM));
	}

	public IOKLOFLNFLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HHHPJBJJAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICHGIPJLLOM = new JLAOALIBKFD(BGAHBEODJDA.GPJCOMGOKNB().transform);
		MHCKECCEIAH.DCCGIKDBLPO(APHEJNDHGII).onClick = HPOMOPFMMLA;
		MHCKECCEIAH.DCCGIKDBLPO(APHEJNDHGII).onDown = EDJFACODOML;
		EEAOMFOBOPO = new JOHBJLDBAFE(HLKMGIMCGGN.transform);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FDMHEGIFCFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mKey_OP");
		BGAHBEODJDA = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_Btn_InputKeyIcon_PC");
		APHEJNDHGII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESMainPCUseItem");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		HHHPJBJJAAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgGlass");
		OFJCCNOKLIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconColor");
	}
}
