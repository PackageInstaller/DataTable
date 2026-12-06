using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MAILIGGMICF : FNJFJGIKAEC, IMessage<MAILIGGMICF>, IMessage, IEquatable<MAILIGGMICF>, IDeepCloneable<MAILIGGMICF>
{
	private static readonly MessageParser<MAILIGGMICF> MMNJJHHIGGP = new MessageParser<MAILIGGMICF>(() => new MAILIGGMICF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFPNHHCDNKD = 2;

	private static readonly MapField<uint, uint>.Codec ENDDKFFLKNL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> GNKEJMDENCH = new MapField<uint, uint>();

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int AIKNDDGBIDL = 4;

	private JPKBLHJDOAI EKHGKBKCIMK;

	public const int OMGIHBDPKLA = 5;

	private string HNJNDOOFJEO = "";

	public const int PBDCBCAOGIL = 6;

	private string PMCKDOKJJKD = "";

	public const int PIFKGDNJGAP = 7;

	private string DBNHFMNPIKC = "";

	public const int OLOIMLDEDME = 8;

	private string LJHEOOACOLA = "";

	public const int FHLLIDJLFAN = 9;

	private string EGMJHLGIAEM = "";

	public const int IPGIKKBLEMI = 10;

	private string EFKKIPLACCN = "";

	public const int BFNNBCEAKKN = 11;

	private string MPPLNAMJNOG = "";

	public const int KKJHBHBHHGC = 12;

	private static readonly FieldCodec<uint> OEMABPHKMMH = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> EJANLFAKBLK = new RepeatedField<uint>();

	public const int DDIMINDNFPI = 13;

	private JPKBLHJDOAI LABBOFIOHHL;

	public const int JOMGMPGPMOL = 14;

	private JPKBLHJDOAI GBMLADFOHHO;

	public const int EJDNOADADLJ = 15;

	private JPKBLHJDOAI MKEBKIFGFHL;

	public const int GDKHBOOJABM = 16;

	private uint AGOIOPCCHFG;

	public const int JEBJOKALAAE = 17;

	private uint FJCILPPAGPA;

	public const int CGPNOFBMOCC = 18;

	private uint MOKPCBHEEGL;

	public const int EINPFKJGKOI = 19;

	private double IJJAKGJNMCP;

	public const int CDEACDJJEPM = 20;

	private double PHJPHPHGALE;

	public const int PKNKOACKDCP = 21;

	private double JECFMEGHNKO;

	public const int LFHICLCHIBI = 22;

	private uint ADADCJKINFI;

	public const int KEIKMOLJBIH = 23;

	private uint DEKCGOBKGFH;

	public const int IGPNOJPDLKO = 24;

	private double OBNCCOOBHAI;

	public const int DFFMJBILMLD = 25;

	private double MMJELPDMNBH;

	public const int OOINFAKMJJH = 26;

	private int CAHEIGFPHOL;

	public const int MBHKIFENKBI = 27;

	private int FDFONCIGAML;

	public const int GMKCODOEFMP = 28;

	private int CNPDGMFDEHL;

	public const int NBIMMCEPFJL = 29;

	private int MMLPBLFMBJF;

	public const int CNIENCLALDL = 30;

	private double NFLIBCHKOEM;

	public const int BGPDBJGBACE = 31;

	private double GGGHHMBMOOF;

	public const int EOMIJFOHBJP = 32;

	private int LKEKHNNBGNP;

	public const int CILPNNHOHMO = 33;

	private int NNPAJNMKHMN;

	public const int IHILEHLCADF = 34;

	private string AALNFNGBMLP = "";

	public const int KBCEOCOAICN = 35;

	private int IIPLGKNNCDC;

	[DebuggerNonUserCode]
	public static MessageParser<MAILIGGMICF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspPlayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> LGIBKMJCLAD => GNKEJMDENCH;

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
	public JPKBLHJDOAI HHCCPINIOMA
	{
		get
		{
			return EKHGKBKCIMK;
		}
		set
		{
			EKHGKBKCIMK = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HKABJEGPDIO
	{
		get
		{
			return PMCKDOKJJKD;
		}
		set
		{
			PMCKDOKJJKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NILFFKJENPI
	{
		get
		{
			return DBNHFMNPIKC;
		}
		set
		{
			DBNHFMNPIKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JFMDPKDEFKH
	{
		get
		{
			return LJHEOOACOLA;
		}
		set
		{
			LJHEOOACOLA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CAGGMFGJFLJ
	{
		get
		{
			return EGMJHLGIAEM;
		}
		set
		{
			EGMJHLGIAEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FHCFNGLAHCK
	{
		get
		{
			return EFKKIPLACCN;
		}
		set
		{
			EFKKIPLACCN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GLPNEBOOPKP
	{
		get
		{
			return MPPLNAMJNOG;
		}
		set
		{
			MPPLNAMJNOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBMPCABEPHF => EJANLFAKBLK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MKDONAPKNPG
	{
		get
		{
			return LABBOFIOHHL;
		}
		set
		{
			LABBOFIOHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GNFKMFKDMGO
	{
		get
		{
			return GBMLADFOHHO;
		}
		set
		{
			GBMLADFOHHO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BHPOIKAKNJE
	{
		get
		{
			return MKEBKIFGFHL;
		}
		set
		{
			MKEBKIFGFHL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJIJACOOENG
	{
		get
		{
			return FJCILPPAGPA;
		}
		set
		{
			FJCILPPAGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJINKGJJLAK
	{
		get
		{
			return MOKPCBHEEGL;
		}
		set
		{
			MOKPCBHEEGL = value;
		}
	}

	[DebuggerNonUserCode]
	public double DNNIHIDNPEO
	{
		get
		{
			return IJJAKGJNMCP;
		}
		set
		{
			IJJAKGJNMCP = value;
		}
	}

	[DebuggerNonUserCode]
	public double LIOHHNLEKFF
	{
		get
		{
			return PHJPHPHGALE;
		}
		set
		{
			PHJPHPHGALE = value;
		}
	}

	[DebuggerNonUserCode]
	public double FOMGNMNPEPI
	{
		get
		{
			return JECFMEGHNKO;
		}
		set
		{
			JECFMEGHNKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMHKANENNEE
	{
		get
		{
			return ADADCJKINFI;
		}
		set
		{
			ADADCJKINFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMHBNKDKDFL
	{
		get
		{
			return DEKCGOBKGFH;
		}
		set
		{
			DEKCGOBKGFH = value;
		}
	}

	[DebuggerNonUserCode]
	public double JGEOOKPEFDN
	{
		get
		{
			return OBNCCOOBHAI;
		}
		set
		{
			OBNCCOOBHAI = value;
		}
	}

	[DebuggerNonUserCode]
	public double OFEDGGAGLHO
	{
		get
		{
			return MMJELPDMNBH;
		}
		set
		{
			MMJELPDMNBH = value;
		}
	}

	[DebuggerNonUserCode]
	public int PAADNBGEJIA
	{
		get
		{
			return CAHEIGFPHOL;
		}
		set
		{
			CAHEIGFPHOL = value;
		}
	}

	[DebuggerNonUserCode]
	public int EJCFMPEIFAA
	{
		get
		{
			return FDFONCIGAML;
		}
		set
		{
			FDFONCIGAML = value;
		}
	}

	[DebuggerNonUserCode]
	public int KFLAFEFHCME
	{
		get
		{
			return CNPDGMFDEHL;
		}
		set
		{
			CNPDGMFDEHL = value;
		}
	}

	[DebuggerNonUserCode]
	public int OPMIPBAOOJK
	{
		get
		{
			return MMLPBLFMBJF;
		}
		set
		{
			MMLPBLFMBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public double OJCMHBFMPAM
	{
		get
		{
			return NFLIBCHKOEM;
		}
		set
		{
			NFLIBCHKOEM = value;
		}
	}

	[DebuggerNonUserCode]
	public double KPPGLAMGCJD
	{
		get
		{
			return GGGHHMBMOOF;
		}
		set
		{
			GGGHHMBMOOF = value;
		}
	}

	[DebuggerNonUserCode]
	public int BLMMGEDAGOC
	{
		get
		{
			return LKEKHNNBGNP;
		}
		set
		{
			LKEKHNNBGNP = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJMFEIIFKPD
	{
		get
		{
			return NNPAJNMKHMN;
		}
		set
		{
			NNPAJNMKHMN = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GGIDHCHJGJF
	{
		get
		{
			return IIPLGKNNCDC;
		}
		set
		{
			IIPLGKNNCDC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> HKFMKBEHIHI => LGIBKMJCLAD;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JFAPFGPBLIB => HHCCPINIOMA;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public string NKADGNOJOHJ => HKABJEGPDIO;

	public string GCNFOGIHEBE => NILFFKJENPI;

	public string ILGFLKKFKNF => JFMDPKDEFKH;

	public string MGJLJKLIMKA => CAGGMFGJFLJ;

	public string BCGFPLDADIK => FHCFNGLAHCK;

	public string BBMNEBPFMPL => GLPNEBOOPKP;

	public RepeatedField<uint> LCHEENAAGGA => OBMPCABEPHF;

	public JPKBLHJDOAI BADGKDLFLCD => MKDONAPKNPG;

	public JPKBLHJDOAI MDOMHAFLNBE => GNFKMFKDMGO;

	public JPKBLHJDOAI JPOAPHLPLOA => BHPOIKAKNJE;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint AMJJCFHKBCD => LJIJACOOENG;

	public uint JBJBANDMKHA => BJINKGJJLAK;

	public double PLCAGKFIJNO => DNNIHIDNPEO;

	public double CAPPBKDANJN => LIOHHNLEKFF;

	public double ADIGPBOOPGC => FOMGNMNPEPI;

	public uint MNJFEGCIAFF => CMHKANENNEE;

	public uint HIKEFEFCJAK => IMHBNKDKDFL;

	public double HBGKNBBBFOG => JGEOOKPEFDN;

	public double EDHKANKADJJ => OFEDGGAGLHO;

	public int PKHFDGMMNAH => PAADNBGEJIA;

	public int LOKIKBMJLHO => EJCFMPEIFAA;

	public int NNFKEMAFNDI => KFLAFEFHCME;

	public int NDOGFFBIJPG => OPMIPBAOOJK;

	public double NLEPJEHDPIN => OJCMHBFMPAM;

	public double GDLAIHPJLFL => KPPGLAMGCJD;

	public int FAHPMDMGPLJ => BLMMGEDAGOC;

	public int PCKNCOGGFLJ => OJMFEIIFKPD;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public int IFBIBGFEIEG => GGIDHCHJGJF;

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
				GNKEJMDENCH.AddEntriesFrom(NJLELAOLJLP, ENDDKFFLKNL);
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (EKHGKBKCIMK == null)
				{
					EKHGKBKCIMK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EKHGKBKCIMK);
				break;
			case 42u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				HKABJEGPDIO = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NILFFKJENPI = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				JFMDPKDEFKH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				CAGGMFGJFLJ = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				FHCFNGLAHCK = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				GLPNEBOOPKP = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				EJANLFAKBLK.AddEntriesFrom(NJLELAOLJLP, OEMABPHKMMH);
				break;
			case 106u:
				if (LABBOFIOHHL == null)
				{
					LABBOFIOHHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LABBOFIOHHL);
				break;
			case 114u:
				if (GBMLADFOHHO == null)
				{
					GBMLADFOHHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GBMLADFOHHO);
				break;
			case 122u:
				if (MKEBKIFGFHL == null)
				{
					MKEBKIFGFHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKEBKIFGFHL);
				break;
			case 128u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				LJIJACOOENG = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				BJINKGJJLAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 153u:
				DNNIHIDNPEO = NJLELAOLJLP.ReadDouble();
				break;
			case 161u:
				LIOHHNLEKFF = NJLELAOLJLP.ReadDouble();
				break;
			case 169u:
				FOMGNMNPEPI = NJLELAOLJLP.ReadDouble();
				break;
			case 176u:
				CMHKANENNEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				IMHBNKDKDFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 193u:
				JGEOOKPEFDN = NJLELAOLJLP.ReadDouble();
				break;
			case 201u:
				OFEDGGAGLHO = NJLELAOLJLP.ReadDouble();
				break;
			case 208u:
				PAADNBGEJIA = NJLELAOLJLP.ReadInt32();
				break;
			case 216u:
				EJCFMPEIFAA = NJLELAOLJLP.ReadInt32();
				break;
			case 224u:
				KFLAFEFHCME = NJLELAOLJLP.ReadInt32();
				break;
			case 232u:
				OPMIPBAOOJK = NJLELAOLJLP.ReadInt32();
				break;
			case 241u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadDouble();
				break;
			case 249u:
				KPPGLAMGCJD = NJLELAOLJLP.ReadDouble();
				break;
			case 256u:
				BLMMGEDAGOC = NJLELAOLJLP.ReadInt32();
				break;
			case 264u:
				OJMFEIIFKPD = NJLELAOLJLP.ReadInt32();
				break;
			case 274u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 280u:
				GGIDHCHJGJF = NJLELAOLJLP.ReadInt32();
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
		num ^= LGIBKMJCLAD.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (EKHGKBKCIMK != null)
		{
			num ^= HHCCPINIOMA.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (HKABJEGPDIO.Length != 0)
		{
			num ^= HKABJEGPDIO.GetHashCode();
		}
		if (NILFFKJENPI.Length != 0)
		{
			num ^= NILFFKJENPI.GetHashCode();
		}
		if (JFMDPKDEFKH.Length != 0)
		{
			num ^= JFMDPKDEFKH.GetHashCode();
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			num ^= CAGGMFGJFLJ.GetHashCode();
		}
		if (FHCFNGLAHCK.Length != 0)
		{
			num ^= FHCFNGLAHCK.GetHashCode();
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num ^= GLPNEBOOPKP.GetHashCode();
		}
		num ^= EJANLFAKBLK.GetHashCode();
		if (LABBOFIOHHL != null)
		{
			num ^= MKDONAPKNPG.GetHashCode();
		}
		if (GBMLADFOHHO != null)
		{
			num ^= GNFKMFKDMGO.GetHashCode();
		}
		if (MKEBKIFGFHL != null)
		{
			num ^= BHPOIKAKNJE.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (LJIJACOOENG != 0)
		{
			num ^= LJIJACOOENG.GetHashCode();
		}
		if (BJINKGJJLAK != 0)
		{
			num ^= BJINKGJJLAK.GetHashCode();
		}
		if (DNNIHIDNPEO != 0.0)
		{
			num ^= DNNIHIDNPEO.GetHashCode();
		}
		if (LIOHHNLEKFF != 0.0)
		{
			num ^= LIOHHNLEKFF.GetHashCode();
		}
		if (FOMGNMNPEPI != 0.0)
		{
			num ^= FOMGNMNPEPI.GetHashCode();
		}
		if (CMHKANENNEE != 0)
		{
			num ^= CMHKANENNEE.GetHashCode();
		}
		if (IMHBNKDKDFL != 0)
		{
			num ^= IMHBNKDKDFL.GetHashCode();
		}
		if (JGEOOKPEFDN != 0.0)
		{
			num ^= JGEOOKPEFDN.GetHashCode();
		}
		if (OFEDGGAGLHO != 0.0)
		{
			num ^= OFEDGGAGLHO.GetHashCode();
		}
		if (PAADNBGEJIA != 0)
		{
			num ^= PAADNBGEJIA.GetHashCode();
		}
		if (EJCFMPEIFAA != 0)
		{
			num ^= EJCFMPEIFAA.GetHashCode();
		}
		if (KFLAFEFHCME != 0)
		{
			num ^= KFLAFEFHCME.GetHashCode();
		}
		if (OPMIPBAOOJK != 0)
		{
			num ^= OPMIPBAOOJK.GetHashCode();
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (KPPGLAMGCJD != 0.0)
		{
			num ^= KPPGLAMGCJD.GetHashCode();
		}
		if (BLMMGEDAGOC != 0)
		{
			num ^= BLMMGEDAGOC.GetHashCode();
		}
		if (OJMFEIIFKPD != 0)
		{
			num ^= OJMFEIIFKPD.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (GGIDHCHJGJF != 0)
		{
			num ^= GGIDHCHJGJF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MAILIGGMICF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		GNKEJMDENCH.Add(FAGMGGJEEDO.GNKEJMDENCH);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.EKHGKBKCIMK != null)
		{
			if (EKHGKBKCIMK == null)
			{
				EKHGKBKCIMK = new JPKBLHJDOAI();
			}
			HHCCPINIOMA.MergeFrom(FAGMGGJEEDO.HHCCPINIOMA);
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.HKABJEGPDIO.Length != 0)
		{
			HKABJEGPDIO = FAGMGGJEEDO.HKABJEGPDIO;
		}
		if (FAGMGGJEEDO.NILFFKJENPI.Length != 0)
		{
			NILFFKJENPI = FAGMGGJEEDO.NILFFKJENPI;
		}
		if (FAGMGGJEEDO.JFMDPKDEFKH.Length != 0)
		{
			JFMDPKDEFKH = FAGMGGJEEDO.JFMDPKDEFKH;
		}
		if (FAGMGGJEEDO.CAGGMFGJFLJ.Length != 0)
		{
			CAGGMFGJFLJ = FAGMGGJEEDO.CAGGMFGJFLJ;
		}
		if (FAGMGGJEEDO.FHCFNGLAHCK.Length != 0)
		{
			FHCFNGLAHCK = FAGMGGJEEDO.FHCFNGLAHCK;
		}
		if (FAGMGGJEEDO.GLPNEBOOPKP.Length != 0)
		{
			GLPNEBOOPKP = FAGMGGJEEDO.GLPNEBOOPKP;
		}
		EJANLFAKBLK.Add(FAGMGGJEEDO.EJANLFAKBLK);
		if (FAGMGGJEEDO.LABBOFIOHHL != null)
		{
			if (LABBOFIOHHL == null)
			{
				LABBOFIOHHL = new JPKBLHJDOAI();
			}
			MKDONAPKNPG.MergeFrom(FAGMGGJEEDO.MKDONAPKNPG);
		}
		if (FAGMGGJEEDO.GBMLADFOHHO != null)
		{
			if (GBMLADFOHHO == null)
			{
				GBMLADFOHHO = new JPKBLHJDOAI();
			}
			GNFKMFKDMGO.MergeFrom(FAGMGGJEEDO.GNFKMFKDMGO);
		}
		if (FAGMGGJEEDO.MKEBKIFGFHL != null)
		{
			if (MKEBKIFGFHL == null)
			{
				MKEBKIFGFHL = new JPKBLHJDOAI();
			}
			BHPOIKAKNJE.MergeFrom(FAGMGGJEEDO.BHPOIKAKNJE);
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.LJIJACOOENG != 0)
		{
			LJIJACOOENG = FAGMGGJEEDO.LJIJACOOENG;
		}
		if (FAGMGGJEEDO.BJINKGJJLAK != 0)
		{
			BJINKGJJLAK = FAGMGGJEEDO.BJINKGJJLAK;
		}
		if (FAGMGGJEEDO.DNNIHIDNPEO != 0.0)
		{
			DNNIHIDNPEO = FAGMGGJEEDO.DNNIHIDNPEO;
		}
		if (FAGMGGJEEDO.LIOHHNLEKFF != 0.0)
		{
			LIOHHNLEKFF = FAGMGGJEEDO.LIOHHNLEKFF;
		}
		if (FAGMGGJEEDO.FOMGNMNPEPI != 0.0)
		{
			FOMGNMNPEPI = FAGMGGJEEDO.FOMGNMNPEPI;
		}
		if (FAGMGGJEEDO.CMHKANENNEE != 0)
		{
			CMHKANENNEE = FAGMGGJEEDO.CMHKANENNEE;
		}
		if (FAGMGGJEEDO.IMHBNKDKDFL != 0)
		{
			IMHBNKDKDFL = FAGMGGJEEDO.IMHBNKDKDFL;
		}
		if (FAGMGGJEEDO.JGEOOKPEFDN != 0.0)
		{
			JGEOOKPEFDN = FAGMGGJEEDO.JGEOOKPEFDN;
		}
		if (FAGMGGJEEDO.OFEDGGAGLHO != 0.0)
		{
			OFEDGGAGLHO = FAGMGGJEEDO.OFEDGGAGLHO;
		}
		if (FAGMGGJEEDO.PAADNBGEJIA != 0)
		{
			PAADNBGEJIA = FAGMGGJEEDO.PAADNBGEJIA;
		}
		if (FAGMGGJEEDO.EJCFMPEIFAA != 0)
		{
			EJCFMPEIFAA = FAGMGGJEEDO.EJCFMPEIFAA;
		}
		if (FAGMGGJEEDO.KFLAFEFHCME != 0)
		{
			KFLAFEFHCME = FAGMGGJEEDO.KFLAFEFHCME;
		}
		if (FAGMGGJEEDO.OPMIPBAOOJK != 0)
		{
			OPMIPBAOOJK = FAGMGGJEEDO.OPMIPBAOOJK;
		}
		if (FAGMGGJEEDO.OJCMHBFMPAM != 0.0)
		{
			OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
		}
		if (FAGMGGJEEDO.KPPGLAMGCJD != 0.0)
		{
			KPPGLAMGCJD = FAGMGGJEEDO.KPPGLAMGCJD;
		}
		if (FAGMGGJEEDO.BLMMGEDAGOC != 0)
		{
			BLMMGEDAGOC = FAGMGGJEEDO.BLMMGEDAGOC;
		}
		if (FAGMGGJEEDO.OJMFEIIFKPD != 0)
		{
			OJMFEIIFKPD = FAGMGGJEEDO.OJMFEIIFKPD;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.GGIDHCHJGJF != 0)
		{
			GGIDHCHJGJF = FAGMGGJEEDO.GGIDHCHJGJF;
		}
	}

	[DebuggerNonUserCode]
	public MAILIGGMICF(MAILIGGMICF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNKEJMDENCH = FAGMGGJEEDO.GNKEJMDENCH.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HHCCPINIOMA = ((FAGMGGJEEDO.EKHGKBKCIMK != null) ? FAGMGGJEEDO.HHCCPINIOMA.Clone() : null);
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		PMCKDOKJJKD = FAGMGGJEEDO.PMCKDOKJJKD;
		DBNHFMNPIKC = FAGMGGJEEDO.DBNHFMNPIKC;
		LJHEOOACOLA = FAGMGGJEEDO.LJHEOOACOLA;
		EGMJHLGIAEM = FAGMGGJEEDO.EGMJHLGIAEM;
		EFKKIPLACCN = FAGMGGJEEDO.EFKKIPLACCN;
		MPPLNAMJNOG = FAGMGGJEEDO.MPPLNAMJNOG;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK.Clone();
		MKDONAPKNPG = ((FAGMGGJEEDO.LABBOFIOHHL != null) ? FAGMGGJEEDO.MKDONAPKNPG.Clone() : null);
		GNFKMFKDMGO = ((FAGMGGJEEDO.GBMLADFOHHO != null) ? FAGMGGJEEDO.GNFKMFKDMGO.Clone() : null);
		BHPOIKAKNJE = ((FAGMGGJEEDO.MKEBKIFGFHL != null) ? FAGMGGJEEDO.BHPOIKAKNJE.Clone() : null);
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		FJCILPPAGPA = FAGMGGJEEDO.FJCILPPAGPA;
		MOKPCBHEEGL = FAGMGGJEEDO.MOKPCBHEEGL;
		IJJAKGJNMCP = FAGMGGJEEDO.IJJAKGJNMCP;
		PHJPHPHGALE = FAGMGGJEEDO.PHJPHPHGALE;
		JECFMEGHNKO = FAGMGGJEEDO.JECFMEGHNKO;
		ADADCJKINFI = FAGMGGJEEDO.ADADCJKINFI;
		DEKCGOBKGFH = FAGMGGJEEDO.DEKCGOBKGFH;
		OBNCCOOBHAI = FAGMGGJEEDO.OBNCCOOBHAI;
		MMJELPDMNBH = FAGMGGJEEDO.MMJELPDMNBH;
		CAHEIGFPHOL = FAGMGGJEEDO.CAHEIGFPHOL;
		FDFONCIGAML = FAGMGGJEEDO.FDFONCIGAML;
		CNPDGMFDEHL = FAGMGGJEEDO.CNPDGMFDEHL;
		MMLPBLFMBJF = FAGMGGJEEDO.MMLPBLFMBJF;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		GGGHHMBMOOF = FAGMGGJEEDO.GGGHHMBMOOF;
		LKEKHNNBGNP = FAGMGGJEEDO.LKEKHNNBGNP;
		NNPAJNMKHMN = FAGMGGJEEDO.NNPAJNMKHMN;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		IIPLGKNNCDC = FAGMGGJEEDO.IIPLGKNNCDC;
	}

	[DebuggerNonUserCode]
	public bool Equals(MAILIGGMICF FAGMGGJEEDO)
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
		if (!LGIBKMJCLAD.Equals(FAGMGGJEEDO.LGIBKMJCLAD))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(HHCCPINIOMA, FAGMGGJEEDO.HHCCPINIOMA))
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (HKABJEGPDIO != FAGMGGJEEDO.HKABJEGPDIO)
		{
			return false;
		}
		if (NILFFKJENPI != FAGMGGJEEDO.NILFFKJENPI)
		{
			return false;
		}
		if (JFMDPKDEFKH != FAGMGGJEEDO.JFMDPKDEFKH)
		{
			return false;
		}
		if (CAGGMFGJFLJ != FAGMGGJEEDO.CAGGMFGJFLJ)
		{
			return false;
		}
		if (FHCFNGLAHCK != FAGMGGJEEDO.FHCFNGLAHCK)
		{
			return false;
		}
		if (GLPNEBOOPKP != FAGMGGJEEDO.GLPNEBOOPKP)
		{
			return false;
		}
		if (!EJANLFAKBLK.Equals(FAGMGGJEEDO.EJANLFAKBLK))
		{
			return false;
		}
		if (!object.Equals(MKDONAPKNPG, FAGMGGJEEDO.MKDONAPKNPG))
		{
			return false;
		}
		if (!object.Equals(GNFKMFKDMGO, FAGMGGJEEDO.GNFKMFKDMGO))
		{
			return false;
		}
		if (!object.Equals(BHPOIKAKNJE, FAGMGGJEEDO.BHPOIKAKNJE))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (LJIJACOOENG != FAGMGGJEEDO.LJIJACOOENG)
		{
			return false;
		}
		if (BJINKGJJLAK != FAGMGGJEEDO.BJINKGJJLAK)
		{
			return false;
		}
		if (DNNIHIDNPEO != FAGMGGJEEDO.DNNIHIDNPEO)
		{
			return false;
		}
		if (LIOHHNLEKFF != FAGMGGJEEDO.LIOHHNLEKFF)
		{
			return false;
		}
		if (FOMGNMNPEPI != FAGMGGJEEDO.FOMGNMNPEPI)
		{
			return false;
		}
		if (CMHKANENNEE != FAGMGGJEEDO.CMHKANENNEE)
		{
			return false;
		}
		if (IMHBNKDKDFL != FAGMGGJEEDO.IMHBNKDKDFL)
		{
			return false;
		}
		if (JGEOOKPEFDN != FAGMGGJEEDO.JGEOOKPEFDN)
		{
			return false;
		}
		if (OFEDGGAGLHO != FAGMGGJEEDO.OFEDGGAGLHO)
		{
			return false;
		}
		if (PAADNBGEJIA != FAGMGGJEEDO.PAADNBGEJIA)
		{
			return false;
		}
		if (EJCFMPEIFAA != FAGMGGJEEDO.EJCFMPEIFAA)
		{
			return false;
		}
		if (KFLAFEFHCME != FAGMGGJEEDO.KFLAFEFHCME)
		{
			return false;
		}
		if (OPMIPBAOOJK != FAGMGGJEEDO.OPMIPBAOOJK)
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (KPPGLAMGCJD != FAGMGGJEEDO.KPPGLAMGCJD)
		{
			return false;
		}
		if (BLMMGEDAGOC != FAGMGGJEEDO.BLMMGEDAGOC)
		{
			return false;
		}
		if (OJMFEIIFKPD != FAGMGGJEEDO.OJMFEIIFKPD)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (GGIDHCHJGJF != FAGMGGJEEDO.GGIDHCHJGJF)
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
		GNKEJMDENCH.WriteTo(PIDKCNDGKEF, ENDDKFFLKNL);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (EKHGKBKCIMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HHCCPINIOMA);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (HKABJEGPDIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HKABJEGPDIO);
		}
		if (NILFFKJENPI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NILFFKJENPI);
		}
		if (JFMDPKDEFKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JFMDPKDEFKH);
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(CAGGMFGJFLJ);
		}
		if (FHCFNGLAHCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(FHCFNGLAHCK);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GLPNEBOOPKP);
		}
		EJANLFAKBLK.WriteTo(PIDKCNDGKEF, OEMABPHKMMH);
		if (LABBOFIOHHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(MKDONAPKNPG);
		}
		if (GBMLADFOHHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(GNFKMFKDMGO);
		}
		if (MKEBKIFGFHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(BHPOIKAKNJE);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (LJIJACOOENG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(LJIJACOOENG);
		}
		if (BJINKGJJLAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(BJINKGJJLAK);
		}
		if (DNNIHIDNPEO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(153, 1);
			PIDKCNDGKEF.WriteDouble(DNNIHIDNPEO);
		}
		if (LIOHHNLEKFF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(161, 1);
			PIDKCNDGKEF.WriteDouble(LIOHHNLEKFF);
		}
		if (FOMGNMNPEPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(169, 1);
			PIDKCNDGKEF.WriteDouble(FOMGNMNPEPI);
		}
		if (CMHKANENNEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(CMHKANENNEE);
		}
		if (IMHBNKDKDFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(IMHBNKDKDFL);
		}
		if (JGEOOKPEFDN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(193, 1);
			PIDKCNDGKEF.WriteDouble(JGEOOKPEFDN);
		}
		if (OFEDGGAGLHO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(201, 1);
			PIDKCNDGKEF.WriteDouble(OFEDGGAGLHO);
		}
		if (PAADNBGEJIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteInt32(PAADNBGEJIA);
		}
		if (EJCFMPEIFAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteInt32(EJCFMPEIFAA);
		}
		if (KFLAFEFHCME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteInt32(KFLAFEFHCME);
		}
		if (OPMIPBAOOJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteInt32(OPMIPBAOOJK);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(241, 1);
			PIDKCNDGKEF.WriteDouble(OJCMHBFMPAM);
		}
		if (KPPGLAMGCJD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(249, 1);
			PIDKCNDGKEF.WriteDouble(KPPGLAMGCJD);
		}
		if (BLMMGEDAGOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteInt32(BLMMGEDAGOC);
		}
		if (OJMFEIIFKPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteInt32(OJMFEIIFKPD);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (GGIDHCHJGJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 2);
			PIDKCNDGKEF.WriteInt32(GGIDHCHJGJF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAILIGGMICF);
	}

	[DebuggerNonUserCode]
	public MAILIGGMICF Clone()
	{
		return new MAILIGGMICF(this);
	}

	[DebuggerNonUserCode]
	public MAILIGGMICF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += GNKEJMDENCH.CalculateSize(ENDDKFFLKNL);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (EKHGKBKCIMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHCCPINIOMA);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (HKABJEGPDIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HKABJEGPDIO);
		}
		if (NILFFKJENPI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NILFFKJENPI);
		}
		if (JFMDPKDEFKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFMDPKDEFKH);
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CAGGMFGJFLJ);
		}
		if (FHCFNGLAHCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FHCFNGLAHCK);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLPNEBOOPKP);
		}
		num += EJANLFAKBLK.CalculateSize(OEMABPHKMMH);
		if (LABBOFIOHHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MKDONAPKNPG);
		}
		if (GBMLADFOHHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFKMFKDMGO);
		}
		if (MKEBKIFGFHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BHPOIKAKNJE);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (LJIJACOOENG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LJIJACOOENG);
		}
		if (BJINKGJJLAK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BJINKGJJLAK);
		}
		if (DNNIHIDNPEO != 0.0)
		{
			num += 10;
		}
		if (LIOHHNLEKFF != 0.0)
		{
			num += 10;
		}
		if (FOMGNMNPEPI != 0.0)
		{
			num += 10;
		}
		if (CMHKANENNEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CMHKANENNEE);
		}
		if (IMHBNKDKDFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IMHBNKDKDFL);
		}
		if (JGEOOKPEFDN != 0.0)
		{
			num += 10;
		}
		if (OFEDGGAGLHO != 0.0)
		{
			num += 10;
		}
		if (PAADNBGEJIA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PAADNBGEJIA);
		}
		if (EJCFMPEIFAA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EJCFMPEIFAA);
		}
		if (KFLAFEFHCME != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KFLAFEFHCME);
		}
		if (OPMIPBAOOJK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OPMIPBAOOJK);
		}
		if (OJCMHBFMPAM != 0.0)
		{
			num += 10;
		}
		if (KPPGLAMGCJD != 0.0)
		{
			num += 10;
		}
		if (BLMMGEDAGOC != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BLMMGEDAGOC);
		}
		if (OJMFEIIFKPD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OJMFEIIFKPD);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (GGIDHCHJGJF != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GGIDHCHJGJF);
		}
		return num;
	}
}
