using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class LDLIOGELCLI : IMessage<LDLIOGELCLI>, IMessage, IEquatable<LDLIOGELCLI>, IDeepCloneable<LDLIOGELCLI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LDLIOGELCLI> MMNJJHHIGGP = new MessageParser<LDLIOGELCLI>(() => new LDLIOGELCLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIPBMOGABMF = 1;

	private uint NJDOPFFPLAH;

	public const int CLDJIODOCJH = 4;

	private uint KEKOGMCJFCH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LDLIOGELCLI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMIOHALHAON
	{
		get
		{
			return NJDOPFFPLAH;
		}
		set
		{
			NJDOPFFPLAH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GODKFCKIGAI
	{
		get
		{
			return KEKOGMCJFCH;
		}
		set
		{
			KEKOGMCJFCH = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (OMIOHALHAON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMIOHALHAON);
		}
		if (GODKFCKIGAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GODKFCKIGAI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				OMIOHALHAON = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GODKFCKIGAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LDLIOGELCLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMIOHALHAON != FAGMGGJEEDO.OMIOHALHAON)
		{
			return false;
		}
		if (GODKFCKIGAI != FAGMGGJEEDO.GODKFCKIGAI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMIOHALHAON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMIOHALHAON);
		}
		if (GODKFCKIGAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GODKFCKIGAI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11927u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMIOHALHAON != 0)
		{
			num ^= OMIOHALHAON.GetHashCode();
		}
		if (GODKFCKIGAI != 0)
		{
			num ^= GODKFCKIGAI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDLIOGELCLI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDLIOGELCLI()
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
	public void MergeFrom(LDLIOGELCLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMIOHALHAON != 0)
			{
				OMIOHALHAON = FAGMGGJEEDO.OMIOHALHAON;
			}
			if (FAGMGGJEEDO.GODKFCKIGAI != 0)
			{
				GODKFCKIGAI = FAGMGGJEEDO.GODKFCKIGAI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDLIOGELCLI Clone()
	{
		return new LDLIOGELCLI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDLIOGELCLI(LDLIOGELCLI FAGMGGJEEDO)
		: this()
	{
		NJDOPFFPLAH = FAGMGGJEEDO.NJDOPFFPLAH;
		KEKOGMCJFCH = FAGMGGJEEDO.KEKOGMCJFCH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
