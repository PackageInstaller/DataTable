using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PGBKJMJHMEG : IMessage<PGBKJMJHMEG>, IMessage, IEquatable<PGBKJMJHMEG>, IDeepCloneable<PGBKJMJHMEG>, IBufferMessage
{
	private static readonly MessageParser<PGBKJMJHMEG> MMNJJHHIGGP = new MessageParser<PGBKJMJHMEG>(() => new PGBKJMJHMEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NHBMOGAJCNI = 1;

	private uint DANKGOEODED;

	public const int OANJDNCLLAM = 2;

	private static readonly FieldCodec<uint> PMEIAKGBIIE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PHNGNDPCFFA = new RepeatedField<uint>();

	public const int PNOFBLHLOIM = 3;

	private uint ENGLNJNNAOJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PGBKJMJHMEG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHJGDEJOFCP
	{
		get
		{
			return DANKGOEODED;
		}
		set
		{
			DANKGOEODED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> APDEAGJFCDI => PHNGNDPCFFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PGBKJMJHMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
			{
				DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
			}
			PHNGNDPCFFA.Add(FAGMGGJEEDO.PHNGNDPCFFA);
			if (FAGMGGJEEDO.OFCHBADIANN != 0)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGBKJMJHMEG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DHJGDEJOFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
		}
		num += PHNGNDPCFFA.CalculateSize(PMEIAKGBIIE);
		if (OFCHBADIANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFCHBADIANN);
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
			case 8u:
				DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PHNGNDPCFFA.AddEntriesFrom(ref NJLELAOLJLP, PMEIAKGBIIE);
				break;
			case 24u:
				OFCHBADIANN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGBKJMJHMEG Clone()
	{
		return new PGBKJMJHMEG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DHJGDEJOFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
		}
		PHNGNDPCFFA.WriteTo(ref PIDKCNDGKEF, PMEIAKGBIIE);
		if (OFCHBADIANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DHJGDEJOFCP != 0)
		{
			num ^= DHJGDEJOFCP.GetHashCode();
		}
		num ^= PHNGNDPCFFA.GetHashCode();
		if (OFCHBADIANN != 0)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGBKJMJHMEG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGBKJMJHMEG(PGBKJMJHMEG FAGMGGJEEDO)
		: this()
	{
		DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGBKJMJHMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
		{
			return false;
		}
		if (!PHNGNDPCFFA.Equals(FAGMGGJEEDO.PHNGNDPCFFA))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
