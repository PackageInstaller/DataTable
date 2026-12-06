using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JLJHBMJBKLF : IMessage<JLJHBMJBKLF>, IMessage, IEquatable<JLJHBMJBKLF>, IDeepCloneable<JLJHBMJBKLF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JLJHBMJBKLF> MMNJJHHIGGP = new MessageParser<JLJHBMJBKLF>(() => new JLJHBMJBKLF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NIIOBNFNKDG = 1;

	private uint AFPDBDHJLAM;

	public const int BKDDHIGFEBG = 2;

	private uint EDJOCLHBHHO;

	public const int LAENDGNHFLF = 3;

	private uint OKFBOJMBFAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JLJHBMJBKLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJKGJBFGLDC
	{
		get
		{
			return AFPDBDHJLAM;
		}
		set
		{
			AFPDBDHJLAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint NIDMGIMJIJA
	{
		get
		{
			return EDJOCLHBHHO;
		}
		set
		{
			EDJOCLHBHHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LHBPLGPANEM
	{
		get
		{
			return OKFBOJMBFAA;
		}
		set
		{
			OKFBOJMBFAA = value;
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
	public void MergeFrom(JLJHBMJBKLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJKGJBFGLDC != 0)
			{
				BJKGJBFGLDC = FAGMGGJEEDO.BJKGJBFGLDC;
			}
			if (FAGMGGJEEDO.NIDMGIMJIJA != 0)
			{
				NIDMGIMJIJA = FAGMGGJEEDO.NIDMGIMJIJA;
			}
			if (FAGMGGJEEDO.LHBPLGPANEM != 0)
			{
				LHBPLGPANEM = FAGMGGJEEDO.LHBPLGPANEM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10903u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLJHBMJBKLF(JLJHBMJBKLF FAGMGGJEEDO)
		: this()
	{
		AFPDBDHJLAM = FAGMGGJEEDO.AFPDBDHJLAM;
		EDJOCLHBHHO = FAGMGGJEEDO.EDJOCLHBHHO;
		OKFBOJMBFAA = FAGMGGJEEDO.OKFBOJMBFAA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJKGJBFGLDC != 0)
		{
			num ^= BJKGJBFGLDC.GetHashCode();
		}
		if (NIDMGIMJIJA != 0)
		{
			num ^= NIDMGIMJIJA.GetHashCode();
		}
		if (LHBPLGPANEM != 0)
		{
			num ^= LHBPLGPANEM.GetHashCode();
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
				BJKGJBFGLDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIDMGIMJIJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LHBPLGPANEM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLJHBMJBKLF Clone()
	{
		return new JLJHBMJBKLF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJKGJBFGLDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJKGJBFGLDC);
		}
		if (NIDMGIMJIJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIDMGIMJIJA);
		}
		if (LHBPLGPANEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHBPLGPANEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLJHBMJBKLF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJKGJBFGLDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJKGJBFGLDC);
		}
		if (NIDMGIMJIJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIDMGIMJIJA);
		}
		if (LHBPLGPANEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHBPLGPANEM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLJHBMJBKLF()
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
	public bool Equals(JLJHBMJBKLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJKGJBFGLDC != FAGMGGJEEDO.BJKGJBFGLDC)
		{
			return false;
		}
		if (NIDMGIMJIJA != FAGMGGJEEDO.NIDMGIMJIJA)
		{
			return false;
		}
		if (LHBPLGPANEM != FAGMGGJEEDO.LHBPLGPANEM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
