using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BHPCCJJIJFK : IMessage<BHPCCJJIJFK>, IMessage, IEquatable<BHPCCJJIJFK>, IDeepCloneable<BHPCCJJIJFK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BHPCCJJIJFK> MMNJJHHIGGP = new MessageParser<BHPCCJJIJFK>(() => new BHPCCJJIJFK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int APIBCBIAAGK = 2;

	private uint FGFGGBCJABB;

	public const int LJGGHNHHPIM = 3;

	private uint HJEGDGOMLNL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHPCCJJIJFK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DIBGGMDKABI
	{
		get
		{
			return FGFGGBCJABB;
		}
		set
		{
			FGFGGBCJABB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKCIGCHBGCD
	{
		get
		{
			return HJEGDGOMLNL;
		}
		set
		{
			HJEGDGOMLNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHPCCJJIJFK(BHPCCJJIJFK FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB;
		HJEGDGOMLNL = FAGMGGJEEDO.HJEGDGOMLNL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BHPCCJJIJFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (DIBGGMDKABI != FAGMGGJEEDO.DIBGGMDKABI)
		{
			return false;
		}
		if (GKCIGCHBGCD != FAGMGGJEEDO.GKCIGCHBGCD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHPCCJJIJFK Clone()
	{
		return new BHPCCJJIJFK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (DIBGGMDKABI != 0)
		{
			num ^= DIBGGMDKABI.GetHashCode();
		}
		if (GKCIGCHBGCD != 0)
		{
			num ^= GKCIGCHBGCD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DIBGGMDKABI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GKCIGCHBGCD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22078u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHPCCJJIJFK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHPCCJJIJFK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (DIBGGMDKABI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DIBGGMDKABI);
		}
		if (GKCIGCHBGCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GKCIGCHBGCD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (DIBGGMDKABI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIBGGMDKABI);
		}
		if (GKCIGCHBGCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCIGCHBGCD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BHPCCJJIJFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.DIBGGMDKABI != 0)
			{
				DIBGGMDKABI = FAGMGGJEEDO.DIBGGMDKABI;
			}
			if (FAGMGGJEEDO.GKCIGCHBGCD != 0)
			{
				GKCIGCHBGCD = FAGMGGJEEDO.GKCIGCHBGCD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
