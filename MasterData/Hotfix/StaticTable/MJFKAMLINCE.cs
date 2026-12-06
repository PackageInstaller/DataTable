using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJFKAMLINCE : FNJFJGIKAEC, IMessage<MJFKAMLINCE>, IMessage, IEquatable<MJFKAMLINCE>, IDeepCloneable<MJFKAMLINCE>
{
	private static readonly MessageParser<MJFKAMLINCE> MMNJJHHIGGP = new MessageParser<MJFKAMLINCE>(() => new MJFKAMLINCE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int BJDHLIFFNCO = 3;

	private bool JNIAODDCFCI;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PDIACCOECLD = 5;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 6;

	private string NBKKGNIBEBF = "";

	public const int JCBJNPOBPMP = 7;

	private string FPDOHAAEACJ = "";

	public const int NPPDDGAOAMF = 8;

	private string CGEIGLLJIFB = "";

	public const int EOHEDGBLBHD = 9;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 10;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int EBNPCBKJACK = 11;

	private string LPIKAIPAMBN = "";

	public const int OLODCEAEPEL = 12;

	private JPKBLHJDOAI JAFJGLEGKNK;

	public const int LHBOMGMMEHO = 13;

	private IPPPIHHGELF CFHAPAPGEJP;

	public const int NFBAGIDFOPC = 14;

	private uint CBKKKGMNDPG;

	public const int HNBIFNDJOFJ = 15;

	private string EFLFENHMJHJ = "";

	public const int MDJEKHJLALL = 16;

	private static readonly FieldCodec<uint> HDFIADAHOPP = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> INEKBAHEFNF = new RepeatedField<uint>();

	public const int LAGLPBHKBLO = 17;

	private uint PCBLDFHGFAI;

	public const int IBCKKFHJMDF = 18;

	private bool HADPAHGFMMK;

	public const int DEFFIOIGACI = 19;

	private bool JEMMDPEGDGL;

	public const int LJPMBBNCLDP = 20;

	private string PGGEHBDDGNN = "";

	public const int FDENNGMODAM = 21;

	private static readonly MapField<uint, uint>.Codec GGPMFNJPALN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 170u);

	private readonly MapField<uint, uint> DIFEMCAMAFC = new MapField<uint, uint>();

	public const int BDDJMGDPKHJ = 22;

	private bool GCPDCJDBBLA;

	public const int NIEKAADMDDK = 23;

	private double JPIFFBEIPIB;

	public const int AFNICOJLGEH = 24;

	private int LKNDGNBKFLE;

	public const int FAOJDAKHMJA = 25;

	private bool MCPOCACPCBM;

	public const int EJNOINKOGGN = 26;

	private bool HCDKPLDKNLA;

	public const int LNLHMNHGJOG = 27;

	private uint AJOJAPHJLIL;

	public const int DFBKIGDHKNM = 28;

	private uint ONHDGBKMPFE;

	public const int LNPNPDOFDAN = 29;

	private uint ABMDFOFMHMA;

	public const int CCNFGAFDLEI = 30;

	private uint FFADBBDHMOH;

	public const int MMCABONCJLH = 31;

	private uint LCFNDCBLCGL;

	public const int BEGBLHENJHM = 32;

	private uint LOFIGDBOIND;

	public const int ECAIIFFHGKB = 33;

	private uint PCBKOEMFCAH;

	[DebuggerNonUserCode]
	public static MessageParser<MJFKAMLINCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialPageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GLFBAIJINDF
	{
		get
		{
			return CGEIGLLJIFB;
		}
		set
		{
			CGEIGLLJIFB = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string GJMAMLHBFCK
	{
		get
		{
			return LPIKAIPAMBN;
		}
		set
		{
			LPIKAIPAMBN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLPBGMJNNC
	{
		get
		{
			return JAFJGLEGKNK;
		}
		set
		{
			JAFJGLEGKNK = value;
		}
	}

	[DebuggerNonUserCode]
	public IPPPIHHGELF OOKEJGOGFFC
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
	public uint CLJMIKILMHA
	{
		get
		{
			return CBKKKGMNDPG;
		}
		set
		{
			CBKKKGMNDPG = value;
		}
	}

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
	public RepeatedField<uint> LHGMLNPNEJD => INEKBAHEFNF;

	[DebuggerNonUserCode]
	public uint BNCPPBLJPDE
	{
		get
		{
			return PCBLDFHGFAI;
		}
		set
		{
			PCBLDFHGFAI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PMDKHFALEEJ
	{
		get
		{
			return HADPAHGFMMK;
		}
		set
		{
			HADPAHGFMMK = value;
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
	public string KBILJHPKPBB
	{
		get
		{
			return PGGEHBDDGNN;
		}
		set
		{
			PGGEHBDDGNN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ABJNGLFKMGK => DIFEMCAMAFC;

	[DebuggerNonUserCode]
	public bool MKFLEOLHPBN
	{
		get
		{
			return GCPDCJDBBLA;
		}
		set
		{
			GCPDCJDBBLA = value;
		}
	}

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
	public int MAFCOOCCNNC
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
	public bool BNOMCGGPBKG
	{
		get
		{
			return MCPOCACPCBM;
		}
		set
		{
			MCPOCACPCBM = value;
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
	public uint CBFJLDCOAAM
	{
		get
		{
			return FFADBBDHMOH;
		}
		set
		{
			FFADBBDHMOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPKFJNBHPEA
	{
		get
		{
			return LCFNDCBLCGL;
		}
		set
		{
			LCFNDCBLCGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGFHPBMADND
	{
		get
		{
			return PCBKOEMFCAH;
		}
		set
		{
			PCBKOEMFCAH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public bool DJDDBFKLBIN => DGFNHEKFACP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public string DPPLNGGEECB => JINKPGKGOIF;

	public string JPIBOGGPEGP => GLFBAIJINDF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public string OFGNFFHEDMM => GJMAMLHBFCK;

	public JPKBLHJDOAI KEFEAENICCH => GOLPBGMJNNC;

	public IPPPIHHGELF POJKBGCNNDB => OOKEJGOGFFC;

	public uint DEFLDLGEJPI => CLJMIKILMHA;

	public string JCOBENPOIGL => DLMGKJEOPEP;

	public RepeatedField<uint> GJPFHCOIAPJ => LHGMLNPNEJD;

	public uint MLEGMAIPBIP => BNCPPBLJPDE;

	public bool FJEEMABMIGP => PMDKHFALEEJ;

	public bool NNLLKHGBPOH => BNFCFLKDEGN;

	public string BEEFKANKCAF => KBILJHPKPBB;

	public MapField<uint, uint> DLJJIPNKNOD => ABJNGLFKMGK;

	public bool ONBFDFCHMMP => MKFLEOLHPBN;

	public double LDFDKFBCNIF => MHNLELMDLHI;

	public int JEILHDJCGGP => MAFCOOCCNNC;

	public bool AJHCCFJKBJN => BNOMCGGPBKG;

	public bool PMGPMMAMGMO => DDIJHOMJGFG;

	public uint JLABFNHJJGM => PBKAEAIGMIM;

	public uint LLADCEENELE => IEGMBBIOBEE;

	public uint KJBDFBNCGHO => HIJKKAEFEIB;

	public uint EHPOCIAKOKH => CBFJLDCOAAM;

	public uint OGAPCCNCIOM => GPKFJNBHPEA;

	public uint PBCFNHDFBKI => AEBGIGLHENM;

	public uint IGFMMBDNPIB => KGFHPBMADND;

	[DebuggerNonUserCode]
	public bool Equals(MJFKAMLINCE FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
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
		if (JINKPGKGOIF != FAGMGGJEEDO.JINKPGKGOIF)
		{
			return false;
		}
		if (GLFBAIJINDF != FAGMGGJEEDO.GLFBAIJINDF)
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
		if (GJMAMLHBFCK != FAGMGGJEEDO.GJMAMLHBFCK)
		{
			return false;
		}
		if (!object.Equals(GOLPBGMJNNC, FAGMGGJEEDO.GOLPBGMJNNC))
		{
			return false;
		}
		if (OOKEJGOGFFC != FAGMGGJEEDO.OOKEJGOGFFC)
		{
			return false;
		}
		if (CLJMIKILMHA != FAGMGGJEEDO.CLJMIKILMHA)
		{
			return false;
		}
		if (DLMGKJEOPEP != FAGMGGJEEDO.DLMGKJEOPEP)
		{
			return false;
		}
		if (!INEKBAHEFNF.Equals(FAGMGGJEEDO.INEKBAHEFNF))
		{
			return false;
		}
		if (BNCPPBLJPDE != FAGMGGJEEDO.BNCPPBLJPDE)
		{
			return false;
		}
		if (PMDKHFALEEJ != FAGMGGJEEDO.PMDKHFALEEJ)
		{
			return false;
		}
		if (BNFCFLKDEGN != FAGMGGJEEDO.BNFCFLKDEGN)
		{
			return false;
		}
		if (KBILJHPKPBB != FAGMGGJEEDO.KBILJHPKPBB)
		{
			return false;
		}
		if (!ABJNGLFKMGK.Equals(FAGMGGJEEDO.ABJNGLFKMGK))
		{
			return false;
		}
		if (MKFLEOLHPBN != FAGMGGJEEDO.MKFLEOLHPBN)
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
		if (BNOMCGGPBKG != FAGMGGJEEDO.BNOMCGGPBKG)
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
		if (HIJKKAEFEIB != FAGMGGJEEDO.HIJKKAEFEIB)
		{
			return false;
		}
		if (CBFJLDCOAAM != FAGMGGJEEDO.CBFJLDCOAAM)
		{
			return false;
		}
		if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
		{
			return false;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (KGFHPBMADND != FAGMGGJEEDO.KGFHPBMADND)
		{
			return false;
		}
		return true;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPGKGOIF);
		}
		if (GLFBAIJINDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLFBAIJINDF);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GJMAMLHBFCK);
		}
		if (JAFJGLEGKNK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLPBGMJNNC);
		}
		if (OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OOKEJGOGFFC);
		}
		if (CLJMIKILMHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLJMIKILMHA);
		}
		if (DLMGKJEOPEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLMGKJEOPEP);
		}
		num += INEKBAHEFNF.CalculateSize(HDFIADAHOPP);
		if (BNCPPBLJPDE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BNCPPBLJPDE);
		}
		if (PMDKHFALEEJ)
		{
			num += 3;
		}
		if (BNFCFLKDEGN)
		{
			num += 3;
		}
		if (KBILJHPKPBB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KBILJHPKPBB);
		}
		num += DIFEMCAMAFC.CalculateSize(GGPMFNJPALN);
		if (MKFLEOLHPBN)
		{
			num += 3;
		}
		if (MHNLELMDLHI != 0.0)
		{
			num += 10;
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MAFCOOCCNNC);
		}
		if (BNOMCGGPBKG)
		{
			num += 3;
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
		if (HIJKKAEFEIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HIJKKAEFEIB);
		}
		if (CBFJLDCOAAM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CBFJLDCOAAM);
		}
		if (GPKFJNBHPEA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GPKFJNBHPEA);
		}
		if (AEBGIGLHENM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
		}
		if (KGFHPBMADND != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KGFHPBMADND);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJFKAMLINCE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJFKAMLINCE FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		if (FAGMGGJEEDO.JINKPGKGOIF.Length != 0)
		{
			JINKPGKGOIF = FAGMGGJEEDO.JINKPGKGOIF;
		}
		if (FAGMGGJEEDO.GLFBAIJINDF.Length != 0)
		{
			GLFBAIJINDF = FAGMGGJEEDO.GLFBAIJINDF;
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
		if (FAGMGGJEEDO.GJMAMLHBFCK.Length != 0)
		{
			GJMAMLHBFCK = FAGMGGJEEDO.GJMAMLHBFCK;
		}
		if (FAGMGGJEEDO.JAFJGLEGKNK != null)
		{
			if (JAFJGLEGKNK == null)
			{
				JAFJGLEGKNK = new JPKBLHJDOAI();
			}
			GOLPBGMJNNC.MergeFrom(FAGMGGJEEDO.GOLPBGMJNNC);
		}
		if (FAGMGGJEEDO.OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			OOKEJGOGFFC = FAGMGGJEEDO.OOKEJGOGFFC;
		}
		if (FAGMGGJEEDO.CLJMIKILMHA != 0)
		{
			CLJMIKILMHA = FAGMGGJEEDO.CLJMIKILMHA;
		}
		if (FAGMGGJEEDO.DLMGKJEOPEP.Length != 0)
		{
			DLMGKJEOPEP = FAGMGGJEEDO.DLMGKJEOPEP;
		}
		INEKBAHEFNF.Add(FAGMGGJEEDO.INEKBAHEFNF);
		if (FAGMGGJEEDO.BNCPPBLJPDE != 0)
		{
			BNCPPBLJPDE = FAGMGGJEEDO.BNCPPBLJPDE;
		}
		if (FAGMGGJEEDO.PMDKHFALEEJ)
		{
			PMDKHFALEEJ = FAGMGGJEEDO.PMDKHFALEEJ;
		}
		if (FAGMGGJEEDO.BNFCFLKDEGN)
		{
			BNFCFLKDEGN = FAGMGGJEEDO.BNFCFLKDEGN;
		}
		if (FAGMGGJEEDO.KBILJHPKPBB.Length != 0)
		{
			KBILJHPKPBB = FAGMGGJEEDO.KBILJHPKPBB;
		}
		DIFEMCAMAFC.Add(FAGMGGJEEDO.DIFEMCAMAFC);
		if (FAGMGGJEEDO.MKFLEOLHPBN)
		{
			MKFLEOLHPBN = FAGMGGJEEDO.MKFLEOLHPBN;
		}
		if (FAGMGGJEEDO.MHNLELMDLHI != 0.0)
		{
			MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
		}
		if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
		{
			MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
		}
		if (FAGMGGJEEDO.BNOMCGGPBKG)
		{
			BNOMCGGPBKG = FAGMGGJEEDO.BNOMCGGPBKG;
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
		if (FAGMGGJEEDO.HIJKKAEFEIB != 0)
		{
			HIJKKAEFEIB = FAGMGGJEEDO.HIJKKAEFEIB;
		}
		if (FAGMGGJEEDO.CBFJLDCOAAM != 0)
		{
			CBFJLDCOAAM = FAGMGGJEEDO.CBFJLDCOAAM;
		}
		if (FAGMGGJEEDO.GPKFJNBHPEA != 0)
		{
			GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
		}
		if (FAGMGGJEEDO.AEBGIGLHENM != 0)
		{
			AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
		}
		if (FAGMGGJEEDO.KGFHPBMADND != 0)
		{
			KGFHPBMADND = FAGMGGJEEDO.KGFHPBMADND;
		}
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		if (JINKPGKGOIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JINKPGKGOIF);
		}
		if (GLFBAIJINDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GLFBAIJINDF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GJMAMLHBFCK);
		}
		if (JAFJGLEGKNK != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(GOLPBGMJNNC);
		}
		if (OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteEnum((int)OOKEJGOGFFC);
		}
		if (CLJMIKILMHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CLJMIKILMHA);
		}
		if (DLMGKJEOPEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(DLMGKJEOPEP);
		}
		INEKBAHEFNF.WriteTo(PIDKCNDGKEF, HDFIADAHOPP);
		if (BNCPPBLJPDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BNCPPBLJPDE);
		}
		if (PMDKHFALEEJ)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteBool(PMDKHFALEEJ);
		}
		if (BNFCFLKDEGN)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(BNFCFLKDEGN);
		}
		if (KBILJHPKPBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(KBILJHPKPBB);
		}
		DIFEMCAMAFC.WriteTo(PIDKCNDGKEF, GGPMFNJPALN);
		if (MKFLEOLHPBN)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(MKFLEOLHPBN);
		}
		if (MHNLELMDLHI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(185, 1);
			PIDKCNDGKEF.WriteDouble(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(MAFCOOCCNNC);
		}
		if (BNOMCGGPBKG)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteBool(BNOMCGGPBKG);
		}
		if (DDIJHOMJGFG)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteBool(DDIJHOMJGFG);
		}
		if (PBKAEAIGMIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(PBKAEAIGMIM);
		}
		if (IEGMBBIOBEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(IEGMBBIOBEE);
		}
		if (HIJKKAEFEIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(HIJKKAEFEIB);
		}
		if (CBFJLDCOAAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(CBFJLDCOAAM);
		}
		if (GPKFJNBHPEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(GPKFJNBHPEA);
		}
		if (AEBGIGLHENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
		}
		if (KGFHPBMADND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(KGFHPBMADND);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MJFKAMLINCE Clone()
	{
		return new MJFKAMLINCE(this);
	}

	[DebuggerNonUserCode]
	public MJFKAMLINCE()
	{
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				JINKPGKGOIF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GLFBAIJINDF = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 82u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 90u:
				GJMAMLHBFCK = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				if (JAFJGLEGKNK == null)
				{
					JAFJGLEGKNK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JAFJGLEGKNK);
				break;
			case 104u:
				CFHAPAPGEJP = (IPPPIHHGELF)NJLELAOLJLP.ReadEnum();
				break;
			case 112u:
				CLJMIKILMHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				DLMGKJEOPEP = NJLELAOLJLP.ReadString();
				break;
			case 128u:
			case 130u:
				INEKBAHEFNF.AddEntriesFrom(NJLELAOLJLP, HDFIADAHOPP);
				break;
			case 136u:
				BNCPPBLJPDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				PMDKHFALEEJ = NJLELAOLJLP.ReadBool();
				break;
			case 152u:
				BNFCFLKDEGN = NJLELAOLJLP.ReadBool();
				break;
			case 162u:
				KBILJHPKPBB = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				DIFEMCAMAFC.AddEntriesFrom(NJLELAOLJLP, GGPMFNJPALN);
				break;
			case 176u:
				MKFLEOLHPBN = NJLELAOLJLP.ReadBool();
				break;
			case 185u:
				MHNLELMDLHI = NJLELAOLJLP.ReadDouble();
				break;
			case 192u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadInt32();
				break;
			case 200u:
				BNOMCGGPBKG = NJLELAOLJLP.ReadBool();
				break;
			case 208u:
				DDIJHOMJGFG = NJLELAOLJLP.ReadBool();
				break;
			case 216u:
				PBKAEAIGMIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				IEGMBBIOBEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				HIJKKAEFEIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				CBFJLDCOAAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				GPKFJNBHPEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
				KGFHPBMADND = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (DGFNHEKFACP)
		{
			num ^= DGFNHEKFACP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		if (JINKPGKGOIF.Length != 0)
		{
			num ^= JINKPGKGOIF.GetHashCode();
		}
		if (GLFBAIJINDF.Length != 0)
		{
			num ^= GLFBAIJINDF.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			num ^= GJMAMLHBFCK.GetHashCode();
		}
		if (JAFJGLEGKNK != null)
		{
			num ^= GOLPBGMJNNC.GetHashCode();
		}
		if (OOKEJGOGFFC != IPPPIHHGELF.None)
		{
			num ^= OOKEJGOGFFC.GetHashCode();
		}
		if (CLJMIKILMHA != 0)
		{
			num ^= CLJMIKILMHA.GetHashCode();
		}
		if (DLMGKJEOPEP.Length != 0)
		{
			num ^= DLMGKJEOPEP.GetHashCode();
		}
		num ^= INEKBAHEFNF.GetHashCode();
		if (BNCPPBLJPDE != 0)
		{
			num ^= BNCPPBLJPDE.GetHashCode();
		}
		if (PMDKHFALEEJ)
		{
			num ^= PMDKHFALEEJ.GetHashCode();
		}
		if (BNFCFLKDEGN)
		{
			num ^= BNFCFLKDEGN.GetHashCode();
		}
		if (KBILJHPKPBB.Length != 0)
		{
			num ^= KBILJHPKPBB.GetHashCode();
		}
		num ^= ABJNGLFKMGK.GetHashCode();
		if (MKFLEOLHPBN)
		{
			num ^= MKFLEOLHPBN.GetHashCode();
		}
		if (MHNLELMDLHI != 0.0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (BNOMCGGPBKG)
		{
			num ^= BNOMCGGPBKG.GetHashCode();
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
		if (HIJKKAEFEIB != 0)
		{
			num ^= HIJKKAEFEIB.GetHashCode();
		}
		if (CBFJLDCOAAM != 0)
		{
			num ^= CBFJLDCOAAM.GetHashCode();
		}
		if (GPKFJNBHPEA != 0)
		{
			num ^= GPKFJNBHPEA.GetHashCode();
		}
		if (AEBGIGLHENM != 0)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (KGFHPBMADND != 0)
		{
			num ^= KGFHPBMADND.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MJFKAMLINCE(MJFKAMLINCE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		JNIAODDCFCI = FAGMGGJEEDO.JNIAODDCFCI;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ;
		CGEIGLLJIFB = FAGMGGJEEDO.CGEIGLLJIFB;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		LPIKAIPAMBN = FAGMGGJEEDO.LPIKAIPAMBN;
		GOLPBGMJNNC = ((FAGMGGJEEDO.JAFJGLEGKNK != null) ? FAGMGGJEEDO.GOLPBGMJNNC.Clone() : null);
		CFHAPAPGEJP = FAGMGGJEEDO.CFHAPAPGEJP;
		CBKKKGMNDPG = FAGMGGJEEDO.CBKKKGMNDPG;
		EFLFENHMJHJ = FAGMGGJEEDO.EFLFENHMJHJ;
		INEKBAHEFNF = FAGMGGJEEDO.INEKBAHEFNF.Clone();
		PCBLDFHGFAI = FAGMGGJEEDO.PCBLDFHGFAI;
		HADPAHGFMMK = FAGMGGJEEDO.HADPAHGFMMK;
		JEMMDPEGDGL = FAGMGGJEEDO.JEMMDPEGDGL;
		PGGEHBDDGNN = FAGMGGJEEDO.PGGEHBDDGNN;
		DIFEMCAMAFC = FAGMGGJEEDO.DIFEMCAMAFC.Clone();
		GCPDCJDBBLA = FAGMGGJEEDO.GCPDCJDBBLA;
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		MCPOCACPCBM = FAGMGGJEEDO.MCPOCACPCBM;
		HCDKPLDKNLA = FAGMGGJEEDO.HCDKPLDKNLA;
		AJOJAPHJLIL = FAGMGGJEEDO.AJOJAPHJLIL;
		ONHDGBKMPFE = FAGMGGJEEDO.ONHDGBKMPFE;
		ABMDFOFMHMA = FAGMGGJEEDO.ABMDFOFMHMA;
		FFADBBDHMOH = FAGMGGJEEDO.FFADBBDHMOH;
		LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		PCBKOEMFCAH = FAGMGGJEEDO.PCBKOEMFCAH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
