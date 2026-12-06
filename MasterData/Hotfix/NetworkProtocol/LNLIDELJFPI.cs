using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LNLIDELJFPI : IMessage<LNLIDELJFPI>, IMessage, IEquatable<LNLIDELJFPI>, IDeepCloneable<LNLIDELJFPI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LNLIDELJFPI> MMNJJHHIGGP = new MessageParser<LNLIDELJFPI>(() => new LNLIDELJFPI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int EJKGMKCGEKM = 2;

	private MODIPILGDDB IKAEEHBIIGP;

	public const int NBOOAHDCEKD = 3;

	private uint EHCKIMFKAOK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LNLIDELJFPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(163);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MODIPILGDDB PPHLBJNANOJ
	{
		get
		{
			return IKAEEHBIIGP;
		}
		set
		{
			IKAEEHBIIGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNLIDELJFPI Clone()
	{
		return new LNLIDELJFPI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNLIDELJFPI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29050u;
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
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (PPHLBJNANOJ != MODIPILGDDB.PayGame)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PPHLBJNANOJ);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNLIDELJFPI()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LNLIDELJFPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
			{
				CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
			}
			if (FAGMGGJEEDO.PPHLBJNANOJ != MODIPILGDDB.PayGame)
			{
				PPHLBJNANOJ = FAGMGGJEEDO.PPHLBJNANOJ;
			}
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PPHLBJNANOJ = (MODIPILGDDB)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNLIDELJFPI(LNLIDELJFPI FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		IKAEEHBIIGP = FAGMGGJEEDO.IKAEEHBIIGP;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LNLIDELJFPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (PPHLBJNANOJ != FAGMGGJEEDO.PPHLBJNANOJ)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (PPHLBJNANOJ != MODIPILGDDB.PayGame)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)PPHLBJNANOJ);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (PPHLBJNANOJ != MODIPILGDDB.PayGame)
		{
			num ^= PPHLBJNANOJ.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
