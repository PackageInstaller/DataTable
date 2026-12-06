using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PELBMGMLDEN : IMessage<PELBMGMLDEN>, IMessage, IEquatable<PELBMGMLDEN>, IDeepCloneable<PELBMGMLDEN>, IBufferMessage
{
	private static readonly MessageParser<PELBMGMLDEN> MMNJJHHIGGP = new MessageParser<PELBMGMLDEN>(() => new PELBMGMLDEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BIIAHHKDHLM = 1;

	private long LBNJLHFPJAJ;

	public const int BMHLOFDJGAD = 2;

	private long ENNJPBOLDEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PELBMGMLDEN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EBCAAIGBGDI
	{
		get
		{
			return LBNJLHFPJAJ;
		}
		set
		{
			LBNJLHFPJAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ONAHILOCLMM
	{
		get
		{
			return ENNJPBOLDEB;
		}
		set
		{
			ENNJPBOLDEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PELBMGMLDEN()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (EBCAAIGBGDI != 0L)
		{
			num ^= EBCAAIGBGDI.GetHashCode();
		}
		if (ONAHILOCLMM != 0L)
		{
			num ^= ONAHILOCLMM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PELBMGMLDEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EBCAAIGBGDI != FAGMGGJEEDO.EBCAAIGBGDI)
		{
			return false;
		}
		if (ONAHILOCLMM != FAGMGGJEEDO.ONAHILOCLMM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PELBMGMLDEN(PELBMGMLDEN FAGMGGJEEDO)
		: this()
	{
		LBNJLHFPJAJ = FAGMGGJEEDO.LBNJLHFPJAJ;
		ENNJPBOLDEB = FAGMGGJEEDO.ENNJPBOLDEB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EBCAAIGBGDI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(EBCAAIGBGDI);
		}
		if (ONAHILOCLMM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(ONAHILOCLMM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				EBCAAIGBGDI = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				ONAHILOCLMM = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EBCAAIGBGDI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EBCAAIGBGDI);
		}
		if (ONAHILOCLMM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONAHILOCLMM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PELBMGMLDEN Clone()
	{
		return new PELBMGMLDEN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PELBMGMLDEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EBCAAIGBGDI != 0L)
			{
				EBCAAIGBGDI = FAGMGGJEEDO.EBCAAIGBGDI;
			}
			if (FAGMGGJEEDO.ONAHILOCLMM != 0L)
			{
				ONAHILOCLMM = FAGMGGJEEDO.ONAHILOCLMM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PELBMGMLDEN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
