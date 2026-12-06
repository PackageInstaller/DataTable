using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PGIGDFHGLOC : IMessage<PGIGDFHGLOC>, IMessage, IEquatable<PGIGDFHGLOC>, IDeepCloneable<PGIGDFHGLOC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PGIGDFHGLOC> MMNJJHHIGGP = new MessageParser<PGIGDFHGLOC>(() => new PGIGDFHGLOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGBJCMHDNCL = 1;

	private uint FBBFEJBKKDN;

	public const int LNHOCAACAFP = 2;

	private bool CIPIGEEDOFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PGIGDFHGLOC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPFAJFADBGF
	{
		get
		{
			return FBBFEJBKKDN;
		}
		set
		{
			FBBFEJBKKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CBGPBGDJGCK
	{
		get
		{
			return CIPIGEEDOFA;
		}
		set
		{
			CIPIGEEDOFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JPFAJFADBGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JPFAJFADBGF);
		}
		if (CBGPBGDJGCK)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CBGPBGDJGCK);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGIGDFHGLOC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JPFAJFADBGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPFAJFADBGF);
		}
		if (CBGPBGDJGCK)
		{
			num += 2;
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
		if (JPFAJFADBGF != 0)
		{
			num ^= JPFAJFADBGF.GetHashCode();
		}
		if (CBGPBGDJGCK)
		{
			num ^= CBGPBGDJGCK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				JPFAJFADBGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBGPBGDJGCK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGIGDFHGLOC Clone()
	{
		return new PGIGDFHGLOC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGIGDFHGLOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JPFAJFADBGF != FAGMGGJEEDO.JPFAJFADBGF)
		{
			return false;
		}
		if (CBGPBGDJGCK != FAGMGGJEEDO.CBGPBGDJGCK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29026u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PGIGDFHGLOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JPFAJFADBGF != 0)
			{
				JPFAJFADBGF = FAGMGGJEEDO.JPFAJFADBGF;
			}
			if (FAGMGGJEEDO.CBGPBGDJGCK)
			{
				CBGPBGDJGCK = FAGMGGJEEDO.CBGPBGDJGCK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGIGDFHGLOC(PGIGDFHGLOC FAGMGGJEEDO)
		: this()
	{
		FBBFEJBKKDN = FAGMGGJEEDO.FBBFEJBKKDN;
		CIPIGEEDOFA = FAGMGGJEEDO.CIPIGEEDOFA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGIGDFHGLOC()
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
}
