using System;
using System.Linq;
using System.Runtime.CompilerServices;
using GF2.Data;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPBLPOHELCD
{
	private uint HGIEAMLNFLI;

	private uint JNOBLNEJICK;

	public int BJCIDJFDBED;

	public string MAGEJNCFCBP;

	public DOJMNCEFIOO HOPJAANEKAM;

	public int POBKJLPPEFL;

	public int FKPMFGNHDPJ;

	private Tuple<uint, uint, uint> JGEONFNOOCP;

	private bool CCOECFOGCJI;

	private int OLPMFGDNPMK;

	private CAFIHAANNGN IPGIAMKNAHN;

	[CompilerGenerated]
	private uint ADBCNIEDKKK__BackingField;

	private int APCNEEDIDPM;

	private int FKILCEFOHKC;

	public float KCHFFMAKEDI;

	public bool PGDDEDIDEAF;

	public bool IKFFICPOOHM;

	private static uint EDJPHJBIMBF = uint.MaxValue;

	private static uint CALJMEFDHDL = 0u;

	private int PDIEIDCCPAD;

	private int IIMBHFFBGEG;

	public bool JEBIGLEKIAE;

	public bool DAAIEHKNICJ;

	private static Color LKOOMNLGEHL;

	private static Color CACNELOAOLD;

	private static Color IOONJPALNCD;

	private static uint IGFFBBFFAMM;

	private static uint PADHBBNMKIH;

	private static uint GOLFFANNFPH;

	private static uint KHPFFDDOEKI;

	private static uint PLDPKIHBLPJ;

	private static uint DKBBHCIPPPB;

	private static uint NHPNGKGJBCK;

	private static uint DEDHHOPPFPM;

	private static uint FLHLFEDBCJK;

	public int GILGNJIDNGD;

	public int EFPMHAMPMEB;

	public int ACMPKLEKIPO;

	public int LFONBBCHDAB = 100;

	public uint OILEHOGJLKP => HGIEAMLNFLI;

	public uint BNKKIECDGIJ => HOPJAANEKAM?.CJNEODFGAGP ?? 0;

	public bool LHJEPBOFADJ => CCOECFOGCJI;

	public uint OCDBEMKEIPD => JGEONFNOOCP?.Item3 ?? 0;

	public uint KKDPKKJAADO => JGEONFNOOCP?.Item1 ?? 0;

	public uint NJAPFKJDJBP
	{
		[CompilerGenerated]
		get
		{
			return ADBCNIEDKKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADBCNIEDKKK__BackingField = value;
		}
	}

	public int EPNLOMLHANN => APCNEEDIDPM;

	public int GILJCABHHDL => FKILCEFOHKC;

	public uint AMBMFDHBHGO
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint GJJGCKBCJKC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static uint CDDJLMAGINO
	{
		get
		{
			if (EDJPHJBIMBF == uint.MaxValue)
			{
				ELMIMBOKANA();
			}
			return EDJPHJBIMBF;
		}
	}

	public static uint MHGKDPAAGEF
	{
		get
		{
			if (CALJMEFDHDL == 0)
			{
				ELMIMBOKANA();
			}
			return CALJMEFDHDL;
		}
	}

	public static Color CADGEMNLFGG
	{
		get
		{
			if (LKOOMNLGEHL == default(Color))
			{
				LKOOMNLGEHL = BJELBPNBMGF.JPDCCPKBBJJ("f0af14");
			}
			return LKOOMNLGEHL;
		}
	}

	public static Color IAEMHDLCLEH
	{
		get
		{
			if (CACNELOAOLD == default(Color))
			{
				CACNELOAOLD = BJELBPNBMGF.JPDCCPKBBJJ("00a0e9");
			}
			return CACNELOAOLD;
		}
	}

	public static Color IJPAABNCLCB
	{
		get
		{
			if (IOONJPALNCD == default(Color))
			{
				IOONJPALNCD = BJELBPNBMGF.JPDCCPKBBJJ("1A2C33");
				IOONJPALNCD.a = 0.65f;
			}
			return IOONJPALNCD;
		}
	}

	public static uint HIPIHGJIDBL
	{
		get
		{
			if (IGFFBBFFAMM == 0)
			{
				IGFFBBFFAMM = LKPKEOCIFAI.HJEOEEHIBHG.IAFMPEBNMPO.Keys.First();
			}
			return IGFFBBFFAMM;
		}
	}

	public static uint NCLDFPHALLB
	{
		get
		{
			if (PADHBBNMKIH == 0)
			{
				PADHBBNMKIH = LKPKEOCIFAI.HJEOEEHIBHG.IAFMPEBNMPO.Values.First();
			}
			return PADHBBNMKIH;
		}
	}

	public static uint MIMEEBGKCPD
	{
		get
		{
			if (PLDPKIHBLPJ == 0)
			{
				PLDPKIHBLPJ = LKPKEOCIFAI.HJEOEEHIBHG.NDCOFPEGPNN.Keys.First();
			}
			return PLDPKIHBLPJ;
		}
	}

	public static uint NLGAEFJLFDD
	{
		get
		{
			if (DKBBHCIPPPB == 0)
			{
				DKBBHCIPPPB = LKPKEOCIFAI.HJEOEEHIBHG.NDCOFPEGPNN.Values.First();
			}
			return DKBBHCIPPPB;
		}
	}

	public static uint APNMLNKFNGM
	{
		get
		{
			if (NHPNGKGJBCK == 0)
			{
				NHPNGKGJBCK = LKPKEOCIFAI.HJEOEEHIBHG.FJMLJECGPIB.Keys.First();
			}
			return NHPNGKGJBCK;
		}
	}

	public static uint ENEOJAGGKLO
	{
		get
		{
			if (DEDHHOPPFPM == 0)
			{
				DEDHHOPPFPM = LKPKEOCIFAI.HJEOEEHIBHG.FJMLJECGPIB.Values.First();
			}
			return DEDHHOPPFPM;
		}
	}

	public static uint DIFEOOEIFAJ
	{
		get
		{
			if (FLHLFEDBCJK == 0)
			{
				FLHLFEDBCJK = LKPKEOCIFAI.HJEOEEHIBHG.DHDFHBPNMNC;
			}
			return FLHLFEDBCJK;
		}
	}

	public static bool DNDCLBHBAOF => LKPKEOCIFAI.HJEOEEHIBHG.DNDCLBHBAOF;

	public float KGBMLBFJAKD(int IDPNPHKPLCG)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
			/*Error near IL_0004: Invalid branch target*/;
		}
	}

	private static void ELMIMBOKANA()
	{
		foreach (uint item in LKPKEOCIFAI.MCMLNPALLPL.GetDataById(1L).BJHIGAPDGBP)
		{
			PFDHHENFIFB dataById = LKPKEOCIFAI.JHPAIFEALFK.GetDataById(item);
			EDJPHJBIMBF = Math.Min(dataById.LHGKJNNJAEI, EDJPHJBIMBF);
			CALJMEFDHDL = Math.Max(dataById.LHGKJNNJAEI, CALJMEFDHDL);
		}
	}

	private void FDCPKLDMDLM(uint JFDBEBMJNEE)
	{
		NJAPFKJDJBP = JFDBEBMJNEE;
		DevelopProperty eFKLPICPEEE = (DevelopProperty)Enum.ToObject(typeof(DevelopProperty), JFDBEBMJNEE);
		MAGEJNCFCBP = eFKLPICPEEE.HOLCJGMMEEL();
		HOPJAANEKAM = JPIJOIMLAHE(eFKLPICPEEE.OCIGKCMKFJN());
		if (HOPJAANEKAM == null)
		{
			LoggerHelper.Error("属性转换失败：PropertyId:" + JFDBEBMJNEE + " developProperty:" + eFKLPICPEEE.ToString() + " developProperty.Convert2TableStr:" + eFKLPICPEEE.OCIGKCMKFJN());
		}
	}

	public float DKCOOGJHPAO(int IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
			/*Error near IL_0004: Invalid branch target*/;
		}
	}

	public void GONMKLJGFHI()
	{
		if (IPGIAMKNAHN == null)
		{
			KCHFFMAKEDI = GILJCABHHDL;
			return;
		}
		uint num = 0u;
		Tuple<uint, uint, uint> tuple = BBHMDCAMHIJ.LONNIGPOFDL(IPGIAMKNAHN, (uint)BJCIDJFDBED);
		if (tuple != null)
		{
			num = tuple.Item3;
		}
		Tuple<uint, uint, uint> tuple2 = BBHMDCAMHIJ.COEAHEMCBCP(IPGIAMKNAHN);
		if (tuple2 != null)
		{
			uint item = tuple2.Item1;
			uint item2 = tuple2.Item3;
			DAAIEHKNICJ = BJCIDJFDBED == item;
			EFPMHAMPMEB = (int)(item2 - num);
			float num2 = (float)item / 1000f;
			KCHFFMAKEDI = (float)GILJCABHHDL * (1f + num2);
			PGDDEDIDEAF = POBKJLPPEFL == GFMath.CeilToInt(KCHFFMAKEDI);
		}
	}

	public void IMLFNDFEDFB(Transform OJEBGDAMEPG)
	{
		LuaBindingNew component = OJEBGDAMEPG.GetComponent<LuaBindingNew>();
		if (!(null == component))
		{
			Image gFDCPKOEEAL = component.GMBACJEEACH<Image>("Img_Decompose");
			Image dHHICOMKHLK = component.GMBACJEEACH<Image>("Img_Calibration");
			IMLFNDFEDFB(gFDCPKOEEAL, dHHICOMKHLK);
		}
	}

	public float BNGMNIGLNOB()
	{
		if (KCHFFMAKEDI == 0f)
		{
			return 0f;
		}
		return 1f * (float)POBKJLPPEFL / KCHFFMAKEDI;
	}

	public float KJDEIFPNBIJ()
	{
		if (KCHFFMAKEDI == 0f)
		{
			return 0f;
		}
		return 1f * (float)GILJCABHHDL / KCHFFMAKEDI;
	}

	public PPBLPOHELCD HKDNAMMGMDH()
	{
		bool flag = false;
		if (IPGIAMKNAHN != null)
		{
			Tuple<uint, uint, uint> tuple = BBHMDCAMHIJ.LONNIGPOFDL(IPGIAMKNAHN, (uint)BJCIDJFDBED);
			if (tuple != null)
			{
				CDICNAMNCEH(tuple);
				flag = true;
			}
		}
		if (flag)
		{
			return this;
		}
		return null;
	}

	private DOJMNCEFIOO JPIJOIMLAHE(string LOFOELMBDBM)
	{
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			if (LOFOELMBDBM == LKPKEOCIFAI.GFJAIFMDLKN[i].MGAHHAMNLIM)
			{
				return LKPKEOCIFAI.GFJAIFMDLKN[i];
			}
		}
		return null;
	}

	public void BLCAGHCHMBD(Text EFAOABPGIJN)
	{
		EFAOABPGIJN.color = (JEBIGLEKIAE ? CADGEMNLFGG : IJPAABNCLCB);
		if (JEBIGLEKIAE)
		{
			EFAOABPGIJN.text = HOMJKCMHFCE.OEFJKLGKDEC(310071);
		}
		else if (HOPJAANEKAM.PEHPKKFOKGN == 2)
		{
			string format = "+{0}%~{1}%";
			EFAOABPGIJN.text = string.Format(format, (float)PDIEIDCCPAD / 10f, (float)IIMBHFFBGEG / 10f);
		}
		else
		{
			string format = "+{0}~{1}";
			EFAOABPGIJN.text = string.Format(format, PDIEIDCCPAD, IIMBHFFBGEG);
		}
	}

	public void CDICNAMNCEH(Tuple<uint, uint, uint> INGBMEMELHK)
	{
		JGEONFNOOCP = INGBMEMELHK;
	}

	public float DBPENCIJMMP()
	{
		if (KCHFFMAKEDI == 0f)
		{
			return 0f;
		}
		return 1f * (float)FKPMFGNHDPJ / KCHFFMAKEDI;
	}

	public PPBLPOHELCD(uint KPJDILHENAD, bool NMDMANBKPAN = false, uint OGFMJCHLFOI = 0u, int NJCMEMFPLIM = 0, int NKDPKJDDACC = 0, int IMBDBDFDNLH = 0, bool JIIFBKACDEL = false, int PMLHNMNFENF = 0)
	{
		BJCIDJFDBED = PMLHNMNFENF;
		IKFFICPOOHM = JIIFBKACDEL;
		CCOECFOGCJI = NMDMANBKPAN;
		HGIEAMLNFLI = (uint)NJCMEMFPLIM;
		if (NJCMEMFPLIM > 0)
		{
			HGIEAMLNFLI = (uint)NJCMEMFPLIM;
		}
		JNOBLNEJICK = KPJDILHENAD;
		if (JNOBLNEJICK != 0)
		{
			IPGIAMKNAHN = LKPKEOCIFAI.KACDAFKMAII.GetDataById(JNOBLNEJICK);
		}
		BPFGBECGGLJ bPFGBECGGLJ = null;
		uint num = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(OGFMJCHLFOI).HBIJCDPMOOK;
		PLHNEKPDANG dataById = LKPKEOCIFAI.JJGDIOOBFJL.GetDataById(num);
		uint num2 = 0u;
		switch (NJCMEMFPLIM)
		{
		case 0:
			num2 = dataById.CALLIMIHOFG;
			break;
		case 1:
			num2 = dataById.PODCDMKNBKP;
			break;
		case 2:
			num2 = dataById.CMGGGKLHBCD;
			break;
		case 3:
			num2 = dataById.JKEPMEDOOHA;
			break;
		}
		LCCEHCNCFOM dataById2 = LKPKEOCIFAI.FHGBHBKLEMK.GetDataById(num2);
		OLPMFGDNPMK = IMBDBDFDNLH;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			BPFGBECGGLJ dataById3 = LKPKEOCIFAI.ALOPJNBKEOM.GetDataById(item);
			if (dataById3.IBMBLHCKKJI == NKDPKJDDACC)
			{
				bPFGBECGGLJ = dataById3;
				break;
			}
		}
		if (bPFGBECGGLJ == null)
		{
			return;
		}
		APCNEEDIDPM = bPFGBECGGLJ.CJAGKLPLNID;
		FKILCEFOHKC = bPFGBECGGLJ.EFELLPGBMMH;
		PDIEIDCCPAD = GFMath.CeilToInt((float)FKILCEFOHKC * ((float)CDDJLMAGINO / 1000f));
		IIMBHFFBGEG = GFMath.CeilToInt((float)FKILCEFOHKC * ((float)MHGKDPAAGEF / 1000f));
		JEBIGLEKIAE = AMBMFDHBHGO == IIMBHFFBGEG;
		ACMPKLEKIPO = bPFGBECGGLJ.BBPJDGKFFKI;
		FDCPKLDMDLM((uint)bPFGBECGGLJ.IBMBLHCKKJI);
		KCOGNGCBPNE();
		if (ACMPKLEKIPO != 0)
		{
			GILGNJIDNGD = (GILJCABHHDL - FKPMFGNHDPJ) / ACMPKLEKIPO;
			if ((GILJCABHHDL - FKPMFGNHDPJ) % ACMPKLEKIPO != 0)
			{
				GILGNJIDNGD++;
			}
		}
	}

	public void KCOGNGCBPNE()
	{
		FKPMFGNHDPJ = OLPMFGDNPMK;
		float num = (float)BJCIDJFDBED / 1000f;
		float num2 = (float)(FKPMFGNHDPJ + AMBMFDHBHGO) * (1f + num);
		POBKJLPPEFL = GFMath.CeilToInt(num2);
	}

	private void IMLFNDFEDFB(Image GFDCPKOEEAL, Image DHHICOMKHLK)
	{
		if (null != GFDCPKOEEAL && PACDLCIAFCK.MJLJHNANJEM)
		{
			GFDCPKOEEAL.gameObject.SetActive(IKFFICPOOHM);
		}
		if (!(null != DHHICOMKHLK) || !PACDLCIAFCK.LAFOFGEJCJH)
		{
			return;
		}
		DHHICOMKHLK.gameObject.SetActive(value: false);
		if (AMBMFDHBHGO != 0)
		{
			if (JEBIGLEKIAE)
			{
				DHHICOMKHLK.sprite = APCFNMEIDEM.NBGFBKGKBJN("Icon_Calibration_Max");
			}
			else
			{
				DHHICOMKHLK.sprite = APCFNMEIDEM.NBGFBKGKBJN("Icon_Calibration_1");
			}
			DHHICOMKHLK.gameObject.SetActive(value: true);
		}
	}

	public void PNEEPLALPDA(Text EFAOABPGIJN)
	{
		EFAOABPGIJN.color = (JEBIGLEKIAE ? CADGEMNLFGG : IAEMHDLCLEH);
	}
}
