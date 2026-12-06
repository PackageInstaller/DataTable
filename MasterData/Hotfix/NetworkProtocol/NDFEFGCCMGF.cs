using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NDFEFGCCMGF : IMessage<NDFEFGCCMGF>, IMessage, IEquatable<NDFEFGCCMGF>, IDeepCloneable<NDFEFGCCMGF>, IBufferMessage
{
	private static readonly MessageParser<NDFEFGCCMGF> MMNJJHHIGGP = new MessageParser<NDFEFGCCMGF>(() => new NDFEFGCCMGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HOKBCGJMFMC = 1;

	private uint FDEDHAHMGNB;

	public const int NFLKMCACCLK = 2;

	private uint FDEFIHDMAPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NDFEFGCCMGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDCAAELMKBE
	{
		get
		{
			return FDEDHAHMGNB;
		}
		set
		{
			FDEDHAHMGNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAPPEHLAOFG
	{
		get
		{
			return FDEFIHDMAPD;
		}
		set
		{
			FDEFIHDMAPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDFEFGCCMGF(NDFEFGCCMGF FAGMGGJEEDO)
		: this()
	{
		FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
		FDEFIHDMAPD = FAGMGGJEEDO.FDEFIHDMAPD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GDCAAELMKBE != 0)
		{
			num ^= GDCAAELMKBE.GetHashCode();
		}
		if (KAPPEHLAOFG != 0)
		{
			num ^= KAPPEHLAOFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDFEFGCCMGF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDFEFGCCMGF()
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
				GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KAPPEHLAOFG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GDCAAELMKBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KAPPEHLAOFG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDFEFGCCMGF Clone()
	{
		return new NDFEFGCCMGF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NDFEFGCCMGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GDCAAELMKBE != 0)
			{
				GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
			}
			if (FAGMGGJEEDO.KAPPEHLAOFG != 0)
			{
				KAPPEHLAOFG = FAGMGGJEEDO.KAPPEHLAOFG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NDFEFGCCMGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GDCAAELMKBE != FAGMGGJEEDO.GDCAAELMKBE)
		{
			return false;
		}
		if (KAPPEHLAOFG != FAGMGGJEEDO.KAPPEHLAOFG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GDCAAELMKBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAPPEHLAOFG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
