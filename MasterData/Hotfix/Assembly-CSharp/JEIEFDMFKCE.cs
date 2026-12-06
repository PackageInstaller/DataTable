using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEIEFDMFKCE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NAKGJCIKHKF
	{
		public uint BNPENNEIKKM = 1u;

		public uint MDOLOIJLDHE;

		public uint BFJLACHNEHM;

		public uint BFLFFCKNHKG;

		public Action<uint> HOLNGGADBOO;

		public int GBDGFGOHFNP;

		public string INLCPEBICPJ;

		public bool PGBMODBENMD;

		public JHCFGJPMEPJ MKEOLDGOINF;
	}

	private NAKGJCIKHKF NIDHDKAAMHH;

	private uint NCJIMHLOBKB;

	private Dictionary<int, MJHJCPICCOD> MDKLMDMBEKH = new Dictionary<int, MJHJCPICCOD>();

	private string EHNKAKBHEGJ;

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

	private RectTransform NJMLBMDELFI;

	private Text PNDCIAEAIHM;

	private RectTransform PKKGANOBBKN;

	private ScrollListChild BEPLGKNGJAL;

	private RectTransform JLOFBLJMDFB;

	private GFButton GKPHONOOMAP;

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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<int, MJHJCPICCOD> item in MDKLMDMBEKH)
		{
			item.Value.MHEEICBDOEE();
		}
		MDKLMDMBEKH.Clear();
	}

	private void EJHOIGDHNOI()
	{
		OIEFHCGAAOA.text = EHNKAKBHEGJ.LDCKJACLBFO(NCJIMHLOBKB);
	}

	private void KIHFBEBELMJ()
	{
	}

	private bool GIGBBJAHMAA()
	{
		for (int i = 0; i < NIDHDKAAMHH.MKEOLDGOINF.OMLJOLDNBOE.Count; i++)
		{
			if (Singleton<KPCJJPMADCP>.Instance.GDJPJPKHPOA(NIDHDKAAMHH.MKEOLDGOINF.OMLJOLDNBOE[i], NIDHDKAAMHH.MKEOLDGOINF.DNKINNAGKKE[i]))
			{
				return true;
			}
		}
		return false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MJPAFFIBBCO()
	{
		if (NCJIMHLOBKB >= NIDHDKAAMHH.MDOLOIJLDHE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
		}
		else
		{
			OGEDFPMHJKH(NCJIMHLOBKB + 1);
		}
	}

	public JEIEFDMFKCE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	[CompilerGenerated]
	private void HJLPPJNNGFG(GameObject PJIBLJBPEAO)
	{
		IGMJLCANPAF();
	}

	private void MCMEDHELELM()
	{
		CLABLAFDPMP.value = NCJIMHLOBKB;
	}

	[CompilerGenerated]
	private void LDOFICOIHOE(GameObject PJIBLJBPEAO)
	{
		EJBFMNFBLOP();
	}

	private void NKDBLKLLPLM()
	{
		PFEHCCOMGJO.NPHPGCCJMMO(NCJIMHLOBKB > NIDHDKAAMHH.BNPENNEIKKM);
		EKOHMAECCPM.NPHPGCCJMMO(NCJIMHLOBKB < NIDHDKAAMHH.MDOLOIJLDHE);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void OABFGHHMFJB()
	{
		uint num = NIDHDKAAMHH.BFLFFCKNHKG * NCJIMHLOBKB;
		EHJJHDDOCPM.text = num.ToString();
		if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(NIDHDKAAMHH.BFJLACHNEHM, KAFGHMIAFED: true, 0L) >= num)
		{
			EHJJHDDOCPM.color = OGHFECDKBND.KOEGBLJCBEI;
		}
		else
		{
			EHJJHDDOCPM.color = OGHFECDKBND.PKGCJACBLPD;
		}
	}

	[CompilerGenerated]
	private void MHGHJCJLAJJ(GameObject PJIBLJBPEAO)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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
		NJMLBMDELFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardContent");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		PKKGANOBBKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CurrencyRoot");
		BEPLGKNGJAL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Reward");
		JLOFBLJMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBtnAutoAdd");
		GKPHONOOMAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoAdd");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NIDHDKAAMHH = MMCIMBBDCPD.CEGOMBCLFEM as NAKGJCIKHKF;
		if (NIDHDKAAMHH == null)
		{
			LoggerHelper.Error("打开自律界面失败,OpenData is null");
			OBBAHOMKLNP();
			return;
		}
		if (NIDHDKAAMHH.BNPENNEIKKM > NIDHDKAAMHH.MDOLOIJLDHE)
		{
			LoggerHelper.Error($"打开自律界面失败, MinRaidCount:{NIDHDKAAMHH.BNPENNEIKKM} 大于MaxRaidCount：{NIDHDKAAMHH.MDOLOIJLDHE}");
			OBBAHOMKLNP();
			return;
		}
		AHPKDCHMMLK.interactable = true;
		CLABLAFDPMP.minValue = NIDHDKAAMHH.BNPENNEIKKM;
		CLABLAFDPMP.maxValue = NIDHDKAAMHH.MDOLOIJLDHE;
		CLABLAFDPMP.value = NIDHDKAAMHH.BNPENNEIKKM;
		IEPKCLBBHAJ.text = NIDHDKAAMHH.BNPENNEIKKM.ToString();
		NMOACOHKBKM.text = NIDHDKAAMHH.MDOLOIJLDHE.ToString();
		NCJIMHLOBKB = NIDHDKAAMHH.BNPENNEIKKM;
		EHNKAKBHEGJ = HOMJKCMHFCE.OEFJKLGKDEC(193010);
		PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(193009);
		if (NIDHDKAAMHH.GBDGFGOHFNP > 0)
		{
			EHNKAKBHEGJ = HOMJKCMHFCE.OEFJKLGKDEC(NIDHDKAAMHH.GBDGFGOHFNP);
		}
		if (!string.IsNullOrEmpty(NIDHDKAAMHH.INLCPEBICPJ))
		{
			PNDCIAEAIHM.text = NIDHDKAAMHH.INLCPEBICPJ;
		}
		PKKGANOBBKN.EJIOKCJNFOL(NIDHDKAAMHH.PGBMODBENMD);
		EAIELJDFLDI();
		IHJMGINJPHL();
		OGEDFPMHJKH(NIDHDKAAMHH.BNPENNEIKKM);
		JLOFBLJMDFB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	private void EJBFMNFBLOP()
	{
		OGEDFPMHJKH(NIDHDKAAMHH.MDOLOIJLDHE);
	}

	[CompilerGenerated]
	private void JMKKMAEOADL(GameObject PJIBLJBPEAO)
	{
		KPHALPGMHAH();
	}

	private void INEGDKFJAKL()
	{
		NJMLBMDELFI.EJIOKCJNFOL(NIDHDKAAMHH.MKEOLDGOINF != null);
		if (NIDHDKAAMHH.MKEOLDGOINF == null)
		{
			return;
		}
		BEPLGKNGJAL.IMOPKEPAJEB(NIDHDKAAMHH.MKEOLDGOINF.OMLJOLDNBOE.Count, (int JFDBEBMJNEE, Transform IIHMKDNGOAA) =>
		{
			uint num = NIDHDKAAMHH.MKEOLDGOINF.OMLJOLDNBOE[JFDBEBMJNEE];
			uint iNBEPFFJIJG = NIDHDKAAMHH.MKEOLDGOINF.DNKINNAGKKE[JFDBEBMJNEE] * NCJIMHLOBKB;
			if (!MDKLMDMBEKH.TryGetValue(JFDBEBMJNEE, out var value))
			{
				value = new MJHJCPICCOD(IIHMKDNGOAA);
				MDKLMDMBEKH.set_Item(JFDBEBMJNEE, value);
			}
			NIBDDEKOMCL nIBDDEKOMCL = Singleton<EEDEOLNDCFF>.Instance.MFMBIPNGOFH(num);
			if (nIBDDEKOMCL != null && Singleton<FDBHFFLALCK>.Instance.DGJMKNMIMIL)
			{
				MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(nIBDDEKOMCL, iNBEPFFJIJG);
				value.BFDNIMKCBJB(nLAAMLBEDBF, null);
			}
			else
			{
				value.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(num), (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		});
	}

	private void IGMJLCANPAF()
	{
		if (NCJIMHLOBKB == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
		}
		else if ((101 != NIDHDKAAMHH.BFJLACHNEHM || Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(NIDHDKAAMHH.BFJLACHNEHM * NCJIMHLOBKB)) && !GIGBBJAHMAA())
		{
			OBBAHOMKLNP();
			NIDHDKAAMHH.HOLNGGADBOO.OIGDDKFNLFK(NCJIMHLOBKB);
		}
	}

	private void OGEDFPMHJKH(uint HHKGPIFHNFE)
	{
		NCJIMHLOBKB = (uint)Mathf.Clamp(HHKGPIFHNFE, NIDHDKAAMHH.BNPENNEIKKM, NIDHDKAAMHH.MDOLOIJLDHE);
		CLABLAFDPMP.value = NCJIMHLOBKB;
		EJHOIGDHNOI();
		MCMEDHELELM();
		NKDBLKLLPLM();
		OABFGHHMFJB();
		INEGDKFJAKL();
	}

	private void IHJMGINJPHL()
	{
		bool flag = NIDHDKAAMHH.BFJLACHNEHM != 0 && NIDHDKAAMHH.BFLFFCKNHKG != 0;
		FHNOBODPJFH.EJIOKCJNFOL(flag);
		if (flag)
		{
			BEPGJNFLCBP.sprite = APCFNMEIDEM.JDOODAFMHIC(NIDHDKAAMHH.BFJLACHNEHM);
		}
	}

	[CompilerGenerated]
	private void GHFDAINLKOB(GameObject PJIBLJBPEAO)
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
	private void MBDJBNOMHIP(int JFDBEBMJNEE, Transform IIHMKDNGOAA)
	{
		uint num = NIDHDKAAMHH.MKEOLDGOINF.OMLJOLDNBOE[JFDBEBMJNEE];
		uint iNBEPFFJIJG = NIDHDKAAMHH.MKEOLDGOINF.DNKINNAGKKE[JFDBEBMJNEE] * NCJIMHLOBKB;
		if (!MDKLMDMBEKH.TryGetValue(JFDBEBMJNEE, out var value))
		{
			value = new MJHJCPICCOD(IIHMKDNGOAA);
			MDKLMDMBEKH.set_Item(JFDBEBMJNEE, value);
		}
		NIBDDEKOMCL nIBDDEKOMCL = Singleton<EEDEOLNDCFF>.Instance.MFMBIPNGOFH(num);
		if (nIBDDEKOMCL != null && Singleton<FDBHFFLALCK>.Instance.DGJMKNMIMIL)
		{
			MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(nIBDDEKOMCL, iNBEPFFJIJG);
			value.BFDNIMKCBJB(nLAAMLBEDBF, null);
		}
		else
		{
			value.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(num), (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	private void EAIELJDFLDI()
	{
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
		PFEHCCOMGJO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KPHALPGMHAH();
		});
		EKOHMAECCPM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MJPAFFIBBCO();
		});
		GKPHONOOMAP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			EJBFMNFBLOP();
		});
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
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			IGMJLCANPAF();
		});
		CLABLAFDPMP.onValueChanged.RemoveAllListeners();
		CLABLAFDPMP.onValueChanged.AddListener(MPAOPABMLEM);
	}

	[CompilerGenerated]
	private void LPLOEPAJBBB(GameObject PJIBLJBPEAO)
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

	private void KPHALPGMHAH()
	{
		if (NCJIMHLOBKB > NIDHDKAAMHH.BNPENNEIKKM)
		{
			OGEDFPMHJKH(NCJIMHLOBKB - 1);
		}
	}

	[CompilerGenerated]
	private void DCGGMMNFILF(GameObject PJIBLJBPEAO)
	{
		MJPAFFIBBCO();
	}

	private void MPAOPABMLEM(float INBEPFFJIJG)
	{
		OGEDFPMHJKH((uint)Mathf.CeilToInt(CLABLAFDPMP.value));
	}
}
