using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GCKIFMNHJDF : IMessage<GCKIFMNHJDF>, IMessage, IEquatable<GCKIFMNHJDF>, IDeepCloneable<GCKIFMNHJDF>, IBufferMessage
{
	private static readonly MessageParser<GCKIFMNHJDF> MMNJJHHIGGP = new MessageParser<GCKIFMNHJDF>(() => new GCKIFMNHJDF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ADCFCCDCNKK = 1;

	private static readonly MapField<ulong, BFDGIEBKMAE>.Codec JKFJEAKOMIH = new MapField<ulong, BFDGIEBKMAE>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, BFDGIEBKMAE.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, BFDGIEBKMAE> DJOCBECDGMG = new MapField<ulong, BFDGIEBKMAE>();

	public const int IHDACGAKGGF = 2;

	private static readonly MapField<ulong, BFDGIEBKMAE>.Codec HHCAPBDJIIF = new MapField<ulong, BFDGIEBKMAE>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, BFDGIEBKMAE.IDHIIDONIOL), 18u);

	private readonly MapField<ulong, BFDGIEBKMAE> GBMFNBOGEBM = new MapField<ulong, BFDGIEBKMAE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GCKIFMNHJDF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonRankReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, BFDGIEBKMAE> GJONINGMPCB => DJOCBECDGMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, BFDGIEBKMAE> CLBAAECEDAI => GBMFNBOGEBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCKIFMNHJDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GJONINGMPCB.Equals(FAGMGGJEEDO.GJONINGMPCB))
		{
			return false;
		}
		if (!CLBAAECEDAI.Equals(FAGMGGJEEDO.CLBAAECEDAI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GCKIFMNHJDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DJOCBECDGMG.Add(FAGMGGJEEDO.DJOCBECDGMG);
			GBMFNBOGEBM.Add(FAGMGGJEEDO.GBMFNBOGEBM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DJOCBECDGMG.CalculateSize(JKFJEAKOMIH);
		num += GBMFNBOGEBM.CalculateSize(HHCAPBDJIIF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCKIFMNHJDF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCKIFMNHJDF Clone()
	{
		return new GCKIFMNHJDF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DJOCBECDGMG.WriteTo(ref PIDKCNDGKEF, JKFJEAKOMIH);
		GBMFNBOGEBM.WriteTo(ref PIDKCNDGKEF, HHCAPBDJIIF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCKIFMNHJDF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GJONINGMPCB.GetHashCode();
		num ^= CLBAAECEDAI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCKIFMNHJDF(GCKIFMNHJDF FAGMGGJEEDO)
		: this()
	{
		DJOCBECDGMG = FAGMGGJEEDO.DJOCBECDGMG.Clone();
		GBMFNBOGEBM = FAGMGGJEEDO.GBMFNBOGEBM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				DJOCBECDGMG.AddEntriesFrom(ref NJLELAOLJLP, JKFJEAKOMIH);
				break;
			case 18u:
				GBMFNBOGEBM.AddEntriesFrom(ref NJLELAOLJLP, HHCAPBDJIIF);
				break;
			}
		}
	}
}
