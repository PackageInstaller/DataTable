using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KAEHAHOPEJM : IMessage<KAEHAHOPEJM>, IMessage, IEquatable<KAEHAHOPEJM>, IDeepCloneable<KAEHAHOPEJM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KAEHAHOPEJM> MMNJJHHIGGP = new MessageParser<KAEHAHOPEJM>(() => new KAEHAHOPEJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AMOCCCIOJBP = 1;

	private static readonly MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>.Codec LKOJJPCEDGL = new MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> BHOMGNFOJEG = new MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KAEHAHOPEJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KAEHAHOPEJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BHOMGNFOJEG.CalculateSize(LKOJJPCEDGL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAEHAHOPEJM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BLEEPHPJDJO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KAEHAHOPEJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BLEEPHPJDJO.Equals(FAGMGGJEEDO.BLEEPHPJDJO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAEHAHOPEJM(KAEHAHOPEJM FAGMGGJEEDO)
		: this()
	{
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAEHAHOPEJM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAEHAHOPEJM Clone()
	{
		return new KAEHAHOPEJM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BHOMGNFOJEG.WriteTo(ref PIDKCNDGKEF, LKOJJPCEDGL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29488u;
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
				BHOMGNFOJEG.AddEntriesFrom(ref NJLELAOLJLP, LKOJJPCEDGL);
			}
		}
	}
}
