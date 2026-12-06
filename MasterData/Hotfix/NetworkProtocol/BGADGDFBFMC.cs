using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BGADGDFBFMC : IMessage<BGADGDFBFMC>, IMessage, IEquatable<BGADGDFBFMC>, IDeepCloneable<BGADGDFBFMC>, IBufferMessage
{
	private static readonly MessageParser<BGADGDFBFMC> MMNJJHHIGGP = new MessageParser<BGADGDFBFMC>(() => new BGADGDFBFMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private int PPEKMLDDNND;

	public const int BEHPBBFNDMO = 2;

	private int LKELOPHJIEH;

	public const int AGFFKHGMIHE = 3;

	private int JHLKCIGMDFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BGADGDFBFMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CPEAKGBLDIJ
	{
		get
		{
			return JHLKCIGMDFO;
		}
		set
		{
			JHLKCIGMDFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGADGDFBFMC()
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
		return Equals(FAGMGGJEEDO as BGADGDFBFMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OMPKIALFHKL);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GEHDGIPELJC);
		}
		if (CPEAKGBLDIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CPEAKGBLDIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BGADGDFBFMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			if (FAGMGGJEEDO.CPEAKGBLDIJ != 0)
			{
				CPEAKGBLDIJ = FAGMGGJEEDO.CPEAKGBLDIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(OMPKIALFHKL);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(GEHDGIPELJC);
		}
		if (CPEAKGBLDIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CPEAKGBLDIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGADGDFBFMC Clone()
	{
		return new BGADGDFBFMC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGADGDFBFMC(BGADGDFBFMC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		JHLKCIGMDFO = FAGMGGJEEDO.JHLKCIGMDFO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (CPEAKGBLDIJ != 0)
		{
			num ^= CPEAKGBLDIJ.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BGADGDFBFMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (CPEAKGBLDIJ != FAGMGGJEEDO.CPEAKGBLDIJ)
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
				OMPKIALFHKL = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GEHDGIPELJC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CPEAKGBLDIJ = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
