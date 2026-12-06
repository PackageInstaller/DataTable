using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIHMOGFKEDC : IMessage<NIHMOGFKEDC>, IMessage, IEquatable<NIHMOGFKEDC>, IDeepCloneable<NIHMOGFKEDC>, IBufferMessage
{
	private static readonly MessageParser<NIHMOGFKEDC> MMNJJHHIGGP = new MessageParser<NIHMOGFKEDC>(() => new NIHMOGFKEDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OOFANHEJCGI = 1;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PDOCGOHHHFK;

	public const int ENEPLLHODIB = 2;

	private DHBLIJOFKJI NBNBKLJFLCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NIHMOGFKEDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP NOHIKMGOGFI
	{
		get
		{
			return PDOCGOHHHFK;
		}
		set
		{
			PDOCGOHHHFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHBLIJOFKJI IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIHMOGFKEDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NOHIKMGOGFI != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
			{
				NOHIKMGOGFI = FAGMGGJEEDO.NOHIKMGOGFI;
			}
			if (FAGMGGJEEDO.IIBBFIKLKGA != DHBLIJOFKJI.CounterSystemNone)
			{
				IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIHMOGFKEDC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NOHIKMGOGFI != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NOHIKMGOGFI);
		}
		if (IIBBFIKLKGA != DHBLIJOFKJI.CounterSystemNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IIBBFIKLKGA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				NOHIKMGOGFI = (JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				IIBBFIKLKGA = (DHBLIJOFKJI)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NOHIKMGOGFI != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num ^= NOHIKMGOGFI.GetHashCode();
		}
		if (IIBBFIKLKGA != DHBLIJOFKJI.CounterSystemNone)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NOHIKMGOGFI != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NOHIKMGOGFI);
		}
		if (IIBBFIKLKGA != DHBLIJOFKJI.CounterSystemNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)IIBBFIKLKGA);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIHMOGFKEDC()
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
	public NIHMOGFKEDC(NIHMOGFKEDC FAGMGGJEEDO)
		: this()
	{
		PDOCGOHHHFK = FAGMGGJEEDO.PDOCGOHHHFK;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIHMOGFKEDC Clone()
	{
		return new NIHMOGFKEDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIHMOGFKEDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NOHIKMGOGFI != FAGMGGJEEDO.NOHIKMGOGFI)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
