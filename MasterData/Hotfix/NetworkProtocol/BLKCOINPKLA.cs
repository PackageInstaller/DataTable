using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BLKCOINPKLA : IMessage<BLKCOINPKLA>, IMessage, IEquatable<BLKCOINPKLA>, IDeepCloneable<BLKCOINPKLA>, IBufferMessage
{
	private static readonly MessageParser<BLKCOINPKLA> MMNJJHHIGGP = new MessageParser<BLKCOINPKLA>(() => new BLKCOINPKLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KADEALCILOG = 1;

	private PGCLDNFPJDI DECEIHBIIIP;

	public const int FAJFDJIPLPG = 2;

	private ECNPOIOEPJA MNJALFGABAB;

	public const int NBOOAHDCEKD = 3;

	private uint EHCKIMFKAOK;

	public const int OPGLOHMMIII = 4;

	private uint PCOKJCMEKPM;

	public const int AMFNBGLFGJP = 5;

	private int NAKMEFLELAE;

	public const int HOACFIIJANL = 6;

	private uint IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 7;

	private uint ENDAHCENIBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BLKCOINPKLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(94);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGCLDNFPJDI BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECNPOIOEPJA FEEBKCEFLHH
	{
		get
		{
			return MNJALFGABAB;
		}
		set
		{
			MNJALFGABAB = value;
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
	public uint BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NBIHLIJFMLH
	{
		get
		{
			return NAKMEFLELAE;
		}
		set
		{
			NAKMEFLELAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMLEAEAAOPK != PGCLDNFPJDI.None)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		if (FEEBKCEFLHH != ECNPOIOEPJA.None)
		{
			num ^= FEEBKCEFLHH.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (BDECDKOIEJO != 0)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (NBIHLIJFMLH != 0)
		{
			num ^= NBIHLIJFMLH.GetHashCode();
		}
		if (MAAHNFPPCKM != 0)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMLEAEAAOPK != PGCLDNFPJDI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BMLEAEAAOPK);
		}
		if (FEEBKCEFLHH != ECNPOIOEPJA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FEEBKCEFLHH);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (BDECDKOIEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDECDKOIEJO);
		}
		if (NBIHLIJFMLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NBIHLIJFMLH);
		}
		if (MAAHNFPPCKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BLKCOINPKLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMLEAEAAOPK != PGCLDNFPJDI.None)
			{
				BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
			}
			if (FAGMGGJEEDO.FEEBKCEFLHH != ECNPOIOEPJA.None)
			{
				FEEBKCEFLHH = FAGMGGJEEDO.FEEBKCEFLHH;
			}
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			if (FAGMGGJEEDO.BDECDKOIEJO != 0)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			if (FAGMGGJEEDO.NBIHLIJFMLH != 0)
			{
				NBIHLIJFMLH = FAGMGGJEEDO.NBIHLIJFMLH;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLKCOINPKLA(BLKCOINPKLA FAGMGGJEEDO)
		: this()
	{
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		MNJALFGABAB = FAGMGGJEEDO.MNJALFGABAB;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		NAKMEFLELAE = FAGMGGJEEDO.NAKMEFLELAE;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as BLKCOINPKLA);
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
				BMLEAEAAOPK = (PGCLDNFPJDI)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				FEEBKCEFLHH = (ECNPOIOEPJA)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BDECDKOIEJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NBIHLIJFMLH = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MAAHNFPPCKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BLKCOINPKLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (FEEBKCEFLHH != FAGMGGJEEDO.FEEBKCEFLHH)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		if (NBIHLIJFMLH != FAGMGGJEEDO.NBIHLIJFMLH)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BLKCOINPKLA()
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
		if (BMLEAEAAOPK != PGCLDNFPJDI.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BMLEAEAAOPK);
		}
		if (FEEBKCEFLHH != ECNPOIOEPJA.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)FEEBKCEFLHH);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (BDECDKOIEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BDECDKOIEJO);
		}
		if (NBIHLIJFMLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(NBIHLIJFMLH);
		}
		if (MAAHNFPPCKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BLKCOINPKLA Clone()
	{
		return new BLKCOINPKLA(this);
	}
}
