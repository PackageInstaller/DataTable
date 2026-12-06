using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFOODPKBKHJ : IMessage<PFOODPKBKHJ>, IMessage, IEquatable<PFOODPKBKHJ>, IDeepCloneable<PFOODPKBKHJ>, IBufferMessage
{
	private static readonly MessageParser<PFOODPKBKHJ> MMNJJHHIGGP = new MessageParser<PFOODPKBKHJ>(() => new PFOODPKBKHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OFCOGNPEPMF = 1;

	private uint JFGEKBPGCAK;

	public const int DABEDHGDNLI = 2;

	private uint OOLODOPGGHB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFOODPKBKHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EPHELABCOPK
	{
		get
		{
			return JFGEKBPGCAK;
		}
		set
		{
			JFGEKBPGCAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HNFBKIMKEEJ
	{
		get
		{
			return OOLODOPGGHB;
		}
		set
		{
			OOLODOPGGHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFOODPKBKHJ);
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
				EPHELABCOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HNFBKIMKEEJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFOODPKBKHJ()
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
	public bool Equals(PFOODPKBKHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EPHELABCOPK != FAGMGGJEEDO.EPHELABCOPK)
		{
			return false;
		}
		if (HNFBKIMKEEJ != FAGMGGJEEDO.HNFBKIMKEEJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EPHELABCOPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPHELABCOPK);
		}
		if (HNFBKIMKEEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNFBKIMKEEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EPHELABCOPK != 0)
		{
			num ^= EPHELABCOPK.GetHashCode();
		}
		if (HNFBKIMKEEJ != 0)
		{
			num ^= HNFBKIMKEEJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFOODPKBKHJ Clone()
	{
		return new PFOODPKBKHJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EPHELABCOPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EPHELABCOPK);
		}
		if (HNFBKIMKEEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HNFBKIMKEEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PFOODPKBKHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EPHELABCOPK != 0)
			{
				EPHELABCOPK = FAGMGGJEEDO.EPHELABCOPK;
			}
			if (FAGMGGJEEDO.HNFBKIMKEEJ != 0)
			{
				HNFBKIMKEEJ = FAGMGGJEEDO.HNFBKIMKEEJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFOODPKBKHJ(PFOODPKBKHJ FAGMGGJEEDO)
		: this()
	{
		JFGEKBPGCAK = FAGMGGJEEDO.JFGEKBPGCAK;
		OOLODOPGGHB = FAGMGGJEEDO.OOLODOPGGHB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
