using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CFNIAJOAJFP : IMessage<CFNIAJOAJFP>, IMessage, IEquatable<CFNIAJOAJFP>, IDeepCloneable<CFNIAJOAJFP>, IBufferMessage
{
	private static readonly MessageParser<CFNIAJOAJFP> MMNJJHHIGGP = new MessageParser<CFNIAJOAJFP>(() => new CFNIAJOAJFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 1;

	private uint NFDGNFMNNOJ;

	public const int BIJDCLCHLFE = 2;

	private bool EHFLFCEADNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CFNIAJOAJFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(39);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPMEMDJCHND
	{
		get
		{
			return NFDGNFMNNOJ;
		}
		set
		{
			NFDGNFMNNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AKDLELACIFF
	{
		get
		{
			return EHFLFCEADNA;
		}
		set
		{
			EHFLFCEADNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		if (AKDLELACIFF)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(AKDLELACIFF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CFNIAJOAJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPMEMDJCHND != 0)
			{
				LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
			}
			if (FAGMGGJEEDO.AKDLELACIFF)
			{
				AKDLELACIFF = FAGMGGJEEDO.AKDLELACIFF;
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
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AKDLELACIFF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		if (AKDLELACIFF)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFNIAJOAJFP(CFNIAJOAJFP FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		EHFLFCEADNA = FAGMGGJEEDO.EHFLFCEADNA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CFNIAJOAJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPMEMDJCHND != FAGMGGJEEDO.LPMEMDJCHND)
		{
			return false;
		}
		if (AKDLELACIFF != FAGMGGJEEDO.AKDLELACIFF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFNIAJOAJFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFNIAJOAJFP()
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
		if (LPMEMDJCHND != 0)
		{
			num ^= LPMEMDJCHND.GetHashCode();
		}
		if (AKDLELACIFF)
		{
			num ^= AKDLELACIFF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFNIAJOAJFP Clone()
	{
		return new CFNIAJOAJFP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
