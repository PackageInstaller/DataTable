using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CKIKLBBPHKA : IMessage<CKIKLBBPHKA>, IMessage, IEquatable<CKIKLBBPHKA>, IDeepCloneable<CKIKLBBPHKA>, IBufferMessage
{
	private static readonly MessageParser<CKIKLBBPHKA> MMNJJHHIGGP = new MessageParser<CKIKLBBPHKA>(() => new CKIKLBBPHKA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNOKCEIJIAF = 1;

	private static readonly MapField<uint, DJPPPCCPCFN>.Codec CAGMFMEFHMP = new MapField<uint, DJPPPCCPCFN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DJPPPCCPCFN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DJPPPCCPCFN> HONLNHPEBJJ = new MapField<uint, DJPPPCCPCFN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CKIKLBBPHKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DJPPPCCPCFN> GBPKOJPKFKM => HONLNHPEBJJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKIKLBBPHKA(CKIKLBBPHKA FAGMGGJEEDO)
		: this()
	{
		HONLNHPEBJJ = FAGMGGJEEDO.HONLNHPEBJJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HONLNHPEBJJ.WriteTo(ref PIDKCNDGKEF, CAGMFMEFHMP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKIKLBBPHKA Clone()
	{
		return new CKIKLBBPHKA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKIKLBBPHKA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GBPKOJPKFKM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CKIKLBBPHKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GBPKOJPKFKM.Equals(FAGMGGJEEDO.GBPKOJPKFKM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HONLNHPEBJJ.CalculateSize(CAGMFMEFHMP);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				HONLNHPEBJJ.AddEntriesFrom(ref NJLELAOLJLP, CAGMFMEFHMP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKIKLBBPHKA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CKIKLBBPHKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HONLNHPEBJJ.Add(FAGMGGJEEDO.HONLNHPEBJJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
