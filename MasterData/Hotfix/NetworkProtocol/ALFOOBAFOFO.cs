using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ALFOOBAFOFO : IMessage<ALFOOBAFOFO>, IMessage, IEquatable<ALFOOBAFOFO>, IDeepCloneable<ALFOOBAFOFO>, IBufferMessage
{
	private static readonly MessageParser<ALFOOBAFOFO> MMNJJHHIGGP = new MessageParser<ALFOOBAFOFO>(() => new ALFOOBAFOFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGOECJMOCLC = 1;

	private string BIEBIKNGKIC = "";

	public const int OFLNCMFOPBJ = 2;

	private static readonly FieldCodec<EIMCGCHFEJM> KMBDCAAHDPF = FieldCodec.ForMessage(18u, EIMCGCHFEJM.IDHIIDONIOL);

	private readonly RepeatedField<EIMCGCHFEJM> OALBMMANPBF = new RepeatedField<EIMCGCHFEJM>();

	public const int HKLELLBJJIJ = 3;

	private static readonly MapField<int, int>.Codec EEFBIKKPLBL = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> EFNPLDPDBEL = new MapField<int, int>();

	public const int AIHNOPCBMGD = 4;

	private uint DNPAOGHKGHG;

	public const int ADPJEJGEMIA = 5;

	private static readonly MapField<uint, BJKMPACKABD>.Codec LEEMANMLLLI = new MapField<uint, BJKMPACKABD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BJKMPACKABD.IDHIIDONIOL), 42u);

	private readonly MapField<uint, BJKMPACKABD> ECAOODBGIIJ = new MapField<uint, BJKMPACKABD>();

	public const int HHEJBKGMDAN = 6;

	private static readonly FieldCodec<uint> IDNDOLPMMBK = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LDMCKAKIMEM = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ALFOOBAFOFO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public RepeatedField<EIMCGCHFEJM> OABOLLJOILE => OALBMMANPBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> OPPJLAANDMD => EFNPLDPDBEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBACDPDBDBE
	{
		get
		{
			return DNPAOGHKGHG;
		}
		set
		{
			DNPAOGHKGHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BJKMPACKABD> EOGCOOPNJFA => ECAOODBGIIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FIIBMIKDFLK => LDMCKAKIMEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += OALBMMANPBF.CalculateSize(KMBDCAAHDPF);
		num += EFNPLDPDBEL.CalculateSize(EEFBIKKPLBL);
		if (LBACDPDBDBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBACDPDBDBE);
		}
		num += ECAOODBGIIJ.CalculateSize(LEEMANMLLLI);
		num += LDMCKAKIMEM.CalculateSize(IDNDOLPMMBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALFOOBAFOFO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ALFOOBAFOFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!OALBMMANPBF.Equals(FAGMGGJEEDO.OALBMMANPBF))
		{
			return false;
		}
		if (!OPPJLAANDMD.Equals(FAGMGGJEEDO.OPPJLAANDMD))
		{
			return false;
		}
		if (LBACDPDBDBE != FAGMGGJEEDO.LBACDPDBDBE)
		{
			return false;
		}
		if (!EOGCOOPNJFA.Equals(FAGMGGJEEDO.EOGCOOPNJFA))
		{
			return false;
		}
		if (!LDMCKAKIMEM.Equals(FAGMGGJEEDO.LDMCKAKIMEM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= OALBMMANPBF.GetHashCode();
		num ^= OPPJLAANDMD.GetHashCode();
		if (LBACDPDBDBE != 0)
		{
			num ^= LBACDPDBDBE.GetHashCode();
		}
		num ^= EOGCOOPNJFA.GetHashCode();
		num ^= LDMCKAKIMEM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ALFOOBAFOFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			OALBMMANPBF.Add(FAGMGGJEEDO.OALBMMANPBF);
			EFNPLDPDBEL.Add(FAGMGGJEEDO.EFNPLDPDBEL);
			if (FAGMGGJEEDO.LBACDPDBDBE != 0)
			{
				LBACDPDBDBE = FAGMGGJEEDO.LBACDPDBDBE;
			}
			ECAOODBGIIJ.Add(FAGMGGJEEDO.ECAOODBGIIJ);
			LDMCKAKIMEM.Add(FAGMGGJEEDO.LDMCKAKIMEM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALFOOBAFOFO Clone()
	{
		return new ALFOOBAFOFO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		OALBMMANPBF.WriteTo(ref PIDKCNDGKEF, KMBDCAAHDPF);
		EFNPLDPDBEL.WriteTo(ref PIDKCNDGKEF, EEFBIKKPLBL);
		if (LBACDPDBDBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBACDPDBDBE);
		}
		ECAOODBGIIJ.WriteTo(ref PIDKCNDGKEF, LEEMANMLLLI);
		LDMCKAKIMEM.WriteTo(ref PIDKCNDGKEF, IDNDOLPMMBK);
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
			case 10u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				OALBMMANPBF.AddEntriesFrom(ref NJLELAOLJLP, KMBDCAAHDPF);
				break;
			case 26u:
				EFNPLDPDBEL.AddEntriesFrom(ref NJLELAOLJLP, EEFBIKKPLBL);
				break;
			case 32u:
				LBACDPDBDBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ECAOODBGIIJ.AddEntriesFrom(ref NJLELAOLJLP, LEEMANMLLLI);
				break;
			case 48u:
			case 50u:
				LDMCKAKIMEM.AddEntriesFrom(ref NJLELAOLJLP, IDNDOLPMMBK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALFOOBAFOFO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALFOOBAFOFO(ALFOOBAFOFO FAGMGGJEEDO)
		: this()
	{
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		OALBMMANPBF = FAGMGGJEEDO.OALBMMANPBF.Clone();
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL.Clone();
		DNPAOGHKGHG = FAGMGGJEEDO.DNPAOGHKGHG;
		ECAOODBGIIJ = FAGMGGJEEDO.ECAOODBGIIJ.Clone();
		LDMCKAKIMEM = FAGMGGJEEDO.LDMCKAKIMEM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
