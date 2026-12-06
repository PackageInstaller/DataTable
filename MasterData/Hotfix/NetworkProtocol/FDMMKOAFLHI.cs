using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FDMMKOAFLHI : IMessage<FDMMKOAFLHI>, IMessage, IEquatable<FDMMKOAFLHI>, IDeepCloneable<FDMMKOAFLHI>, IBufferMessage
{
	private static readonly MessageParser<FDMMKOAFLHI> MMNJJHHIGGP = new MessageParser<FDMMKOAFLHI>(() => new FDMMKOAFLHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBKJLBMOODF = 1;

	private long DOHNLJANNAO;

	public const int IEIJGCJBGHP = 2;

	private long CGDAIKACFLJ;

	public const int FLJDMABAKLA = 3;

	private long OFKMLDBFGFC;

	public const int ADIDPEPIEIO = 4;

	private long NNADOKGLNCB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FDMMKOAFLHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CJOGAIEOLHK
	{
		get
		{
			return DOHNLJANNAO;
		}
		set
		{
			DOHNLJANNAO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EJBNOFHGDHB
	{
		get
		{
			return CGDAIKACFLJ;
		}
		set
		{
			CGDAIKACFLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JMKFPJCMGHC
	{
		get
		{
			return OFKMLDBFGFC;
		}
		set
		{
			OFKMLDBFGFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long DBGIEPCJKAK
	{
		get
		{
			return NNADOKGLNCB;
		}
		set
		{
			NNADOKGLNCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CJOGAIEOLHK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CJOGAIEOLHK);
		}
		if (EJBNOFHGDHB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EJBNOFHGDHB);
		}
		if (JMKFPJCMGHC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JMKFPJCMGHC);
		}
		if (DBGIEPCJKAK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DBGIEPCJKAK);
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
		if (CJOGAIEOLHK != 0L)
		{
			num ^= CJOGAIEOLHK.GetHashCode();
		}
		if (EJBNOFHGDHB != 0L)
		{
			num ^= EJBNOFHGDHB.GetHashCode();
		}
		if (JMKFPJCMGHC != 0L)
		{
			num ^= JMKFPJCMGHC.GetHashCode();
		}
		if (DBGIEPCJKAK != 0L)
		{
			num ^= DBGIEPCJKAK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FDMMKOAFLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CJOGAIEOLHK != FAGMGGJEEDO.CJOGAIEOLHK)
		{
			return false;
		}
		if (EJBNOFHGDHB != FAGMGGJEEDO.EJBNOFHGDHB)
		{
			return false;
		}
		if (JMKFPJCMGHC != FAGMGGJEEDO.JMKFPJCMGHC)
		{
			return false;
		}
		if (DBGIEPCJKAK != FAGMGGJEEDO.DBGIEPCJKAK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CJOGAIEOLHK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(CJOGAIEOLHK);
		}
		if (EJBNOFHGDHB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EJBNOFHGDHB);
		}
		if (JMKFPJCMGHC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JMKFPJCMGHC);
		}
		if (DBGIEPCJKAK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(DBGIEPCJKAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDMMKOAFLHI()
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
				CJOGAIEOLHK = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				EJBNOFHGDHB = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				JMKFPJCMGHC = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				DBGIEPCJKAK = NJLELAOLJLP.ReadInt64();
				break;
			}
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
	public void MergeFrom(FDMMKOAFLHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CJOGAIEOLHK != 0L)
			{
				CJOGAIEOLHK = FAGMGGJEEDO.CJOGAIEOLHK;
			}
			if (FAGMGGJEEDO.EJBNOFHGDHB != 0L)
			{
				EJBNOFHGDHB = FAGMGGJEEDO.EJBNOFHGDHB;
			}
			if (FAGMGGJEEDO.JMKFPJCMGHC != 0L)
			{
				JMKFPJCMGHC = FAGMGGJEEDO.JMKFPJCMGHC;
			}
			if (FAGMGGJEEDO.DBGIEPCJKAK != 0L)
			{
				DBGIEPCJKAK = FAGMGGJEEDO.DBGIEPCJKAK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDMMKOAFLHI(FDMMKOAFLHI FAGMGGJEEDO)
		: this()
	{
		DOHNLJANNAO = FAGMGGJEEDO.DOHNLJANNAO;
		CGDAIKACFLJ = FAGMGGJEEDO.CGDAIKACFLJ;
		OFKMLDBFGFC = FAGMGGJEEDO.OFKMLDBFGFC;
		NNADOKGLNCB = FAGMGGJEEDO.NNADOKGLNCB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDMMKOAFLHI Clone()
	{
		return new FDMMKOAFLHI(this);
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
		return Equals(FAGMGGJEEDO as FDMMKOAFLHI);
	}
}
