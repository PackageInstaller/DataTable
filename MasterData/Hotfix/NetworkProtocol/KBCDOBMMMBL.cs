using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KBCDOBMMMBL : IMessage<KBCDOBMMMBL>, IMessage, IEquatable<KBCDOBMMMBL>, IDeepCloneable<KBCDOBMMMBL>, IBufferMessage
{
	private static readonly MessageParser<KBCDOBMMMBL> MMNJJHHIGGP = new MessageParser<KBCDOBMMMBL>(() => new KBCDOBMMMBL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MNDKGPGFEIH = 2;

	private static readonly FieldCodec<uint> FHCBNHAPLGH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJAABEBGPPB = new RepeatedField<uint>();

	public const int CHBIJOLAIHG = 3;

	private uint PGPJICNIKLI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBCDOBMMMBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IBMDJBHLJBM => CJAABEBGPPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public bool Equals(KBCDOBMMMBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBCDOBMMMBL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBCDOBMMMBL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBCDOBMMMBL Clone()
	{
		return new KBCDOBMMMBL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBCDOBMMMBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJAABEBGPPB.Add(FAGMGGJEEDO.CJAABEBGPPB);
			if (FAGMGGJEEDO.FPKMLNMLAIN != 0)
			{
				FPKMLNMLAIN = FAGMGGJEEDO.FPKMLNMLAIN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBCDOBMMMBL(KBCDOBMMMBL FAGMGGJEEDO)
		: this()
	{
		CJAABEBGPPB = FAGMGGJEEDO.CJAABEBGPPB.Clone();
		PGPJICNIKLI = FAGMGGJEEDO.PGPJICNIKLI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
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
}
