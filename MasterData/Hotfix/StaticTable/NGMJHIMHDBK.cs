using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGMJHIMHDBK : FNJFJGIKAEC, IMessage<NGMJHIMHDBK>, IMessage, IEquatable<NGMJHIMHDBK>, IDeepCloneable<NGMJHIMHDBK>
{
	private static readonly MessageParser<NGMJHIMHDBK> MMNJJHHIGGP = new MessageParser<NGMJHIMHDBK>(() => new NGMJHIMHDBK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int BJDHLIFFNCO = 3;

	private bool JNIAODDCFCI;

	public const int PDIACCOECLD = 4;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 5;

	private string NBKKGNIBEBF = "";

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int JCBJNPOBPMP = 7;

	private string FPDOHAAEACJ = "";

	public const int EOHEDGBLBHD = 8;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 9;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int LHBOMGMMEHO = 10;

	private NBMNIIABCEE CFHAPAPGEJP;

	public const int BGGHOLBCPKP = 11;

	private AOHIDBHLLJC GEAGICEOAMA;

	public const int KFKILBGGBIP = 12;

	private uint HAFICHIDLFN;

	public const int CNMJPOKCPOJ = 13;

	private long KKHCKKBDMDF;

	public const int FLEKLCJBFJO = 14;

	private string KOOLBFNIDHD = "";

	public const int KJHBGDILBAP = 15;

	private uint ECNGOEAFOEC;

	public const int PHNCBOKILEF = 16;

	private string ICEJGMCDNAD = "";

	public const int DBJEPCJIFDK = 17;

	private static readonly FieldCodec<string> OKOFMCOPMIP = FieldCodec.ForString(138u);

	private readonly RepeatedField<string> JODGMFOFMFI = new RepeatedField<string>();

	public const int HNBIFNDJOFJ = 18;

	private string EFLFENHMJHJ = "";

	public const int AFCIIOLEHAC = 19;

	private string JHEDLAANECL = "";

	public const int EKPHOIBNMFA = 20;

	private static readonly MapField<string, string>.Codec GPILMKDEFFF = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 162u);

	private readonly MapField<string, string> ALGHJLHFCNO = new MapField<string, string>();

	public const int HMLMPPNFECB = 21;

	private string BFOMKCMDMEJ = "";

	public const int GDNIOOCDOPB = 22;

	private bool CHFHEPBBAMH;

	public const int DEFFIOIGACI = 23;

	private bool JEMMDPEGDGL;

	public const int FDENNGMODAM = 24;

	private static readonly MapField<uint, uint>.Codec GGPMFNJPALN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 194u);

	private readonly MapField<uint, uint> DIFEMCAMAFC = new MapField<uint, uint>();

	public const int NIEKAADMDDK = 25;

	private double JPIFFBEIPIB;

	public const int AFNICOJLGEH = 26;

	private uint LKNDGNBKFLE;

	public const int LNPNPDOFDAN = 27;

	private uint ABMDFOFMHMA;

	public const int JCNLKOMMJIL = 28;

	private uint PJEKBOPKADI;

	public const int LPCKKEKKAGK = 29;

	private uint MEKEJGJDFKF;

	public const int EJNOINKOGGN = 30;

	private bool HCDKPLDKNLA;

	public const int LNLHMNHGJOG = 31;

	private uint AJOJAPHJLIL;

	public const int DFBKIGDHKNM = 32;

	private uint ONHDGBKMPFE;

	[DebuggerNonUserCode]
	public static MessageParser<NGMJHIMHDBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialPageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DGFNHEKFACP
	{
		get
		{
			return JNIAODDCFCI;
		}
		set
		{
			JNIAODDCFCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FOBAMNDJMAL
	{
		get
		{
			return NBKKGNIBEBF;
		}
		set
		{
			NBKKGNIBEBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string JINKPGKGOIF
	{
		get
		{
			return FPDOHAAEACJ;
		}
		set
		{
			FPDOHAAEACJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCGAKGFHJEA
	{
		get
		{
			return OELFEJLCEMO;
		}
		set
		{
			OELFEJLCEMO = value;
		}
	}

	[DebuggerNonUserCode]
	public NBMNIIABCEE OOKEJGOGFFC
	{
		get
		{
			return CFHAPAPGEJP;
		}
		set
		{
			CFHAPAPGEJP = value;
		}
	}

	[DebuggerNonUserCode]
	public AOHIDBHLLJC BFDPPANBBNI
	{
		get
		{
			return GEAGICEOAMA;
		}
		set
		{
			GEAGICEOAMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJPKCFPBIPE
	{
		get
		{
			return HAFICHIDLFN;
		}
		set
		{
			HAFICHIDLFN = value;
		}
	}

	[DebuggerNonUserCode]
	public long NDOMEIJOCBI
	{
		get
		{
			return KKHCKKBDMDF;
		}
		set
		{
			KKHCKKBDMDF = value;
		}
	}

	[DebuggerNonUserCode]
	public string AHIABEJBMFA
	{
		get
		{
			return KOOLBFNIDHD;
		}
		set
		{
			KOOLBFNIDHD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JBALMEAODIK
	{
		get
		{
			return ECNGOEAFOEC;
		}
		set
		{
			ECNGOEAFOEC = value;
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> BKANHANNJLH => JODGMFOFMFI;

	[DebuggerNonUserCode]
	public string DLMGKJEOPEP
	{
		get
		{
			return EFLFENHMJHJ;
		}
		set
		{
			EFLFENHMJHJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ILGPKJPPPAG
	{
		get
		{
			return JHEDLAANECL;
		}
		set
		{
			JHEDLAANECL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> DELEFPEPFFN => ALGHJLHFCNO;

	[DebuggerNonUserCode]
	public string PJCHDELOHID
	{
		get
		{
			return BFOMKCMDMEJ;
		}
		set
		{
			BFOMKCMDMEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HIPAIGGNBMC
	{
		get
		{
			return CHFHEPBBAMH;
		}
		set
		{
			CHFHEPBBAMH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BNFCFLKDEGN
	{
		get
		{
			return JEMMDPEGDGL;
		}
		set
		{
			JEMMDPEGDGL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ABJNGLFKMGK => DIFEMCAMAFC;

	[DebuggerNonUserCode]
	public double MHNLELMDLHI
	{
		get
		{
			return JPIFFBEIPIB;
		}
		set
		{
			JPIFFBEIPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAFCOOCCNNC
	{
		get
		{
			return LKNDGNBKFLE;
		}
		set
		{
			LKNDGNBKFLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIJKKAEFEIB
	{
		get
		{
			return ABMDFOFMHMA;
		}
		set
		{
			ABMDFOFMHMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IFMOHDAGFMB
	{
		get
		{
			return PJEKBOPKADI;
		}
		set
		{
			PJEKBOPKADI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGLEBGLMLO
	{
		get
		{
			return MEKEJGJDFKF;
		}
		set
		{
			MEKEJGJDFKF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DDIJHOMJGFG
	{
		get
		{
			return HCDKPLDKNLA;
		}
		set
		{
			HCDKPLDKNLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBKAEAIGMIM
	{
		get
		{
			return AJOJAPHJLIL;
		}
		set
		{
			AJOJAPHJLIL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEGMBBIOBEE
	{
		get
		{
			return ONHDGBKMPFE;
		}
		set
		{
			ONHDGBKMPFE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public bool DJDDBFKLBIN => DGFNHEKFACP;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DPPLNGGEECB => JINKPGKGOIF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public NBMNIIABCEE POJKBGCNNDB => OOKEJGOGFFC;

	public AOHIDBHLLJC AKKGGLHGDMD => BFDPPANBBNI;

	public uint IPEKKFGLHPN => BJPKCFPBIPE;

	public long JJGOPPGODEL => NDOMEIJOCBI;

	public string GLPECPJHFOL => AHIABEJBMFA;

	public uint CCPAKCDCOGK => JBALMEAODIK;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public RepeatedField<string> KAIAKJOHBDB => BKANHANNJLH;

	public string JCOBENPOIGL => DLMGKJEOPEP;

	public string JDHIDMNGCKF => ILGPKJPPPAG;

	public MapField<string, string> BKHPBHBGAJB => DELEFPEPFFN;

	public string JPKPOAGEEJN => PJCHDELOHID;

	public bool PLMFPJBLGCE => HIPAIGGNBMC;

	public bool NNLLKHGBPOH => BNFCFLKDEGN;

	public MapField<uint, uint> DLJJIPNKNOD => ABJNGLFKMGK;

	public double LDFDKFBCNIF => MHNLELMDLHI;

	public uint JEILHDJCGGP => MAFCOOCCNNC;

	public uint KJBDFBNCGHO => HIJKKAEFEIB;

	public uint NACIJHEKJAI => IFMOHDAGFMB;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

	public bool PMGPMMAMGMO => DDIJHOMJGFG;

	public uint JLABFNHJJGM => PBKAEAIGMIM;

	public uint LLADCEENELE => IEGMBBIOBEE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(DGFNHEKFACP);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (OOKEJGOGFFC != NBMNIIABCEE.None)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteEnum((int)OOKEJGOGFFC);
		}
		if (BFDPPANBBNI != AOHIDBHLLJC.None)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteEnum((int)BFDPPANBBNI);
		}
		if (BJPKCFPBIPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BJPKCFPBIPE);
		}
		if (NDOMEIJOCBI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt64(NDOMEIJOCBI);
		}
		if (AHIABEJBMFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(AHIABEJBMFA);
		}
		if (JBALMEAODIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JBALMEAODIK);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		JODGMFOFMFI.WriteTo(PIDKCNDGKEF, OKOFMCOPMIP);
		if (DLMGKJEOPEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(DLMGKJEOPEP);
		}
		if (ILGPKJPPPAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(ILGPKJPPPAG);
		}
		ALGHJLHFCNO.WriteTo(PIDKCNDGKEF, GPILMKDEFFF);
		if (PJCHDELOHID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(PJCHDELOHID);
		}
		if (HIPAIGGNBMC)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(HIPAIGGNBMC);
		}
		if (BNFCFLKDEGN)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteBool(BNFCFLKDEGN);
		}
		DIFEMCAMAFC.WriteTo(PIDKCNDGKEF, GGPMFNJPALN);
		if (MHNLELMDLHI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(201, 1);
			PIDKCNDGKEF.WriteDouble(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(MAFCOOCCNNC);
		}
		if (HIJKKAEFEIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(HIJKKAEFEIB);
		}
		if (IFMOHDAGFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(IFMOHDAGFMB);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
		}
		if (DDIJHOMJGFG)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteBool(DDIJHOMJGFG);
		}
		if (PBKAEAIGMIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(IEGMBBIOBEE);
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (DGFNHEKFACP)
		{
			num += 2;
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPGKGOIF);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
		}
		if (OOKEJGOGFFC != NBMNIIABCEE.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OOKEJGOGFFC);
		}
		if (BFDPPANBBNI != AOHIDBHLLJC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFDPPANBBNI);
		}
		if (BJPKCFPBIPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJPKCFPBIPE);
		}
		if (NDOMEIJOCBI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NDOMEIJOCBI);
		}
		if (AHIABEJBMFA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHIABEJBMFA);
		}
		if (JBALMEAODIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBALMEAODIK);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		num += JODGMFOFMFI.CalculateSize(OKOFMCOPMIP);
		if (DLMGKJEOPEP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DLMGKJEOPEP);
		}
		if (ILGPKJPPPAG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ILGPKJPPPAG);
		}
		num += ALGHJLHFCNO.CalculateSize(GPILMKDEFFF);
		if (PJCHDELOHID.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PJCHDELOHID);
		}
		if (HIPAIGGNBMC)
		{
			num += 3;
		}
		if (BNFCFLKDEGN)
		{
			num += 3;
		}
		num += DIFEMCAMAFC.CalculateSize(GGPMFNJPALN);
		if (MHNLELMDLHI != 0.0)
		{
			num += 10;
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MAFCOOCCNNC);
		}
		if (HIJKKAEFEIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HIJKKAEFEIB);
		}
		if (IFMOHDAGFMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IFMOHDAGFMB);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		if (DDIJHOMJGFG)
		{
			num += 3;
		}
		if (PBKAEAIGMIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEGMBBIOBEE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGMJHIMHDBK Clone()
	{
		return new NGMJHIMHDBK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGMJHIMHDBK);
	}

	[DebuggerNonUserCode]
	public NGMJHIMHDBK()
	{
	}

	[DebuggerNonUserCode]
	public NGMJHIMHDBK(NGMJHIMHDBK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JNIAODDCFCI = FAGMGGJEEDO.JNIAODDCFCI;
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		CFHAPAPGEJP = FAGMGGJEEDO.CFHAPAPGEJP;
		GEAGICEOAMA = FAGMGGJEEDO.GEAGICEOAMA;
		HAFICHIDLFN = FAGMGGJEEDO.HAFICHIDLFN;
		KKHCKKBDMDF = FAGMGGJEEDO.KKHCKKBDMDF;
		KOOLBFNIDHD = FAGMGGJEEDO.KOOLBFNIDHD;
		ECNGOEAFOEC = FAGMGGJEEDO.ECNGOEAFOEC;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		JODGMFOFMFI = FAGMGGJEEDO.JODGMFOFMFI.Clone();
		EFLFENHMJHJ = FAGMGGJEEDO.EFLFENHMJHJ;
		JHEDLAANECL = FAGMGGJEEDO.JHEDLAANECL;
		ALGHJLHFCNO = FAGMGGJEEDO.ALGHJLHFCNO.Clone();
		BFOMKCMDMEJ = FAGMGGJEEDO.BFOMKCMDMEJ;
		CHFHEPBBAMH = FAGMGGJEEDO.CHFHEPBBAMH;
		JEMMDPEGDGL = FAGMGGJEEDO.JEMMDPEGDGL;
		DIFEMCAMAFC = FAGMGGJEEDO.DIFEMCAMAFC.Clone();
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		ABMDFOFMHMA = FAGMGGJEEDO.ABMDFOFMHMA;
		PJEKBOPKADI = FAGMGGJEEDO.PJEKBOPKADI;
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
		HCDKPLDKNLA = FAGMGGJEEDO.HCDKPLDKNLA;
		AJOJAPHJLIL = FAGMGGJEEDO.AJOJAPHJLIL;
		ONHDGBKMPFE = FAGMGGJEEDO.ONHDGBKMPFE;
	}

	[DebuggerNonUserCode]
	public bool Equals(NGMJHIMHDBK FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (DGFNHEKFACP != FAGMGGJEEDO.DGFNHEKFACP)
		{
			return false;
		}
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (FOBAMNDJMAL != FAGMGGJEEDO.FOBAMNDJMAL)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (JINKPGKGOIF != FAGMGGJEEDO.JINKPGKGOIF)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(MCGAKGFHJEA, FAGMGGJEEDO.MCGAKGFHJEA))
		{
			return false;
		}
		if (OOKEJGOGFFC != FAGMGGJEEDO.OOKEJGOGFFC)
		{
			return false;
		}
		if (BFDPPANBBNI != FAGMGGJEEDO.BFDPPANBBNI)
		{
			return false;
		}
		if (BJPKCFPBIPE != FAGMGGJEEDO.BJPKCFPBIPE)
		{
			return false;
		}
		if (NDOMEIJOCBI != FAGMGGJEEDO.NDOMEIJOCBI)
		{
			return false;
		}
		if (AHIABEJBMFA != FAGMGGJEEDO.AHIABEJBMFA)
		{
			return false;
		}
		if (JBALMEAODIK != FAGMGGJEEDO.JBALMEAODIK)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (!JODGMFOFMFI.Equals(FAGMGGJEEDO.JODGMFOFMFI))
		{
			return false;
		}
		if (DLMGKJEOPEP != FAGMGGJEEDO.DLMGKJEOPEP)
		{
			return false;
		}
		if (ILGPKJPPPAG != FAGMGGJEEDO.ILGPKJPPPAG)
		{
			return false;
		}
		if (!DELEFPEPFFN.Equals(FAGMGGJEEDO.DELEFPEPFFN))
		{
			return false;
		}
		if (PJCHDELOHID != FAGMGGJEEDO.PJCHDELOHID)
		{
			return false;
		}
		if (HIPAIGGNBMC != FAGMGGJEEDO.HIPAIGGNBMC)
		{
			return false;
		}
		if (BNFCFLKDEGN != FAGMGGJEEDO.BNFCFLKDEGN)
		{
			return false;
		}
		if (!ABJNGLFKMGK.Equals(FAGMGGJEEDO.ABJNGLFKMGK))
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		if (MAFCOOCCNNC != FAGMGGJEEDO.MAFCOOCCNNC)
		{
			return false;
		}
		if (HIJKKAEFEIB != FAGMGGJEEDO.HIJKKAEFEIB)
		{
			return false;
		}
		if (IFMOHDAGFMB != FAGMGGJEEDO.IFMOHDAGFMB)
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		if (DDIJHOMJGFG != FAGMGGJEEDO.DDIJHOMJGFG)
		{
			return false;
		}
		if (PBKAEAIGMIM != FAGMGGJEEDO.PBKAEAIGMIM)
		{
			return false;
		}
		if (IEGMBBIOBEE != FAGMGGJEEDO.IEGMBBIOBEE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGMJHIMHDBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.DGFNHEKFACP)
		{
			DGFNHEKFACP = FAGMGGJEEDO.DGFNHEKFACP;
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.JINKPGKGOIF.Length != 0)
		{
			JINKPGKGOIF = FAGMGGJEEDO.JINKPGKGOIF;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OELFEJLCEMO != null)
		{
			if (OELFEJLCEMO == null)
			{
				OELFEJLCEMO = new JPKBLHJDOAI();
			}
			MCGAKGFHJEA.MergeFrom(FAGMGGJEEDO.MCGAKGFHJEA);
		}
		if (FAGMGGJEEDO.OOKEJGOGFFC != NBMNIIABCEE.None)
		{
			OOKEJGOGFFC = FAGMGGJEEDO.OOKEJGOGFFC;
		}
		if (FAGMGGJEEDO.BFDPPANBBNI != AOHIDBHLLJC.None)
		{
			BFDPPANBBNI = FAGMGGJEEDO.BFDPPANBBNI;
		}
		if (FAGMGGJEEDO.BJPKCFPBIPE != 0)
		{
			BJPKCFPBIPE = FAGMGGJEEDO.BJPKCFPBIPE;
		}
		if (FAGMGGJEEDO.NDOMEIJOCBI != 0L)
		{
			NDOMEIJOCBI = FAGMGGJEEDO.NDOMEIJOCBI;
		}
		if (FAGMGGJEEDO.AHIABEJBMFA.Length != 0)
		{
			AHIABEJBMFA = FAGMGGJEEDO.AHIABEJBMFA;
		}
		if (FAGMGGJEEDO.JBALMEAODIK != 0)
		{
			JBALMEAODIK = FAGMGGJEEDO.JBALMEAODIK;
		}
		if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
		{
			AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
		}
		JODGMFOFMFI.Add(FAGMGGJEEDO.JODGMFOFMFI);
		if (FAGMGGJEEDO.DLMGKJEOPEP.Length != 0)
		{
			DLMGKJEOPEP = FAGMGGJEEDO.DLMGKJEOPEP;
		}
		if (FAGMGGJEEDO.ILGPKJPPPAG.Length != 0)
		{
			ILGPKJPPPAG = FAGMGGJEEDO.ILGPKJPPPAG;
		}
		ALGHJLHFCNO.Add(FAGMGGJEEDO.ALGHJLHFCNO);
		if (FAGMGGJEEDO.PJCHDELOHID.Length != 0)
		{
			PJCHDELOHID = FAGMGGJEEDO.PJCHDELOHID;
		}
		if (FAGMGGJEEDO.HIPAIGGNBMC)
		{
			HIPAIGGNBMC = FAGMGGJEEDO.HIPAIGGNBMC;
		}
		if (FAGMGGJEEDO.BNFCFLKDEGN)
		{
			BNFCFLKDEGN = FAGMGGJEEDO.BNFCFLKDEGN;
		}
		DIFEMCAMAFC.Add(FAGMGGJEEDO.DIFEMCAMAFC);
		if (FAGMGGJEEDO.MHNLELMDLHI != 0.0)
		{
			MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
		}
		if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
		{
			MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
		}
		if (FAGMGGJEEDO.HIJKKAEFEIB != 0)
		{
			HIJKKAEFEIB = FAGMGGJEEDO.HIJKKAEFEIB;
		}
		if (FAGMGGJEEDO.IFMOHDAGFMB != 0)
		{
			IFMOHDAGFMB = FAGMGGJEEDO.IFMOHDAGFMB;
		}
		if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
		{
			KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
		}
		if (FAGMGGJEEDO.DDIJHOMJGFG)
		{
			DDIJHOMJGFG = FAGMGGJEEDO.DDIJHOMJGFG;
		}
		if (FAGMGGJEEDO.PBKAEAIGMIM != 0)
		{
			PBKAEAIGMIM = FAGMGGJEEDO.PBKAEAIGMIM;
		}
		if (FAGMGGJEEDO.IEGMBBIOBEE != 0)
		{
			IEGMBBIOBEE = FAGMGGJEEDO.IEGMBBIOBEE;
		}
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
			case 16u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DGFNHEKFACP = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				JINKPGKGOIF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 74u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 80u:
				CFHAPAPGEJP = (NBMNIIABCEE)NJLELAOLJLP.ReadEnum();
				break;
			case 88u:
				GEAGICEOAMA = (AOHIDBHLLJC)NJLELAOLJLP.ReadEnum();
				break;
			case 96u:
				BJPKCFPBIPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NDOMEIJOCBI = NJLELAOLJLP.ReadInt64();
				break;
			case 114u:
				AHIABEJBMFA = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				JBALMEAODIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				JODGMFOFMFI.AddEntriesFrom(NJLELAOLJLP, OKOFMCOPMIP);
				break;
			case 146u:
				DLMGKJEOPEP = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				ILGPKJPPPAG = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				ALGHJLHFCNO.AddEntriesFrom(NJLELAOLJLP, GPILMKDEFFF);
				break;
			case 170u:
				PJCHDELOHID = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				HIPAIGGNBMC = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				BNFCFLKDEGN = NJLELAOLJLP.ReadBool();
				break;
			case 194u:
				DIFEMCAMAFC.AddEntriesFrom(NJLELAOLJLP, GGPMFNJPALN);
				break;
			case 201u:
				MHNLELMDLHI = NJLELAOLJLP.ReadDouble();
				break;
			case 208u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				HIJKKAEFEIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				IFMOHDAGFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				DDIJHOMJGFG = NJLELAOLJLP.ReadBool();
				break;
			case 248u:
				PBKAEAIGMIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				IEGMBBIOBEE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (DGFNHEKFACP)
		{
			num ^= DGFNHEKFACP.GetHashCode();
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num ^= JINKPGKGOIF.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
		}
		if (OOKEJGOGFFC != NBMNIIABCEE.None)
		{
			num ^= OOKEJGOGFFC.GetHashCode();
		}
		if (BFDPPANBBNI != AOHIDBHLLJC.None)
		{
			num ^= BFDPPANBBNI.GetHashCode();
		}
		if (BJPKCFPBIPE != 0)
		{
			num ^= BJPKCFPBIPE.GetHashCode();
		}
		if (NDOMEIJOCBI != 0L)
		{
			num ^= NDOMEIJOCBI.GetHashCode();
		}
		if (AHIABEJBMFA.Length != 0)
		{
			num ^= AHIABEJBMFA.GetHashCode();
		}
		if (JBALMEAODIK != 0)
		{
			num ^= JBALMEAODIK.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		num ^= JODGMFOFMFI.GetHashCode();
		if (DLMGKJEOPEP.Length != 0)
		{
			num ^= DLMGKJEOPEP.GetHashCode();
		}
		if (ILGPKJPPPAG.Length != 0)
		{
			num ^= ILGPKJPPPAG.GetHashCode();
		}
		num ^= DELEFPEPFFN.GetHashCode();
		if (PJCHDELOHID.Length != 0)
		{
			num ^= PJCHDELOHID.GetHashCode();
		}
		if (HIPAIGGNBMC)
		{
			num ^= HIPAIGGNBMC.GetHashCode();
		}
		if (BNFCFLKDEGN)
		{
			num ^= BNFCFLKDEGN.GetHashCode();
		}
		num ^= ABJNGLFKMGK.GetHashCode();
		if (MHNLELMDLHI != 0.0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (HIJKKAEFEIB != 0)
		{
			num ^= HIJKKAEFEIB.GetHashCode();
		}
		if (IFMOHDAGFMB != 0)
		{
			num ^= IFMOHDAGFMB.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		if (DDIJHOMJGFG)
		{
			num ^= DDIJHOMJGFG.GetHashCode();
		}
		if (PBKAEAIGMIM != 0)
		{
			num ^= PBKAEAIGMIM.GetHashCode();
		}
		if (IEGMBBIOBEE != 0)
		{
			num ^= IEGMBBIOBEE.GetHashCode();
		}
		return num;
	}
}
