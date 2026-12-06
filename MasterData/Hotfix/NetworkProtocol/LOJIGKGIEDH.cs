using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LOJIGKGIEDH : IMessage<LOJIGKGIEDH>, IMessage, IEquatable<LOJIGKGIEDH>, IDeepCloneable<LOJIGKGIEDH>, IBufferMessage
{
	private static readonly MessageParser<LOJIGKGIEDH> MMNJJHHIGGP = new MessageParser<LOJIGKGIEDH>(() => new LOJIGKGIEDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BLJKJOPPJCP = 1;

	private FOADPLIJOCA HBFOKNLMPIN;

	public const int GCABHJDNEPM = 2;

	private uint IMMCNMGLCBG;

	public const int BDKHIIKBALC = 3;

	private GAHLOCHPEDC ILNOJEPBCGP;

	public const int FDIDLDPICPM = 4;

	private uint PFIIGADCPAD;

	public const int MBHJJCGPOFB = 5;

	private uint JAPHACNPCJI;

	public const int JHECIGDFDIF = 6;

	private uint GCLAHJJLEHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LOJIGKGIEDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(47);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOADPLIJOCA MFNIMLPMJMJ
	{
		get
		{
			return HBFOKNLMPIN;
		}
		set
		{
			HBFOKNLMPIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJOMALJCNHD
	{
		get
		{
			return IMMCNMGLCBG;
		}
		set
		{
			IMMCNMGLCBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAHLOCHPEDC GDKMPMJBDFB
	{
		get
		{
			return ILNOJEPBCGP;
		}
		set
		{
			ILNOJEPBCGP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EHMNDADKGPE
	{
		get
		{
			return PFIIGADCPAD;
		}
		set
		{
			PFIIGADCPAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MEDONGGBAPI
	{
		get
		{
			return JAPHACNPCJI;
		}
		set
		{
			JAPHACNPCJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LGHMFJKMFHB
	{
		get
		{
			return GCLAHJJLEHM;
		}
		set
		{
			GCLAHJJLEHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LOJIGKGIEDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HBFOKNLMPIN != null)
		{
			if (HBFOKNLMPIN == null)
			{
				MFNIMLPMJMJ = new FOADPLIJOCA();
			}
			MFNIMLPMJMJ.MergeFrom(FAGMGGJEEDO.MFNIMLPMJMJ);
		}
		if (FAGMGGJEEDO.MJOMALJCNHD != 0)
		{
			MJOMALJCNHD = FAGMGGJEEDO.MJOMALJCNHD;
		}
		if (FAGMGGJEEDO.GDKMPMJBDFB != GAHLOCHPEDC.None)
		{
			GDKMPMJBDFB = FAGMGGJEEDO.GDKMPMJBDFB;
		}
		if (FAGMGGJEEDO.EHMNDADKGPE != 0)
		{
			EHMNDADKGPE = FAGMGGJEEDO.EHMNDADKGPE;
		}
		if (FAGMGGJEEDO.MEDONGGBAPI != 0)
		{
			MEDONGGBAPI = FAGMGGJEEDO.MEDONGGBAPI;
		}
		if (FAGMGGJEEDO.LGHMFJKMFHB != 0)
		{
			LGHMFJKMFHB = FAGMGGJEEDO.LGHMFJKMFHB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBFOKNLMPIN != null)
		{
			num ^= MFNIMLPMJMJ.GetHashCode();
		}
		if (MJOMALJCNHD != 0)
		{
			num ^= MJOMALJCNHD.GetHashCode();
		}
		if (GDKMPMJBDFB != GAHLOCHPEDC.None)
		{
			num ^= GDKMPMJBDFB.GetHashCode();
		}
		if (EHMNDADKGPE != 0)
		{
			num ^= EHMNDADKGPE.GetHashCode();
		}
		if (MEDONGGBAPI != 0)
		{
			num ^= MEDONGGBAPI.GetHashCode();
		}
		if (LGHMFJKMFHB != 0)
		{
			num ^= LGHMFJKMFHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOJIGKGIEDH(LOJIGKGIEDH FAGMGGJEEDO)
		: this()
	{
		HBFOKNLMPIN = ((FAGMGGJEEDO.HBFOKNLMPIN != null) ? FAGMGGJEEDO.HBFOKNLMPIN.Clone() : null);
		IMMCNMGLCBG = FAGMGGJEEDO.IMMCNMGLCBG;
		ILNOJEPBCGP = FAGMGGJEEDO.ILNOJEPBCGP;
		PFIIGADCPAD = FAGMGGJEEDO.PFIIGADCPAD;
		JAPHACNPCJI = FAGMGGJEEDO.JAPHACNPCJI;
		GCLAHJJLEHM = FAGMGGJEEDO.GCLAHJJLEHM;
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
			case 10u:
				if (HBFOKNLMPIN == null)
				{
					MFNIMLPMJMJ = new FOADPLIJOCA();
				}
				NJLELAOLJLP.ReadMessage(MFNIMLPMJMJ);
				break;
			case 16u:
				MJOMALJCNHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GDKMPMJBDFB = (GAHLOCHPEDC)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				EHMNDADKGPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MEDONGGBAPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LGHMFJKMFHB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOJIGKGIEDH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOJIGKGIEDH Clone()
	{
		return new LOJIGKGIEDH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HBFOKNLMPIN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MFNIMLPMJMJ);
		}
		if (MJOMALJCNHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJOMALJCNHD);
		}
		if (GDKMPMJBDFB != GAHLOCHPEDC.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)GDKMPMJBDFB);
		}
		if (EHMNDADKGPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EHMNDADKGPE);
		}
		if (MEDONGGBAPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MEDONGGBAPI);
		}
		if (LGHMFJKMFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LGHMFJKMFHB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBFOKNLMPIN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MFNIMLPMJMJ);
		}
		if (MJOMALJCNHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJOMALJCNHD);
		}
		if (GDKMPMJBDFB != GAHLOCHPEDC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GDKMPMJBDFB);
		}
		if (EHMNDADKGPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EHMNDADKGPE);
		}
		if (MEDONGGBAPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEDONGGBAPI);
		}
		if (LGHMFJKMFHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGHMFJKMFHB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOJIGKGIEDH()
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
	public bool Equals(LOJIGKGIEDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MFNIMLPMJMJ, FAGMGGJEEDO.MFNIMLPMJMJ))
		{
			return false;
		}
		if (MJOMALJCNHD != FAGMGGJEEDO.MJOMALJCNHD)
		{
			return false;
		}
		if (GDKMPMJBDFB != FAGMGGJEEDO.GDKMPMJBDFB)
		{
			return false;
		}
		if (EHMNDADKGPE != FAGMGGJEEDO.EHMNDADKGPE)
		{
			return false;
		}
		if (MEDONGGBAPI != FAGMGGJEEDO.MEDONGGBAPI)
		{
			return false;
		}
		if (LGHMFJKMFHB != FAGMGGJEEDO.LGHMFJKMFHB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
