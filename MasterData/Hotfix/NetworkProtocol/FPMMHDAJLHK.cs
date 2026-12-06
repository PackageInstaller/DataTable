using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FPMMHDAJLHK : IMessage<FPMMHDAJLHK>, IMessage, IEquatable<FPMMHDAJLHK>, IDeepCloneable<FPMMHDAJLHK>, IBufferMessage
{
	private static readonly MessageParser<FPMMHDAJLHK> MMNJJHHIGGP = new MessageParser<FPMMHDAJLHK>(() => new FPMMHDAJLHK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNENMFMJNNK = 1;

	private uint APOHEGKELKJ;

	public const int EBPKCGOHPKD = 2;

	private uint ADIGBNCLOPB;

	public const int CNFMCPKGINF = 3;

	private uint OBIJAFOEILH;

	public const int KFFMBDJNKKP = 4;

	private uint EACCAJKCJAG;

	public const int PHCMBCPPIJG = 5;

	private uint LPKFOMNDBBG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPMMHDAJLHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OPNBNFOEEFP
	{
		get
		{
			return APOHEGKELKJ;
		}
		set
		{
			APOHEGKELKJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEPCGPHBDFO
	{
		get
		{
			return OBIJAFOEILH;
		}
		set
		{
			OBIJAFOEILH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CJIHPJMMHCB
	{
		get
		{
			return LPKFOMNDBBG;
		}
		set
		{
			LPKFOMNDBBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OPNBNFOEEFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OPNBNFOEEFP);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (CJIHPJMMHCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CJIHPJMMHCB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				OPNBNFOEEFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CJIHPJMMHCB = NJLELAOLJLP.ReadUInt32();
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
	public FPMMHDAJLHK(FPMMHDAJLHK FAGMGGJEEDO)
		: this()
	{
		APOHEGKELKJ = FAGMGGJEEDO.APOHEGKELKJ;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		LPKFOMNDBBG = FAGMGGJEEDO.LPKFOMNDBBG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPMMHDAJLHK Clone()
	{
		return new FPMMHDAJLHK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPMMHDAJLHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OPNBNFOEEFP != FAGMGGJEEDO.OPNBNFOEEFP)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (CJIHPJMMHCB != FAGMGGJEEDO.CJIHPJMMHCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPMMHDAJLHK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OPNBNFOEEFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPNBNFOEEFP);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (CJIHPJMMHCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJIHPJMMHCB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FPMMHDAJLHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OPNBNFOEEFP != 0)
			{
				OPNBNFOEEFP = FAGMGGJEEDO.OPNBNFOEEFP;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
			{
				NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.CJIHPJMMHCB != 0)
			{
				CJIHPJMMHCB = FAGMGGJEEDO.CJIHPJMMHCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OPNBNFOEEFP != 0)
		{
			num ^= OPNBNFOEEFP.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (CJIHPJMMHCB != 0)
		{
			num ^= CJIHPJMMHCB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPMMHDAJLHK()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
