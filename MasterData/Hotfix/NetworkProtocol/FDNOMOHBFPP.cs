using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FDNOMOHBFPP : IMessage<FDNOMOHBFPP>, IMessage, IEquatable<FDNOMOHBFPP>, IDeepCloneable<FDNOMOHBFPP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FDNOMOHBFPP> MMNJJHHIGGP = new MessageParser<FDNOMOHBFPP>(() => new FDNOMOHBFPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int EJKGMKCGEKM = 2;

	private MODIPILGDDB IKAEEHBIIGP;

	public const int NBOOAHDCEKD = 3;

	private uint EHCKIMFKAOK;

	public const int FHEFEAOLAHI = 4;

	private DPDENFIDFMB EFODFIBGDEP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FDNOMOHBFPP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(164);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public DPDENFIDFMB OLGFGHIJANP
	{
		get
		{
			return EFODFIBGDEP;
		}
		set
		{
			EFODFIBGDEP = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29051u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (EFODFIBGDEP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLGFGHIJANP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 34u:
				if (EFODFIBGDEP == null)
				{
					OLGFGHIJANP = new DPDENFIDFMB();
				}
				NJLELAOLJLP.ReadMessage(OLGFGHIJANP);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDNOMOHBFPP(FDNOMOHBFPP FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		IKAEEHBIIGP = FAGMGGJEEDO.IKAEEHBIIGP;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		EFODFIBGDEP = ((FAGMGGJEEDO.EFODFIBGDEP != null) ? FAGMGGJEEDO.EFODFIBGDEP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDNOMOHBFPP()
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
		if (EFODFIBGDEP != null)
		{
			num ^= OLGFGHIJANP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FDNOMOHBFPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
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
		if (FAGMGGJEEDO.EFODFIBGDEP != null)
		{
			if (EFODFIBGDEP == null)
			{
				OLGFGHIJANP = new DPDENFIDFMB();
			}
			OLGFGHIJANP.MergeFrom(FAGMGGJEEDO.OLGFGHIJANP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FDNOMOHBFPP FAGMGGJEEDO)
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
		if (!object.Equals(OLGFGHIJANP, FAGMGGJEEDO.OLGFGHIJANP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDNOMOHBFPP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (EFODFIBGDEP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OLGFGHIJANP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDNOMOHBFPP Clone()
	{
		return new FDNOMOHBFPP(this);
	}
}
