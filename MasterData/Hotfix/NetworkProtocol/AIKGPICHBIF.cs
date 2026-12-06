using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AIKGPICHBIF : IMessage<AIKGPICHBIF>, IMessage, IEquatable<AIKGPICHBIF>, IDeepCloneable<AIKGPICHBIF>, IBufferMessage
{
	private static readonly MessageParser<AIKGPICHBIF> MMNJJHHIGGP = new MessageParser<AIKGPICHBIF>(() => new AIKGPICHBIF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ADCFCCDCNKK = 1;

	private static readonly MapField<ulong, ECDPGPGALFH>.Codec JKFJEAKOMIH = new MapField<ulong, ECDPGPGALFH>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, ECDPGPGALFH.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, ECDPGPGALFH> DJOCBECDGMG = new MapField<ulong, ECDPGPGALFH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AIKGPICHBIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommonRankReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ECDPGPGALFH> GJONINGMPCB => DJOCBECDGMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AIKGPICHBIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DJOCBECDGMG.Add(FAGMGGJEEDO.DJOCBECDGMG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AIKGPICHBIF FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIKGPICHBIF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GJONINGMPCB.GetHashCode();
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
		num += DJOCBECDGMG.CalculateSize(JKFJEAKOMIH);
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
				DJOCBECDGMG.AddEntriesFrom(ref NJLELAOLJLP, JKFJEAKOMIH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DJOCBECDGMG.WriteTo(ref PIDKCNDGKEF, JKFJEAKOMIH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIKGPICHBIF Clone()
	{
		return new AIKGPICHBIF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIKGPICHBIF(AIKGPICHBIF FAGMGGJEEDO)
		: this()
	{
		DJOCBECDGMG = FAGMGGJEEDO.DJOCBECDGMG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIKGPICHBIF);
	}
}
