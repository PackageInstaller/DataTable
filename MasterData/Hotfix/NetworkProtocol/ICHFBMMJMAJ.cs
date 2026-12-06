using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ICHFBMMJMAJ : IMessage<ICHFBMMJMAJ>, IMessage, IEquatable<ICHFBMMJMAJ>, IDeepCloneable<ICHFBMMJMAJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ICHFBMMJMAJ> MMNJJHHIGGP = new MessageParser<ICHFBMMJMAJ>(() => new ICHFBMMJMAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int GKACGBEHIEH = 2;

	private uint NOGDKOBGEKP;

	public const int EFLBKAHDBEI = 3;

	private uint HGOMIHLIAIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICHFBMMJMAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ILHHEBJIMJJ
	{
		get
		{
			return NOGDKOBGEKP;
		}
		set
		{
			NOGDKOBGEKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MLFAJAPNCIG
	{
		get
		{
			return HGOMIHLIAIN;
		}
		set
		{
			HGOMIHLIAIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICHFBMMJMAJ()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11894u;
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ILHHEBJIMJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MLFAJAPNCIG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (ILHHEBJIMJJ != 0)
		{
			num ^= ILHHEBJIMJJ.GetHashCode();
		}
		if (MLFAJAPNCIG != 0)
		{
			num ^= MLFAJAPNCIG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (ILHHEBJIMJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILHHEBJIMJJ);
		}
		if (MLFAJAPNCIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLFAJAPNCIG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICHFBMMJMAJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICHFBMMJMAJ(ICHFBMMJMAJ FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		NOGDKOBGEKP = FAGMGGJEEDO.NOGDKOBGEKP;
		HGOMIHLIAIN = FAGMGGJEEDO.HGOMIHLIAIN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICHFBMMJMAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (ILHHEBJIMJJ != FAGMGGJEEDO.ILHHEBJIMJJ)
		{
			return false;
		}
		if (MLFAJAPNCIG != FAGMGGJEEDO.MLFAJAPNCIG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (ILHHEBJIMJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ILHHEBJIMJJ);
		}
		if (MLFAJAPNCIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MLFAJAPNCIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICHFBMMJMAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.ILHHEBJIMJJ != 0)
			{
				ILHHEBJIMJJ = FAGMGGJEEDO.ILHHEBJIMJJ;
			}
			if (FAGMGGJEEDO.MLFAJAPNCIG != 0)
			{
				MLFAJAPNCIG = FAGMGGJEEDO.MLFAJAPNCIG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICHFBMMJMAJ Clone()
	{
		return new ICHFBMMJMAJ(this);
	}
}
