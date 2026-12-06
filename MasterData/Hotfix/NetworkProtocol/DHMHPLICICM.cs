using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DHMHPLICICM : IMessage<DHMHPLICICM>, IMessage, IEquatable<DHMHPLICICM>, IDeepCloneable<DHMHPLICICM>, IBufferMessage
{
	private static readonly MessageParser<DHMHPLICICM> MMNJJHHIGGP = new MessageParser<DHMHPLICICM>(() => new DHMHPLICICM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EPJLNNDLIPB = 1;

	private int LCLHCDEEOCK;

	public const int CBGOJICLJHC = 2;

	private int HNJBACMOCLP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DHMHPLICICM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(137);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CLKDCPKDMCI
	{
		get
		{
			return LCLHCDEEOCK;
		}
		set
		{
			LCLHCDEEOCK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OAOMCBPKLMA
	{
		get
		{
			return HNJBACMOCLP;
		}
		set
		{
			HNJBACMOCLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHMHPLICICM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLKDCPKDMCI != 0)
		{
			num ^= CLKDCPKDMCI.GetHashCode();
		}
		if (OAOMCBPKLMA != 0)
		{
			num ^= OAOMCBPKLMA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DHMHPLICICM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CLKDCPKDMCI != 0)
			{
				CLKDCPKDMCI = FAGMGGJEEDO.CLKDCPKDMCI;
			}
			if (FAGMGGJEEDO.OAOMCBPKLMA != 0)
			{
				OAOMCBPKLMA = FAGMGGJEEDO.OAOMCBPKLMA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHMHPLICICM()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHMHPLICICM(DHMHPLICICM FAGMGGJEEDO)
		: this()
	{
		LCLHCDEEOCK = FAGMGGJEEDO.LCLHCDEEOCK;
		HNJBACMOCLP = FAGMGGJEEDO.HNJBACMOCLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				CLKDCPKDMCI = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				OAOMCBPKLMA = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CLKDCPKDMCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CLKDCPKDMCI);
		}
		if (OAOMCBPKLMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OAOMCBPKLMA);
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
		if (CLKDCPKDMCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(CLKDCPKDMCI);
		}
		if (OAOMCBPKLMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(OAOMCBPKLMA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHMHPLICICM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CLKDCPKDMCI != FAGMGGJEEDO.CLKDCPKDMCI)
		{
			return false;
		}
		if (OAOMCBPKLMA != FAGMGGJEEDO.OAOMCBPKLMA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHMHPLICICM Clone()
	{
		return new DHMHPLICICM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
