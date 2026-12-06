using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Data;
using GF2.FixedMath;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECKCCONAFPA : FNJFJGIKAEC, IMessage<ECKCCONAFPA>, IMessage, IEquatable<ECKCCONAFPA>, IDeepCloneable<ECKCCONAFPA>, OCKHJIPBLAO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct KHAGGGHDMGA
	{
		public string piece;
	}

	private static readonly MessageParser<ECKCCONAFPA> MMNJJHHIGGP = new MessageParser<ECKCCONAFPA>(() => new ECKCCONAFPA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJNDPJGIAGH = 2;

	private string BIBNCFILIKI = "";

	public const int JGBAAJDJIOI = 3;

	private string HEBEBFMDEHO = "";

	public const int EBDBMOKKCDE = 4;

	private string PDOAFJIFBAD = "";

	public const int BNCGLFJELBB = 5;

	private string MLGDLMBIGEC = "";

	public const int ONOCEGAPDGG = 6;

	private string KDIGBIAMGFA = "";

	public const int FNPLAJDNFBJ = 7;

	private string FFOMDKAGOCC = "";

	public const int KIAIIMJEPJM = 8;

	private string OCFKGBCOGNP = "";

	public const int EEOMFCMHDEH = 9;

	private string KGLFOCMGMPD = "";

	public const int BMIKDEBFCEI = 10;

	private string FGIJDOKCAOE = "";

	public const int NKCCDOGJLJC = 11;

	private string OGHDOOLLMIG = "";

	public const int EAIHPOBKIML = 12;

	private string LOLMHMOIKOA = "";

	public const int LJGHNALLCKO = 13;

	private string DOMJCPMLNGH = "";

	public const int HOPGBHAOKME = 14;

	private uint DGPNJODHBDE;

	public const int OALNMEELIMJ = 15;

	private string AFHFAADMECG = "";

	public const int OHGFCGOJONC = 16;

	private string DMJJEEJOEIB = "";

	public const int IDMGLBBDIOL = 17;

	private string BFFBMPOANEO = "";

	public const int JLENNACNLEM = 18;

	private static readonly FieldCodec<double> BIPKGAJBCHO = FieldCodec.ForDouble(146u);

	private readonly RepeatedField<double> JJIJCGNKLPJ = new RepeatedField<double>();

	public const int EMMKBHAOBNB = 19;

	private uint ANCNILIOFHD;

	public const int JLKPHGOCGJB = 20;

	private string OFMLNKFJIOM = "";

	public const int JDMEGODHHCO = 21;

	private string IFJCENHBNCL = "";

	public BPPPKMEKDAK[] MHOFPOBEPCK;

	public ACGGLJAOIKE[] EJANMECLEKH;

	public AKGIJNBMBIM[] DHGCEIDGBDO;

	public JDLPEDDFGJM[] JNKCLFNLODO;

	public int[] BJEMHNEFBGE;

	public LBNMMGDCDFN[] BFBKEBALALA;

	public NJGEIFOGKLG[] NPEOAPBKJJP;

	public OGEENFDMLCM[] HEPNPHGIGBL;

	public CABEPHEIHFG OACFCFMPIEC;

	public int LEKIOGABNJP;

	public string DPIODKGHJHB;

	public const string EKOPMICECEP = "battleExpressionParams";

	public const string ICMPOLMPEAO = "F1";

	public const string DIMAAMEIPFN = "F2";

	public const string GFDOFGAAHPH = "F3";

	private List<object> CIDGPCPIICN = new List<object>();

	public readonly string JMKEGCLODBA = "1.0d";

	public List<PieceWishStage> LDKMLPMALJA;

	[DebuggerNonUserCode]
	public static MessageParser<ECKCCONAFPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CalculateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string MFOJLLIMNIN
	{
		get
		{
			return BIBNCFILIKI;
		}
		set
		{
			BIBNCFILIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OKGDADKEBFL
	{
		get
		{
			return HEBEBFMDEHO;
		}
		set
		{
			HEBEBFMDEHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HLJKIFDIADI
	{
		get
		{
			return PDOAFJIFBAD;
		}
		set
		{
			PDOAFJIFBAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FMPEFLFKJOP
	{
		get
		{
			return MLGDLMBIGEC;
		}
		set
		{
			MLGDLMBIGEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FHLKBFDBACP
	{
		get
		{
			return KDIGBIAMGFA;
		}
		set
		{
			KDIGBIAMGFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HFFJHOMFNHK
	{
		get
		{
			return FFOMDKAGOCC;
		}
		set
		{
			FFOMDKAGOCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NMPLIBNNALD
	{
		get
		{
			return OCFKGBCOGNP;
		}
		set
		{
			OCFKGBCOGNP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OGJPMJPHCEI
	{
		get
		{
			return KGLFOCMGMPD;
		}
		set
		{
			KGLFOCMGMPD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BODPAJJFJMO
	{
		get
		{
			return FGIJDOKCAOE;
		}
		set
		{
			FGIJDOKCAOE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NECCNOBCMGL
	{
		get
		{
			return OGHDOOLLMIG;
		}
		set
		{
			OGHDOOLLMIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ONAGMKBCGDJ
	{
		get
		{
			return LOLMHMOIKOA;
		}
		set
		{
			LOLMHMOIKOA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HBGFJKGFFBJ
	{
		get
		{
			return DOMJCPMLNGH;
		}
		set
		{
			DOMJCPMLNGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GNNMBHMPIHO
	{
		get
		{
			return DGPNJODHBDE;
		}
		set
		{
			DGPNJODHBDE = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLPLDKIFAPH
	{
		get
		{
			return AFHFAADMECG;
		}
		set
		{
			AFHFAADMECG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GBIOCPKEMOD
	{
		get
		{
			return DMJJEEJOEIB;
		}
		set
		{
			DMJJEEJOEIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ALMDMHNLEOA
	{
		get
		{
			return BFFBMPOANEO;
		}
		set
		{
			BFFBMPOANEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> AJMADLLLLDF => JJIJCGNKLPJ;

	[DebuggerNonUserCode]
	public uint GIAHPCHDFPO
	{
		get
		{
			return ANCNILIOFHD;
		}
		set
		{
			ANCNILIOFHD = value;
		}
	}

	[DebuggerNonUserCode]
	public string JNBJBCMGGIO
	{
		get
		{
			return OFMLNKFJIOM;
		}
		set
		{
			OFMLNKFJIOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHDNEPGHKBH
	{
		get
		{
			return IFJCENHBNCL;
		}
		set
		{
			IFJCENHBNCL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string AJKMGHMPGPO => MFOJLLIMNIN;

	public string OHONBAIHFMB => OKGDADKEBFL;

	public string MNNELEGLOIF => HLJKIFDIADI;

	public string MOPLFOBEBKG => FMPEFLFKJOP;

	public string KCINAODCKFF => FHLKBFDBACP;

	public string NBMFCEAJEFL => HFFJHOMFNHK;

	public string FMGFHNFOPLL => NMPLIBNNALD;

	public string HLHLEGEGNCI => OGJPMJPHCEI;

	public string EIOLIEHLOAN => BODPAJJFJMO;

	public string ILOOFFCJIPE => NECCNOBCMGL;

	public string CIGNIOHELAB => ONAGMKBCGDJ;

	public string PJMEICJDPLN => HBGFJKGFFBJ;

	public uint DDPBKONGMOC => GNNMBHMPIHO;

	public string OLPMGPLDPOB => GLPLDKIFAPH;

	public string IABJLJFLKKK => GBIOCPKEMOD;

	public string JMDKGGHJGFI => ALMDMHNLEOA;

	public RepeatedField<double> CIMLBAOOEFI => AJMADLLLLDF;

	public uint BCHAKEMEGEK => GIAHPCHDFPO;

	public string MNKEOONEMAG => JNBJBCMGGIO;

	public string HPJGHIFBFJO => AHDNEPGHKBH;

	[DebuggerNonUserCode]
	public bool Equals(ECKCCONAFPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MFOJLLIMNIN != FAGMGGJEEDO.MFOJLLIMNIN)
		{
			return false;
		}
		if (OKGDADKEBFL != FAGMGGJEEDO.OKGDADKEBFL)
		{
			return false;
		}
		if (HLJKIFDIADI != FAGMGGJEEDO.HLJKIFDIADI)
		{
			return false;
		}
		if (FMPEFLFKJOP != FAGMGGJEEDO.FMPEFLFKJOP)
		{
			return false;
		}
		if (FHLKBFDBACP != FAGMGGJEEDO.FHLKBFDBACP)
		{
			return false;
		}
		if (HFFJHOMFNHK != FAGMGGJEEDO.HFFJHOMFNHK)
		{
			return false;
		}
		if (NMPLIBNNALD != FAGMGGJEEDO.NMPLIBNNALD)
		{
			return false;
		}
		if (OGJPMJPHCEI != FAGMGGJEEDO.OGJPMJPHCEI)
		{
			return false;
		}
		if (BODPAJJFJMO != FAGMGGJEEDO.BODPAJJFJMO)
		{
			return false;
		}
		if (NECCNOBCMGL != FAGMGGJEEDO.NECCNOBCMGL)
		{
			return false;
		}
		if (ONAGMKBCGDJ != FAGMGGJEEDO.ONAGMKBCGDJ)
		{
			return false;
		}
		if (HBGFJKGFFBJ != FAGMGGJEEDO.HBGFJKGFFBJ)
		{
			return false;
		}
		if (GNNMBHMPIHO != FAGMGGJEEDO.GNNMBHMPIHO)
		{
			return false;
		}
		if (GLPLDKIFAPH != FAGMGGJEEDO.GLPLDKIFAPH)
		{
			return false;
		}
		if (GBIOCPKEMOD != FAGMGGJEEDO.GBIOCPKEMOD)
		{
			return false;
		}
		if (ALMDMHNLEOA != FAGMGGJEEDO.ALMDMHNLEOA)
		{
			return false;
		}
		if (!JJIJCGNKLPJ.Equals(FAGMGGJEEDO.JJIJCGNKLPJ))
		{
			return false;
		}
		if (GIAHPCHDFPO != FAGMGGJEEDO.GIAHPCHDFPO)
		{
			return false;
		}
		if (JNBJBCMGGIO != FAGMGGJEEDO.JNBJBCMGGIO)
		{
			return false;
		}
		if (AHDNEPGHKBH != FAGMGGJEEDO.AHDNEPGHKBH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MFOJLLIMNIN);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OKGDADKEBFL);
		}
		if (HLJKIFDIADI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HLJKIFDIADI);
		}
		if (FMPEFLFKJOP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FMPEFLFKJOP);
		}
		if (FHLKBFDBACP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FHLKBFDBACP);
		}
		if (HFFJHOMFNHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(HFFJHOMFNHK);
		}
		if (NMPLIBNNALD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NMPLIBNNALD);
		}
		if (OGJPMJPHCEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OGJPMJPHCEI);
		}
		if (BODPAJJFJMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BODPAJJFJMO);
		}
		if (NECCNOBCMGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(NECCNOBCMGL);
		}
		if (ONAGMKBCGDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(ONAGMKBCGDJ);
		}
		if (HBGFJKGFFBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(HBGFJKGFFBJ);
		}
		if (GNNMBHMPIHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GNNMBHMPIHO);
		}
		if (GLPLDKIFAPH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(GLPLDKIFAPH);
		}
		if (GBIOCPKEMOD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(GBIOCPKEMOD);
		}
		if (ALMDMHNLEOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(ALMDMHNLEOA);
		}
		JJIJCGNKLPJ.WriteTo(PIDKCNDGKEF, BIPKGAJBCHO);
		if (GIAHPCHDFPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(GIAHPCHDFPO);
		}
		if (JNBJBCMGGIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(JNBJBCMGGIO);
		}
		if (AHDNEPGHKBH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(AHDNEPGHKBH);
		}
	}

	[DebuggerNonUserCode]
	public ECKCCONAFPA Clone()
	{
		return new ECKCCONAFPA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public void Init()
	{
		if (!string.IsNullOrEmpty(OHONBAIHFMB))
		{
			string[] array = OHONBAIHFMB.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			MHOFPOBEPCK = new BPPPKMEKDAK[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				MHOFPOBEPCK[i] = new BPPPKMEKDAK(array[i]);
				if (!string.IsNullOrEmpty(array[i]))
				{
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "Property", i + 1));
				}
			}
		}
		else
		{
			MHOFPOBEPCK = Array.Empty<BPPPKMEKDAK>();
		}
		if (!string.IsNullOrEmpty(MNNELEGLOIF))
		{
			string[] array2 = MNNELEGLOIF.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			EJANMECLEKH = new ACGGLJAOIKE[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				EJANMECLEKH[j] = new ACGGLJAOIKE(array2[j]);
				if (!string.IsNullOrEmpty(array2[j]))
				{
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "DynamicProperty", j + 1));
				}
			}
		}
		else
		{
			EJANMECLEKH = Array.Empty<ACGGLJAOIKE>();
		}
		if (!string.IsNullOrEmpty(NBMFCEAJEFL))
		{
			string[] array3 = NBMFCEAJEFL.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			JNKCLFNLODO = new JDLPEDDFGJM[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				JNKCLFNLODO[k] = new JDLPEDDFGJM(array3[k]);
				if (!string.IsNullOrEmpty(array3[k]))
				{
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "Buffs", k + 1));
				}
			}
		}
		else
		{
			JNKCLFNLODO = Array.Empty<JDLPEDDFGJM>();
		}
		if (!string.IsNullOrEmpty(ILOOFFCJIPE))
		{
			string[] array4 = ILOOFFCJIPE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			DHGCEIDGBDO = new AKGIJNBMBIM[array4.Length];
			for (int l = 0; l < array4.Length; l++)
			{
				DHGCEIDGBDO[l] = new AKGIJNBMBIM(array4[l]);
				if (!string.IsNullOrEmpty(array4[l]))
				{
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "RegisterValue", l + 1));
				}
			}
		}
		else
		{
			DHGCEIDGBDO = Array.Empty<AKGIJNBMBIM>();
		}
		if (!string.IsNullOrEmpty(FHLKBFDBACP))
		{
			CIDGPCPIICN.Add("battleExpressionParams.Distance");
		}
		if (!string.IsNullOrEmpty(FMPEFLFKJOP))
		{
			CIDGPCPIICN.Add("battleExpressionParams.Potential");
		}
		if (!string.IsNullOrEmpty(NMPLIBNNALD))
		{
			CIDGPCPIICN.Add("battleExpressionParams.Suppress");
		}
		if (!string.IsNullOrEmpty(OGJPMJPHCEI))
		{
			CIDGPCPIICN.Add("battleExpressionParams.BeSuppress");
		}
		if (!string.IsNullOrEmpty(BODPAJJFJMO))
		{
			string[] array5 = BODPAJJFJMO.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
			BJEMHNEFBGE = new int[array5.Length];
			for (int m = 0; m < array5.Length; m++)
			{
				BJEMHNEFBGE[m] = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array5[m].BBIDCLOJABF());
				if (!string.IsNullOrEmpty(array5[m]))
				{
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "WeaponPartSepc", m + 1));
				}
			}
		}
		else
		{
			BJEMHNEFBGE = Array.Empty<int>();
		}
		if (!string.IsNullOrEmpty(HBGFJKGFFBJ))
		{
			string[] array6 = HBGFJKGFFBJ.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			BFBKEBALALA = new LBNMMGDCDFN[array6.Length];
			for (int n = 0; n < array6.Length; n++)
			{
				string[] array7 = array6[n].DJBJBDBOEHC(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array7.Length >= 2)
				{
					BFBKEBALALA[n] = new LBNMMGDCDFN
					{
						NLCEOGLCJCH = array7[0].CDDOOMEOCPC<FGGJALEHDEI>(),
						IOBJJHNEPDJ = (short)((array7.Length > 1) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array7[1].BBIDCLOJABF()) : 0)
					};
					if (!string.IsNullOrEmpty(array7[n]))
					{
						CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "SysParameters", n + 1));
					}
				}
			}
		}
		else
		{
			BFBKEBALALA = Array.Empty<LBNMMGDCDFN>();
		}
		if (GNNMBHMPIHO != 0)
		{
			CIDGPCPIICN.Add("battleExpressionParams.Round");
		}
		if (!string.IsNullOrEmpty(GLPLDKIFAPH))
		{
			string[] array8 = GLPLDKIFAPH.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			NPEOAPBKJJP = new NJGEIFOGKLG[array8.Length];
			for (int num = 0; num < array8.Length; num++)
			{
				string[] array9 = array8[num].DJBJBDBOEHC(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array9.Length >= 2)
				{
					NPEOAPBKJJP[num] = new NJGEIFOGKLG
					{
						NLCEOGLCJCH = array9[0].CDDOOMEOCPC<KDNACBDJPCG>(),
						IOBJJHNEPDJ = ((array9.Length > 1) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array9[1].BBIDCLOJABF()) : 0)
					};
					if (!string.IsNullOrEmpty(array9[num]))
					{
						CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "Energy", num + 1));
					}
				}
			}
		}
		else
		{
			NPEOAPBKJJP = Array.Empty<NJGEIFOGKLG>();
		}
		if (!string.IsNullOrEmpty(GBIOCPKEMOD))
		{
			string[] array10 = GBIOCPKEMOD.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
			List<OGEENFDMLCM> list = new List<OGEENFDMLCM>();
			for (int num2 = 0; num2 < array10.Length; num2++)
			{
				string[] array11 = array10[num2].DJBJBDBOEHC(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array11.Length >= 2 && !string.IsNullOrEmpty(array11[0]) && !string.IsNullOrEmpty(array11[1]))
				{
					list.Add(new OGEENFDMLCM(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array11[0].BBIDCLOJABF()), OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array11[1].BBIDCLOJABF())));
					CIDGPCPIICN.Add(string.Format("{0}.{1}.Item{2}", "battleExpressionParams", "AbilityUsageTimes", list.Count));
				}
			}
			HEPNPHGIGBL = list.ToArray();
		}
		else
		{
			HEPNPHGIGBL = Array.Empty<OGEENFDMLCM>();
		}
		if (!string.IsNullOrEmpty(JNBJBCMGGIO))
		{
			LEKIOGABNJP = int.Parse(JNBJBCMGGIO);
			if (LEKIOGABNJP != 0)
			{
				CIDGPCPIICN.Add("battleExpressionParams.LvOnMagicfield");
			}
		}
		if (!string.IsNullOrWhiteSpace(HPJGHIFBFJO))
		{
			string[] array12 = HPJGHIFBFJO.DJBJBDBOEHC(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array12.Length < 2 || !int.TryParse(array12[0], out var result) || !int.TryParse(array12[1], out var result2))
			{
				OACFCFMPIEC = null;
				NKPCJIMOOLG.HCACLDKOOCC($"Calculate.xlsx id:{BJHIGAPDGBP} displacement参数配置错误:{HPJGHIFBFJO}，格式应为 1(施法者)/2(承受者):位移表ID(-1表示任意)");
			}
			else
			{
				OACFCFMPIEC = new CABEPHEIHFG
				{
					ABJMHMEFHOE = result,
					HIEIAKBBOAE = result2
				};
				CIDGPCPIICN.Add("battleExpressionParams.Displacement");
			}
		}
		HBNDOCIHHEB();
		DPIODKGHJHB = COFGEBNFMEK(AJKMGHMPGPO);
	}

	private void HBNDOCIHHEB()
	{
		if (string.IsNullOrEmpty(ONAGMKBCGDJ))
		{
			return;
		}
		LDKMLPMALJA = new List<PieceWishStage>();
		string[] array = ONAGMKBCGDJ.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		KHAGGGHDMGA kHAGGGHDMGA = default;
		for (int i = 0; i < array.Length; i++)
		{
			kHAGGGHDMGA.piece = array[i];
			string[] array2 = kHAGGGHDMGA.piece.Split(FOLNGIKNDAM.JCPGMGCIBNJ, 2);
			if (array2.Length < 2)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"分段函数 配置错误 id:{BJHIGAPDGBP}, 参数缺失");
				continue;
			}
			int result = 0;
			string formula = null;
			if (array2[1].DMILCPDEDKK("$"))
			{
				formula = COFGEBNFMEK(array2[1].Substring(1, array2[1].Length - 1));
			}
			else if (!int.TryParse(array2[1], out result))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"Calculate.xlsx id:{BJHIGAPDGBP} 分段函数中 {kHAGGGHDMGA.piece} 的数值配置错误");
			}
			string text = array2[0];
			int num = text.IndexOf(',');
			string dOLLMPLBIIJ = text.Substring(1, num - 1);
			string dOLLMPLBIIJ2 = text.Substring(1 + num, text.Length - 1 - (1 + num));
			JGEMEBJOOJK(dOLLMPLBIIJ, out var NMLCEEFFLJA, false, ref kHAGGGHDMGA);
			JGEMEBJOOJK(dOLLMPLBIIJ2, out var NMLCEEFFLJA2, true, ref kHAGGGHDMGA);
			LDKMLPMALJA.Add(new PieceWishStage
			{
				Idx = LDKMLPMALJA.Count + 1,
				Min = NMLCEEFFLJA,
				Max = NMLCEEFFLJA2,
				Value = result,
				Formula = formula
			});
		}
	}

	[CompilerGenerated]
	private void JGEMEBJOOJK(string DOLLMPLBIIJ, out int NMLCEEFFLJA, bool JHKCBBHIPJP, ref KHAGGGHDMGA P_3)
	{
		if (!int.TryParse(DOLLMPLBIIJ, out NMLCEEFFLJA))
		{
			if (string.IsNullOrEmpty(DOLLMPLBIIJ))
			{
				NMLCEEFFLJA = (JHKCBBHIPJP ? int.MaxValue : int.MinValue);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"Calculate.xlsx id:{BJHIGAPDGBP} 分段函数解析失败 {P_3.piece}");
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num ^= MFOJLLIMNIN.GetHashCode();
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num ^= OKGDADKEBFL.GetHashCode();
		}
		if (HLJKIFDIADI.Length != 0)
		{
			num ^= HLJKIFDIADI.GetHashCode();
		}
		if (FMPEFLFKJOP.Length != 0)
		{
			num ^= FMPEFLFKJOP.GetHashCode();
		}
		if (FHLKBFDBACP.Length != 0)
		{
			num ^= FHLKBFDBACP.GetHashCode();
		}
		if (HFFJHOMFNHK.Length != 0)
		{
			num ^= HFFJHOMFNHK.GetHashCode();
		}
		if (NMPLIBNNALD.Length != 0)
		{
			num ^= NMPLIBNNALD.GetHashCode();
		}
		if (OGJPMJPHCEI.Length != 0)
		{
			num ^= OGJPMJPHCEI.GetHashCode();
		}
		if (BODPAJJFJMO.Length != 0)
		{
			num ^= BODPAJJFJMO.GetHashCode();
		}
		if (NECCNOBCMGL.Length != 0)
		{
			num ^= NECCNOBCMGL.GetHashCode();
		}
		if (ONAGMKBCGDJ.Length != 0)
		{
			num ^= ONAGMKBCGDJ.GetHashCode();
		}
		if (HBGFJKGFFBJ.Length != 0)
		{
			num ^= HBGFJKGFFBJ.GetHashCode();
		}
		if (GNNMBHMPIHO != 0)
		{
			num ^= GNNMBHMPIHO.GetHashCode();
		}
		if (GLPLDKIFAPH.Length != 0)
		{
			num ^= GLPLDKIFAPH.GetHashCode();
		}
		if (GBIOCPKEMOD.Length != 0)
		{
			num ^= GBIOCPKEMOD.GetHashCode();
		}
		if (ALMDMHNLEOA.Length != 0)
		{
			num ^= ALMDMHNLEOA.GetHashCode();
		}
		num ^= JJIJCGNKLPJ.GetHashCode();
		if (GIAHPCHDFPO != 0)
		{
			num ^= GIAHPCHDFPO.GetHashCode();
		}
		if (JNBJBCMGGIO.Length != 0)
		{
			num ^= JNBJBCMGGIO.GetHashCode();
		}
		if (AHDNEPGHKBH.Length != 0)
		{
			num ^= AHDNEPGHKBH.GetHashCode();
		}
		return num;
	}

	private string COFGEBNFMEK(string EENCBAHDLBL)
	{
		string format = EENCBAHDLBL.Replace("F1", fix64.EN1.ToString()).Replace("F2", fix64.EN2.ToString()).Replace("F3", fix64.EN3.ToString());
		return "(" + string.Format(format, CIDGPCPIICN.ToArray()) + ")*" + JMKEGCLODBA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECKCCONAFPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MFOJLLIMNIN.Length != 0)
			{
				MFOJLLIMNIN = FAGMGGJEEDO.MFOJLLIMNIN;
			}
			if (FAGMGGJEEDO.OKGDADKEBFL.Length != 0)
			{
				OKGDADKEBFL = FAGMGGJEEDO.OKGDADKEBFL;
			}
			if (FAGMGGJEEDO.HLJKIFDIADI.Length != 0)
			{
				HLJKIFDIADI = FAGMGGJEEDO.HLJKIFDIADI;
			}
			if (FAGMGGJEEDO.FMPEFLFKJOP.Length != 0)
			{
				FMPEFLFKJOP = FAGMGGJEEDO.FMPEFLFKJOP;
			}
			if (FAGMGGJEEDO.FHLKBFDBACP.Length != 0)
			{
				FHLKBFDBACP = FAGMGGJEEDO.FHLKBFDBACP;
			}
			if (FAGMGGJEEDO.HFFJHOMFNHK.Length != 0)
			{
				HFFJHOMFNHK = FAGMGGJEEDO.HFFJHOMFNHK;
			}
			if (FAGMGGJEEDO.NMPLIBNNALD.Length != 0)
			{
				NMPLIBNNALD = FAGMGGJEEDO.NMPLIBNNALD;
			}
			if (FAGMGGJEEDO.OGJPMJPHCEI.Length != 0)
			{
				OGJPMJPHCEI = FAGMGGJEEDO.OGJPMJPHCEI;
			}
			if (FAGMGGJEEDO.BODPAJJFJMO.Length != 0)
			{
				BODPAJJFJMO = FAGMGGJEEDO.BODPAJJFJMO;
			}
			if (FAGMGGJEEDO.NECCNOBCMGL.Length != 0)
			{
				NECCNOBCMGL = FAGMGGJEEDO.NECCNOBCMGL;
			}
			if (FAGMGGJEEDO.ONAGMKBCGDJ.Length != 0)
			{
				ONAGMKBCGDJ = FAGMGGJEEDO.ONAGMKBCGDJ;
			}
			if (FAGMGGJEEDO.HBGFJKGFFBJ.Length != 0)
			{
				HBGFJKGFFBJ = FAGMGGJEEDO.HBGFJKGFFBJ;
			}
			if (FAGMGGJEEDO.GNNMBHMPIHO != 0)
			{
				GNNMBHMPIHO = FAGMGGJEEDO.GNNMBHMPIHO;
			}
			if (FAGMGGJEEDO.GLPLDKIFAPH.Length != 0)
			{
				GLPLDKIFAPH = FAGMGGJEEDO.GLPLDKIFAPH;
			}
			if (FAGMGGJEEDO.GBIOCPKEMOD.Length != 0)
			{
				GBIOCPKEMOD = FAGMGGJEEDO.GBIOCPKEMOD;
			}
			if (FAGMGGJEEDO.ALMDMHNLEOA.Length != 0)
			{
				ALMDMHNLEOA = FAGMGGJEEDO.ALMDMHNLEOA;
			}
			JJIJCGNKLPJ.Add(FAGMGGJEEDO.JJIJCGNKLPJ);
			if (FAGMGGJEEDO.GIAHPCHDFPO != 0)
			{
				GIAHPCHDFPO = FAGMGGJEEDO.GIAHPCHDFPO;
			}
			if (FAGMGGJEEDO.JNBJBCMGGIO.Length != 0)
			{
				JNBJBCMGGIO = FAGMGGJEEDO.JNBJBCMGGIO;
			}
			if (FAGMGGJEEDO.AHDNEPGHKBH.Length != 0)
			{
				AHDNEPGHKBH = FAGMGGJEEDO.AHDNEPGHKBH;
			}
		}
	}

	[DebuggerNonUserCode]
	public ECKCCONAFPA(ECKCCONAFPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIBNCFILIKI = FAGMGGJEEDO.BIBNCFILIKI;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO;
		PDOAFJIFBAD = FAGMGGJEEDO.PDOAFJIFBAD;
		MLGDLMBIGEC = FAGMGGJEEDO.MLGDLMBIGEC;
		KDIGBIAMGFA = FAGMGGJEEDO.KDIGBIAMGFA;
		FFOMDKAGOCC = FAGMGGJEEDO.FFOMDKAGOCC;
		OCFKGBCOGNP = FAGMGGJEEDO.OCFKGBCOGNP;
		KGLFOCMGMPD = FAGMGGJEEDO.KGLFOCMGMPD;
		FGIJDOKCAOE = FAGMGGJEEDO.FGIJDOKCAOE;
		OGHDOOLLMIG = FAGMGGJEEDO.OGHDOOLLMIG;
		LOLMHMOIKOA = FAGMGGJEEDO.LOLMHMOIKOA;
		DOMJCPMLNGH = FAGMGGJEEDO.DOMJCPMLNGH;
		DGPNJODHBDE = FAGMGGJEEDO.DGPNJODHBDE;
		AFHFAADMECG = FAGMGGJEEDO.AFHFAADMECG;
		DMJJEEJOEIB = FAGMGGJEEDO.DMJJEEJOEIB;
		BFFBMPOANEO = FAGMGGJEEDO.BFFBMPOANEO;
		JJIJCGNKLPJ = FAGMGGJEEDO.JJIJCGNKLPJ.Clone();
		ANCNILIOFHD = FAGMGGJEEDO.ANCNILIOFHD;
		OFMLNKFJIOM = FAGMGGJEEDO.OFMLNKFJIOM;
		IFJCENHBNCL = FAGMGGJEEDO.IFJCENHBNCL;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECKCCONAFPA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MFOJLLIMNIN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OKGDADKEBFL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HLJKIFDIADI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FMPEFLFKJOP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FHLKBFDBACP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				HFFJHOMFNHK = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				NMPLIBNNALD = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				OGJPMJPHCEI = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				BODPAJJFJMO = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				NECCNOBCMGL = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				ONAGMKBCGDJ = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				HBGFJKGFFBJ = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				GNNMBHMPIHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				GLPLDKIFAPH = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				GBIOCPKEMOD = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				ALMDMHNLEOA = NJLELAOLJLP.ReadString();
				break;
			case 145u:
			case 146u:
				JJIJCGNKLPJ.AddEntriesFrom(NJLELAOLJLP, BIPKGAJBCHO);
				break;
			case 152u:
				GIAHPCHDFPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				JNBJBCMGGIO = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				AHDNEPGHKBH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFOJLLIMNIN);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKGDADKEBFL);
		}
		if (HLJKIFDIADI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLJKIFDIADI);
		}
		if (FMPEFLFKJOP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMPEFLFKJOP);
		}
		if (FHLKBFDBACP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FHLKBFDBACP);
		}
		if (HFFJHOMFNHK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HFFJHOMFNHK);
		}
		if (NMPLIBNNALD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NMPLIBNNALD);
		}
		if (OGJPMJPHCEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OGJPMJPHCEI);
		}
		if (BODPAJJFJMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BODPAJJFJMO);
		}
		if (NECCNOBCMGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NECCNOBCMGL);
		}
		if (ONAGMKBCGDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ONAGMKBCGDJ);
		}
		if (HBGFJKGFFBJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBGFJKGFFBJ);
		}
		if (GNNMBHMPIHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNNMBHMPIHO);
		}
		if (GLPLDKIFAPH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLPLDKIFAPH);
		}
		if (GBIOCPKEMOD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GBIOCPKEMOD);
		}
		if (ALMDMHNLEOA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ALMDMHNLEOA);
		}
		num += JJIJCGNKLPJ.CalculateSize(BIPKGAJBCHO);
		if (GIAHPCHDFPO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GIAHPCHDFPO);
		}
		if (JNBJBCMGGIO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JNBJBCMGGIO);
		}
		if (AHDNEPGHKBH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AHDNEPGHKBH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ECKCCONAFPA()
	{
	}
}
