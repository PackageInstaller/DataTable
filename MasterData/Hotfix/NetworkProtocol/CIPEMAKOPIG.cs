using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CIPEMAKOPIG : IMessage<CIPEMAKOPIG>, IMessage, IEquatable<CIPEMAKOPIG>, IDeepCloneable<CIPEMAKOPIG>, IBufferMessage
{
	private static readonly MessageParser<CIPEMAKOPIG> MMNJJHHIGGP = new MessageParser<CIPEMAKOPIG>(() => new CIPEMAKOPIG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHJKECKCPCP = 1;

	private uint IEEGLALKCEP;

	public const int LGANJMLFDEG = 2;

	private LIKMMHPDKPJ NHFHMNNECCP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CIPEMAKOPIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EIBILALLMAF
	{
		get
		{
			return IEEGLALKCEP;
		}
		set
		{
			IEEGLALKCEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIKMMHPDKPJ EEBDPKHMIID
	{
		get
		{
			return NHFHMNNECCP;
		}
		set
		{
			NHFHMNNECCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPEMAKOPIG Clone()
	{
		return new CIPEMAKOPIG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIPEMAKOPIG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		if (NHFHMNNECCP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEBDPKHMIID);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
	public bool Equals(CIPEMAKOPIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
		{
			return false;
		}
		if (!object.Equals(EEBDPKHMIID, FAGMGGJEEDO.EEBDPKHMIID))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
		if (NHFHMNNECCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EEBDPKHMIID);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
		}
		if (NHFHMNNECCP != null)
		{
			num ^= EEBDPKHMIID.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CIPEMAKOPIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EIBILALLMAF != 0)
		{
			EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
		}
		if (FAGMGGJEEDO.NHFHMNNECCP != null)
		{
			if (NHFHMNNECCP == null)
			{
				EEBDPKHMIID = new LIKMMHPDKPJ();
			}
			EEBDPKHMIID.MergeFrom(FAGMGGJEEDO.EEBDPKHMIID);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NHFHMNNECCP == null)
				{
					EEBDPKHMIID = new LIKMMHPDKPJ();
				}
				NJLELAOLJLP.ReadMessage(EEBDPKHMIID);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPEMAKOPIG(CIPEMAKOPIG FAGMGGJEEDO)
		: this()
	{
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
		NHFHMNNECCP = ((FAGMGGJEEDO.NHFHMNNECCP != null) ? FAGMGGJEEDO.NHFHMNNECCP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPEMAKOPIG()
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
}
