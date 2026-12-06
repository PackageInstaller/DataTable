using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MDOMNINEAIF : IMessage<MDOMNINEAIF>, IMessage, IEquatable<MDOMNINEAIF>, IDeepCloneable<MDOMNINEAIF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MDOMNINEAIF> MMNJJHHIGGP = new MessageParser<MDOMNINEAIF>(() => new MDOMNINEAIF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFIFDJNJODJ = 1;

	private uint IOKAECFPEIB;

	public const int BANAKEDLOEA = 2;

	private uint PLLLACDKHNI;

	public const int DLJPFLFEDKG = 3;

	private uint OJLHHNOMNFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MDOMNINEAIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(181);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJBLFKOOPJB
	{
		get
		{
			return IOKAECFPEIB;
		}
		set
		{
			IOKAECFPEIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJFGHNAKGIA
	{
		get
		{
			return OJLHHNOMNFO;
		}
		set
		{
			OJLHHNOMNFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDOMNINEAIF()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJBLFKOOPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJBLFKOOPJB);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (HJFGHNAKGIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJFGHNAKGIA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDOMNINEAIF Clone()
	{
		return new MDOMNINEAIF(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29310u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDOMNINEAIF(MDOMNINEAIF FAGMGGJEEDO)
		: this()
	{
		IOKAECFPEIB = FAGMGGJEEDO.IOKAECFPEIB;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		OJLHHNOMNFO = FAGMGGJEEDO.OJLHHNOMNFO;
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
				MJBLFKOOPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJFGHNAKGIA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJBLFKOOPJB != 0)
		{
			num ^= MJBLFKOOPJB.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (HJFGHNAKGIA != 0)
		{
			num ^= HJFGHNAKGIA.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MDOMNINEAIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJBLFKOOPJB != 0)
			{
				MJBLFKOOPJB = FAGMGGJEEDO.MJBLFKOOPJB;
			}
			if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
			{
				DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
			}
			if (FAGMGGJEEDO.HJFGHNAKGIA != 0)
			{
				HJFGHNAKGIA = FAGMGGJEEDO.HJFGHNAKGIA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJBLFKOOPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJBLFKOOPJB);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (HJFGHNAKGIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJFGHNAKGIA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MDOMNINEAIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJBLFKOOPJB != FAGMGGJEEDO.MJBLFKOOPJB)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (HJFGHNAKGIA != FAGMGGJEEDO.HJFGHNAKGIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDOMNINEAIF);
	}
}
