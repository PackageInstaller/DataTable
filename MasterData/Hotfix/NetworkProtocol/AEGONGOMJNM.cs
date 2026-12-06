using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AEGONGOMJNM : IMessage<AEGONGOMJNM>, IMessage, IEquatable<AEGONGOMJNM>, IDeepCloneable<AEGONGOMJNM>, IBufferMessage
{
	private static readonly MessageParser<AEGONGOMJNM> MMNJJHHIGGP = new MessageParser<AEGONGOMJNM>(() => new AEGONGOMJNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 1;

	private uint NFDGNFMNNOJ;

	public const int LIMJGOOJELB = 2;

	private static readonly FieldCodec<NAOONIFAMML> GGCHOCPNJEC = FieldCodec.ForMessage(18u, NAOONIFAMML.IDHIIDONIOL);

	private readonly RepeatedField<NAOONIFAMML> BFMJDCHJIKG = new RepeatedField<NAOONIFAMML>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AEGONGOMJNM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPMEMDJCHND
	{
		get
		{
			return NFDGNFMNNOJ;
		}
		set
		{
			NFDGNFMNNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NAOONIFAMML> OAEKDPPHBAH => BFMJDCHJIKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AEGONGOMJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPMEMDJCHND != FAGMGGJEEDO.LPMEMDJCHND)
		{
			return false;
		}
		if (!BFMJDCHJIKG.Equals(FAGMGGJEEDO.BFMJDCHJIKG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		BFMJDCHJIKG.WriteTo(ref PIDKCNDGKEF, GGCHOCPNJEC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEGONGOMJNM Clone()
	{
		return new AEGONGOMJNM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGONGOMJNM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEGONGOMJNM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AEGONGOMJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPMEMDJCHND != 0)
			{
				LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
			}
			BFMJDCHJIKG.Add(FAGMGGJEEDO.BFMJDCHJIKG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		num += BFMJDCHJIKG.CalculateSize(GGCHOCPNJEC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BFMJDCHJIKG.AddEntriesFrom(ref NJLELAOLJLP, GGCHOCPNJEC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPMEMDJCHND != 0)
		{
			num ^= LPMEMDJCHND.GetHashCode();
		}
		num ^= BFMJDCHJIKG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGONGOMJNM(AEGONGOMJNM FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		BFMJDCHJIKG = FAGMGGJEEDO.BFMJDCHJIKG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
