using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDPFNLOBAJL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OFDKEAHPHBP
	{
		public uint BNPENNEIKKM = 1u;

		public uint MDOLOIJLDHE;

		public uint BFJLACHNEHM;

		public uint BFLFFCKNHKG;

		public Action<int> HOLNGGADBOO;

		public Func<int, bool> KCPMDLDAPKL;

		public uint JDJIPOCBMDE;

		public uint PJEABIIEBKC;

		public bool KPFOMAHDJOL;

		public bool HGJGEMBKLLL;

		public bool HOCFLLMOHIJ;

		public string JBJLMBFMCAF;

		public bool OMBCLECEJJC = true;

		public bool KAGKDPCMADF;
	}

	private OFDKEAHPHBP DGDHAPMNAGH;

	private int NCJIMHLOBKB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OIEFHCGAAOA;

	private Text EHJJHDDOCPM;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button PFEHCCOMGJO;

	private Button EKOHMAECCPM;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private Slider CLABLAFDPMP;

	private Image BEPGJNFLCBP;

	private RectTransform FHNOBODPJFH;

	private RectTransform MAPPKGKABIM;

	private RectTransform NOBCBEACLNL;

	private Image HEMJKHFFHAK;

	private Text OAPKFHFDHPB;

	private RectTransform JLOFBLJMDFB;

	private GFButton GKPHONOOMAP;

	private RectTransform JPBEHPMNBAJ;

	private Text GPPGILAIIJA;

	private RectTransform DFADEODHLAC;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public static void NPHCFNJDHKI(uint AHODKMPDNEP, uint HIDMHKCBMGC, uint HGKMOHKMAHH, uint JMFJLCEODGI, Action<int> FFEFOLFDGBN, Func<int, bool> MKOPMJIMJEP = null)
	{
		OFDKEAHPHBP oFDKEAHPHBP = new OFDKEAHPHBP();
		oFDKEAHPHBP.BNPENNEIKKM = AHODKMPDNEP;
		oFDKEAHPHBP.MDOLOIJLDHE = HIDMHKCBMGC;
		oFDKEAHPHBP.BFJLACHNEHM = HGKMOHKMAHH;
		oFDKEAHPHBP.BFLFFCKNHKG = JMFJLCEODGI;
		oFDKEAHPHBP.HOLNGGADBOO = FFEFOLFDGBN;
		oFDKEAHPHBP.KCPMDLDAPKL = MKOPMJIMJEP;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDialog, oFDKEAHPHBP);
	}

	private void KCCLKKEDGFL()
	{
		string empty = string.Empty;
		if (DGDHAPMNAGH.JDJIPOCBMDE != 0)
		{
			empty = "{1},{0}:2".LDCKJACLBFO(DGDHAPMNAGH.BFJLACHNEHM, DGDHAPMNAGH.JDJIPOCBMDE);
		}
		else
		{
			empty = ((DGDHAPMNAGH.BFJLACHNEHM != 101 || !DGDHAPMNAGH.KAGKDPCMADF) ? "{0}".LDCKJACLBFO(DGDHAPMNAGH.BFJLACHNEHM) : "{0}:2".LDCKJACLBFO(DGDHAPMNAGH.BFJLACHNEHM));
		}
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: false);
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(empty);
		IEFJJDIPBFP.JPCFHINBFMJ.KEJPNJJNEFB();
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void IMADNKIJAED(GameObject PJIBLJBPEAO)
	{
		FOKLAKMIGLI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DGDHAPMNAGH = MMCIMBBDCPD.CEGOMBCLFEM as OFDKEAHPHBP;
		if (DGDHAPMNAGH == null)
		{
			LoggerHelper.Error("打开自律界面失败,OpenData is null");
			OBBAHOMKLNP();
			return;
		}
		if (DGDHAPMNAGH.BNPENNEIKKM > DGDHAPMNAGH.MDOLOIJLDHE)
		{
			LoggerHelper.Error($"打开自律界面失败, MinRaidCount:{DGDHAPMNAGH.BNPENNEIKKM} 大于MaxRaidCount：{DGDHAPMNAGH.MDOLOIJLDHE}");
			OBBAHOMKLNP();
			return;
		}
		EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		EKOHMAECCPM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OGEDFPMHJKH(NCJIMHLOBKB + 1);
		});
		PFEHCCOMGJO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OGEDFPMHJKH(NCJIMHLOBKB - 1);
		});
		GKPHONOOMAP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OGEDFPMHJKH((int)DGDHAPMNAGH.MDOLOIJLDHE);
		});
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OHMMBNNKADP();
		});
		GKPHONOOMAP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			FOKLAKMIGLI();
		});
		AHPKDCHMMLK.interactable = true;
		FHNOBODPJFH.KJKHOEOBEPE(JLDANEKNAAH: true);
		CLABLAFDPMP.onValueChanged.RemoveAllListeners();
		CLABLAFDPMP.onValueChanged.AddListener(KIHFBEBELMJ);
		BEPGJNFLCBP.sprite = APCFNMEIDEM.JDOODAFMHIC(DGDHAPMNAGH.BFJLACHNEHM);
		NOBCBEACLNL.KJKHOEOBEPE(DGDHAPMNAGH.JDJIPOCBMDE != 0);
		if (DGDHAPMNAGH.JDJIPOCBMDE != 0)
		{
			HEMJKHFFHAK.sprite = APCFNMEIDEM.JDOODAFMHIC(DGDHAPMNAGH.JDJIPOCBMDE);
		}
		CLABLAFDPMP.minValue = DGDHAPMNAGH.BNPENNEIKKM;
		CLABLAFDPMP.maxValue = DGDHAPMNAGH.MDOLOIJLDHE;
		CLABLAFDPMP.value = DGDHAPMNAGH.BNPENNEIKKM;
		IEPKCLBBHAJ.text = DGDHAPMNAGH.BNPENNEIKKM.ToString();
		NMOACOHKBKM.text = DGDHAPMNAGH.MDOLOIJLDHE.ToString();
		OGEDFPMHJKH((int)DGDHAPMNAGH.BNPENNEIKKM);
		JPBEHPMNBAJ.KJKHOEOBEPE(DGDHAPMNAGH.HOCFLLMOHIJ);
		if (DGDHAPMNAGH.HOCFLLMOHIJ)
		{
			GPPGILAIIJA.text = DGDHAPMNAGH.JBJLMBFMCAF;
		}
		KCCLKKEDGFL();
		JLOFBLJMDFB.gameObject.JMHGAPHAOEO(DGDHAPMNAGH.HGJGEMBKLLL);
		GKPHONOOMAP.NPHPGCCJMMO(DGDHAPMNAGH.MDOLOIJLDHE > 1);
		DFADEODHLAC.gameObject.JMHGAPHAOEO(DGDHAPMNAGH.OMBCLECEJJC && DGDHAPMNAGH.BFJLACHNEHM == 101 && Singleton<ELCLECKEIGP>.Instance.JINCGHEACFE);
	}

	private void FOKLAKMIGLI()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(DGDHAPMNAGH.BFJLACHNEHM, 0L) / (int)DGDHAPMNAGH.BFLFFCKNHKG;
		if (num > DGDHAPMNAGH.MDOLOIJLDHE)
		{
			num = (int)DGDHAPMNAGH.MDOLOIJLDHE;
		}
		else if (num < 1)
		{
			num = 1;
		}
		OGEDFPMHJKH(num);
	}

	public HDPFNLOBAJL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OGEDFPMHJKH(Mathf.CeilToInt(CLABLAFDPMP.value));
	}

	[CompilerGenerated]
	private void FAKPLLFNEKM(GameObject PJIBLJBPEAO)
	{
		OHMMBNNKADP();
	}

	private void OGEDFPMHJKH(int HHKGPIFHNFE)
	{
		NCJIMHLOBKB = Mathf.Clamp(HHKGPIFHNFE, (int)DGDHAPMNAGH.BNPENNEIKKM, (int)DGDHAPMNAGH.MDOLOIJLDHE);
		CLABLAFDPMP.value = NCJIMHLOBKB;
		OIEFHCGAAOA.text = NCJIMHLOBKB.ToString();
		PFEHCCOMGJO.NPHPGCCJMMO(NCJIMHLOBKB > DGDHAPMNAGH.BNPENNEIKKM);
		EKOHMAECCPM.NPHPGCCJMMO(NCJIMHLOBKB < DGDHAPMNAGH.MDOLOIJLDHE);
		EHJJHDDOCPM.text = (DGDHAPMNAGH.BFLFFCKNHKG * NCJIMHLOBKB).ToString();
		if (DGDHAPMNAGH.KPFOMAHDJOL)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(DGDHAPMNAGH.BFJLACHNEHM, 0L) >= HHKGPIFHNFE * DGDHAPMNAGH.BFLFFCKNHKG)
			{
				EHJJHDDOCPM.color = BJELBPNBMGF.JPDCCPKBBJJ("325563");
			}
			else
			{
				EHJJHDDOCPM.color = OGHFECDKBND.PKGCJACBLPD;
			}
		}
		if (DGDHAPMNAGH.JDJIPOCBMDE != 0)
		{
			int num = Math.Min((int)DGDHAPMNAGH.PJEABIIEBKC * NCJIMHLOBKB, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(DGDHAPMNAGH.JDJIPOCBMDE, 0L));
			OAPKFHFDHPB.text = num.ToString();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		PFEHCCOMGJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnReduce");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		BEPGJNFLCBP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_CostItem");
		FHNOBODPJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostItem");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		NOBCBEACLNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtendCost");
		HEMJKHFFHAK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ExtendCost");
		OAPKFHFDHPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExtendCost");
		JLOFBLJMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBtnAutoAdd");
		GKPHONOOMAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoAdd");
		JPBEHPMNBAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RaidTip");
		GPPGILAIIJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RaidTip");
		DFADEODHLAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyTip");
	}

	[CompilerGenerated]
	private void NFBCMEBPFGI(GameObject PJIBLJBPEAO)
	{
		OGEDFPMHJKH(NCJIMHLOBKB + 1);
	}

	private void KIHFBEBELMJ(float IMBDBDFDNLH)
	{
		OGEDFPMHJKH(Mathf.CeilToInt(CLABLAFDPMP.value));
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void PCEONJFKDMK(GameObject PJIBLJBPEAO)
	{
		OGEDFPMHJKH(NCJIMHLOBKB - 1);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void JALICJKFHLK(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OHMMBNNKADP()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (DGDHAPMNAGH.KCPMDLDAPKL == null || DGDHAPMNAGH.KCPMDLDAPKL(NCJIMHLOBKB))
		{
			OBBAHOMKLNP();
			if (DGDHAPMNAGH.HOLNGGADBOO != null)
			{
				DGDHAPMNAGH.HOLNGGADBOO.OIGDDKFNLFK(NCJIMHLOBKB);
			}
		}
	}

	[CompilerGenerated]
	private void MCDOJAFIPPC(GameObject PJIBLJBPEAO)
	{
		OGEDFPMHJKH((int)DGDHAPMNAGH.MDOLOIJLDHE);
	}
}
