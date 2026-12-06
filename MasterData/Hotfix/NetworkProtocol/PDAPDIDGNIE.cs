using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PDAPDIDGNIE : IMessage<PDAPDIDGNIE>, IMessage, IEquatable<PDAPDIDGNIE>, IDeepCloneable<PDAPDIDGNIE>, IBufferMessage
{
	private static readonly MessageParser<PDAPDIDGNIE> MMNJJHHIGGP = new MessageParser<PDAPDIDGNIE>(() => new PDAPDIDGNIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DIIGBNINMLG = 1;

	private static readonly FieldCodec<LOONMDDEMOG> MAJEDJNDIAE = FieldCodec.ForMessage(10u, LOONMDDEMOG.IDHIIDONIOL);

	private readonly RepeatedField<LOONMDDEMOG> NJOJJGNEDEI = new RepeatedField<LOONMDDEMOG>();

	public const int PFDLGMJCGEB = 2;

	private int BNFCADLIIPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PDAPDIDGNIE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LOONMDDEMOG> DJEEHKLIEEM => NJOJJGNEDEI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CEJCBFCNMKO
	{
		get
		{
			return BNFCADLIIPM;
		}
		set
		{
			BNFCADLIIPM = value;
		}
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
				NJOJJGNEDEI.AddEntriesFrom(ref NJLELAOLJLP, MAJEDJNDIAE);
				break;
			case 16u:
				CEJCBFCNMKO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDAPDIDGNIE Clone()
	{
		return new PDAPDIDGNIE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDAPDIDGNIE(PDAPDIDGNIE FAGMGGJEEDO)
		: this()
	{
		NJOJJGNEDEI = FAGMGGJEEDO.NJOJJGNEDEI.Clone();
		BNFCADLIIPM = FAGMGGJEEDO.BNFCADLIIPM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NJOJJGNEDEI.WriteTo(ref PIDKCNDGKEF, MAJEDJNDIAE);
		if (CEJCBFCNMKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CEJCBFCNMKO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PDAPDIDGNIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NJOJJGNEDEI.Equals(FAGMGGJEEDO.NJOJJGNEDEI))
		{
			return false;
		}
		if (CEJCBFCNMKO != FAGMGGJEEDO.CEJCBFCNMKO)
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
		num ^= NJOJJGNEDEI.GetHashCode();
		if (CEJCBFCNMKO != 0)
		{
			num ^= CEJCBFCNMKO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PDAPDIDGNIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NJOJJGNEDEI.Add(FAGMGGJEEDO.NJOJJGNEDEI);
			if (FAGMGGJEEDO.CEJCBFCNMKO != 0)
			{
				CEJCBFCNMKO = FAGMGGJEEDO.CEJCBFCNMKO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDAPDIDGNIE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDAPDIDGNIE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NJOJJGNEDEI.CalculateSize(MAJEDJNDIAE);
		if (CEJCBFCNMKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CEJCBFCNMKO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
