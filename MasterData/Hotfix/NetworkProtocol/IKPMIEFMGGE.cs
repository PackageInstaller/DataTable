using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IKPMIEFMGGE : IMessage<IKPMIEFMGGE>, IMessage, IEquatable<IKPMIEFMGGE>, IDeepCloneable<IKPMIEFMGGE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IKPMIEFMGGE> MMNJJHHIGGP = new MessageParser<IKPMIEFMGGE>(() => new IKPMIEFMGGE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int OCKGNFDNJHP = 2;

	private uint KMEPBMOJCCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IKPMIEFMGGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JGHOMMNALCB
	{
		get
		{
			return KMEPBMOJCCM;
		}
		set
		{
			KMEPBMOJCCM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IKPMIEFMGGE Clone()
	{
		return new IKPMIEFMGGE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IKPMIEFMGGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
			{
				LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
			}
			if (FAGMGGJEEDO.JGHOMMNALCB != 0)
			{
				JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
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
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IKPMIEFMGGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IKPMIEFMGGE()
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
	public IKPMIEFMGGE(IKPMIEFMGGE FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKPMIEFMGGE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10510u;
	}
}
