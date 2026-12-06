using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AIEKFGCCPFN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GJKLPFKLBHJ
	{
		public List<PMMKIDDAADL> FBLIMCOFPBN;

		public int IHFMCEDJEIG;

		public GJKLPFKLBHJ()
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

	private int FNABKCDNAAD;

	private List<PMMKIDDAADL> FBLIMCOFPBN;

	private LNOKDFOCKBJ NHFKBIBFKLM;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private Button GDAFPBPJKPG;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private RectTransform IFFKPHHMPPN;

	private RectTransform JEDCPFPIGPG;

	private RectTransform KLIPIJGGAIG;

	private Text NJMNEIFLHJH;

	private RectTransform NDKLGADKMBH;

	private RectTransform ICPHOIDEEAM;

	private Text FAAIAPONOAI;

	private Text MPACINCKEFI;

	private Image IMOFFHDIEAB;

	private Text ANCAELGLGFC;

	private RectTransform BJFJNMBJFOG;

	private RectTransform OHLCHCGPLKH;

	private RectTransform IMLJEMDDOCI;

	private RectTransform NMIHOILFFEM;

	private Image NBGEINCADMC;

	private Animator IIELBLPBLKC;

	private void EPFKOGBAAGC(PMMKIDDAADL DMLAAAJAFLL)
	{
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(DMLAAAJAFLL.KCLMEGHNBAH);
		IANFKFLLLAJ dataById2 = LKPKEOCIFAI.ONDECJDPHJB.GetDataById(dataById.OBMOLPPDAGM);
		FJKOIHNIMCF((MJBABAJDFAN)dataById2.OBMOLPPDAGM);
		NJMNEIFLHJH.text = dataById2.PILCIILECJM.EFBNCCHMFCE;
		NBGEINCADMC.color = OGHFECDKBND.JPDCCPKBBJJ(dataById2.MFNCGBIGOCJ, NBGEINCADMC.color.a);
		NHFKBIBFKLM.PGMOHELLOMG((MJBABAJDFAN)dataById2.OBMOLPPDAGM);
		NDKLGADKMBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICPHOIDEEAM.KJKHOEOBEPE(JLDANEKNAAH: true);
		FAAIAPONOAI.text = DMLAAAJAFLL.KFFJLLOPADB();
		MPACINCKEFI.text = dataById.KMCAAFOHALN.EFBNCCHMFCE;
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
		ANCAELGLGFC.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
		OOEDOMCFFAM dataById4 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById3.LOOJIMMPAKK);
		IMOFFHDIEAB.sprite = APCFNMEIDEM.CEDEKFNOHFJ("Avatar", dataById4.FKDGELDHGHP);
	}

	private void BCOKGMKDPNN(int JFDBEBMJNEE)
	{
		FNABKCDNAAD = JFDBEBMJNEE;
		EPFKOGBAAGC(FBLIMCOFPBN.get_Item(FNABKCDNAAD));
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = EJGBPOBICGA;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = BFBDMFHFIJI;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is GJKLPFKLBHJ gJKLPFKLBHJ)
		{
			FBLIMCOFPBN = gJKLPFKLBHJ.FBLIMCOFPBN;
			FNABKCDNAAD = gJKLPFKLBHJ.IHFMCEDJEIG;
		}
		if (FBLIMCOFPBN == null || FBLIMCOFPBN.Count == 0)
		{
			LoggerHelper.Error("输入的留言列表为空，无法正确显示留言内容，将自动关闭面板");
			OBBAHOMKLNP();
			return;
		}
		IFFKPHHMPPN.KJKHOEOBEPE(FBLIMCOFPBN.Count > 1);
		JEDCPFPIGPG.KJKHOEOBEPE(FBLIMCOFPBN.Count > 1);
		NHFKBIBFKLM = new LNOKDFOCKBJ(KLIPIJGGAIG);
		BAPLPIKFMKH();
		BCOKGMKDPNN(FNABKCDNAAD);
	}

	private void BFBDMFHFIJI(GameObject ILBHDFODPJI)
	{
		IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
		if (FNABKCDNAAD < FBLIMCOFPBN.Count - 1)
		{
			BCOKGMKDPNN(FNABKCDNAAD + 1);
		}
		else
		{
			BCOKGMKDPNN(0);
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = null;
	}

	private void FJKOIHNIMCF(MJBABAJDFAN APHNAKNEGED)
	{
		switch (APHNAKNEGED)
		{
		case MJBABAJDFAN.Sunny:
		case MJBABAJDFAN.Cloudy:
		case MJBABAJDFAN.HighTemperatures:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: true);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case MJBABAJDFAN.Smoggy:
		case MJBABAJDFAN.FloatingDusty:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case MJBABAJDFAN.Rainy:
		case MJBABAJDFAN.ThunderStorm:
		case MJBABAJDFAN.ColdWave:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case MJBABAJDFAN.Cool:
		case MJBABAJDFAN.Snowy:
		case MJBABAJDFAN.Windy:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		default:
			BJFJNMBJFOG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHLCHCGPLKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			IMLJEMDDOCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMIHOILFFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public AIEKFGCCPFN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void EJGBPOBICGA(GameObject ILBHDFODPJI)
	{
		IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
		if (FNABKCDNAAD > 0)
		{
			BCOKGMKDPNN(FNABKCDNAAD - 1);
		}
		else
		{
			BCOKGMKDPNN(FBLIMCOFPBN.Count - 1);
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Left");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		KLIPIJGGAIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeatherGraph");
		NJMNEIFLHJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weather");
		NDKLGADKMBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WetherDetail");
		ICPHOIDEEAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WetherDetailEmpty");
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		MPACINCKEFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MessageContent");
		IMOFFHDIEAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Character");
		ANCAELGLGFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CharacterName");
		BJFJNMBJFOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Snow");
		OHLCHCGPLKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sunny");
		IMLJEMDDOCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Haze");
		NMIHOILFFEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rain");
		NBGEINCADMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeatherColor");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}
}
