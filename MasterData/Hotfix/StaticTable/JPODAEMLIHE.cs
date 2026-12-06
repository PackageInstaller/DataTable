using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPODAEMLIHE : FNJFJGIKAEC, IMessage<JPODAEMLIHE>, IMessage, IEquatable<JPODAEMLIHE>, IDeepCloneable<JPODAEMLIHE>
{
	private static readonly MessageParser<JPODAEMLIHE> MMNJJHHIGGP = new MessageParser<JPODAEMLIHE>(() => new JPODAEMLIHE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OMGIHBDPKLA = 3;

	private string HNJNDOOFJEO = "";

	public const int KDHNMEAAAAD = 4;

	private string LMAJIOFDFPE = "";

	public const int DKCONGOEGFK = 5;

	private int GFGPANFFPPH;

	public const int FKGEGKCDAPE = 6;

	private string MLBCKPCBIED = "";

	public const int OFNHCLEGBLF = 7;

	private bool FFOCGAMNGFC;

	public const int JGFLOGAPIBP = 8;

	private string FAJEGELDJKP = "";

	public const int CNCJPNOPEGM = 9;

	private static readonly FieldCodec<int> LDJBKMMEHNE = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> JFDLEKIHHKK = new RepeatedField<int>();

	public const int LHPKFLBLGMC = 10;

	private int IDFJHDEDKOM;

	public const int FEOFEBBCHEH = 11;

	private int HBOPBKMNLJF;

	public const int AGMJABOKMPD = 12;

	private uint HPOOBBILFNL;

	public const int IBDANEAIKPI = 13;

	private uint JFCMEMECAFO;

	public const int PGLKCMMIDEA = 14;

	private uint ADBKLLBFMIE;

	public const int AIEJPBOGDBO = 15;

	private uint PBAOBOIHENJ;

	public const int LGJGEALGIBK = 16;

	private uint JCGGNJMJEHE;

	public const int OANANPJHEFN = 17;

	private uint BEKOIBJIOCM;

	public const int OMKGECNKPGE = 18;

	private uint GNDLMODDDHH;

	public const int POHBMIKBDKO = 19;

	private uint JHILCGNPFPK;

	public const int GJEINLEGGCH = 20;

	private static readonly MapField<uint, int>.Codec FNBDAKDOBOO = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 162u);

	private readonly MapField<uint, int> LCMECKLNNCK = new MapField<uint, int>();

	public const int CNIENCLALDL = 21;

	private double NFLIBCHKOEM;

	public const int HHAKAHIAKBI = 22;

	private double JEFFBIBJLKL;

	public const int FHLLIDJLFAN = 23;

	private string EGMJHLGIAEM = "";

	public const int KEIKMOLJBIH = 24;

	private double DEKCGOBKGFH;

	public const int CDEACDJJEPM = 25;

	private int PHJPHPHGALE;

	public const int IGPNOJPDLKO = 26;

	private double OBNCCOOBHAI;

	public const int PKNKOACKDCP = 27;

	private double JECFMEGHNKO;

	public const int LFHICLCHIBI = 28;

	private uint ADADCJKINFI;

	public const int IOCFAEIJOPK = 29;

	private int BCOLDFEMGLB;

	public const int HLDONIPAJOC = 30;

	private int PEJPPKHNCMC;

	[DebuggerNonUserCode]
	public static MessageParser<JPODAEMLIHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspMonsterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BJPHPFFLPPA
	{
		get
		{
			return LMAJIOFDFPE;
		}
		set
		{
			LMAJIOFDFPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EOOIAAJDIFK
	{
		get
		{
			return GFGPANFFPPH;
		}
		set
		{
			GFGPANFFPPH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FEKIJHAGONK
	{
		get
		{
			return MLBCKPCBIED;
		}
		set
		{
			MLBCKPCBIED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IAGEKMPOBCL
	{
		get
		{
			return FFOCGAMNGFC;
		}
		set
		{
			FFOCGAMNGFC = value;
		}
	}

	[DebuggerNonUserCode]
	public string IPDBNGPEPGA
	{
		get
		{
			return FAJEGELDJKP;
		}
		set
		{
			FAJEGELDJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HEENKKEOHHD => JFDLEKIHHKK;

	[DebuggerNonUserCode]
	public int LLPAGCDGMIK
	{
		get
		{
			return IDFJHDEDKOM;
		}
		set
		{
			IDFJHDEDKOM = value;
		}
	}

	[DebuggerNonUserCode]
	public int GPCLGILBBBI
	{
		get
		{
			return HBOPBKMNLJF;
		}
		set
		{
			HBOPBKMNLJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JAOFICJEFJP
	{
		get
		{
			return ADBKLLBFMIE;
		}
		set
		{
			ADBKLLBFMIE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABCCBAINAMK
	{
		get
		{
			return PBAOBOIHENJ;
		}
		set
		{
			PBAOBOIHENJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGPAMJDJLDI
	{
		get
		{
			return BEKOIBJIOCM;
		}
		set
		{
			BEKOIBJIOCM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FOCBMANKDIH
	{
		get
		{
			return GNDLMODDDHH;
		}
		set
		{
			GNDLMODDDHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNNAAPCKJHL
	{
		get
		{
			return JHILCGNPFPK;
		}
		set
		{
			JHILCGNPFPK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> BGOBEEDFHOL => LCMECKLNNCK;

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
	public double JMIBOPMHLDL
	{
		get
		{
			return JEFFBIBJLKL;
		}
		set
		{
			JEFFBIBJLKL = value;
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
	public double IMHBNKDKDFL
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
	public int LIOHHNLEKFF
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
	public int EMMCGCDJMGK
	{
		get
		{
			return BCOLDFEMGLB;
		}
		set
		{
			BCOLDFEMGLB = value;
		}
	}

	[DebuggerNonUserCode]
	public int BKINCKFINNH
	{
		get
		{
			return PEJPPKHNCMC;
		}
		set
		{
			PEJPPKHNCMC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public string JOKHGFMKLHL => BJPHPFFLPPA;

	public int KAACBCNIFFE => EOOIAAJDIFK;

	public string MINNNEGMCFI => FEKIJHAGONK;

	public bool HANPNFCHHCG => IAGEKMPOBCL;

	public string ODPBAFHHPOP => IPDBNGPEPGA;

	public RepeatedField<int> CJLMGGHBLBA => HEENKKEOHHD;

	public int KAMKMABBHKA => LLPAGCDGMIK;

	public int PNBHJNPDBFH => GPCLGILBBBI;

	public uint FEPEPHPEMFG => BOLNHJPCGLC;

	public uint GMLNMKJCLGK => JENMMJFKBCO;

	public uint KPPGCGKAENN => JAOFICJEFJP;

	public uint MCBHINGPBBK => ABCCBAINAMK;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint KAGJCPKJPLJ => GGPAMJDJLDI;

	public uint HKGPENAJNBM => FOCBMANKDIH;

	public uint HBJLIKHMGKG => NNNAAPCKJHL;

	public MapField<uint, int> CHLBOGGCHEM => BGOBEEDFHOL;

	public double NLEPJEHDPIN => OJCMHBFMPAM;

	public double LNFMBJOALOM => JMIBOPMHLDL;

	public string MGJLJKLIMKA => CAGGMFGJFLJ;

	public double HIKEFEFCJAK => IMHBNKDKDFL;

	public int CAPPBKDANJN => LIOHHNLEKFF;

	public double HBGKNBBBFOG => JGEOOKPEFDN;

	public double ADIGPBOOPGC => FOMGNMNPEPI;

	public uint MNJFEGCIAFF => CMHKANENNEE;

	public int DANDNFKPJKD => EMMCGCDJMGK;

	public int DDJGNNHAJGC => BKINCKFINNH;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num ^= BJPHPFFLPPA.GetHashCode();
		}
		if (EOOIAAJDIFK != 0)
		{
			num ^= EOOIAAJDIFK.GetHashCode();
		}
		if (FEKIJHAGONK.Length != 0)
		{
			num ^= FEKIJHAGONK.GetHashCode();
		}
		if (IAGEKMPOBCL)
		{
			num ^= IAGEKMPOBCL.GetHashCode();
		}
		if (IPDBNGPEPGA.Length != 0)
		{
			num ^= IPDBNGPEPGA.GetHashCode();
		}
		num ^= JFDLEKIHHKK.GetHashCode();
		if (LLPAGCDGMIK != 0)
		{
			num ^= LLPAGCDGMIK.GetHashCode();
		}
		if (GPCLGILBBBI != 0)
		{
			num ^= GPCLGILBBBI.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (JAOFICJEFJP != 0)
		{
			num ^= JAOFICJEFJP.GetHashCode();
		}
		if (ABCCBAINAMK != 0)
		{
			num ^= ABCCBAINAMK.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (GGPAMJDJLDI != 0)
		{
			num ^= GGPAMJDJLDI.GetHashCode();
		}
		if (FOCBMANKDIH != 0)
		{
			num ^= FOCBMANKDIH.GetHashCode();
		}
		if (NNNAAPCKJHL != 0)
		{
			num ^= NNNAAPCKJHL.GetHashCode();
		}
		num ^= BGOBEEDFHOL.GetHashCode();
		if (OJCMHBFMPAM != 0.0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (JMIBOPMHLDL != 0.0)
		{
			num ^= JMIBOPMHLDL.GetHashCode();
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			num ^= CAGGMFGJFLJ.GetHashCode();
		}
		if (IMHBNKDKDFL != 0.0)
		{
			num ^= IMHBNKDKDFL.GetHashCode();
		}
		if (LIOHHNLEKFF != 0)
		{
			num ^= LIOHHNLEKFF.GetHashCode();
		}
		if (JGEOOKPEFDN != 0.0)
		{
			num ^= JGEOOKPEFDN.GetHashCode();
		}
		if (FOMGNMNPEPI != 0.0)
		{
			num ^= FOMGNMNPEPI.GetHashCode();
		}
		if (CMHKANENNEE != 0)
		{
			num ^= CMHKANENNEE.GetHashCode();
		}
		if (EMMCGCDJMGK != 0)
		{
			num ^= EMMCGCDJMGK.GetHashCode();
		}
		if (BKINCKFINNH != 0)
		{
			num ^= BKINCKFINNH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BJPHPFFLPPA);
		}
		if (EOOIAAJDIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EOOIAAJDIFK);
		}
		if (FEKIJHAGONK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FEKIJHAGONK);
		}
		if (IAGEKMPOBCL)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(IAGEKMPOBCL);
		}
		if (IPDBNGPEPGA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IPDBNGPEPGA);
		}
		JFDLEKIHHKK.WriteTo(PIDKCNDGKEF, LDJBKMMEHNE);
		if (LLPAGCDGMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(LLPAGCDGMIK);
		}
		if (GPCLGILBBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(GPCLGILBBBI);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BOLNHJPCGLC);
		}
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (JAOFICJEFJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JAOFICJEFJP);
		}
		if (ABCCBAINAMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(ABCCBAINAMK);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (GGPAMJDJLDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(GGPAMJDJLDI);
		}
		if (FOCBMANKDIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(FOCBMANKDIH);
		}
		if (NNNAAPCKJHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(NNNAAPCKJHL);
		}
		LCMECKLNNCK.WriteTo(PIDKCNDGKEF, FNBDAKDOBOO);
		if (OJCMHBFMPAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(169, 1);
			PIDKCNDGKEF.WriteDouble(OJCMHBFMPAM);
		}
		if (JMIBOPMHLDL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(177, 1);
			PIDKCNDGKEF.WriteDouble(JMIBOPMHLDL);
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(CAGGMFGJFLJ);
		}
		if (IMHBNKDKDFL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(193, 1);
			PIDKCNDGKEF.WriteDouble(IMHBNKDKDFL);
		}
		if (LIOHHNLEKFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteInt32(LIOHHNLEKFF);
		}
		if (JGEOOKPEFDN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(209, 1);
			PIDKCNDGKEF.WriteDouble(JGEOOKPEFDN);
		}
		if (FOMGNMNPEPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(217, 1);
			PIDKCNDGKEF.WriteDouble(FOMGNMNPEPI);
		}
		if (CMHKANENNEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(CMHKANENNEE);
		}
		if (EMMCGCDJMGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteInt32(EMMCGCDJMGK);
		}
		if (BKINCKFINNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteInt32(BKINCKFINNH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BJPHPFFLPPA = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				EOOIAAJDIFK = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				FEKIJHAGONK = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				IAGEKMPOBCL = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				IPDBNGPEPGA = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				JFDLEKIHHKK.AddEntriesFrom(NJLELAOLJLP, LDJBKMMEHNE);
				break;
			case 80u:
				LLPAGCDGMIK = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				GPCLGILBBBI = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				JAOFICJEFJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				ABCCBAINAMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GGPAMJDJLDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				FOCBMANKDIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				NNNAAPCKJHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				LCMECKLNNCK.AddEntriesFrom(NJLELAOLJLP, FNBDAKDOBOO);
				break;
			case 169u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadDouble();
				break;
			case 177u:
				JMIBOPMHLDL = NJLELAOLJLP.ReadDouble();
				break;
			case 186u:
				CAGGMFGJFLJ = NJLELAOLJLP.ReadString();
				break;
			case 193u:
				IMHBNKDKDFL = NJLELAOLJLP.ReadDouble();
				break;
			case 200u:
				LIOHHNLEKFF = NJLELAOLJLP.ReadInt32();
				break;
			case 209u:
				JGEOOKPEFDN = NJLELAOLJLP.ReadDouble();
				break;
			case 217u:
				FOMGNMNPEPI = NJLELAOLJLP.ReadDouble();
				break;
			case 224u:
				CMHKANENNEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				EMMCGCDJMGK = NJLELAOLJLP.ReadInt32();
				break;
			case 240u:
				BKINCKFINNH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JPODAEMLIHE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPODAEMLIHE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPODAEMLIHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.BJPHPFFLPPA.Length != 0)
		{
			BJPHPFFLPPA = FAGMGGJEEDO.BJPHPFFLPPA;
		}
		if (FAGMGGJEEDO.EOOIAAJDIFK != 0)
		{
			EOOIAAJDIFK = FAGMGGJEEDO.EOOIAAJDIFK;
		}
		if (FAGMGGJEEDO.FEKIJHAGONK.Length != 0)
		{
			FEKIJHAGONK = FAGMGGJEEDO.FEKIJHAGONK;
		}
		if (FAGMGGJEEDO.IAGEKMPOBCL)
		{
			IAGEKMPOBCL = FAGMGGJEEDO.IAGEKMPOBCL;
		}
		if (FAGMGGJEEDO.IPDBNGPEPGA.Length != 0)
		{
			IPDBNGPEPGA = FAGMGGJEEDO.IPDBNGPEPGA;
		}
		JFDLEKIHHKK.Add(FAGMGGJEEDO.JFDLEKIHHKK);
		if (FAGMGGJEEDO.LLPAGCDGMIK != 0)
		{
			LLPAGCDGMIK = FAGMGGJEEDO.LLPAGCDGMIK;
		}
		if (FAGMGGJEEDO.GPCLGILBBBI != 0)
		{
			GPCLGILBBBI = FAGMGGJEEDO.GPCLGILBBBI;
		}
		if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
		{
			BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
		}
		if (FAGMGGJEEDO.JENMMJFKBCO != 0)
		{
			JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
		}
		if (FAGMGGJEEDO.JAOFICJEFJP != 0)
		{
			JAOFICJEFJP = FAGMGGJEEDO.JAOFICJEFJP;
		}
		if (FAGMGGJEEDO.ABCCBAINAMK != 0)
		{
			ABCCBAINAMK = FAGMGGJEEDO.ABCCBAINAMK;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.GGPAMJDJLDI != 0)
		{
			GGPAMJDJLDI = FAGMGGJEEDO.GGPAMJDJLDI;
		}
		if (FAGMGGJEEDO.FOCBMANKDIH != 0)
		{
			FOCBMANKDIH = FAGMGGJEEDO.FOCBMANKDIH;
		}
		if (FAGMGGJEEDO.NNNAAPCKJHL != 0)
		{
			NNNAAPCKJHL = FAGMGGJEEDO.NNNAAPCKJHL;
		}
		LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
		if (FAGMGGJEEDO.OJCMHBFMPAM != 0.0)
		{
			OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
		}
		if (FAGMGGJEEDO.JMIBOPMHLDL != 0.0)
		{
			JMIBOPMHLDL = FAGMGGJEEDO.JMIBOPMHLDL;
		}
		if (FAGMGGJEEDO.CAGGMFGJFLJ.Length != 0)
		{
			CAGGMFGJFLJ = FAGMGGJEEDO.CAGGMFGJFLJ;
		}
		if (FAGMGGJEEDO.IMHBNKDKDFL != 0.0)
		{
			IMHBNKDKDFL = FAGMGGJEEDO.IMHBNKDKDFL;
		}
		if (FAGMGGJEEDO.LIOHHNLEKFF != 0)
		{
			LIOHHNLEKFF = FAGMGGJEEDO.LIOHHNLEKFF;
		}
		if (FAGMGGJEEDO.JGEOOKPEFDN != 0.0)
		{
			JGEOOKPEFDN = FAGMGGJEEDO.JGEOOKPEFDN;
		}
		if (FAGMGGJEEDO.FOMGNMNPEPI != 0.0)
		{
			FOMGNMNPEPI = FAGMGGJEEDO.FOMGNMNPEPI;
		}
		if (FAGMGGJEEDO.CMHKANENNEE != 0)
		{
			CMHKANENNEE = FAGMGGJEEDO.CMHKANENNEE;
		}
		if (FAGMGGJEEDO.EMMCGCDJMGK != 0)
		{
			EMMCGCDJMGK = FAGMGGJEEDO.EMMCGCDJMGK;
		}
		if (FAGMGGJEEDO.BKINCKFINNH != 0)
		{
			BKINCKFINNH = FAGMGGJEEDO.BKINCKFINNH;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPHPFFLPPA);
		}
		if (EOOIAAJDIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EOOIAAJDIFK);
		}
		if (FEKIJHAGONK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FEKIJHAGONK);
		}
		if (IAGEKMPOBCL)
		{
			num += 2;
		}
		if (IPDBNGPEPGA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPDBNGPEPGA);
		}
		num += JFDLEKIHHKK.CalculateSize(LDJBKMMEHNE);
		if (LLPAGCDGMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LLPAGCDGMIK);
		}
		if (GPCLGILBBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPCLGILBBBI);
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOLNHJPCGLC);
		}
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (JAOFICJEFJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAOFICJEFJP);
		}
		if (ABCCBAINAMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABCCBAINAMK);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (GGPAMJDJLDI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GGPAMJDJLDI);
		}
		if (FOCBMANKDIH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FOCBMANKDIH);
		}
		if (NNNAAPCKJHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NNNAAPCKJHL);
		}
		num += LCMECKLNNCK.CalculateSize(FNBDAKDOBOO);
		if (OJCMHBFMPAM != 0.0)
		{
			num += 10;
		}
		if (JMIBOPMHLDL != 0.0)
		{
			num += 10;
		}
		if (CAGGMFGJFLJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CAGGMFGJFLJ);
		}
		if (IMHBNKDKDFL != 0.0)
		{
			num += 10;
		}
		if (LIOHHNLEKFF != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LIOHHNLEKFF);
		}
		if (JGEOOKPEFDN != 0.0)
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
		if (EMMCGCDJMGK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EMMCGCDJMGK);
		}
		if (BKINCKFINNH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BKINCKFINNH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JPODAEMLIHE FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (BJPHPFFLPPA != FAGMGGJEEDO.BJPHPFFLPPA)
		{
			return false;
		}
		if (EOOIAAJDIFK != FAGMGGJEEDO.EOOIAAJDIFK)
		{
			return false;
		}
		if (FEKIJHAGONK != FAGMGGJEEDO.FEKIJHAGONK)
		{
			return false;
		}
		if (IAGEKMPOBCL != FAGMGGJEEDO.IAGEKMPOBCL)
		{
			return false;
		}
		if (IPDBNGPEPGA != FAGMGGJEEDO.IPDBNGPEPGA)
		{
			return false;
		}
		if (!JFDLEKIHHKK.Equals(FAGMGGJEEDO.JFDLEKIHHKK))
		{
			return false;
		}
		if (LLPAGCDGMIK != FAGMGGJEEDO.LLPAGCDGMIK)
		{
			return false;
		}
		if (GPCLGILBBBI != FAGMGGJEEDO.GPCLGILBBBI)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (JAOFICJEFJP != FAGMGGJEEDO.JAOFICJEFJP)
		{
			return false;
		}
		if (ABCCBAINAMK != FAGMGGJEEDO.ABCCBAINAMK)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (GGPAMJDJLDI != FAGMGGJEEDO.GGPAMJDJLDI)
		{
			return false;
		}
		if (FOCBMANKDIH != FAGMGGJEEDO.FOCBMANKDIH)
		{
			return false;
		}
		if (NNNAAPCKJHL != FAGMGGJEEDO.NNNAAPCKJHL)
		{
			return false;
		}
		if (!BGOBEEDFHOL.Equals(FAGMGGJEEDO.BGOBEEDFHOL))
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (JMIBOPMHLDL != FAGMGGJEEDO.JMIBOPMHLDL)
		{
			return false;
		}
		if (CAGGMFGJFLJ != FAGMGGJEEDO.CAGGMFGJFLJ)
		{
			return false;
		}
		if (IMHBNKDKDFL != FAGMGGJEEDO.IMHBNKDKDFL)
		{
			return false;
		}
		if (LIOHHNLEKFF != FAGMGGJEEDO.LIOHHNLEKFF)
		{
			return false;
		}
		if (JGEOOKPEFDN != FAGMGGJEEDO.JGEOOKPEFDN)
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
		if (EMMCGCDJMGK != FAGMGGJEEDO.EMMCGCDJMGK)
		{
			return false;
		}
		if (BKINCKFINNH != FAGMGGJEEDO.BKINCKFINNH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JPODAEMLIHE Clone()
	{
		return new JPODAEMLIHE(this);
	}

	[DebuggerNonUserCode]
	public JPODAEMLIHE(JPODAEMLIHE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE;
		GFGPANFFPPH = FAGMGGJEEDO.GFGPANFFPPH;
		MLBCKPCBIED = FAGMGGJEEDO.MLBCKPCBIED;
		FFOCGAMNGFC = FAGMGGJEEDO.FFOCGAMNGFC;
		FAJEGELDJKP = FAGMGGJEEDO.FAJEGELDJKP;
		JFDLEKIHHKK = FAGMGGJEEDO.JFDLEKIHHKK.Clone();
		IDFJHDEDKOM = FAGMGGJEEDO.IDFJHDEDKOM;
		HBOPBKMNLJF = FAGMGGJEEDO.HBOPBKMNLJF;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		ADBKLLBFMIE = FAGMGGJEEDO.ADBKLLBFMIE;
		PBAOBOIHENJ = FAGMGGJEEDO.PBAOBOIHENJ;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		BEKOIBJIOCM = FAGMGGJEEDO.BEKOIBJIOCM;
		GNDLMODDDHH = FAGMGGJEEDO.GNDLMODDDHH;
		JHILCGNPFPK = FAGMGGJEEDO.JHILCGNPFPK;
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		JEFFBIBJLKL = FAGMGGJEEDO.JEFFBIBJLKL;
		EGMJHLGIAEM = FAGMGGJEEDO.EGMJHLGIAEM;
		DEKCGOBKGFH = FAGMGGJEEDO.DEKCGOBKGFH;
		PHJPHPHGALE = FAGMGGJEEDO.PHJPHPHGALE;
		OBNCCOOBHAI = FAGMGGJEEDO.OBNCCOOBHAI;
		JECFMEGHNKO = FAGMGGJEEDO.JECFMEGHNKO;
		ADADCJKINFI = FAGMGGJEEDO.ADADCJKINFI;
		BCOLDFEMGLB = FAGMGGJEEDO.BCOLDFEMGLB;
		PEJPPKHNCMC = FAGMGGJEEDO.PEJPPKHNCMC;
	}
}
