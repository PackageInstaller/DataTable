using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PLNCOLIMAGL : IMessage<PLNCOLIMAGL>, IMessage, IEquatable<PLNCOLIMAGL>, IDeepCloneable<PLNCOLIMAGL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PLNCOLIMAGL> MMNJJHHIGGP = new MessageParser<PLNCOLIMAGL>(() => new PLNCOLIMAGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AMOCCCIOJBP = 1;

	private static readonly MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>.Codec LKOJJPCEDGL = new MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> BHOMGNFOJEG = new MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>();

	public const int INLGMDDKJKD = 2;

	private long JCJHOEHGKFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PLNCOLIMAGL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BMDNDGKMNJD
	{
		get
		{
			return JCJHOEHGKFA;
		}
		set
		{
			JCJHOEHGKFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLNCOLIMAGL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BLEEPHPJDJO.GetHashCode();
		if (BMDNDGKMNJD != 0L)
		{
			num ^= BMDNDGKMNJD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLNCOLIMAGL()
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
	public PLNCOLIMAGL(PLNCOLIMAGL FAGMGGJEEDO)
		: this()
	{
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		JCJHOEHGKFA = FAGMGGJEEDO.JCJHOEHGKFA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BHOMGNFOJEG.AddEntriesFrom(ref NJLELAOLJLP, LKOJJPCEDGL);
				break;
			case 16u:
				BMDNDGKMNJD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLNCOLIMAGL Clone()
	{
		return new PLNCOLIMAGL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BHOMGNFOJEG.CalculateSize(LKOJJPCEDGL);
		if (BMDNDGKMNJD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BMDNDGKMNJD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PLNCOLIMAGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			if (FAGMGGJEEDO.BMDNDGKMNJD != 0L)
			{
				BMDNDGKMNJD = FAGMGGJEEDO.BMDNDGKMNJD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29482u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PLNCOLIMAGL FAGMGGJEEDO)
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
		if (BMDNDGKMNJD != FAGMGGJEEDO.BMDNDGKMNJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BHOMGNFOJEG.WriteTo(ref PIDKCNDGKEF, LKOJJPCEDGL);
		if (BMDNDGKMNJD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(BMDNDGKMNJD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
