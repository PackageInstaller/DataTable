using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PHANGLGMLIG : IMLIHOEEPCL
{
	private class AHCMHJKINGE
	{
		public COHMCCLHAPG GBHEEMBOAEC;

		public LDLDDKKCPLH AEMNBFLDPLA;

		public AHCMHJKINGE()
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

		public bool FFCPKNEIDJI()
		{
			if (AEMNBFLDPLA != null)
			{
				return AEMNBFLDPLA.AOJLKMGGJCD();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class MLJNMAJDBGK
	{
		public EOICOPLMKAL gunCmdData;

		public PHANGLGMLIG _003C_003E4__this;

		internal void NCEKAFMDNJC(bool _)
		{
			ANPJKHEHOBH.PNOFIBBOFJM jKDLNFGCMHA = new ANPJKHEHOBH.PNOFIBBOFJM(gunCmdData, _003C_003E4__this.IAJBDPGFADP, null, ReplaceableModel.NCAMMDGGFNF.Fight, ReplaceableModel.JGNODIPFEKB.Barrack)
			{
				BHFMBDJADCM = true,
				CDEJOMMPKLC = true
			};
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, new ABNNCPJHHMN(_003C_003E4__this.IAJBDPGFADP.AHIMLLJCLLP, jKDLNFGCMHA));
		}

		public MLJNMAJDBGK()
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

	private List<AHCMHJKINGE> EADGMFEBPFB = new List<AHCMHJKINGE>();

	private FNHNMNFDBKA APMAENFCPAM;

	private LDLDDKKCPLH EAGAPEOIPBJ;

	private OOEDOMCFFAM IAJBDPGFADP;

	private bool EGIPHAPNDMJ;

	private Animator EOBHELMIIEL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	private GFButton FGLJKIECFBC;

	private GFButton NFNCHDNEKEJ;

	private GFButton IKPDKCOKGCP;

	private RectTransform HDBHGGOMEAC;

	private RectTransform GGEMJHDHNAF;

	private RectTransform FNCLHAMFJDH;

	private Text PMJNMNCODMF;

	private Text BFHCDDBABKH;

	private GFButton OGIFLEFHDFE;

	private RectTransform FJDDOHKGNCK;

	private GFButton AIPBNCDFPMP;

	private ScrollListChild GGEIKLEOAFP;

	private RectTransform AKKAKMDIPAL;

	private ScrollListChild MEBPPGBJCDB;

	private ImageGroupColor PCDEDMBJJFP;

	private Animator KNLOEPNJDIK;

	private RectTransform KDNNFLBOADN;

	private ScrollListChild CKKBFFAODAI;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private Text AEAEMNGPIFA;

	private Text MCKDIJJNMLD;

	private Text NEFMBNJFKPD;

	private Text NAMLHGHNCCE;

	private Image IBHCEFLAIKB;

	private Image OKKOGPIOIJM;

	private Image JACADCHOLAN;

	private GFButton FFMKONOGMHJ;

	private Image LLEONINPLOD;

	private RectTransform JJGICLFADDA;

	private RectTransform OKLDBLBAHGG;

	private RectTransform KPLMBLGFGHB;

	private RectTransform CGAPMENKHDN;

	private RectTransform PPMDFHMGJJI;

	private RectTransform IGLDCNHPOBF;

	private Image FDDLDACIDGD;

	private void OHLNCBHLPEA()
	{
		if (!ONJFDOHMDKF)
		{
			EOBHELMIIEL.SetTrigger("Switch");
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		for (int i = 0; i < EADGMFEBPFB.Count; i++)
		{
			EADGMFEBPFB.get_Item(i).GBHEEMBOAEC?.MHEEICBDOEE();
		}
		EADGMFEBPFB.Clear();
		APMAENFCPAM?.MHEEICBDOEE();
		APMAENFCPAM = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		FGLJKIECFBC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpAppearance");
		NFNCHDNEKEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GroDorm");
		IKPDKCOKGCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpVideo");
		HDBHGGOMEAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAppearance");
		GGEMJHDHNAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroDorm");
		FNCLHAMFJDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpVideo");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		FJDDOHKGNCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPart");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Part");
		GGEIKLEOAFP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Discount");
		AKKAKMDIPAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGoto");
		MEBPPGBJCDB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Tab");
		PCDEDMBJJFP = EBPOFLJGDIC.GMBACJEEACH<ImageGroupColor>("mGroupColor_Avatar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KDNNFLBOADN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Push");
		CKKBFFAODAI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Push");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		NEFMBNJFKPD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BargainLabel");
		NAMLHGHNCCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiscountTicketRemainTime");
		IBHCEFLAIKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco1");
		OKKOGPIOIJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco2");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		LLEONINPLOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgSkinLogo");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		CGAPMENKHDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BargainLabel");
		PPMDFHMGJJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiscountTicket");
		IGLDCNHPOBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkinWedding");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
	}

	public override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public PHANGLGMLIG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIOABMACGMK.gameObject.GetComponent<Animator>();
	}

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override void HEKGDJBHLCE()
	{
	}

	private bool IKNEJOCDMFM()
	{
		if (EAGAPEOIPBJ != null && EAGAPEOIPBJ.AOJLKMGGJCD())
		{
			return false;
		}
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103604));
		OOBMAFNFHCM();
		return true;
	}

	public override void CCCEDIBMMAM()
	{
		base.CCCEDIBMMAM();
		EOBHELMIIEL.Play("FadeIn");
	}

	private void DPPLMCHMJPC(GameObject PJIBLJBPEAO)
	{
		if (IKNEJOCDMFM() || EAGAPEOIPBJ == null)
		{
			return;
		}
		OIIOOCMHDAO.FKFDJMPHOPJ(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM, 5u, EAGAPEOIPBJ.IHCHOJFOAAJ);
		if (Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(EAGAPEOIPBJ))
		{
			MLJNMAJDBGK CS_0024_003C_003E8__locals8 = new MLJNMAJDBGK();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.gunCmdData = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IAJBDPGFADP.AHIMLLJCLLP);
			if (CS_0024_003C_003E8__locals8.gunCmdData == null)
			{
				CS_0024_003C_003E8__locals8.gunCmdData = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(IAJBDPGFADP.AHIMLLJCLLP, GLOELFEHPNK: true);
			}
			Singleton<KPAPOJAFCEN>.Instance.EMDBMPGBOJC(CS_0024_003C_003E8__locals8.gunCmdData, IAJBDPGFADP.IHCHOJFOAAJ, (bool _) =>
			{
				ANPJKHEHOBH.PNOFIBBOFJM jKDLNFGCMHA2 = new ANPJKHEHOBH.PNOFIBBOFJM(CS_0024_003C_003E8__locals8.gunCmdData, CS_0024_003C_003E8__locals8._003C_003E4__this.IAJBDPGFADP, null, ReplaceableModel.NCAMMDGGFNF.Fight, ReplaceableModel.JGNODIPFEKB.Barrack)
				{
					BHFMBDJADCM = true,
					CDEJOMMPKLC = true
				};
				Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, new ABNNCPJHHMN(CS_0024_003C_003E8__locals8._003C_003E4__this.IAJBDPGFADP.AHIMLLJCLLP, jKDLNFGCMHA2));
			});
		}
		else if (EAGAPEOIPBJ.PJCOINFBAFE)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)EAGAPEOIPBJ.KMDJNEJNOAM);
		}
		else if (EAGAPEOIPBJ.NHNONCOPGKP)
		{
			IBJCENFDKEK.PGPCBGKGDNP jKDLNFGCMHA = new IBJCENFDKEK.PGPCBGKGDNP
			{
				GLMHFKJLMDP = IAJBDPGFADP.AHIMLLJCLLP,
				NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes,
				OPKMALFJPLH = IAJBDPGFADP.IHCHOJFOAAJ
			};
			Singleton<IHNCCNCGBBM>.Instance.KKGLEBGLMLO(OPAIOHOAACK.Barrack, new FGOOMGOBHMK(IAJBDPGFADP.AHIMLLJCLLP, jKDLNFGCMHA));
		}
		else
		{
			PDOCNHDPILG.LMNJKPJOPIG(260048);
		}
	}

	private void ELHBPLCHPKG()
	{
		bool flag = Singleton<ELCLECKEIGP>.Instance.KLIGLMJHGAD(IAJBDPGFADP.IHCHOJFOAAJ);
		FDDLDACIDGD.gameObject.transform.parent.KJKHOEOBEPE(!flag);
		IGLDCNHPOBF.KJKHOEOBEPE(flag);
	}

	private void JAGJFKDFPGI()
	{
		if (JOOFBDNBCEG(EAGAPEOIPBJ.IHCHOJFOAAJ, out var BAEIAAKFLBN))
		{
			if (APMAENFCPAM == null)
			{
				APMAENFCPAM = new FNHNMNFDBKA(CKKBFFAODAI.JBJILGPFMHJ());
			}
			LDLDDKKCPLH aEMNBFLDPLA = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(BAEIAAKFLBN.EEONJILHNMF);
			APMAENFCPAM.EHHDIGMOFAA(aEMNBFLDPLA);
			APMAENFCPAM.HACMGHNIMIE(APCFNMEIDEM.JJGIPFFFDLA(BAEIAAKFLBN.JLIOINNMGFA));
			KDNNFLBOADN.gameObject.SetActive(value: true);
		}
		else
		{
			KDNNFLBOADN.gameObject.SetActive(value: false);
		}
	}

	private void EKAPMIBEOCN()
	{
		OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		CGAPMENKHDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		JJGICLFADDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(EAGAPEOIPBJ))
		{
			return;
		}
		OKLDBLBAHGG.KJKHOEOBEPE(EAGAPEOIPBJ.DPNEGCDHJHI != 0);
		if (EAGAPEOIPBJ.DPNEGCDHJHI != 0L)
		{
			AEAEMNGPIFA.text = EAGAPEOIPBJ.OEMMIPHLAGD;
		}
		KPLMBLGFGHB.KJKHOEOBEPE(EAGAPEOIPBJ.JOPFAHLGKHJ || EAGAPEOIPBJ.OBEKMJGNOBK);
		IJEJOMCEIAJ.MEIHNLPJNHI(MCKDIJJNMLD, EAGAPEOIPBJ);
		switch (EAGAPEOIPBJ.KFLGEBPKECI())
		{
		case GMALPIDMFKE.BargainActivity:
		{
			MCKDIJJNMLD.text = HOMJKCMHFCE.OEFJKLGKDEC(600010) + "(" + (EAGAPEOIPBJ.JOPFAHLGKHJ ? EAGAPEOIPBJ.KDGKKGHHEIN : EAGAPEOIPBJ.BNHKCGFHEPN) + ")";
			CGAPMENKHDN.KJKHOEOBEPE(JLDANEKNAAH: true);
			TimeSpan lFKBGHAIOAA2 = TimeSpan.FromSeconds(EAGAPEOIPBJ.ODNGELELIJA());
			string text2 = Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA2);
			NEFMBNJFKPD.text = HOMJKCMHFCE.OEFJKLGKDEC(279015, text2);
			break;
		}
		case GMALPIDMFKE.DiscountTicket:
		{
			PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: true);
			long num = EAGAPEOIPBJ.ODNGELELIJA();
			if (num >= 0)
			{
				TimeSpan lFKBGHAIOAA = TimeSpan.FromSeconds(num);
				string text = Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA);
				NAMLHGHNCCE.text = HOMJKCMHFCE.OEFJKLGKDEC(279054, text);
			}
			break;
		}
		}
		JJGICLFADDA.KJKHOEOBEPE(OKLDBLBAHGG.gameObject.activeSelf || KPLMBLGFGHB.gameObject.activeSelf || CGAPMENKHDN.gameObject.activeSelf || PPMDFHMGJJI.gameObject.activeSelf);
	}

	private void BJCBPJDFKNI(COHMCCLHAPG OIAPNLFMIFI)
	{
		AHCMHJKINGE aHCMHJKINGE = PMPGDLKBBKB(OIAPNLFMIFI);
		if (aHCMHJKINGE != null)
		{
			if (!aHCMHJKINGE.FFCPKNEIDJI())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103604));
				OOBMAFNFHCM();
			}
			else
			{
				DPBPPEGLHIP(aHCMHJKINGE);
				OHLNCBHLPEA();
			}
		}
	}

	public override void OHFINPJHGHO()
	{
		if (!EGIPHAPNDMJ)
		{
			PPFJLPBPNIJ();
			EGIPHAPNDMJ = true;
		}
		OOBMAFNFHCM();
	}

	private void DPBPPEGLHIP(AHCMHJKINGE OIACPGFHFKJ)
	{
		foreach (AHCMHJKINGE item in EADGMFEBPFB)
		{
			item.GBHEEMBOAEC.NKKEJDKGIKJ(item == OIACPGFHFKJ);
		}
		if (IMGJCKONECM != null)
		{
			IMGJCKONECM.LNPHMFPIMCN = OIACPGFHFKJ.AEMNBFLDPLA.IHCHOJFOAAJ;
		}
		EAGAPEOIPBJ = OIACPGFHFKJ.AEMNBFLDPLA;
		KHLHEMECDPM kHLHEMECDPM = EAGAPEOIPBJ.NDNLKANMBJF();
		if (EAGAPEOIPBJ.HNBNOGKEIIL == null || EAGAPEOIPBJ.HNBNOGKEIIL.Count == 0)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(EAGAPEOIPBJ.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (oIJFLKHENML == null)
		{
			return;
		}
		IAJBDPGFADP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
		if (IAJBDPGFADP == null)
		{
			return;
		}
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + IAJBDPGFADP.CLPIBAHMDDP);
		BFHCDDBABKH.text = kHLHEMECDPM.LOFOELMBDBM.EFBNCCHMFCE;
		PCDEDMBJJFP.HEJDOGFIPMM(BJELBPNBMGF.JPDCCPKBBJJ(IAJBDPGFADP.DEMILDDLMBN));
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IAJBDPGFADP.AFALBEJNOGK);
		PMJNMNCODMF.text = dataById?.LOFOELMBDBM?.EFBNCCHMFCE;
		GDBADMBODGN.KJKHOEOBEPE(IAJBDPGFADP.FLDHOOJKOOH != 1);
		AMHIJDNANLG.KJKHOEOBEPE(IAJBDPGFADP.FLDHOOJKOOH == 1);
		if (!MFOJJCADFLK.FNGCCMMKDEK(IAJBDPGFADP.NKBLLIDEIHL))
		{
			LLEONINPLOD.KJKHOEOBEPE(JLDANEKNAAH: true);
			LLEONINPLOD.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/SkinLogo/" + IAJBDPGFADP.NKBLLIDEIHL);
		}
		else
		{
			LLEONINPLOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		EKAPMIBEOCN();
		if (kHLHEMECDPM.MGAGFIDCLEL.Count > 0)
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(kHLHEMECDPM.MGAGFIDCLEL[0]);
			if (dataById2 != null)
			{
				FDDLDACIDGD.sprite = APCFNMEIDEM.LACOLGMKKAJ(dataById2.HJANMMINPGN);
			}
		}
		ELHBPLCHPKG();
		JAGJFKDFPGI();
		HDBHGGOMEAC.KJKHOEOBEPE(kHLHEMECDPM.MGAGFIDCLEL.Count > 0);
		GGEMJHDHNAF.KJKHOEOBEPE(IAJBDPGFADP.FLDHOOJKOOH != 1 && IAJBDPGFADP.DHDIDCIBCCN != 0);
		FNCLHAMFJDH.KJKHOEOBEPE(!Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(EAGAPEOIPBJ) && IAJBDPGFADP.KKGGKKJLEFG >= 5);
		FJDDOHKGNCK.KJKHOEOBEPE(Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(IAJBDPGFADP));
		OHLNCBHLPEA();
	}

	private void IINNCIEKELB()
	{
		List<LDLDDKKCPLH> list = DMHEGIDNBIH();
		int num = 0;
		foreach (LDLDDKKCPLH item in list)
		{
			AHCMHJKINGE aHCMHJKINGE = new AHCMHJKINGE
			{
				GBHEEMBOAEC = new COHMCCLHAPG(MEBPPGBJCDB.JBJILGPFMHJ()),
				AEMNBFLDPLA = item
			};
			aHCMHJKINGE.GBHEEMBOAEC.MPCNKJNKGOL(num, item, BJCBPJDFKNI);
			EADGMFEBPFB.Add(aHCMHJKINGE);
			num++;
		}
		if (EADGMFEBPFB.Count <= 0)
		{
			return;
		}
		AHCMHJKINGE aHCMHJKINGE2 = null;
		if (IMGJCKONECM != null && IMGJCKONECM.LNPHMFPIMCN > 0)
		{
			aHCMHJKINGE2 = EADGMFEBPFB.Find((AHCMHJKINGE ILNNHDBMNMF) => ILNNHDBMNMF.AEMNBFLDPLA.IHCHOJFOAAJ == (uint)IMGJCKONECM.LNPHMFPIMCN);
		}
		DPBPPEGLHIP(aHCMHJKINGE2 ?? EADGMFEBPFB.get_Item(0));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HDNOMOACAKP(GameObject PJIBLJBPEAO)
	{
		if (!IKNEJOCDMFM() && EAGAPEOIPBJ != null)
		{
			IJEJOMCEIAJ.NNHGDPLJMAL(EAGAPEOIPBJ);
		}
	}

	private void PPFJLPBPNIJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FGLJKIECFBC).onClick = HDNOMOACAKP;
		ButtonEventTriggerListener.GMBACJEEACH(NFNCHDNEKEJ).onClick = FJBEHAGHIBN;
		ButtonEventTriggerListener.GMBACJEEACH(IKPDKCOKGCP).onClick = BPBOECELGNO;
		ButtonEventTriggerListener.GMBACJEEACH(OGIFLEFHDFE).onClick = PENPJMOFLIJ;
		ButtonEventTriggerListener.GMBACJEEACH(AIPBNCDFPMP).onClick = AFHEODOLNAO;
		Button button = AKKAKMDIPAL.GetComponent<UIContainer>().BAELAHFIHKD();
		if (button != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(button).onClick = DPPLMCHMJPC;
		}
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = HDNOMOACAKP;
	}

	[CompilerGenerated]
	private bool PGEEBBKOPBC(AHCMHJKINGE ILNNHDBMNMF)
	{
		return ILNNHDBMNMF.AEMNBFLDPLA.IHCHOJFOAAJ == (uint)IMGJCKONECM.LNPHMFPIMCN;
	}

	private void PENPJMOFLIJ(GameObject PJIBLJBPEAO)
	{
		if (!IKNEJOCDMFM() && IAJBDPGFADP != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(IAJBDPGFADP));
		}
	}

	private void FJBEHAGHIBN(GameObject PJIBLJBPEAO)
	{
		if (!IKNEJOCDMFM() && IAJBDPGFADP != null)
		{
			Singleton<CBKFICBBIIB>.Instance.EOOODGEJEOF(IAJBDPGFADP.AHIMLLJCLLP, IAJBDPGFADP.IHCHOJFOAAJ);
		}
	}

	private List<LDLDDKKCPLH> DMHEGIDNBIH()
	{
		List<LDLDDKKCPLH> list = new List<LDLDDKKCPLH>();
		HBEHJGBBNDB dataById = LKPKEOCIFAI.PFCLPIBLOFE.GetDataById(1L);
		if (dataById == null)
		{
			return list;
		}
		List<FOJHPAKEMGD> list2 = new List<FOJHPAKEMGD>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			FOJHPAKEMGD dataById2 = LKPKEOCIFAI.GHKKHBMCDKO.GetDataById(item);
			if (dataById2 != null)
			{
				list2.Add(dataById2);
			}
		}
		list2.Sort((FOJHPAKEMGD a, FOJHPAKEMGD b) =>
		{
			LDLDDKKCPLH kNJIBGLMBJP = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(a.FPLAAHCJOOB);
			LDLDDKKCPLH kNJIBGLMBJP2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(b.FPLAAHCJOOB);
			bool flag = Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(kNJIBGLMBJP);
			bool flag2 = Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(kNJIBGLMBJP2);
			return (flag != flag2) ? flag.CompareTo(flag2) : a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH);
		});
		foreach (FOJHPAKEMGD item2 in list2)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item2.FPLAAHCJOOB);
			if (lDLDDKKCPLH != null && lDLDDKKCPLH.AOJLKMGGJCD() && !Singleton<OILGONAIODM>.Instance.JFIBHPECFCO(lDLDDKKCPLH))
			{
				list.Add(lDLDDKKCPLH);
				if (list.Count == 4)
				{
					return list;
				}
			}
		}
		return list;
	}

	public override void OOBMAFNFHCM()
	{
		for (int i = 0; i < EADGMFEBPFB.Count; i++)
		{
			EADGMFEBPFB.get_Item(i).GBHEEMBOAEC?.MHEEICBDOEE();
		}
		EADGMFEBPFB.Clear();
		EAGAPEOIPBJ = null;
		IAJBDPGFADP = null;
		IINNCIEKELB();
		ACICCCDGLIF = EADGMFEBPFB.Count == 0;
		if (ACICCCDGLIF)
		{
			JCJADPKHECA?.Invoke();
		}
	}

	private void AFHEODOLNAO(GameObject PJIBLJBPEAO)
	{
		if (!IKNEJOCDMFM() && IAJBDPGFADP != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(IAJBDPGFADP, GNHHLMOFCEC.LIDIICAHPEO.RepalceableModel));
		}
	}

	private void BPBOECELGNO(GameObject PJIBLJBPEAO)
	{
		if (!IKNEJOCDMFM() && IAJBDPGFADP != null)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IAJBDPGFADP.AHIMLLJCLLP);
			if (dataById != null)
			{
				Singleton<NMNOFEHKGAE>.Instance.CBFJKKCOHHG(IAJBDPGFADP.IHCHOJFOAAJ, dataById.FBCJAAKEGHB);
			}
		}
	}

	private AHCMHJKINGE PMPGDLKBBKB(COHMCCLHAPG OIAPNLFMIFI)
	{
		foreach (AHCMHJKINGE item in EADGMFEBPFB)
		{
			if (item.GBHEEMBOAEC == OIAPNLFMIFI)
			{
				return item;
			}
		}
		return null;
	}

	private bool JOOFBDNBCEG(uint LBDGPDDJFGL, out PCMAAENBGJJ BAEIAAKFLBN)
	{
		BAEIAAKFLBN = null;
		JNAOBLNEBGH dataById = LKPKEOCIFAI.ANEIHENDENE.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (BAEIAAKFLBN != null && BAEIAAKFLBN.IHCHOJFOAAJ < dataById.BJHIGAPDGBP[i])
			{
				continue;
			}
			PCMAAENBGJJ dataById2 = LKPKEOCIFAI.KNNCKCBECIO.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.MACDBCOMCLN <= num && dataById2.LKHOJFPFBAF >= num)
			{
				KHLHEMECDPM lIBJHDKCLGM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById2.EEONJILHNMF).NDNLKANMBJF();
				if (Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(lIBJHDKCLGM))
				{
					BAEIAAKFLBN = dataById2;
				}
			}
		}
		return BAEIAAKFLBN != null;
	}

	protected override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}
}
