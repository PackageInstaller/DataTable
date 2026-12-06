using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFPCAFJHDPN
{
	[CompilerGenerated]
	private sealed class ICCGMCDHONO
	{
		public IFPCAFJHDPN _003C_003E4__this;

		public AGCFGEGKAGE optionalConf;

		internal void IKPBMLBFOCH(GameObject o)
		{
			List<int> aAKOKEIHKDG = new List<int>
			{
				(int)_003C_003E4__this.BJHIGAPDGBP,
				4,
				0
			};
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
		}

		public ICCGMCDHONO()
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

		internal void IMFOCCJEMGK(GameObject o)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(optionalConf.JJJCIPHCKHN))
			{
				uint num = uint.Parse(optionalConf.JJJCIPHCKHN);
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(dataById);
				}
			}
		}
	}

	public uint BJHIGAPDGBP;

	private Action<IFPCAFJHDPN> AKGEKNHBLAG;

	private AJODGIIMAMM EGBBCNAEALC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image JLAOPHIJGLJ;

	private GFButton NAOJFEMEPIJ;

	private RectTransform AKGOHGBGGEH;

	private RectTransform ICBEICABLIC;

	private GFButton NILJJOGEGOD;

	private RectTransform BLDJJFDKDJN;

	private Button KNGFHHPBIAI;

	private RectTransform IIMJICMGGPB;

	private Image LIKIDELGKHK;

	private ScrollListChild IKLOPAMNBPF;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		AKGOHGBGGEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gray");
		ICBEICABLIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Get");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		KNGFHHPBIAI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Try");
		IIMJICMGGPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnTry");
		LIKIDELGKHK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ElementIcon");
		IKLOPAMNBPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStage");
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(GFDABLKFBKG);
		EBPOFLJGDIC.PKIGGPEMOPA(NILJJOGEGOD.transform, GFDABLKFBKG ? 710079 : 710078);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NEEABHNAAGI(uint IHCHOJFOAAJ, Action<IFPCAFJHDPN> FAPMMFAGJFE, bool ABALNIHDOFL)
	{
		ICCGMCDHONO CS_0024_003C_003E8__locals7 = new ICCGMCDHONO();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		BJHIGAPDGBP = IHCHOJFOAAJ;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLAOPHIJGLJ.sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN("Avatar_Half_" + dataById.KDOFGHLOOCC);
		ICBEICABLIC.gameObject.KLCJCELOAKB(Singleton<JPNCPBHPNLA>.Instance.ODLAOFOHBLF(dataById.HFEHAIICHFN));
		AKGEKNHBLAG = FAPMMFAGJFE;
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = FDLJOFLLPCM;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = (GameObject o) =>
		{
			List<int> aAKOKEIHKDG = new List<int>
			{
				(int)CS_0024_003C_003E8__locals7._003C_003E4__this.BJHIGAPDGBP,
				4,
				0
			};
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
		};
		CS_0024_003C_003E8__locals7.optionalConf = LKPKEOCIFAI.HIOJGMIFDBI.GetDataById(IHCHOJFOAAJ);
		IIMJICMGGPB.gameObject.KLCJCELOAKB(ABALNIHDOFL && CS_0024_003C_003E8__locals7.optionalConf != null && !MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals7.optionalConf.JJJCIPHCKHN));
		EBPOFLJGDIC.BOMPAAMLPKN();
		if (NILJJOGEGOD.enabled)
		{
			EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, NILJJOGEGOD.transform, null, PPMBNIEFEDN.Common_Submit);
		}
		MHCKECCEIAH.DCCGIKDBLPO(KNGFHHPBIAI).onClick = (GameObject o) =>
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals7.optionalConf.JJJCIPHCKHN))
			{
				uint num = uint.Parse(CS_0024_003C_003E8__locals7.optionalConf.JJJCIPHCKHN);
				HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(dataById3);
				}
			}
		};
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.FEEFMPNHIOM);
		LIKIDELGKHK.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IHCHOJFOAAJ);
		if (eOICOPLMKAL != null)
		{
			if (EGBBCNAEALC == null)
			{
				EGBBCNAEALC = new AJODGIIMAMM(IKLOPAMNBPF.GHHMGPGKEBD());
			}
			EGBBCNAEALC.PKBKGFGNFBL(eOICOPLMKAL.LLAAIHEOMDD);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<IFPCAFJHDPN> FAPMMFAGJFE)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLAOPHIJGLJ.sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN("Avatar_Half_" + dataById.KDOFGHLOOCC);
		AKGOHGBGGEH.gameObject.KLCJCELOAKB(Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE < LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB);
		ICBEICABLIC.gameObject.KLCJCELOAKB(Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE >= LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB && Singleton<JPNCPBHPNLA>.Instance.ODLAOFOHBLF(dataById.HFEHAIICHFN));
		NILJJOGEGOD.enabled = Singleton<HAICIEFCEOB>.Instance.PEOLAACDBOE >= LKPKEOCIFAI.HJEOEEHIBHG.IIKPAPEACPB;
		EBPOFLJGDIC.BOMPAAMLPKN();
		if (NILJJOGEGOD.enabled)
		{
			EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, NILJJOGEGOD.transform, null, PPMBNIEFEDN.Common_Submit);
		}
		AKGEKNHBLAG = FAPMMFAGJFE;
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = FDLJOFLLPCM;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = (GameObject BPHHALPPCME) =>
		{
			List<int> aAKOKEIHKDG = new List<int>
			{
				(int)BJHIGAPDGBP,
				4,
				0
			};
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
		};
		MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.FEEFMPNHIOM);
		LIKIDELGKHK.sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
	}

	[CompilerGenerated]
	private void JBLIANGNLIM(GameObject BPHHALPPCME)
	{
		List<int> aAKOKEIHKDG = new List<int>
		{
			(int)BJHIGAPDGBP,
			4,
			0
		};
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
	}

	public IFPCAFJHDPN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}
}
