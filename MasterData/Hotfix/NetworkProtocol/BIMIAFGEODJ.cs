using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BIMIAFGEODJ : IMessage<BIMIAFGEODJ>, IMessage, IEquatable<BIMIAFGEODJ>, IDeepCloneable<BIMIAFGEODJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BIMIAFGEODJ> MMNJJHHIGGP = new MessageParser<BIMIAFGEODJ>(() => new BIMIAFGEODJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPHCOBDMOOP = 1;

	private bool AHOHMFHIGFO;

	public const int HCLOOIFOJMF = 2;

	private EIMLCDNCGCF IIEGEGGLEOC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BIMIAFGEODJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassCommonReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ACDKMMOCBED
	{
		get
		{
			return AHOHMFHIGFO;
		}
		set
		{
			AHOHMFHIGFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIMLCDNCGCF MMCNOFGHDEP
	{
		get
		{
			return IIEGEGGLEOC;
		}
		set
		{
			IIEGEGGLEOC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BIMIAFGEODJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACDKMMOCBED != FAGMGGJEEDO.ACDKMMOCBED)
		{
			return false;
		}
		if (!object.Equals(MMCNOFGHDEP, FAGMGGJEEDO.MMCNOFGHDEP))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIMIAFGEODJ()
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
	public BIMIAFGEODJ(BIMIAFGEODJ FAGMGGJEEDO)
		: this()
	{
		AHOHMFHIGFO = FAGMGGJEEDO.AHOHMFHIGFO;
		IIEGEGGLEOC = ((FAGMGGJEEDO.IIEGEGGLEOC != null) ? FAGMGGJEEDO.IIEGEGGLEOC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACDKMMOCBED)
		{
			num ^= ACDKMMOCBED.GetHashCode();
		}
		if (IIEGEGGLEOC != null)
		{
			num ^= MMCNOFGHDEP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIMIAFGEODJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12357u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ACDKMMOCBED)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(ACDKMMOCBED);
		}
		if (IIEGEGGLEOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MMCNOFGHDEP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ACDKMMOCBED)
		{
			num += 2;
		}
		if (IIEGEGGLEOC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMCNOFGHDEP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(BIMIAFGEODJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ACDKMMOCBED)
		{
			ACDKMMOCBED = FAGMGGJEEDO.ACDKMMOCBED;
		}
		if (FAGMGGJEEDO.IIEGEGGLEOC != null)
		{
			if (IIEGEGGLEOC == null)
			{
				MMCNOFGHDEP = new EIMLCDNCGCF();
			}
			MMCNOFGHDEP.MergeFrom(FAGMGGJEEDO.MMCNOFGHDEP);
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
				ACDKMMOCBED = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				if (IIEGEGGLEOC == null)
				{
					MMCNOFGHDEP = new EIMLCDNCGCF();
				}
				NJLELAOLJLP.ReadMessage(MMCNOFGHDEP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIMIAFGEODJ Clone()
	{
		return new BIMIAFGEODJ(this);
	}
}
