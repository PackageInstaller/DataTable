using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DBONBFEGLDB : IMessage<DBONBFEGLDB>, IMessage, IEquatable<DBONBFEGLDB>, IDeepCloneable<DBONBFEGLDB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DBONBFEGLDB> MMNJJHHIGGP = new MessageParser<DBONBFEGLDB>(() => new DBONBFEGLDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FMHMCJBHDFE = 1;

	private uint LOCEMOIDIOG;

	public const int FCFHNHEFDCB = 2;

	private bool KGNKFBJLCMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DBONBFEGLDB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CIJDKNMHBAE
	{
		get
		{
			return KGNKFBJLCMM;
		}
		set
		{
			KGNKFBJLCMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBONBFEGLDB Clone()
	{
		return new DBONBFEGLDB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBONBFEGLDB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		if (CIJDKNMHBAE)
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
		return 10214u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		if (CIJDKNMHBAE)
		{
			num ^= CIJDKNMHBAE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBONBFEGLDB()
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
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CIJDKNMHBAE = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		if (CIJDKNMHBAE)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CIJDKNMHBAE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DBONBFEGLDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
			if (FAGMGGJEEDO.CIJDKNMHBAE)
			{
				CIJDKNMHBAE = FAGMGGJEEDO.CIJDKNMHBAE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DBONBFEGLDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (CIJDKNMHBAE != FAGMGGJEEDO.CIJDKNMHBAE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBONBFEGLDB(DBONBFEGLDB FAGMGGJEEDO)
		: this()
	{
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		KGNKFBJLCMM = FAGMGGJEEDO.KGNKFBJLCMM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
