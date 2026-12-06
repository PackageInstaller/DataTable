using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JPAKDNKGIEE : IMessage<JPAKDNKGIEE>, IMessage, IEquatable<JPAKDNKGIEE>, IDeepCloneable<JPAKDNKGIEE>, IBufferMessage
{
	private static readonly MessageParser<JPAKDNKGIEE> MMNJJHHIGGP = new MessageParser<JPAKDNKGIEE>(() => new JPAKDNKGIEE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDMOKIKPGGK = 1;

	private uint KPJGKHJOJKB;

	public const int ECLKOGFOPII = 2;

	private uint HFKKKJOOMBP;

	public const int IKCFCKHHLFH = 3;

	private uint KOBPMDMLEJO;

	public const int GMFPOEBMEOP = 4;

	private int LHPGKOOHJLE;

	public const int LKMBKAAOIPK = 5;

	private int ONMEJPHDOOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPAKDNKGIEE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JCGILBILHAN
	{
		get
		{
			return KPJGKHJOJKB;
		}
		set
		{
			KPJGKHJOJKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NMNILIOKKFP
	{
		get
		{
			return KOBPMDMLEJO;
		}
		set
		{
			KOBPMDMLEJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NCOHKANKFLD
	{
		get
		{
			return LHPGKOOHJLE;
		}
		set
		{
			LHPGKOOHJLE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OOJBHIDABJL
	{
		get
		{
			return ONMEJPHDOOE;
		}
		set
		{
			ONMEJPHDOOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPAKDNKGIEE(JPAKDNKGIEE FAGMGGJEEDO)
		: this()
	{
		KPJGKHJOJKB = FAGMGGJEEDO.KPJGKHJOJKB;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KOBPMDMLEJO = FAGMGGJEEDO.KOBPMDMLEJO;
		LHPGKOOHJLE = FAGMGGJEEDO.LHPGKOOHJLE;
		ONMEJPHDOOE = FAGMGGJEEDO.ONMEJPHDOOE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				JCGILBILHAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NMNILIOKKFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NCOHKANKFLD = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				OOJBHIDABJL = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPAKDNKGIEE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPAKDNKGIEE()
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
	public void MergeFrom(JPAKDNKGIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JCGILBILHAN != 0)
			{
				JCGILBILHAN = FAGMGGJEEDO.JCGILBILHAN;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.NMNILIOKKFP != 0)
			{
				NMNILIOKKFP = FAGMGGJEEDO.NMNILIOKKFP;
			}
			if (FAGMGGJEEDO.NCOHKANKFLD != 0)
			{
				NCOHKANKFLD = FAGMGGJEEDO.NCOHKANKFLD;
			}
			if (FAGMGGJEEDO.OOJBHIDABJL != 0)
			{
				OOJBHIDABJL = FAGMGGJEEDO.OOJBHIDABJL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPAKDNKGIEE Clone()
	{
		return new JPAKDNKGIEE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JPAKDNKGIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JCGILBILHAN != FAGMGGJEEDO.JCGILBILHAN)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (NMNILIOKKFP != FAGMGGJEEDO.NMNILIOKKFP)
		{
			return false;
		}
		if (NCOHKANKFLD != FAGMGGJEEDO.NCOHKANKFLD)
		{
			return false;
		}
		if (OOJBHIDABJL != FAGMGGJEEDO.OOJBHIDABJL)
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
		if (JCGILBILHAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCGILBILHAN);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNILIOKKFP);
		}
		if (NCOHKANKFLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOJBHIDABJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JCGILBILHAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JCGILBILHAN);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NMNILIOKKFP);
		}
		if (NCOHKANKFLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OOJBHIDABJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JCGILBILHAN != 0)
		{
			num ^= JCGILBILHAN.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (NMNILIOKKFP != 0)
		{
			num ^= NMNILIOKKFP.GetHashCode();
		}
		if (NCOHKANKFLD != 0)
		{
			num ^= NCOHKANKFLD.GetHashCode();
		}
		if (OOJBHIDABJL != 0)
		{
			num ^= OOJBHIDABJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
