using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIIFHEFPOKJ : IMessage<PIIFHEFPOKJ>, IMessage, IEquatable<PIIFHEFPOKJ>, IDeepCloneable<PIIFHEFPOKJ>, IBufferMessage
{
	private static readonly MessageParser<PIIFHEFPOKJ> MMNJJHHIGGP = new MessageParser<PIIFHEFPOKJ>(() => new PIIFHEFPOKJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int AHPCCAMPION = 3;

	private uint FGKHLDKKLJL;

	public const int MPKIHBGAFAO = 4;

	private uint DFKELAPNLMG;

	public const int GPAHCEKJFDJ = 5;

	private uint KNKIHEFAGNA;

	public const int PCALCMHODDH = 6;

	private uint MBLEMFECGFB;

	public const int PCNKJJAAEMH = 7;

	private uint BAIHFDHFCFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIIFHEFPOKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RankReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FNIMAGJNHPH
	{
		get
		{
			return DFKELAPNLMG;
		}
		set
		{
			DFKELAPNLMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PCILPNCKCPP
	{
		get
		{
			return KNKIHEFAGNA;
		}
		set
		{
			KNKIHEFAGNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KIHBECLLEMO
	{
		get
		{
			return MBLEMFECGFB;
		}
		set
		{
			MBLEMFECGFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EOGMOBBDFFL
	{
		get
		{
			return BAIHFDHFCFG;
		}
		set
		{
			BAIHFDHFCFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIIFHEFPOKJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIIFHEFPOKJ(PIIFHEFPOKJ FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		DFKELAPNLMG = FAGMGGJEEDO.DFKELAPNLMG;
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
		MBLEMFECGFB = FAGMGGJEEDO.MBLEMFECGFB;
		BAIHFDHFCFG = FAGMGGJEEDO.BAIHFDHFCFG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IJKEAFKNBND);
		}
		if (FNIMAGJNHPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FNIMAGJNHPH);
		}
		if (PCILPNCKCPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
		}
		if (KIHBECLLEMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KIHBECLLEMO);
		}
		if (EOGMOBBDFFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EOGMOBBDFFL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PIIFHEFPOKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.IJKEAFKNBND != 0)
			{
				IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
			}
			if (FAGMGGJEEDO.FNIMAGJNHPH != 0)
			{
				FNIMAGJNHPH = FAGMGGJEEDO.FNIMAGJNHPH;
			}
			if (FAGMGGJEEDO.PCILPNCKCPP != 0)
			{
				PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
			}
			if (FAGMGGJEEDO.KIHBECLLEMO != 0)
			{
				KIHBECLLEMO = FAGMGGJEEDO.KIHBECLLEMO;
			}
			if (FAGMGGJEEDO.EOGMOBBDFFL != 0)
			{
				EOGMOBBDFFL = FAGMGGJEEDO.EOGMOBBDFFL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJKEAFKNBND);
		}
		if (FNIMAGJNHPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNIMAGJNHPH);
		}
		if (PCILPNCKCPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
		}
		if (KIHBECLLEMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIHBECLLEMO);
		}
		if (EOGMOBBDFFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOGMOBBDFFL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIIFHEFPOKJ()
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
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (FNIMAGJNHPH != 0)
		{
			num ^= FNIMAGJNHPH.GetHashCode();
		}
		if (PCILPNCKCPP != 0)
		{
			num ^= PCILPNCKCPP.GetHashCode();
		}
		if (KIHBECLLEMO != 0)
		{
			num ^= KIHBECLLEMO.GetHashCode();
		}
		if (EOGMOBBDFFL != 0)
		{
			num ^= EOGMOBBDFFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IJKEAFKNBND = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FNIMAGJNHPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KIHBECLLEMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EOGMOBBDFFL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIIFHEFPOKJ Clone()
	{
		return new PIIFHEFPOKJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PIIFHEFPOKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (FNIMAGJNHPH != FAGMGGJEEDO.FNIMAGJNHPH)
		{
			return false;
		}
		if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
		{
			return false;
		}
		if (KIHBECLLEMO != FAGMGGJEEDO.KIHBECLLEMO)
		{
			return false;
		}
		if (EOGMOBBDFFL != FAGMGGJEEDO.EOGMOBBDFFL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
