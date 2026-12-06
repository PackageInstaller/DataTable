using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GPGKABODLDN : IMessage<GPGKABODLDN>, IMessage, IEquatable<GPGKABODLDN>, IDeepCloneable<GPGKABODLDN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GPGKABODLDN> MMNJJHHIGGP = new MessageParser<GPGKABODLDN>(() => new GPGKABODLDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BPJBGBMFOAE = 1;

	private uint OLEEOHPDLGJ;

	public const int KJLAPDGIKDO = 2;

	private uint NDOCNHPCEHG;

	public const int DOGAOKEKDAE = 3;

	private uint JJGAEHBPBGB;

	public const int MAKJJGDPHFK = 4;

	private uint PKCAFJPJOIM;

	public const int JCPFIHABGJF = 5;

	private uint EBCFFIJJPBG;

	public const int PLGJECIAJIG = 6;

	private static readonly FieldCodec<uint> OCBIMPJMCIM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> GJFGPIHOOII = new RepeatedField<uint>();

	public const int EBPKCGOHPKD = 7;

	private uint ADIGBNCLOPB;

	public const int HBHGNIEOCJN = 8;

	private static readonly MapField<uint, OKPHMOFBCOH>.Codec EFLFJHIMAKM = new MapField<uint, OKPHMOFBCOH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OKPHMOFBCOH.IDHIIDONIOL), 66u);

	private readonly MapField<uint, OKPHMOFBCOH> BNFDCFPIFHA = new MapField<uint, OKPHMOFBCOH>();

	public const int OFOEEIGJJHN = 9;

	private uint BHFLMEFJCLM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GPGKABODLDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(141);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PEDNGHOJJDF
	{
		get
		{
			return OLEEOHPDLGJ;
		}
		set
		{
			OLEEOHPDLGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACFMBAFAOAD
	{
		get
		{
			return NDOCNHPCEHG;
		}
		set
		{
			NDOCNHPCEHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GHKCIOEDPBA
	{
		get
		{
			return JJGAEHBPBGB;
		}
		set
		{
			JJGAEHBPBGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EPKEIMIIKMN
	{
		get
		{
			return PKCAFJPJOIM;
		}
		set
		{
			PKCAFJPJOIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JHMDPFGBALN => GJFGPIHOOII;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, OKPHMOFBCOH> ABELBOCGHCD => BNFDCFPIFHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCHJEBJNKIO
	{
		get
		{
			return BHFLMEFJCLM;
		}
		set
		{
			BHFLMEFJCLM = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 24015u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPGKABODLDN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PEDNGHOJJDF != 0)
		{
			num ^= PEDNGHOJJDF.GetHashCode();
		}
		if (ACFMBAFAOAD != 0)
		{
			num ^= ACFMBAFAOAD.GetHashCode();
		}
		if (GHKCIOEDPBA != 0)
		{
			num ^= GHKCIOEDPBA.GetHashCode();
		}
		if (EPKEIMIIKMN != 0)
		{
			num ^= EPKEIMIIKMN.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= GJFGPIHOOII.GetHashCode();
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		num ^= ABELBOCGHCD.GetHashCode();
		if (MCHJEBJNKIO != 0)
		{
			num ^= MCHJEBJNKIO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GPGKABODLDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PEDNGHOJJDF != 0)
			{
				PEDNGHOJJDF = FAGMGGJEEDO.PEDNGHOJJDF;
			}
			if (FAGMGGJEEDO.ACFMBAFAOAD != 0)
			{
				ACFMBAFAOAD = FAGMGGJEEDO.ACFMBAFAOAD;
			}
			if (FAGMGGJEEDO.GHKCIOEDPBA != 0)
			{
				GHKCIOEDPBA = FAGMGGJEEDO.GHKCIOEDPBA;
			}
			if (FAGMGGJEEDO.EPKEIMIIKMN != 0)
			{
				EPKEIMIIKMN = FAGMGGJEEDO.EPKEIMIIKMN;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			GJFGPIHOOII.Add(FAGMGGJEEDO.GJFGPIHOOII);
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			BNFDCFPIFHA.Add(FAGMGGJEEDO.BNFDCFPIFHA);
			if (FAGMGGJEEDO.MCHJEBJNKIO != 0)
			{
				MCHJEBJNKIO = FAGMGGJEEDO.MCHJEBJNKIO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GPGKABODLDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PEDNGHOJJDF != FAGMGGJEEDO.PEDNGHOJJDF)
		{
			return false;
		}
		if (ACFMBAFAOAD != FAGMGGJEEDO.ACFMBAFAOAD)
		{
			return false;
		}
		if (GHKCIOEDPBA != FAGMGGJEEDO.GHKCIOEDPBA)
		{
			return false;
		}
		if (EPKEIMIIKMN != FAGMGGJEEDO.EPKEIMIIKMN)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!GJFGPIHOOII.Equals(FAGMGGJEEDO.GJFGPIHOOII))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!ABELBOCGHCD.Equals(FAGMGGJEEDO.ABELBOCGHCD))
		{
			return false;
		}
		if (MCHJEBJNKIO != FAGMGGJEEDO.MCHJEBJNKIO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPGKABODLDN(GPGKABODLDN FAGMGGJEEDO)
		: this()
	{
		OLEEOHPDLGJ = FAGMGGJEEDO.OLEEOHPDLGJ;
		NDOCNHPCEHG = FAGMGGJEEDO.NDOCNHPCEHG;
		JJGAEHBPBGB = FAGMGGJEEDO.JJGAEHBPBGB;
		PKCAFJPJOIM = FAGMGGJEEDO.PKCAFJPJOIM;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		GJFGPIHOOII = FAGMGGJEEDO.GJFGPIHOOII.Clone();
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		BNFDCFPIFHA = FAGMGGJEEDO.BNFDCFPIFHA.Clone();
		BHFLMEFJCLM = FAGMGGJEEDO.BHFLMEFJCLM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PEDNGHOJJDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEDNGHOJJDF);
		}
		if (ACFMBAFAOAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACFMBAFAOAD);
		}
		if (GHKCIOEDPBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHKCIOEDPBA);
		}
		if (EPKEIMIIKMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPKEIMIIKMN);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += GJFGPIHOOII.CalculateSize(OCBIMPJMCIM);
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		num += BNFDCFPIFHA.CalculateSize(EFLFJHIMAKM);
		if (MCHJEBJNKIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCHJEBJNKIO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPGKABODLDN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPGKABODLDN Clone()
	{
		return new GPGKABODLDN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PEDNGHOJJDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PEDNGHOJJDF);
		}
		if (ACFMBAFAOAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACFMBAFAOAD);
		}
		if (GHKCIOEDPBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GHKCIOEDPBA);
		}
		if (EPKEIMIIKMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EPKEIMIIKMN);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		GJFGPIHOOII.WriteTo(ref PIDKCNDGKEF, OCBIMPJMCIM);
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		BNFDCFPIFHA.WriteTo(ref PIDKCNDGKEF, EFLFJHIMAKM);
		if (MCHJEBJNKIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MCHJEBJNKIO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				PEDNGHOJJDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ACFMBAFAOAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GHKCIOEDPBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EPKEIMIIKMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				GJFGPIHOOII.AddEntriesFrom(ref NJLELAOLJLP, OCBIMPJMCIM);
				break;
			case 56u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				BNFDCFPIFHA.AddEntriesFrom(ref NJLELAOLJLP, EFLFJHIMAKM);
				break;
			case 72u:
				MCHJEBJNKIO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
