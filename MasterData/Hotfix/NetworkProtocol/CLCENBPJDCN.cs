using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CLCENBPJDCN : IMessage<CLCENBPJDCN>, IMessage, IEquatable<CLCENBPJDCN>, IDeepCloneable<CLCENBPJDCN>, IBufferMessage
{
	private static readonly MessageParser<CLCENBPJDCN> MMNJJHHIGGP = new MessageParser<CLCENBPJDCN>(() => new CLCENBPJDCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int APIBCBIAAGK = 1;

	private static readonly FieldCodec<uint> LLBPJCABHPG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FGFGGBCJABB = new RepeatedField<uint>();

	public const int MNDKGPGFEIH = 2;

	private static readonly FieldCodec<uint> FHCBNHAPLGH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJAABEBGPPB = new RepeatedField<uint>();

	public const int CHBIJOLAIHG = 3;

	private uint PGPJICNIKLI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CLCENBPJDCN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DIBGGMDKABI => FGFGGBCJABB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IBMDJBHLJBM => CJAABEBGPPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPKMLNMLAIN
	{
		get
		{
			return PGPJICNIKLI;
		}
		set
		{
			PGPJICNIKLI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLCENBPJDCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FGFGGBCJABB.WriteTo(ref PIDKCNDGKEF, LLBPJCABHPG);
		CJAABEBGPPB.WriteTo(ref PIDKCNDGKEF, FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKMLNMLAIN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLCENBPJDCN Clone()
	{
		return new CLCENBPJDCN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CLCENBPJDCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FGFGGBCJABB.Add(FAGMGGJEEDO.FGFGGBCJABB);
			CJAABEBGPPB.Add(FAGMGGJEEDO.CJAABEBGPPB);
			if (FAGMGGJEEDO.FPKMLNMLAIN != 0)
			{
				FPKMLNMLAIN = FAGMGGJEEDO.FPKMLNMLAIN;
			}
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FGFGGBCJABB.GetHashCode();
		num ^= CJAABEBGPPB.GetHashCode();
		if (FPKMLNMLAIN != 0)
		{
			num ^= FPKMLNMLAIN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FGFGGBCJABB.CalculateSize(LLBPJCABHPG);
		num += CJAABEBGPPB.CalculateSize(FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMLNMLAIN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				FGFGGBCJABB.AddEntriesFrom(ref NJLELAOLJLP, LLBPJCABHPG);
				break;
			case 16u:
			case 18u:
				CJAABEBGPPB.AddEntriesFrom(ref NJLELAOLJLP, FHCBNHAPLGH);
				break;
			case 24u:
				FPKMLNMLAIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLCENBPJDCN(CLCENBPJDCN FAGMGGJEEDO)
		: this()
	{
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB.Clone();
		CJAABEBGPPB = FAGMGGJEEDO.CJAABEBGPPB.Clone();
		PGPJICNIKLI = FAGMGGJEEDO.PGPJICNIKLI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CLCENBPJDCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FGFGGBCJABB.Equals(FAGMGGJEEDO.FGFGGBCJABB))
		{
			return false;
		}
		if (!CJAABEBGPPB.Equals(FAGMGGJEEDO.CJAABEBGPPB))
		{
			return false;
		}
		if (FPKMLNMLAIN != FAGMGGJEEDO.FPKMLNMLAIN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLCENBPJDCN()
	{
	}
}
