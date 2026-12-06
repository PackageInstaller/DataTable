using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANCOLIDHGEB : IMessage<ANCOLIDHGEB>, IMessage, IEquatable<ANCOLIDHGEB>, IDeepCloneable<ANCOLIDHGEB>, IBufferMessage
{
	private static readonly MessageParser<ANCOLIDHGEB> MMNJJHHIGGP = new MessageParser<ANCOLIDHGEB>(() => new ANCOLIDHGEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHCDOMGCNGK = 1;

	private static readonly MapField<long, LKLLHFJLLHI>.Codec MDBMDIDGPFN = new MapField<long, LKLLHFJLLHI>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, LKLLHFJLLHI.IDHIIDONIOL), 10u);

	private readonly MapField<long, LKLLHFJLLHI> NPANLCHFBGN = new MapField<long, LKLLHFJLLHI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ANCOLIDHGEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, LKLLHFJLLHI> PHJFFOIIDNC => NPANLCHFBGN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHJFFOIIDNC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANCOLIDHGEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PHJFFOIIDNC.Equals(FAGMGGJEEDO.PHJFFOIIDNC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				NPANLCHFBGN.AddEntriesFrom(ref NJLELAOLJLP, MDBMDIDGPFN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANCOLIDHGEB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANCOLIDHGEB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ANCOLIDHGEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NPANLCHFBGN.Add(FAGMGGJEEDO.NPANLCHFBGN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANCOLIDHGEB(ANCOLIDHGEB FAGMGGJEEDO)
		: this()
	{
		NPANLCHFBGN = FAGMGGJEEDO.NPANLCHFBGN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NPANLCHFBGN.WriteTo(ref PIDKCNDGKEF, MDBMDIDGPFN);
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
		num += NPANLCHFBGN.CalculateSize(MDBMDIDGPFN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANCOLIDHGEB Clone()
	{
		return new ANCOLIDHGEB(this);
	}
}
