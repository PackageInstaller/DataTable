using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIMFFLHOIJE : IMessage<NIMFFLHOIJE>, IMessage, IEquatable<NIMFFLHOIJE>, IDeepCloneable<NIMFFLHOIJE>, IBufferMessage
{
	private static readonly MessageParser<NIMFFLHOIJE> MMNJJHHIGGP = new MessageParser<NIMFFLHOIJE>(() => new NIMFFLHOIJE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHNEPNMLDBI = 1;

	private static readonly MapField<uint, uint>.Codec CECBCGFFNJJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> DFKIAKPPOHP = new MapField<uint, uint>();

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GNJFCIHMCLJ = 3;

	private uint KFEBBKIIIDA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIMFFLHOIJE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> FPGLDIJHMNL => DFKIAKPPOHP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAFMICJIPDF
	{
		get
		{
			return KFEBBKIIIDA;
		}
		set
		{
			KFEBBKIIIDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIMFFLHOIJE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIMFFLHOIJE(NIMFFLHOIJE FAGMGGJEEDO)
		: this()
	{
		DFKIAKPPOHP = FAGMGGJEEDO.DFKIAKPPOHP.Clone();
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		KFEBBKIIIDA = FAGMGGJEEDO.KFEBBKIIIDA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FPGLDIJHMNL.GetHashCode();
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KAFMICJIPDF != 0)
		{
			num ^= KAFMICJIPDF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DFKIAKPPOHP.WriteTo(ref PIDKCNDGKEF, CECBCGFFNJJ);
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (KAFMICJIPDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KAFMICJIPDF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIMFFLHOIJE Clone()
	{
		return new NIMFFLHOIJE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIMFFLHOIJE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DFKIAKPPOHP.CalculateSize(CECBCGFFNJJ);
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (KAFMICJIPDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAFMICJIPDF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				DFKIAKPPOHP.AddEntriesFrom(ref NJLELAOLJLP, CECBCGFFNJJ);
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				KAFMICJIPDF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIMFFLHOIJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FPGLDIJHMNL.Equals(FAGMGGJEEDO.FPGLDIJHMNL))
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (KAFMICJIPDF != FAGMGGJEEDO.KAFMICJIPDF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIMFFLHOIJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DFKIAKPPOHP.Add(FAGMGGJEEDO.DFKIAKPPOHP);
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.KAFMICJIPDF != 0)
			{
				KAFMICJIPDF = FAGMGGJEEDO.KAFMICJIPDF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
