using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AIMAODHOHGO : IMessage<AIMAODHOHGO>, IMessage, IEquatable<AIMAODHOHGO>, IDeepCloneable<AIMAODHOHGO>, IBufferMessage
{
	private static readonly MessageParser<AIMAODHOHGO> MMNJJHHIGGP = new MessageParser<AIMAODHOHGO>(() => new AIMAODHOHGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMACDEABNFB = 1;

	private bool AINEJKNCCLD;

	public const int CBHIHGDJMIH = 2;

	private long CPJEBBNDCAE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AIMAODHOHGO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FMPJKDLGEFN
	{
		get
		{
			return AINEJKNCCLD;
		}
		set
		{
			AINEJKNCCLD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EHIAEIJPLGN
	{
		get
		{
			return CPJEBBNDCAE;
		}
		set
		{
			CPJEBBNDCAE = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (FMPJKDLGEFN)
		{
			num += 2;
		}
		if (EHIAEIJPLGN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EHIAEIJPLGN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AIMAODHOHGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FMPJKDLGEFN)
			{
				FMPJKDLGEFN = FAGMGGJEEDO.FMPJKDLGEFN;
			}
			if (FAGMGGJEEDO.EHIAEIJPLGN != 0L)
			{
				EHIAEIJPLGN = FAGMGGJEEDO.EHIAEIJPLGN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIMAODHOHGO()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMPJKDLGEFN)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(FMPJKDLGEFN);
		}
		if (EHIAEIJPLGN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EHIAEIJPLGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMPJKDLGEFN)
		{
			num ^= FMPJKDLGEFN.GetHashCode();
		}
		if (EHIAEIJPLGN != 0L)
		{
			num ^= EHIAEIJPLGN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIMAODHOHGO(AIMAODHOHGO FAGMGGJEEDO)
		: this()
	{
		AINEJKNCCLD = FAGMGGJEEDO.AINEJKNCCLD;
		CPJEBBNDCAE = FAGMGGJEEDO.CPJEBBNDCAE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIMAODHOHGO Clone()
	{
		return new AIMAODHOHGO(this);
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
				FMPJKDLGEFN = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				EHIAEIJPLGN = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIMAODHOHGO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AIMAODHOHGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FMPJKDLGEFN != FAGMGGJEEDO.FMPJKDLGEFN)
		{
			return false;
		}
		if (EHIAEIJPLGN != FAGMGGJEEDO.EHIAEIJPLGN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
