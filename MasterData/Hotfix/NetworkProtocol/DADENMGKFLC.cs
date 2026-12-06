using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DADENMGKFLC : IMessage<DADENMGKFLC>, IMessage, IEquatable<DADENMGKFLC>, IDeepCloneable<DADENMGKFLC>, IBufferMessage
{
	private static readonly MessageParser<DADENMGKFLC> MMNJJHHIGGP = new MessageParser<DADENMGKFLC>(() => new DADENMGKFLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNEFCKNBOMF = 1;

	private static readonly MapField<uint, GCMEGFFJLNI>.Codec CHBOMIHAIJF = new MapField<uint, GCMEGFFJLNI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GCMEGFFJLNI.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GCMEGFFJLNI> KOOPJMACFAH = new MapField<uint, GCMEGFFJLNI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DADENMGKFLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(49);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GCMEGFFJLNI> KCPGCCOGDEP => KOOPJMACFAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DADENMGKFLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KOOPJMACFAH.Add(FAGMGGJEEDO.KOOPJMACFAH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KOOPJMACFAH.AddEntriesFrom(ref NJLELAOLJLP, CHBOMIHAIJF);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DADENMGKFLC Clone()
	{
		return new DADENMGKFLC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DADENMGKFLC()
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
	public bool Equals(DADENMGKFLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KCPGCCOGDEP.Equals(FAGMGGJEEDO.KCPGCCOGDEP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DADENMGKFLC(DADENMGKFLC FAGMGGJEEDO)
		: this()
	{
		KOOPJMACFAH = FAGMGGJEEDO.KOOPJMACFAH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KOOPJMACFAH.WriteTo(ref PIDKCNDGKEF, CHBOMIHAIJF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DADENMGKFLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KCPGCCOGDEP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KOOPJMACFAH.CalculateSize(CHBOMIHAIJF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
