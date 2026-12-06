using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDFLHOFPBJF : IMessage<CDFLHOFPBJF>, IMessage, IEquatable<CDFLHOFPBJF>, IDeepCloneable<CDFLHOFPBJF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDFLHOFPBJF> MMNJJHHIGGP = new MessageParser<CDFLHOFPBJF>(() => new CDFLHOFPBJF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int JBGKKPDGHEM = 2;

	private uint IMBJODHMOLM;

	public const int IIDBLDBMEEM = 3;

	private uint LHIDBIMHKKG;

	public const int CCJPFJHGIPN = 4;

	private uint DCCMLMCMKNJ;

	public const int HFIEAIKLAMB = 5;

	private KGKLCFEOLPC DAAOLFLNCPN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CDFLHOFPBJF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(125);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IEINABLLBPF
	{
		get
		{
			return IMBJODHMOLM;
		}
		set
		{
			IMBJODHMOLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJFHKMNPENK
	{
		get
		{
			return LHIDBIMHKKG;
		}
		set
		{
			LHIDBIMHKKG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MEBBNMMEAHD
	{
		get
		{
			return DCCMLMCMKNJ;
		}
		set
		{
			DCCMLMCMKNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGKLCFEOLPC LDMCHAKJPCC
	{
		get
		{
			return DAAOLFLNCPN;
		}
		set
		{
			DAAOLFLNCPN = value;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (IEINABLLBPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEINABLLBPF);
		}
		if (OJFHKMNPENK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OJFHKMNPENK);
		}
		if (MEBBNMMEAHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MEBBNMMEAHD);
		}
		if (LDMCHAKJPCC != KGKLCFEOLPC.ReasonNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)LDMCHAKJPCC);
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
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (IEINABLLBPF != 0)
		{
			num ^= IEINABLLBPF.GetHashCode();
		}
		if (OJFHKMNPENK != 0)
		{
			num ^= OJFHKMNPENK.GetHashCode();
		}
		if (MEBBNMMEAHD != 0)
		{
			num ^= MEBBNMMEAHD.GetHashCode();
		}
		if (LDMCHAKJPCC != KGKLCFEOLPC.ReasonNone)
		{
			num ^= LDMCHAKJPCC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CDFLHOFPBJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.IEINABLLBPF != 0)
			{
				IEINABLLBPF = FAGMGGJEEDO.IEINABLLBPF;
			}
			if (FAGMGGJEEDO.OJFHKMNPENK != 0)
			{
				OJFHKMNPENK = FAGMGGJEEDO.OJFHKMNPENK;
			}
			if (FAGMGGJEEDO.MEBBNMMEAHD != 0)
			{
				MEBBNMMEAHD = FAGMGGJEEDO.MEBBNMMEAHD;
			}
			if (FAGMGGJEEDO.LDMCHAKJPCC != KGKLCFEOLPC.ReasonNone)
			{
				LDMCHAKJPCC = FAGMGGJEEDO.LDMCHAKJPCC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDFLHOFPBJF(CDFLHOFPBJF FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		IMBJODHMOLM = FAGMGGJEEDO.IMBJODHMOLM;
		LHIDBIMHKKG = FAGMGGJEEDO.LHIDBIMHKKG;
		DCCMLMCMKNJ = FAGMGGJEEDO.DCCMLMCMKNJ;
		DAAOLFLNCPN = FAGMGGJEEDO.DAAOLFLNCPN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (IEINABLLBPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEINABLLBPF);
		}
		if (OJFHKMNPENK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHKMNPENK);
		}
		if (MEBBNMMEAHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEBBNMMEAHD);
		}
		if (LDMCHAKJPCC != KGKLCFEOLPC.ReasonNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LDMCHAKJPCC);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IEINABLLBPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OJFHKMNPENK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MEBBNMMEAHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDMCHAKJPCC = (KGKLCFEOLPC)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDFLHOFPBJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (IEINABLLBPF != FAGMGGJEEDO.IEINABLLBPF)
		{
			return false;
		}
		if (OJFHKMNPENK != FAGMGGJEEDO.OJFHKMNPENK)
		{
			return false;
		}
		if (MEBBNMMEAHD != FAGMGGJEEDO.MEBBNMMEAHD)
		{
			return false;
		}
		if (LDMCHAKJPCC != FAGMGGJEEDO.LDMCHAKJPCC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDFLHOFPBJF()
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

	public uint KGGCAEPMFHB()
	{
		return 12597u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDFLHOFPBJF Clone()
	{
		return new CDFLHOFPBJF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDFLHOFPBJF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
