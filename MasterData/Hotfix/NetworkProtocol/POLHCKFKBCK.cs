using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class POLHCKFKBCK : IMessage<POLHCKFKBCK>, IMessage, IEquatable<POLHCKFKBCK>, IDeepCloneable<POLHCKFKBCK>, IBufferMessage
{
	private static readonly MessageParser<POLHCKFKBCK> MMNJJHHIGGP = new MessageParser<POLHCKFKBCK>(() => new POLHCKFKBCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BIDAJBOFMNO = 1;

	private uint LADIKMNCOBI;

	public const int LHJBCCHLLHB = 2;

	private uint OABFILPBLDD;

	public const int MGJCNFJHMML = 3;

	private static readonly FieldCodec<uint> LHHJJGBIBBC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ADKPEILDEIH = new RepeatedField<uint>();

	public const int BCALALCAPJJ = 4;

	private uint ABDFPKDJGAD;

	public const int FAEBNIGFGCD = 5;

	private uint ALNNJBPPKHC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<POLHCKFKBCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIBPOOJFOBN
	{
		get
		{
			return LADIKMNCOBI;
		}
		set
		{
			LADIKMNCOBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LNCENEBMJAE => ADKPEILDEIH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJFANNPFCL
	{
		get
		{
			return ABDFPKDJGAD;
		}
		set
		{
			ABDFPKDJGAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCPAFHIJNKL
	{
		get
		{
			return ALNNJBPPKHC;
		}
		set
		{
			ALNNJBPPKHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIBPOOJFOBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIBPOOJFOBN);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		ADKPEILDEIH.WriteTo(ref PIDKCNDGKEF, LHHJJGBIBBC);
		if (BJJFANNPFCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJJFANNPFCL);
		}
		if (MCPAFHIJNKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MCPAFHIJNKL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POLHCKFKBCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIBPOOJFOBN != 0)
			{
				NIBPOOJFOBN = FAGMGGJEEDO.NIBPOOJFOBN;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			ADKPEILDEIH.Add(FAGMGGJEEDO.ADKPEILDEIH);
			if (FAGMGGJEEDO.BJJFANNPFCL != 0)
			{
				BJJFANNPFCL = FAGMGGJEEDO.BJJFANNPFCL;
			}
			if (FAGMGGJEEDO.MCPAFHIJNKL != 0)
			{
				MCPAFHIJNKL = FAGMGGJEEDO.MCPAFHIJNKL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(POLHCKFKBCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIBPOOJFOBN != FAGMGGJEEDO.NIBPOOJFOBN)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!ADKPEILDEIH.Equals(FAGMGGJEEDO.ADKPEILDEIH))
		{
			return false;
		}
		if (BJJFANNPFCL != FAGMGGJEEDO.BJJFANNPFCL)
		{
			return false;
		}
		if (MCPAFHIJNKL != FAGMGGJEEDO.MCPAFHIJNKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POLHCKFKBCK Clone()
	{
		return new POLHCKFKBCK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NIBPOOJFOBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIBPOOJFOBN);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		num += ADKPEILDEIH.CalculateSize(LHHJJGBIBBC);
		if (BJJFANNPFCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJFANNPFCL);
		}
		if (MCPAFHIJNKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCPAFHIJNKL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POLHCKFKBCK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 8u:
				NIBPOOJFOBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ADKPEILDEIH.AddEntriesFrom(ref NJLELAOLJLP, LHHJJGBIBBC);
				break;
			case 32u:
				BJJFANNPFCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MCPAFHIJNKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POLHCKFKBCK(POLHCKFKBCK FAGMGGJEEDO)
		: this()
	{
		LADIKMNCOBI = FAGMGGJEEDO.LADIKMNCOBI;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		ADKPEILDEIH = FAGMGGJEEDO.ADKPEILDEIH.Clone();
		ABDFPKDJGAD = FAGMGGJEEDO.ABDFPKDJGAD;
		ALNNJBPPKHC = FAGMGGJEEDO.ALNNJBPPKHC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIBPOOJFOBN != 0)
		{
			num ^= NIBPOOJFOBN.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		num ^= ADKPEILDEIH.GetHashCode();
		if (BJJFANNPFCL != 0)
		{
			num ^= BJJFANNPFCL.GetHashCode();
		}
		if (MCPAFHIJNKL != 0)
		{
			num ^= MCPAFHIJNKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POLHCKFKBCK);
	}
}
