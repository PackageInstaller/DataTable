using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLDLIPLLOMB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KGOJLOGHJFH
	{
		public uint JBNLGMDCFFI;

		public uint IPOPMAMCKGL;

		public List<uint> DGENDJHBAOM;

		public uint HMHKNJLLGDK;

		public KGOJLOGHJFH()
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

		public static KGOJLOGHJFH NLNDEEOIHNC(uint JBNLGMDCFFI, uint IPOPMAMCKGL, List<uint> DGENDJHBAOM, uint HMHKNJLLGDK)
		{
			return new KGOJLOGHJFH
			{
				JBNLGMDCFFI = JBNLGMDCFFI,
				IPOPMAMCKGL = IPOPMAMCKGL,
				DGENDJHBAOM = DGENDJHBAOM,
				HMHKNJLLGDK = HMHKNJLLGDK
			};
		}
	}

	private KGOJLOGHJFH MLPEHLKDLNO;

	private List<LNLJGMHNLFK> FJAJKLJGFFD = new List<LNLJGMHNLFK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text PEDNAMCAMIM;

	private GFButton EAKKMIPIHLG;

	private Image NALGFEGIOJM;

	private Text DCLHIBHKHKB;

	private RectTransform MMJDLBKLMAM;

	private Text HFNPHAELKID;

	private Text HPLNCAGPOOH;

	private Text PKFKHBDEMNG;

	private TextImgColorList KNKJNMJOFAB;

	private Text DAABPJDNFDI;

	private Button GDAFPBPJKPG;

	private Image LBHEJMDLBEI;

	private RectTransform HCCCMKBBEIF;

	private TextImgColorList BCENNPJBJCA;

	private Text PPFFFOAFMFP;

	private RectTransform BFOAOPOGMFH;

	private RectTransform IBNHMFCBEIJ;

	private ScrollListChild DLFGLLFHBEI;

	private RectTransform GLLHFODIKNH;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PEDNAMCAMIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumScore");
		EAKKMIPIHLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Statistics ");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MMJDLBKLMAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScore");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		HPLNCAGPOOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level_1");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		KNKJNMJOFAB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Bg");
		DAABPJDNFDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficulty_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BCENNPJBJCA = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Light");
		PPFFFOAFMFP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SingleNumScore");
		BFOAOPOGMFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SingleNew");
		IBNHMFCBEIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TotalNew");
		DLFGLLFHBEI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_HeadContent");
		GLLHFODIKNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHurt");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LNMNPDDOKOJ()
	{
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(MLPEHLKDLNO.JBNLGMDCFFI);
		HPLNCAGPOOH.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		if (dataById.CNIAKPFKFJF == 1)
		{
			DAABPJDNFDI.text = HOMJKCMHFCE.OEFJKLGKDEC(660010);
			KNKJNMJOFAB.JPMGGLICMPB(1);
		}
		else if (dataById.CNIAKPFKFJF == 2)
		{
			DAABPJDNFDI.text = HOMJKCMHFCE.OEFJKLGKDEC(660011);
			KNKJNMJOFAB.JPMGGLICMPB(0);
		}
		else if (dataById.CNIAKPFKFJF == 3)
		{
			DAABPJDNFDI.text = HOMJKCMHFCE.OEFJKLGKDEC(660012);
			KNKJNMJOFAB.JPMGGLICMPB(2);
		}
		PICCAADLCED dataById2 = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(MLPEHLKDLNO.HMHKNJLLGDK);
		if (dataById2 != null)
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById2.OEEKFOOGACM);
			DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		(uint, uint) tuple = Singleton<IKLGPGLPCHM>.Instance.KLEMHIKBEJN(MLPEHLKDLNO.JBNLGMDCFFI);
		Singleton<IKLGPGLPCHM>.Instance.KIJKAHPPHCM(MLPEHLKDLNO.JBNLGMDCFFI, tuple.Item1, out var PFBOKALCABJ);
		NALGFEGIOJM.sprite = APCFNMEIDEM.HKAOKHNKAIE("Img_ChessRating_" + PFBOKALCABJ);
		PCOPCDIGOLE(PFBOKALCABJ);
		MMJDLBKLMAM.KJKHOEOBEPE(JLDANEKNAAH: false);
		GLLHFODIKNH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void BBEAAGBLNOK()
	{
		MMJDLBKLMAM.KJKHOEOBEPE(JLDANEKNAAH: true);
		(uint, uint) tuple = Singleton<IKLGPGLPCHM>.Instance.KLEMHIKBEJN(MLPEHLKDLNO.JBNLGMDCFFI);
		PEDNAMCAMIM.text = tuple.Item1.ToString();
		IBNHMFCBEIJ.KJKHOEOBEPE(tuple.Item1 > tuple.Item2);
		GLLHFODIKNH.KJKHOEOBEPE(JLDANEKNAAH: true);
		(ulong, ulong) tuple2 = Singleton<IKLGPGLPCHM>.Instance.CJLDANMBKAL(MLPEHLKDLNO.JBNLGMDCFFI);
		PPFFFOAFMFP.text = tuple2.Item1.ToString();
		BFOAOPOGMFH.KJKHOEOBEPE(tuple2.Item1 > tuple2.Item2);
		DBAJCGGFNIK();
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		DLPLGNHPJKE.BLLBNFNCDLH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LNMNPDDOKOJ();
		BBEAAGBLNOK();
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EAKKMIPIHLG).onClick = BKMOIGKKJNK;
	}

	public CLDLIPLLOMB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KGOJLOGHJFH mLPEHLKDLNO)
		{
			MLPEHLKDLNO = mLPEHLKDLNO;
		}
	}

	private void PCOPCDIGOLE(string PFBOKALCABJ)
	{
		switch (PFBOKALCABJ)
		{
		case "D":
			BCENNPJBJCA.JPMGGLICMPB(0);
			break;
		case "C":
			BCENNPJBJCA.JPMGGLICMPB(1);
			break;
		case "B":
			BCENNPJBJCA.JPMGGLICMPB(2);
			break;
		case "A":
			BCENNPJBJCA.JPMGGLICMPB(3);
			break;
		case "S":
			BCENNPJBJCA.JPMGGLICMPB(4);
			break;
		case "SS":
			BCENNPJBJCA.JPMGGLICMPB(5);
			break;
		case "SSS":
			BCENNPJBJCA.JPMGGLICMPB(6);
			break;
		default:
			BCENNPJBJCA.JPMGGLICMPB(0);
			break;
		}
	}

	private void BKMOIGKKJNK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessSettlementStatisticsDialog);
	}

	private void DBAJCGGFNIK()
	{
		foreach (LNLJGMHNLFK item in FJAJKLJGFFD)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < MLPEHLKDLNO.DGENDJHBAOM.Count; i++)
		{
			LNLJGMHNLFK lNLJGMHNLFK;
			if (i < FJAJKLJGFFD.Count)
			{
				lNLJGMHNLFK = FJAJKLJGFFD.get_Item(i);
			}
			else
			{
				lNLJGMHNLFK = new LNLJGMHNLFK(DLFGLLFHBEI.GHHMGPGKEBD());
				FJAJKLJGFFD.Add(lNLJGMHNLFK);
			}
			lNLJGMHNLFK.CNNENFNFPNP(MLPEHLKDLNO.DGENDJHBAOM.get_Item(i));
			lNLJGMHNLFK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
