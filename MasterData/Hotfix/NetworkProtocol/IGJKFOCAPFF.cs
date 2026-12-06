using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IGJKFOCAPFF : IMessage<IGJKFOCAPFF>, IMessage, IEquatable<IGJKFOCAPFF>, IDeepCloneable<IGJKFOCAPFF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IGJKFOCAPFF> MMNJJHHIGGP = new MessageParser<IGJKFOCAPFF>(() => new IGJKFOCAPFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMALIOOMKEF = 1;

	private long KCGDCDJOBKN;

	public const int KAPICAJMLKM = 2;

	private bool KLJMBFNOLHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IGJKFOCAPFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(63);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JHOFKPPGHHH
	{
		get
		{
			return KCGDCDJOBKN;
		}
		set
		{
			KCGDCDJOBKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LMOMEGOILHD
	{
		get
		{
			return KLJMBFNOLHL;
		}
		set
		{
			KLJMBFNOLHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JHOFKPPGHHH != 0L)
		{
			num ^= JHOFKPPGHHH.GetHashCode();
		}
		if (LMOMEGOILHD)
		{
			num ^= LMOMEGOILHD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				JHOFKPPGHHH = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LMOMEGOILHD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IGJKFOCAPFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JHOFKPPGHHH != FAGMGGJEEDO.JHOFKPPGHHH)
		{
			return false;
		}
		if (LMOMEGOILHD != FAGMGGJEEDO.LMOMEGOILHD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JHOFKPPGHHH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(JHOFKPPGHHH);
		}
		if (LMOMEGOILHD)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LMOMEGOILHD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGJKFOCAPFF(IGJKFOCAPFF FAGMGGJEEDO)
		: this()
	{
		KCGDCDJOBKN = FAGMGGJEEDO.KCGDCDJOBKN;
		KLJMBFNOLHL = FAGMGGJEEDO.KLJMBFNOLHL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JHOFKPPGHHH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JHOFKPPGHHH);
		}
		if (LMOMEGOILHD)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 23016u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IGJKFOCAPFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JHOFKPPGHHH != 0L)
			{
				JHOFKPPGHHH = FAGMGGJEEDO.JHOFKPPGHHH;
			}
			if (FAGMGGJEEDO.LMOMEGOILHD)
			{
				LMOMEGOILHD = FAGMGGJEEDO.LMOMEGOILHD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGJKFOCAPFF()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGJKFOCAPFF Clone()
	{
		return new IGJKFOCAPFF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGJKFOCAPFF);
	}
}
