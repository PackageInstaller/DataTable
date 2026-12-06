using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FBOJCHMIDBN : IMessage<FBOJCHMIDBN>, IMessage, IEquatable<FBOJCHMIDBN>, IDeepCloneable<FBOJCHMIDBN>, IBufferMessage
{
	private static readonly MessageParser<FBOJCHMIDBN> MMNJJHHIGGP = new MessageParser<FBOJCHMIDBN>(() => new FBOJCHMIDBN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int INCDJICBNBK = 2;

	private uint DJCMAMKCPPM;

	public const int MJDDGOKEADE = 3;

	private uint BGLIODKIHFK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FBOJCHMIDBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OEEJMMKLOLE
	{
		get
		{
			return DJCMAMKCPPM;
		}
		set
		{
			DJCMAMKCPPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBCFDIGNBMD
	{
		get
		{
			return BGLIODKIHFK;
		}
		set
		{
			BGLIODKIHFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBOJCHMIDBN(FBOJCHMIDBN FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		DJCMAMKCPPM = FAGMGGJEEDO.DJCMAMKCPPM;
		BGLIODKIHFK = FAGMGGJEEDO.BGLIODKIHFK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				OEEJMMKLOLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LBCFDIGNBMD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FBOJCHMIDBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.OEEJMMKLOLE != 0)
			{
				OEEJMMKLOLE = FAGMGGJEEDO.OEEJMMKLOLE;
			}
			if (FAGMGGJEEDO.LBCFDIGNBMD != 0)
			{
				LBCFDIGNBMD = FAGMGGJEEDO.LBCFDIGNBMD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (OEEJMMKLOLE != 0)
		{
			num ^= OEEJMMKLOLE.GetHashCode();
		}
		if (LBCFDIGNBMD != 0)
		{
			num ^= LBCFDIGNBMD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBOJCHMIDBN()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBOJCHMIDBN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBOJCHMIDBN Clone()
	{
		return new FBOJCHMIDBN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBOJCHMIDBN FAGMGGJEEDO)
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
		if (OEEJMMKLOLE != FAGMGGJEEDO.OEEJMMKLOLE)
		{
			return false;
		}
		if (LBCFDIGNBMD != FAGMGGJEEDO.LBCFDIGNBMD)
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
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (OEEJMMKLOLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEEJMMKLOLE);
		}
		if (LBCFDIGNBMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBCFDIGNBMD);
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
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (OEEJMMKLOLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OEEJMMKLOLE);
		}
		if (LBCFDIGNBMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LBCFDIGNBMD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
