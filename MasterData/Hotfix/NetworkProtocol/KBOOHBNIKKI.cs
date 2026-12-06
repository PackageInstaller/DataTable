using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KBOOHBNIKKI : IMessage<KBOOHBNIKKI>, IMessage, IEquatable<KBOOHBNIKKI>, IDeepCloneable<KBOOHBNIKKI>, IBufferMessage
{
	private static readonly MessageParser<KBOOHBNIKKI> MMNJJHHIGGP = new MessageParser<KBOOHBNIKKI>(() => new KBOOHBNIKKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BFMIPOMKCLA = 1;

	private uint IHFMBNPIHDE;

	public const int IPGGBBAHLNJ = 2;

	private uint NKNBPFOENHO;

	public const int AAFLMJLEHCK = 3;

	private DJJHFPLCIKC OPNNHCGJNBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBOOHBNIKKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKFKOBINOAF
	{
		get
		{
			return NKNBPFOENHO;
		}
		set
		{
			NKNBPFOENHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJJHFPLCIKC DPDJOFEMJFE
	{
		get
		{
			return OPNNHCGJNBJ;
		}
		set
		{
			OPNNHCGJNBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBOOHBNIKKI);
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
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IKFKOBINOAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DPDJOFEMJFE = (DJJHFPLCIKC)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBOOHBNIKKI()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (IKFKOBINOAF != 0)
		{
			num ^= IKFKOBINOAF.GetHashCode();
		}
		if (DPDJOFEMJFE != DJJHFPLCIKC.BehaviorNone)
		{
			num ^= DPDJOFEMJFE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (IKFKOBINOAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IKFKOBINOAF);
		}
		if (DPDJOFEMJFE != DJJHFPLCIKC.BehaviorNone)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)DPDJOFEMJFE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBOOHBNIKKI(KBOOHBNIKKI FAGMGGJEEDO)
		: this()
	{
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		NKNBPFOENHO = FAGMGGJEEDO.NKNBPFOENHO;
		OPNNHCGJNBJ = FAGMGGJEEDO.OPNNHCGJNBJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBOOHBNIKKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.IKFKOBINOAF != 0)
			{
				IKFKOBINOAF = FAGMGGJEEDO.IKFKOBINOAF;
			}
			if (FAGMGGJEEDO.DPDJOFEMJFE != DJJHFPLCIKC.BehaviorNone)
			{
				DPDJOFEMJFE = FAGMGGJEEDO.DPDJOFEMJFE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBOOHBNIKKI Clone()
	{
		return new KBOOHBNIKKI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KBOOHBNIKKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (IKFKOBINOAF != FAGMGGJEEDO.IKFKOBINOAF)
		{
			return false;
		}
		if (DPDJOFEMJFE != FAGMGGJEEDO.DPDJOFEMJFE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (IKFKOBINOAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFKOBINOAF);
		}
		if (DPDJOFEMJFE != DJJHFPLCIKC.BehaviorNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DPDJOFEMJFE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
