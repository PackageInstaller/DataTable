using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class HDHLMJOKIEC : IMessage<HDHLMJOKIEC>, IMessage, IEquatable<HDHLMJOKIEC>, IDeepCloneable<HDHLMJOKIEC>, IBufferMessage
{
	private static readonly MessageParser<HDHLMJOKIEC> MMNJJHHIGGP = new MessageParser<HDHLMJOKIEC>(() => new HDHLMJOKIEC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EJOKPOGLHOE = 1;

	private long AKEIIHNAOKB;

	public const int KKEEIGJCBMI = 2;

	private uint LPMKEEIHOHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HDHLMJOKIEC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CINGKCFMPDI
	{
		get
		{
			return AKEIIHNAOKB;
		}
		set
		{
			AKEIIHNAOKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EHIFCCLICLL
	{
		get
		{
			return LPMKEEIHOHE;
		}
		set
		{
			LPMKEEIHOHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CINGKCFMPDI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(CINGKCFMPDI);
		}
		if (EHIFCCLICLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EHIFCCLICLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CINGKCFMPDI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CINGKCFMPDI);
		}
		if (EHIFCCLICLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EHIFCCLICLL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HDHLMJOKIEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
		{
			return false;
		}
		if (EHIFCCLICLL != FAGMGGJEEDO.EHIFCCLICLL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDHLMJOKIEC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDHLMJOKIEC Clone()
	{
		return new HDHLMJOKIEC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDHLMJOKIEC()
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
				CINGKCFMPDI = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				EHIFCCLICLL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HDHLMJOKIEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
			{
				CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
			}
			if (FAGMGGJEEDO.EHIFCCLICLL != 0)
			{
				EHIFCCLICLL = FAGMGGJEEDO.EHIFCCLICLL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CINGKCFMPDI != 0L)
		{
			num ^= CINGKCFMPDI.GetHashCode();
		}
		if (EHIFCCLICLL != 0)
		{
			num ^= EHIFCCLICLL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDHLMJOKIEC(HDHLMJOKIEC FAGMGGJEEDO)
		: this()
	{
		AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
		LPMKEEIHOHE = FAGMGGJEEDO.LPMKEEIHOHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
