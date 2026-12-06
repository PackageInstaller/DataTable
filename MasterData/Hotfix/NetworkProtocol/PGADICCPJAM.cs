using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PGADICCPJAM : IMessage<PGADICCPJAM>, IMessage, IEquatable<PGADICCPJAM>, IDeepCloneable<PGADICCPJAM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PGADICCPJAM> MMNJJHHIGGP = new MessageParser<PGADICCPJAM>(() => new PGADICCPJAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CLGNNCPMCHK = 1;

	private uint DAALHBLFMMJ;

	public const int DHJJFEICMLB = 2;

	private uint JMCHBEMCMGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PGADICCPJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(57);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LHLLFKNCAND
	{
		get
		{
			return DAALHBLFMMJ;
		}
		set
		{
			DAALHBLFMMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NKHKNPCBOHL
	{
		get
		{
			return JMCHBEMCMGO;
		}
		set
		{
			JMCHBEMCMGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGADICCPJAM(PGADICCPJAM FAGMGGJEEDO)
		: this()
	{
		DAALHBLFMMJ = FAGMGGJEEDO.DAALHBLFMMJ;
		JMCHBEMCMGO = FAGMGGJEEDO.JMCHBEMCMGO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGADICCPJAM()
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
	public void MergeFrom(PGADICCPJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LHLLFKNCAND != 0)
			{
				LHLLFKNCAND = FAGMGGJEEDO.LHLLFKNCAND;
			}
			if (FAGMGGJEEDO.NKHKNPCBOHL != 0)
			{
				NKHKNPCBOHL = FAGMGGJEEDO.NKHKNPCBOHL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHLLFKNCAND != 0)
		{
			num ^= LHLLFKNCAND.GetHashCode();
		}
		if (NKHKNPCBOHL != 0)
		{
			num ^= NKHKNPCBOHL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11853u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGADICCPJAM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LHLLFKNCAND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LHLLFKNCAND);
		}
		if (NKHKNPCBOHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NKHKNPCBOHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGADICCPJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHLLFKNCAND != FAGMGGJEEDO.LHLLFKNCAND)
		{
			return false;
		}
		if (NKHKNPCBOHL != FAGMGGJEEDO.NKHKNPCBOHL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LHLLFKNCAND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NKHKNPCBOHL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LHLLFKNCAND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHLLFKNCAND);
		}
		if (NKHKNPCBOHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKHKNPCBOHL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGADICCPJAM Clone()
	{
		return new PGADICCPJAM(this);
	}
}
