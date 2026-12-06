using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PPDEDEFKDID : IMessage<PPDEDEFKDID>, IMessage, IEquatable<PPDEDEFKDID>, IDeepCloneable<PPDEDEFKDID>, IBufferMessage
{
	private static readonly MessageParser<PPDEDEFKDID> MMNJJHHIGGP = new MessageParser<PPDEDEFKDID>(() => new PPDEDEFKDID());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGBGGJMJFDL = 1;

	private uint LPFKPNNKOCF;

	public const int FPMMFIAACHH = 2;

	private uint ECKPAOHNGNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PPDEDEFKDID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(191);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCMKHEDGEKC
	{
		get
		{
			return LPFKPNNKOCF;
		}
		set
		{
			LPFKPNNKOCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CFBHDGLIICO
	{
		get
		{
			return ECKPAOHNGNC;
		}
		set
		{
			ECKPAOHNGNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPDEDEFKDID);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CCMKHEDGEKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CCMKHEDGEKC);
		}
		if (CFBHDGLIICO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CFBHDGLIICO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PPDEDEFKDID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CCMKHEDGEKC != 0)
			{
				CCMKHEDGEKC = FAGMGGJEEDO.CCMKHEDGEKC;
			}
			if (FAGMGGJEEDO.CFBHDGLIICO != 0)
			{
				CFBHDGLIICO = FAGMGGJEEDO.CFBHDGLIICO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPDEDEFKDID Clone()
	{
		return new PPDEDEFKDID(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CCMKHEDGEKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCMKHEDGEKC);
		}
		if (CFBHDGLIICO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFBHDGLIICO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				CCMKHEDGEKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CFBHDGLIICO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PPDEDEFKDID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CCMKHEDGEKC != FAGMGGJEEDO.CCMKHEDGEKC)
		{
			return false;
		}
		if (CFBHDGLIICO != FAGMGGJEEDO.CFBHDGLIICO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CCMKHEDGEKC != 0)
		{
			num ^= CCMKHEDGEKC.GetHashCode();
		}
		if (CFBHDGLIICO != 0)
		{
			num ^= CFBHDGLIICO.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPDEDEFKDID(PPDEDEFKDID FAGMGGJEEDO)
		: this()
	{
		LPFKPNNKOCF = FAGMGGJEEDO.LPFKPNNKOCF;
		ECKPAOHNGNC = FAGMGGJEEDO.ECKPAOHNGNC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPDEDEFKDID()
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
