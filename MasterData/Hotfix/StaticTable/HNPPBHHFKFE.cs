using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNPPBHHFKFE : FNJFJGIKAEC, IMessage<HNPPBHHFKFE>, IMessage, IEquatable<HNPPBHHFKFE>, IDeepCloneable<HNPPBHHFKFE>
{
	private static readonly MessageParser<HNPPBHHFKFE> MMNJJHHIGGP = new MessageParser<HNPPBHHFKFE>(() => new HNPPBHHFKFE());

	public const int OKKDLCDMPNH = 1;

	private uint NGNAHNBJGNG;

	public const int IOMNJEMHHCL = 2;

	private uint OHIOGICMEBD;

	public const int JGMCDEGBJGD = 3;

	private uint ODAOLCFNMBG;

	public const int BPGHPFIOLFJ = 4;

	private uint BLGFJPIEIEI;

	public const int PMNBDNEACCH = 5;

	private static readonly FieldCodec<uint> BNBOLNJFNBK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ILMGPDBGDOG = new RepeatedField<uint>();

	public const int IFHFCOBJOBJ = 6;

	private string FMILLFMBEOE = "";

	public const int DFNBELMDPHM = 7;

	private string JOBANFFEOKF = "";

	public const int LOCNEPGDNDP = 8;

	private uint KBFMOGPJKHH;

	public const int GFHGKABEMPE = 9;

	private uint FKNIJDPPMFF;

	public const int LEEMCEKDIFG = 10;

	private uint BJIHIKIMCLM;

	public const int KNEKHFNDANM = 11;

	private static readonly MapField<uint, uint>.Codec NDNIKGBJBAC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> BKEAHNJGAOC = new MapField<uint, uint>();

	public const int IGHPDMJIMGE = 12;

	private uint BKHAMEGEKDM;

	public const int DGOOMCBIMKG = 13;

	private uint JNFMEJGKGBE;

	public const int EHNIOCFDLKK = 14;

	private uint DNGEONMILNF;

	public const int HBOLIKKABAD = 15;

	private uint LOPJLIOMOOP;

	public const int AILAJFIFDJL = 16;

	private uint IIHNOJMGAIO;

	public const int GEIPKKJNGDM = 17;

	private uint FPNBKMFCGGI;

	public const int PLFKCGGCFKG = 18;

	private static readonly FieldCodec<uint> BNBNJDHNDCL = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> FNGJPJEIHKM = new RepeatedField<uint>();

	public const int GKDLJBJPDOL = 19;

	private static readonly FieldCodec<string> NCOPLNBOOGO = FieldCodec.ForString(154u);

	private readonly RepeatedField<string> CLAFMLOOLHB = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<HNPPBHHFKFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyActionListReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PLICOCCGIGE
	{
		get
		{
			return NGNAHNBJGNG;
		}
		set
		{
			NGNAHNBJGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGCPEMEDFHF
	{
		get
		{
			return OHIOGICMEBD;
		}
		set
		{
			OHIOGICMEBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCOCOKGOGDB
	{
		get
		{
			return ODAOLCFNMBG;
		}
		set
		{
			ODAOLCFNMBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DBAIOIEMLNB => ILMGPDBGDOG;

	[DebuggerNonUserCode]
	public string IDHDHCINKBG
	{
		get
		{
			return FMILLFMBEOE;
		}
		set
		{
			FMILLFMBEOE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JBOPFKFAJBB
	{
		get
		{
			return JOBANFFEOKF;
		}
		set
		{
			JOBANFFEOKF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OJCPPBJAMDH
	{
		get
		{
			return KBFMOGPJKHH;
		}
		set
		{
			KBFMOGPJKHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOEMGJGHKAK
	{
		get
		{
			return FKNIJDPPMFF;
		}
		set
		{
			FKNIJDPPMFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMJIGBOKIJJ
	{
		get
		{
			return BJIHIKIMCLM;
		}
		set
		{
			BJIHIKIMCLM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JMBLGFDDKIK => BKEAHNJGAOC;

	[DebuggerNonUserCode]
	public uint LPKHEECLCMA
	{
		get
		{
			return BKHAMEGEKDM;
		}
		set
		{
			BKHAMEGEKDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPLAGAOJECP
	{
		get
		{
			return DNGEONMILNF;
		}
		set
		{
			DNGEONMILNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCLNEIJCFHP
	{
		get
		{
			return LOPJLIOMOOP;
		}
		set
		{
			LOPJLIOMOOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJCNEOAEGCP
	{
		get
		{
			return IIHNOJMGAIO;
		}
		set
		{
			IIHNOJMGAIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNGECLMAFNH
	{
		get
		{
			return FPNBKMFCGGI;
		}
		set
		{
			FPNBKMFCGGI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PKIPNMIIHJD => FNGJPJEIHKM;

	[DebuggerNonUserCode]
	public RepeatedField<string> KJNNLCGMHGP => CLAFMLOOLHB;

	public uint NEFLNFPCDFO => PLICOCCGIGE;

	public uint NHGHFOOABHC => PGCPEMEDFHF;

	public uint JCIKHHHFBDC => GCOCOKGOGDB;

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public RepeatedField<uint> IHIDJKOAPPJ => DBAIOIEMLNB;

	public string LFHBAFDKJMI => IDHDHCINKBG;

	public string MGLIKBBEEAD => JBOPFKFAJBB;

	public uint OGJOAHHGGLL => OJCPPBJAMDH;

	public uint NEOJDFCDHBN => OOEMGJGHKAK;

	public uint AALAAOMHFKJ => PMJIGBOKIJJ;

	public MapField<uint, uint> OMFBJEJOLEN => JMBLGFDDKIK;

	public uint FIPEMHKGJEO => LPKHEECLCMA;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	public uint EHBGLFGJMHF => EPLAGAOJECP;

	public uint PNMEDAHDPAI => JCLNEIJCFHP;

	public uint DMNKKONKLPI => KJCNEOAEGCP;

	public uint AJFLKOIGGHO => KNGECLMAFNH;

	public RepeatedField<uint> HENCCIKALHF => PKIPNMIIHJD;

	public RepeatedField<string> ILAADHLJMCF => KJNNLCGMHGP;

	[DebuggerNonUserCode]
	public HNPPBHHFKFE Clone()
	{
		return new HNPPBHHFKFE(this);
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
				PLICOCCGIGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGCPEMEDFHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GCOCOKGOGDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				ILMGPDBGDOG.AddEntriesFrom(NJLELAOLJLP, BNBOLNJFNBK);
				break;
			case 50u:
				IDHDHCINKBG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				JBOPFKFAJBB = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OJCPPBJAMDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OOEMGJGHKAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PMJIGBOKIJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				BKEAHNJGAOC.AddEntriesFrom(NJLELAOLJLP, NDNIKGBJBAC);
				break;
			case 96u:
				LPKHEECLCMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				EPLAGAOJECP = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				JCLNEIJCFHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				KJCNEOAEGCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				KNGECLMAFNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
			case 146u:
				FNGJPJEIHKM.AddEntriesFrom(NJLELAOLJLP, BNBNJDHNDCL);
				break;
			case 154u:
				CLAFMLOOLHB.AddEntriesFrom(NJLELAOLJLP, NCOPLNBOOGO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNPPBHHFKFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLICOCCGIGE != 0)
			{
				PLICOCCGIGE = FAGMGGJEEDO.PLICOCCGIGE;
			}
			if (FAGMGGJEEDO.PGCPEMEDFHF != 0)
			{
				PGCPEMEDFHF = FAGMGGJEEDO.PGCPEMEDFHF;
			}
			if (FAGMGGJEEDO.GCOCOKGOGDB != 0)
			{
				GCOCOKGOGDB = FAGMGGJEEDO.GCOCOKGOGDB;
			}
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			ILMGPDBGDOG.Add(FAGMGGJEEDO.ILMGPDBGDOG);
			if (FAGMGGJEEDO.IDHDHCINKBG.Length != 0)
			{
				IDHDHCINKBG = FAGMGGJEEDO.IDHDHCINKBG;
			}
			if (FAGMGGJEEDO.JBOPFKFAJBB.Length != 0)
			{
				JBOPFKFAJBB = FAGMGGJEEDO.JBOPFKFAJBB;
			}
			if (FAGMGGJEEDO.OJCPPBJAMDH != 0)
			{
				OJCPPBJAMDH = FAGMGGJEEDO.OJCPPBJAMDH;
			}
			if (FAGMGGJEEDO.OOEMGJGHKAK != 0)
			{
				OOEMGJGHKAK = FAGMGGJEEDO.OOEMGJGHKAK;
			}
			if (FAGMGGJEEDO.PMJIGBOKIJJ != 0)
			{
				PMJIGBOKIJJ = FAGMGGJEEDO.PMJIGBOKIJJ;
			}
			BKEAHNJGAOC.Add(FAGMGGJEEDO.BKEAHNJGAOC);
			if (FAGMGGJEEDO.LPKHEECLCMA != 0)
			{
				LPKHEECLCMA = FAGMGGJEEDO.LPKHEECLCMA;
			}
			if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
			{
				CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
			}
			if (FAGMGGJEEDO.EPLAGAOJECP != 0)
			{
				EPLAGAOJECP = FAGMGGJEEDO.EPLAGAOJECP;
			}
			if (FAGMGGJEEDO.JCLNEIJCFHP != 0)
			{
				JCLNEIJCFHP = FAGMGGJEEDO.JCLNEIJCFHP;
			}
			if (FAGMGGJEEDO.KJCNEOAEGCP != 0)
			{
				KJCNEOAEGCP = FAGMGGJEEDO.KJCNEOAEGCP;
			}
			if (FAGMGGJEEDO.KNGECLMAFNH != 0)
			{
				KNGECLMAFNH = FAGMGGJEEDO.KNGECLMAFNH;
			}
			FNGJPJEIHKM.Add(FAGMGGJEEDO.FNGJPJEIHKM);
			CLAFMLOOLHB.Add(FAGMGGJEEDO.CLAFMLOOLHB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HNPPBHHFKFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLICOCCGIGE != FAGMGGJEEDO.PLICOCCGIGE)
		{
			return false;
		}
		if (PGCPEMEDFHF != FAGMGGJEEDO.PGCPEMEDFHF)
		{
			return false;
		}
		if (GCOCOKGOGDB != FAGMGGJEEDO.GCOCOKGOGDB)
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (!ILMGPDBGDOG.Equals(FAGMGGJEEDO.ILMGPDBGDOG))
		{
			return false;
		}
		if (IDHDHCINKBG != FAGMGGJEEDO.IDHDHCINKBG)
		{
			return false;
		}
		if (JBOPFKFAJBB != FAGMGGJEEDO.JBOPFKFAJBB)
		{
			return false;
		}
		if (OJCPPBJAMDH != FAGMGGJEEDO.OJCPPBJAMDH)
		{
			return false;
		}
		if (OOEMGJGHKAK != FAGMGGJEEDO.OOEMGJGHKAK)
		{
			return false;
		}
		if (PMJIGBOKIJJ != FAGMGGJEEDO.PMJIGBOKIJJ)
		{
			return false;
		}
		if (!JMBLGFDDKIK.Equals(FAGMGGJEEDO.JMBLGFDDKIK))
		{
			return false;
		}
		if (LPKHEECLCMA != FAGMGGJEEDO.LPKHEECLCMA)
		{
			return false;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
		{
			return false;
		}
		if (EPLAGAOJECP != FAGMGGJEEDO.EPLAGAOJECP)
		{
			return false;
		}
		if (JCLNEIJCFHP != FAGMGGJEEDO.JCLNEIJCFHP)
		{
			return false;
		}
		if (KJCNEOAEGCP != FAGMGGJEEDO.KJCNEOAEGCP)
		{
			return false;
		}
		if (KNGECLMAFNH != FAGMGGJEEDO.KNGECLMAFNH)
		{
			return false;
		}
		if (!FNGJPJEIHKM.Equals(FAGMGGJEEDO.FNGJPJEIHKM))
		{
			return false;
		}
		if (!CLAFMLOOLHB.Equals(FAGMGGJEEDO.CLAFMLOOLHB))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return PLICOCCGIGE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PLICOCCGIGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PLICOCCGIGE);
		}
		if (PGCPEMEDFHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGCPEMEDFHF);
		}
		if (GCOCOKGOGDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GCOCOKGOGDB);
		}
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		ILMGPDBGDOG.WriteTo(PIDKCNDGKEF, BNBOLNJFNBK);
		if (IDHDHCINKBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IDHDHCINKBG);
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JBOPFKFAJBB);
		}
		if (OJCPPBJAMDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OJCPPBJAMDH);
		}
		if (OOEMGJGHKAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OOEMGJGHKAK);
		}
		if (PMJIGBOKIJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PMJIGBOKIJJ);
		}
		BKEAHNJGAOC.WriteTo(PIDKCNDGKEF, NDNIKGBJBAC);
		if (LPKHEECLCMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		if (EPLAGAOJECP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(EPLAGAOJECP);
		}
		if (JCLNEIJCFHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JCLNEIJCFHP);
		}
		if (KJCNEOAEGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(KJCNEOAEGCP);
		}
		if (KNGECLMAFNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(KNGECLMAFNH);
		}
		FNGJPJEIHKM.WriteTo(PIDKCNDGKEF, BNBNJDHNDCL);
		CLAFMLOOLHB.WriteTo(PIDKCNDGKEF, NCOPLNBOOGO);
	}

	[DebuggerNonUserCode]
	public HNPPBHHFKFE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNPPBHHFKFE);
	}

	[DebuggerNonUserCode]
	public HNPPBHHFKFE(HNPPBHHFKFE FAGMGGJEEDO)
		: this()
	{
		NGNAHNBJGNG = FAGMGGJEEDO.NGNAHNBJGNG;
		OHIOGICMEBD = FAGMGGJEEDO.OHIOGICMEBD;
		ODAOLCFNMBG = FAGMGGJEEDO.ODAOLCFNMBG;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		ILMGPDBGDOG = FAGMGGJEEDO.ILMGPDBGDOG.Clone();
		FMILLFMBEOE = FAGMGGJEEDO.FMILLFMBEOE;
		JOBANFFEOKF = FAGMGGJEEDO.JOBANFFEOKF;
		KBFMOGPJKHH = FAGMGGJEEDO.KBFMOGPJKHH;
		FKNIJDPPMFF = FAGMGGJEEDO.FKNIJDPPMFF;
		BJIHIKIMCLM = FAGMGGJEEDO.BJIHIKIMCLM;
		BKEAHNJGAOC = FAGMGGJEEDO.BKEAHNJGAOC.Clone();
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		DNGEONMILNF = FAGMGGJEEDO.DNGEONMILNF;
		LOPJLIOMOOP = FAGMGGJEEDO.LOPJLIOMOOP;
		IIHNOJMGAIO = FAGMGGJEEDO.IIHNOJMGAIO;
		FPNBKMFCGGI = FAGMGGJEEDO.FPNBKMFCGGI;
		FNGJPJEIHKM = FAGMGGJEEDO.FNGJPJEIHKM.Clone();
		CLAFMLOOLHB = FAGMGGJEEDO.CLAFMLOOLHB.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PLICOCCGIGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLICOCCGIGE);
		}
		if (PGCPEMEDFHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGCPEMEDFHF);
		}
		if (GCOCOKGOGDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCOCOKGOGDB);
		}
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		num += ILMGPDBGDOG.CalculateSize(BNBOLNJFNBK);
		if (IDHDHCINKBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IDHDHCINKBG);
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBOPFKFAJBB);
		}
		if (OJCPPBJAMDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJCPPBJAMDH);
		}
		if (OOEMGJGHKAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOEMGJGHKAK);
		}
		if (PMJIGBOKIJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJIGBOKIJJ);
		}
		num += BKEAHNJGAOC.CalculateSize(NDNIKGBJBAC);
		if (LPKHEECLCMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		if (EPLAGAOJECP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPLAGAOJECP);
		}
		if (JCLNEIJCFHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCLNEIJCFHP);
		}
		if (KJCNEOAEGCP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KJCNEOAEGCP);
		}
		if (KNGECLMAFNH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KNGECLMAFNH);
		}
		num += FNGJPJEIHKM.CalculateSize(BNBNJDHNDCL);
		return num + CLAFMLOOLHB.CalculateSize(NCOPLNBOOGO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLICOCCGIGE != 0)
		{
			num ^= PLICOCCGIGE.GetHashCode();
		}
		if (PGCPEMEDFHF != 0)
		{
			num ^= PGCPEMEDFHF.GetHashCode();
		}
		if (GCOCOKGOGDB != 0)
		{
			num ^= GCOCOKGOGDB.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		num ^= ILMGPDBGDOG.GetHashCode();
		if (IDHDHCINKBG.Length != 0)
		{
			num ^= IDHDHCINKBG.GetHashCode();
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			num ^= JBOPFKFAJBB.GetHashCode();
		}
		if (OJCPPBJAMDH != 0)
		{
			num ^= OJCPPBJAMDH.GetHashCode();
		}
		if (OOEMGJGHKAK != 0)
		{
			num ^= OOEMGJGHKAK.GetHashCode();
		}
		if (PMJIGBOKIJJ != 0)
		{
			num ^= PMJIGBOKIJJ.GetHashCode();
		}
		num ^= JMBLGFDDKIK.GetHashCode();
		if (LPKHEECLCMA != 0)
		{
			num ^= LPKHEECLCMA.GetHashCode();
		}
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		if (EPLAGAOJECP != 0)
		{
			num ^= EPLAGAOJECP.GetHashCode();
		}
		if (JCLNEIJCFHP != 0)
		{
			num ^= JCLNEIJCFHP.GetHashCode();
		}
		if (KJCNEOAEGCP != 0)
		{
			num ^= KJCNEOAEGCP.GetHashCode();
		}
		if (KNGECLMAFNH != 0)
		{
			num ^= KNGECLMAFNH.GetHashCode();
		}
		num ^= FNGJPJEIHKM.GetHashCode();
		return num ^ CLAFMLOOLHB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
