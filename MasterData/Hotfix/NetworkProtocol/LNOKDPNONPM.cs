using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LNOKDPNONPM : IMessage<LNOKDPNONPM>, IMessage, IEquatable<LNOKDPNONPM>, IDeepCloneable<LNOKDPNONPM>, IBufferMessage
{
	private static readonly MessageParser<LNOKDPNONPM> MMNJJHHIGGP = new MessageParser<LNOKDPNONPM>(() => new LNOKDPNONPM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNALJCCBEHB = 1;

	private uint MNEGOKMEHFE;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<FBGCLIOMHED> CDJAKNNAJPL = FieldCodec.ForMessage(18u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> BBNALJPIKLN = new RepeatedField<FBGCLIOMHED>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LNOKDPNONPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MAJJGBNPLDL
	{
		get
		{
			return MNEGOKMEHFE;
		}
		set
		{
			MNEGOKMEHFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBGCLIOMHED> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MAJJGBNPLDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAJJGBNPLDL);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNOKDPNONPM Clone()
	{
		return new LNOKDPNONPM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LNOKDPNONPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MAJJGBNPLDL != 0)
			{
				MAJJGBNPLDL = FAGMGGJEEDO.MAJJGBNPLDL;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MAJJGBNPLDL != 0)
		{
			num ^= MAJJGBNPLDL.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				MAJJGBNPLDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MAJJGBNPLDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MAJJGBNPLDL);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNOKDPNONPM(LNOKDPNONPM FAGMGGJEEDO)
		: this()
	{
		MNEGOKMEHFE = FAGMGGJEEDO.MNEGOKMEHFE;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LNOKDPNONPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MAJJGBNPLDL != FAGMGGJEEDO.MAJJGBNPLDL)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNOKDPNONPM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNOKDPNONPM()
	{
	}
}
