using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMJEDHOJBMP : FNJFJGIKAEC, IMessage<DMJEDHOJBMP>, IMessage, IEquatable<DMJEDHOJBMP>, IDeepCloneable<DMJEDHOJBMP>
{
	private static readonly MessageParser<DMJEDHOJBMP> MMNJJHHIGGP = new MessageParser<DMJEDHOJBMP>(() => new DMJEDHOJBMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHHMEEBCEGN = 2;

	private static readonly FieldCodec<uint> IFJNFAFAGKH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PDLPPJJCHFM = new RepeatedField<uint>();

	public const int PKMGGDAMLDD = 3;

	private uint EMLCGIKPADE;

	public const int PCEFEPKANJJ = 4;

	private uint AGDFGLOBIIC;

	public const int OAGMJJIGLHF = 5;

	private uint EMPOALIKOMG;

	public const int FLEIHAOKPMM = 6;

	private uint NDOLOFMMEGD;

	public const int HMPFNMOLCKL = 7;

	private uint GNJJPDMOEDC;

	public const int GGOECJMOCLC = 8;

	private string BIEBIKNGKIC = "";

	public const int ENKEAJJFBOI = 9;

	private string LMEHGECIPPP = "";

	public const int FNEKBPPEKPG = 10;

	private string KCBKDKKLJIJ = "";

	public const int HBJHICNKPAP = 11;

	private static readonly MapField<uint, string>.Codec AJNAGFILFIL = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 90u);

	private readonly MapField<uint, string> AGEOPKODAAG = new MapField<uint, string>();

	public const int DDFDBNDJAMA = 12;

	private uint AJKNLAIIMND;

	public const int FNIKGLJBINM = 13;

	private uint ANNPOJIIKJM;

	public const int IFFGALMACMD = 14;

	private static readonly MapField<uint, uint>.Codec PMLJPJKKDEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> DKNJIJEDHED = new MapField<uint, uint>();

	public const int EHEMOEGPELK = 15;

	private static readonly MapField<uint, uint>.Codec KNHPKAMMFFA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> COPJECLIHCL = new MapField<uint, uint>();

	public const int HFBKJCDIBOI = 16;

	private string OEPMLHDBDCK = "";

	public const int HDFODLLJMPM = 17;

	private uint OEIFADPEBHE;

	public const int LPDMKABEHLJ = 18;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DMJEDHOJBMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyCycleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> ONOLIHLMPKM => PDLPPJJCHFM;

	[DebuggerNonUserCode]
	public uint BDLHOACPNMP
	{
		get
		{
			return EMLCGIKPADE;
		}
		set
		{
			EMLCGIKPADE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKNHDJNGGGF
	{
		get
		{
			return AGDFGLOBIIC;
		}
		set
		{
			AGDFGLOBIIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DAJBNJAJBGA
	{
		get
		{
			return NDOLOFMMEGD;
		}
		set
		{
			NDOLOFMMEGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABDAFLGKOJA
	{
		get
		{
			return GNJJPDMOEDC;
		}
		set
		{
			GNJJPDMOEDC = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> DLJBHKHHFLG => AGEOPKODAAG;

	[DebuggerNonUserCode]
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJFAPBMNDPB
	{
		get
		{
			return ANNPOJIIKJM;
		}
		set
		{
			ANNPOJIIKJM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GIJFAJPEMMA => DKNJIJEDHED;

	[DebuggerNonUserCode]
	public MapField<uint, uint> BKMHBCPNIAC => COPJECLIHCL;

	[DebuggerNonUserCode]
	public string PGLOLAGJDNH
	{
		get
		{
			return OEPMLHDBDCK;
		}
		set
		{
			OEPMLHDBDCK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NLHFBLLKPHC
	{
		get
		{
			return OEIFADPEBHE;
		}
		set
		{
			OEIFADPEBHE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KJDADNKFMKC => ONOLIHLMPKM;

	public uint PLDAKKNIMNB => BDLHOACPNMP;

	public uint AOOGLBCPGLH => NKNHDJNGGGF;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint NLNPFOMKLPJ => DAJBNJAJBGA;

	public uint DIINLBKFGFI => ABDAFLGKOJA;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string CGEJJBBMAJA => OINLJGAIAHL;

	public MapField<uint, string> DPFBBPLKOGF => DLJBHKHHFLG;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public uint OAPGFKHAMJG => LJFAPBMNDPB;

	public MapField<uint, uint> BCOPOLNMIFO => GIJFAJPEMMA;

	public MapField<uint, uint> BNODIDIBCKO => BKMHBCPNIAC;

	public string PGFIIENJOEI => PGLOLAGJDNH;

	public uint ONHDIIJOEFJ => NLHFBLLKPHC;

	public RepeatedField<uint> KOPEKKOAHAD => OMPKIALFHKL;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PDLPPJJCHFM.CalculateSize(IFJNFAFAGKH);
		if (BDLHOACPNMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDLHOACPNMP);
		}
		if (NKNHDJNGGGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKNHDJNGGGF);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (DAJBNJAJBGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAJBNJAJBGA);
		}
		if (ABDAFLGKOJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABDAFLGKOJA);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (OINLJGAIAHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OINLJGAIAHL);
		}
		num += AGEOPKODAAG.CalculateSize(AJNAGFILFIL);
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (LJFAPBMNDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJFAPBMNDPB);
		}
		num += DKNJIJEDHED.CalculateSize(PMLJPJKKDEL);
		num += COPJECLIHCL.CalculateSize(KNHPKAMMFFA);
		if (PGLOLAGJDNH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PGLOLAGJDNH);
		}
		if (NLHFBLLKPHC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLHFBLLKPHC);
		}
		return num + PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
	}

	[DebuggerNonUserCode]
	public DMJEDHOJBMP Clone()
	{
		return new DMJEDHOJBMP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PDLPPJJCHFM.WriteTo(PIDKCNDGKEF, IFJNFAFAGKH);
		if (BDLHOACPNMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BDLHOACPNMP);
		}
		if (NKNHDJNGGGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NKNHDJNGGGF);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (DAJBNJAJBGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DAJBNJAJBGA);
		}
		if (ABDAFLGKOJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ABDAFLGKOJA);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (OINLJGAIAHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OINLJGAIAHL);
		}
		AGEOPKODAAG.WriteTo(PIDKCNDGKEF, AJNAGFILFIL);
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (LJFAPBMNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LJFAPBMNDPB);
		}
		DKNJIJEDHED.WriteTo(PIDKCNDGKEF, PMLJPJKKDEL);
		COPJECLIHCL.WriteTo(PIDKCNDGKEF, KNHPKAMMFFA);
		if (PGLOLAGJDNH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(PGLOLAGJDNH);
		}
		if (NLHFBLLKPHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(NLHFBLLKPHC);
		}
		PPEKMLDDNND.WriteTo(PIDKCNDGKEF, MNAIPCFIFFB);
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
			case 18u:
				PDLPPJJCHFM.AddEntriesFrom(NJLELAOLJLP, IFJNFAFAGKH);
				break;
			case 24u:
				BDLHOACPNMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NKNHDJNGGGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DAJBNJAJBGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ABDAFLGKOJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				OINLJGAIAHL = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				AGEOPKODAAG.AddEntriesFrom(NJLELAOLJLP, AJNAGFILFIL);
				break;
			case 96u:
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LJFAPBMNDPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				DKNJIJEDHED.AddEntriesFrom(NJLELAOLJLP, PMLJPJKKDEL);
				break;
			case 122u:
				COPJECLIHCL.AddEntriesFrom(NJLELAOLJLP, KNHPKAMMFFA);
				break;
			case 130u:
				PGLOLAGJDNH = NJLELAOLJLP.ReadString();
				break;
			case 136u:
				NLHFBLLKPHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
			case 146u:
				PPEKMLDDNND.AddEntriesFrom(NJLELAOLJLP, MNAIPCFIFFB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMJEDHOJBMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PDLPPJJCHFM.Add(FAGMGGJEEDO.PDLPPJJCHFM);
			if (FAGMGGJEEDO.BDLHOACPNMP != 0)
			{
				BDLHOACPNMP = FAGMGGJEEDO.BDLHOACPNMP;
			}
			if (FAGMGGJEEDO.NKNHDJNGGGF != 0)
			{
				NKNHDJNGGGF = FAGMGGJEEDO.NKNHDJNGGGF;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.DAJBNJAJBGA != 0)
			{
				DAJBNJAJBGA = FAGMGGJEEDO.DAJBNJAJBGA;
			}
			if (FAGMGGJEEDO.ABDAFLGKOJA != 0)
			{
				ABDAFLGKOJA = FAGMGGJEEDO.ABDAFLGKOJA;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.OINLJGAIAHL.Length != 0)
			{
				OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
			}
			AGEOPKODAAG.Add(FAGMGGJEEDO.AGEOPKODAAG);
			if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
			{
				NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
			}
			if (FAGMGGJEEDO.LJFAPBMNDPB != 0)
			{
				LJFAPBMNDPB = FAGMGGJEEDO.LJFAPBMNDPB;
			}
			DKNJIJEDHED.Add(FAGMGGJEEDO.DKNJIJEDHED);
			COPJECLIHCL.Add(FAGMGGJEEDO.COPJECLIHCL);
			if (FAGMGGJEEDO.PGLOLAGJDNH.Length != 0)
			{
				PGLOLAGJDNH = FAGMGGJEEDO.PGLOLAGJDNH;
			}
			if (FAGMGGJEEDO.NLHFBLLKPHC != 0)
			{
				NLHFBLLKPHC = FAGMGGJEEDO.NLHFBLLKPHC;
			}
			PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DMJEDHOJBMP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PDLPPJJCHFM.GetHashCode();
		if (BDLHOACPNMP != 0)
		{
			num ^= BDLHOACPNMP.GetHashCode();
		}
		if (NKNHDJNGGGF != 0)
		{
			num ^= NKNHDJNGGGF.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (DAJBNJAJBGA != 0)
		{
			num ^= DAJBNJAJBGA.GetHashCode();
		}
		if (ABDAFLGKOJA != 0)
		{
			num ^= ABDAFLGKOJA.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (OINLJGAIAHL.Length != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
		}
		num ^= DLJBHKHHFLG.GetHashCode();
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (LJFAPBMNDPB != 0)
		{
			num ^= LJFAPBMNDPB.GetHashCode();
		}
		num ^= GIJFAJPEMMA.GetHashCode();
		num ^= BKMHBCPNIAC.GetHashCode();
		if (PGLOLAGJDNH.Length != 0)
		{
			num ^= PGLOLAGJDNH.GetHashCode();
		}
		if (NLHFBLLKPHC != 0)
		{
			num ^= NLHFBLLKPHC.GetHashCode();
		}
		return num ^ PPEKMLDDNND.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DMJEDHOJBMP FAGMGGJEEDO)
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
		if (!PDLPPJJCHFM.Equals(FAGMGGJEEDO.PDLPPJJCHFM))
		{
			return false;
		}
		if (BDLHOACPNMP != FAGMGGJEEDO.BDLHOACPNMP)
		{
			return false;
		}
		if (NKNHDJNGGGF != FAGMGGJEEDO.NKNHDJNGGGF)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (DAJBNJAJBGA != FAGMGGJEEDO.DAJBNJAJBGA)
		{
			return false;
		}
		if (ABDAFLGKOJA != FAGMGGJEEDO.ABDAFLGKOJA)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
		{
			return false;
		}
		if (!DLJBHKHHFLG.Equals(FAGMGGJEEDO.DLJBHKHHFLG))
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (LJFAPBMNDPB != FAGMGGJEEDO.LJFAPBMNDPB)
		{
			return false;
		}
		if (!GIJFAJPEMMA.Equals(FAGMGGJEEDO.GIJFAJPEMMA))
		{
			return false;
		}
		if (!BKMHBCPNIAC.Equals(FAGMGGJEEDO.BKMHBCPNIAC))
		{
			return false;
		}
		if (PGLOLAGJDNH != FAGMGGJEEDO.PGLOLAGJDNH)
		{
			return false;
		}
		if (NLHFBLLKPHC != FAGMGGJEEDO.NLHFBLLKPHC)
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DMJEDHOJBMP(DMJEDHOJBMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PDLPPJJCHFM = FAGMGGJEEDO.PDLPPJJCHFM.Clone();
		EMLCGIKPADE = FAGMGGJEEDO.EMLCGIKPADE;
		AGDFGLOBIIC = FAGMGGJEEDO.AGDFGLOBIIC;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		NDOLOFMMEGD = FAGMGGJEEDO.NDOLOFMMEGD;
		GNJJPDMOEDC = FAGMGGJEEDO.GNJJPDMOEDC;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
		AGEOPKODAAG = FAGMGGJEEDO.AGEOPKODAAG.Clone();
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		ANNPOJIIKJM = FAGMGGJEEDO.ANNPOJIIKJM;
		DKNJIJEDHED = FAGMGGJEEDO.DKNJIJEDHED.Clone();
		COPJECLIHCL = FAGMGGJEEDO.COPJECLIHCL.Clone();
		OEPMLHDBDCK = FAGMGGJEEDO.OEPMLHDBDCK;
		OEIFADPEBHE = FAGMGGJEEDO.OEIFADPEBHE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMJEDHOJBMP);
	}
}
