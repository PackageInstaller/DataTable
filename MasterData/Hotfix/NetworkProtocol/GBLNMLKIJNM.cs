using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GBLNMLKIJNM : IMessage<GBLNMLKIJNM>, IMessage, IEquatable<GBLNMLKIJNM>, IDeepCloneable<GBLNMLKIJNM>, IBufferMessage
{
	private static readonly MessageParser<GBLNMLKIJNM> MMNJJHHIGGP = new MessageParser<GBLNMLKIJNM>(() => new GBLNMLKIJNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGNKFKDFDPH = 1;

	private uint GENBBJFNFBB;

	public const int HJHIJILHNFN = 2;

	private uint AIMIHNNHLFO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GBLNMLKIJNM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(134);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JGPLGBKCKNN
	{
		get
		{
			return GENBBJFNFBB;
		}
		set
		{
			GENBBJFNFBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KHBGNGJAHKM
	{
		get
		{
			return AIMIHNNHLFO;
		}
		set
		{
			AIMIHNNHLFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GBLNMLKIJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JGPLGBKCKNN != 0)
			{
				JGPLGBKCKNN = FAGMGGJEEDO.JGPLGBKCKNN;
			}
			if (FAGMGGJEEDO.KHBGNGJAHKM != 0)
			{
				KHBGNGJAHKM = FAGMGGJEEDO.KHBGNGJAHKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBLNMLKIJNM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLNMLKIJNM(GBLNMLKIJNM FAGMGGJEEDO)
		: this()
	{
		GENBBJFNFBB = FAGMGGJEEDO.GENBBJFNFBB;
		AIMIHNNHLFO = FAGMGGJEEDO.AIMIHNNHLFO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JGPLGBKCKNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JGPLGBKCKNN);
		}
		if (KHBGNGJAHKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KHBGNGJAHKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GBLNMLKIJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JGPLGBKCKNN != FAGMGGJEEDO.JGPLGBKCKNN)
		{
			return false;
		}
		if (KHBGNGJAHKM != FAGMGGJEEDO.KHBGNGJAHKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLNMLKIJNM()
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
	public GBLNMLKIJNM Clone()
	{
		return new GBLNMLKIJNM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JGPLGBKCKNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGPLGBKCKNN);
		}
		if (KHBGNGJAHKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHBGNGJAHKM);
		}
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
		if (JGPLGBKCKNN != 0)
		{
			num ^= JGPLGBKCKNN.GetHashCode();
		}
		if (KHBGNGJAHKM != 0)
		{
			num ^= KHBGNGJAHKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 8u:
				JGPLGBKCKNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KHBGNGJAHKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
