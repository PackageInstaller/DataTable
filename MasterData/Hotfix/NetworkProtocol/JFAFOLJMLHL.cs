using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFAFOLJMLHL : IMessage<JFAFOLJMLHL>, IMessage, IEquatable<JFAFOLJMLHL>, IDeepCloneable<JFAFOLJMLHL>, IBufferMessage
{
	private static readonly MessageParser<JFAFOLJMLHL> MMNJJHHIGGP = new MessageParser<JFAFOLJMLHL>(() => new JFAFOLJMLHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int JCJMFEGHEDH = 2;

	private int BAAPMGGGNNG;

	public const int PLKBCHNLBAL = 3;

	private long GDCDJKBBBPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JFAFOLJMLHL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NCJAEFPHCJB.AJBGJDMNCDO.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OEPMDDMGIJI
	{
		get
		{
			return BAAPMGGGNNG;
		}
		set
		{
			BAAPMGGGNNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CBFABECHKAD
	{
		get
		{
			return GDCDJKBBBPH;
		}
		set
		{
			GDCDJKBBBPH = value;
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
	public JFAFOLJMLHL Clone()
	{
		return new JFAFOLJMLHL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFAFOLJMLHL()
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				OEPMDDMGIJI = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CBFABECHKAD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFAFOLJMLHL(JFAFOLJMLHL FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		BAAPMGGGNNG = FAGMGGJEEDO.BAAPMGGGNNG;
		GDCDJKBBBPH = FAGMGGJEEDO.GDCDJKBBBPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JFAFOLJMLHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.OEPMDDMGIJI != 0)
			{
				OEPMDDMGIJI = FAGMGGJEEDO.OEPMDDMGIJI;
			}
			if (FAGMGGJEEDO.CBFABECHKAD != 0L)
			{
				CBFABECHKAD = FAGMGGJEEDO.CBFABECHKAD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFAFOLJMLHL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (OEPMDDMGIJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OEPMDDMGIJI);
		}
		if (CBFABECHKAD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CBFABECHKAD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (OEPMDDMGIJI != 0)
		{
			num ^= OEPMDDMGIJI.GetHashCode();
		}
		if (CBFABECHKAD != 0L)
		{
			num ^= CBFABECHKAD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JFAFOLJMLHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (OEPMDDMGIJI != FAGMGGJEEDO.OEPMDDMGIJI)
		{
			return false;
		}
		if (CBFABECHKAD != FAGMGGJEEDO.CBFABECHKAD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (OEPMDDMGIJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(OEPMDDMGIJI);
		}
		if (CBFABECHKAD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(CBFABECHKAD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
