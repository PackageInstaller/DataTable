using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OLJJKALELIP : IMessage<OLJJKALELIP>, IMessage, IEquatable<OLJJKALELIP>, IDeepCloneable<OLJJKALELIP>, IBufferMessage
{
	private static readonly MessageParser<OLJJKALELIP> MMNJJHHIGGP = new MessageParser<OLJJKALELIP>(() => new OLJJKALELIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

	public const int DHBPCKCFMNK = 2;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec IOBFKNBFCHH = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, CEAEFDODDFO> KDHGDMMEKCK = new MapField<uint, CEAEFDODDFO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OLJJKALELIP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEAEFDODDFO> BDAMNPFAMOM => KDHGDMMEKCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLJJKALELIP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLJJKALELIP Clone()
	{
		return new OLJJKALELIP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLJJKALELIP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OLJJKALELIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			KDHGDMMEKCK.Add(FAGMGGJEEDO.KDHGDMMEKCK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 10u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 18u:
				KDHGDMMEKCK.AddEntriesFrom(ref NJLELAOLJLP, IOBFKNBFCHH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		KDHGDMMEKCK.WriteTo(ref PIDKCNDGKEF, IOBFKNBFCHH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += KDHGDMMEKCK.CalculateSize(IOBFKNBFCHH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= BDAMNPFAMOM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public bool Equals(OLJJKALELIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!BDAMNPFAMOM.Equals(FAGMGGJEEDO.BDAMNPFAMOM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLJJKALELIP(OLJJKALELIP FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KDHGDMMEKCK = FAGMGGJEEDO.KDHGDMMEKCK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
