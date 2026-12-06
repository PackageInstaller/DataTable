using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CCNBEBOHKBJ : IMessage<CCNBEBOHKBJ>, IMessage, IEquatable<CCNBEBOHKBJ>, IDeepCloneable<CCNBEBOHKBJ>, IBufferMessage
{
	private static readonly MessageParser<CCNBEBOHKBJ> MMNJJHHIGGP = new MessageParser<CCNBEBOHKBJ>(() => new CCNBEBOHKBJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOJFKHJNOOF = 1;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec BDKKDCCEHJD = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CEAEFDODDFO> IBBKFJJMFBF = new MapField<uint, CEAEFDODDFO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CCNBEBOHKBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEAEFDODDFO> EHJPCNPFNEM => IBBKFJJMFBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IBBKFJJMFBF.WriteTo(ref PIDKCNDGKEF, BDKKDCCEHJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CCNBEBOHKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EHJPCNPFNEM.Equals(FAGMGGJEEDO.EHJPCNPFNEM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EHJPCNPFNEM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				IBBKFJJMFBF.AddEntriesFrom(ref NJLELAOLJLP, BDKKDCCEHJD);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCNBEBOHKBJ(CCNBEBOHKBJ FAGMGGJEEDO)
		: this()
	{
		IBBKFJJMFBF = FAGMGGJEEDO.IBBKFJJMFBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IBBKFJJMFBF.CalculateSize(BDKKDCCEHJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCNBEBOHKBJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CCNBEBOHKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IBBKFJJMFBF.Add(FAGMGGJEEDO.IBBKFJJMFBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCNBEBOHKBJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCNBEBOHKBJ Clone()
	{
		return new CCNBEBOHKBJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
