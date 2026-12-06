using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LJCPOEIIKAM : IMessage<LJCPOEIIKAM>, IMessage, IEquatable<LJCPOEIIKAM>, IDeepCloneable<LJCPOEIIKAM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LJCPOEIIKAM> MMNJJHHIGGP = new MessageParser<LJCPOEIIKAM>(() => new LJCPOEIIKAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJLKPLNFNCF = 1;

	private uint CHEOGCEDCOC;

	public const int GPAHCEKJFDJ = 2;

	private static readonly FieldCodec<ONMNPKKJAMK> DCGMHFEFHLL = FieldCodec.ForEnum<ONMNPKKJAMK>(18u, (ONMNPKKJAMK x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, (int x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	});

	private readonly RepeatedField<ONMNPKKJAMK> KNKIHEFAGNA = new RepeatedField<ONMNPKKJAMK>();

	public const int LHIFNNNOGNE = 3;

	private static readonly FieldCodec<uint> JGHEJGBHOFF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PLNLFFCOFFC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LJCPOEIIKAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(52);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLGOBEKGCCA
	{
		get
		{
			return CHEOGCEDCOC;
		}
		set
		{
			CHEOGCEDCOC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ONMNPKKJAMK> PCILPNCKCPP => KNKIHEFAGNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LJCPOEIIKAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HLGOBEKGCCA != 0)
			{
				HLGOBEKGCCA = FAGMGGJEEDO.HLGOBEKGCCA;
			}
			KNKIHEFAGNA.Add(FAGMGGJEEDO.KNKIHEFAGNA);
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJCPOEIIKAM);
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
			case 8u:
				HLGOBEKGCCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KNKIHEFAGNA.AddEntriesFrom(ref NJLELAOLJLP, DCGMHFEFHLL);
				break;
			case 24u:
			case 26u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, JGHEJGBHOFF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LJCPOEIIKAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HLGOBEKGCCA != FAGMGGJEEDO.HLGOBEKGCCA)
		{
			return false;
		}
		if (!KNKIHEFAGNA.Equals(FAGMGGJEEDO.KNKIHEFAGNA))
		{
			return false;
		}
		if (!PLNLFFCOFFC.Equals(FAGMGGJEEDO.PLNLFFCOFFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HLGOBEKGCCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HLGOBEKGCCA);
		}
		KNKIHEFAGNA.WriteTo(ref PIDKCNDGKEF, DCGMHFEFHLL);
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, JGHEJGBHOFF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJCPOEIIKAM(LJCPOEIIKAM FAGMGGJEEDO)
		: this()
	{
		CHEOGCEDCOC = FAGMGGJEEDO.CHEOGCEDCOC;
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA.Clone();
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJCPOEIIKAM()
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
	public int CalculateSize()
	{
		int num = 0;
		if (HLGOBEKGCCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLGOBEKGCCA);
		}
		num += KNKIHEFAGNA.CalculateSize(DCGMHFEFHLL);
		num += PLNLFFCOFFC.CalculateSize(JGHEJGBHOFF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HLGOBEKGCCA != 0)
		{
			num ^= HLGOBEKGCCA.GetHashCode();
		}
		num ^= KNKIHEFAGNA.GetHashCode();
		num ^= PLNLFFCOFFC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJCPOEIIKAM Clone()
	{
		return new LJCPOEIIKAM(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10335u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
