using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DLCBBAPMEMH : IMessage<DLCBBAPMEMH>, IMessage, IEquatable<DLCBBAPMEMH>, IDeepCloneable<DLCBBAPMEMH>, IBufferMessage
{
	private static readonly MessageParser<DLCBBAPMEMH> MMNJJHHIGGP = new MessageParser<DLCBBAPMEMH>(() => new DLCBBAPMEMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBCOPJOKEAN = 1;

	private uint JFNNOLCJFOP;

	public const int FJBOMKBLEMJ = 2;

	private uint HJMBINFFLAC;

	public const int OEJODKMGLDO = 3;

	private uint LOPEJALLJGG;

	public const int EJKJFCEKDOP = 4;

	private uint FDFAEBPGHPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DLCBBAPMEMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DCKABONAMOO
	{
		get
		{
			return JFNNOLCJFOP;
		}
		set
		{
			JFNNOLCJFOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FDFNMPCNEHC
	{
		get
		{
			return HJMBINFFLAC;
		}
		set
		{
			HJMBINFFLAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHNOPIJEJMA
	{
		get
		{
			return LOPEJALLJGG;
		}
		set
		{
			LOPEJALLJGG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LKAKJIBHLNI
	{
		get
		{
			return FDFAEBPGHPH;
		}
		set
		{
			FDFAEBPGHPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLCBBAPMEMH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DCKABONAMOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCKABONAMOO);
		}
		if (FDFNMPCNEHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FDFNMPCNEHC);
		}
		if (FHNOPIJEJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHNOPIJEJMA);
		}
		if (LKAKJIBHLNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LKAKJIBHLNI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DLCBBAPMEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCKABONAMOO != FAGMGGJEEDO.DCKABONAMOO)
		{
			return false;
		}
		if (FDFNMPCNEHC != FAGMGGJEEDO.FDFNMPCNEHC)
		{
			return false;
		}
		if (FHNOPIJEJMA != FAGMGGJEEDO.FHNOPIJEJMA)
		{
			return false;
		}
		if (LKAKJIBHLNI != FAGMGGJEEDO.LKAKJIBHLNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DCKABONAMOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCKABONAMOO);
		}
		if (FDFNMPCNEHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDFNMPCNEHC);
		}
		if (FHNOPIJEJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHNOPIJEJMA);
		}
		if (LKAKJIBHLNI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKAKJIBHLNI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCKABONAMOO != 0)
		{
			num ^= DCKABONAMOO.GetHashCode();
		}
		if (FDFNMPCNEHC != 0)
		{
			num ^= FDFNMPCNEHC.GetHashCode();
		}
		if (FHNOPIJEJMA != 0)
		{
			num ^= FHNOPIJEJMA.GetHashCode();
		}
		if (LKAKJIBHLNI != 0)
		{
			num ^= LKAKJIBHLNI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLCBBAPMEMH(DLCBBAPMEMH FAGMGGJEEDO)
		: this()
	{
		JFNNOLCJFOP = FAGMGGJEEDO.JFNNOLCJFOP;
		HJMBINFFLAC = FAGMGGJEEDO.HJMBINFFLAC;
		LOPEJALLJGG = FAGMGGJEEDO.LOPEJALLJGG;
		FDFAEBPGHPH = FAGMGGJEEDO.FDFAEBPGHPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				DCKABONAMOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FDFNMPCNEHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHNOPIJEJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LKAKJIBHLNI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DLCBBAPMEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DCKABONAMOO != 0)
			{
				DCKABONAMOO = FAGMGGJEEDO.DCKABONAMOO;
			}
			if (FAGMGGJEEDO.FDFNMPCNEHC != 0)
			{
				FDFNMPCNEHC = FAGMGGJEEDO.FDFNMPCNEHC;
			}
			if (FAGMGGJEEDO.FHNOPIJEJMA != 0)
			{
				FHNOPIJEJMA = FAGMGGJEEDO.FHNOPIJEJMA;
			}
			if (FAGMGGJEEDO.LKAKJIBHLNI != 0)
			{
				LKAKJIBHLNI = FAGMGGJEEDO.LKAKJIBHLNI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLCBBAPMEMH()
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
	public DLCBBAPMEMH Clone()
	{
		return new DLCBBAPMEMH(this);
	}
}
