using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBLCBBPBEGJ : FNJFJGIKAEC, IMessage<PBLCBBPBEGJ>, IMessage, IEquatable<PBLCBBPBEGJ>, IDeepCloneable<PBLCBBPBEGJ>
{
	private static readonly MessageParser<PBLCBBPBEGJ> MMNJJHHIGGP = new MessageParser<PBLCBBPBEGJ>(() => new PBLCBBPBEGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HJGAMILCFKD = 2;

	private uint PHKICILMGIO;

	public const int OPCOIBMPIIH = 3;

	private uint FHJCBNKIKBD;

	public const int CLBGPOKEEEF = 4;

	private uint PAOHFKPIOAC;

	public const int MMHLGHEIJAF = 5;

	private uint NLBOKMKDNGO;

	public const int MEBBANDFNDB = 6;

	private uint OAPJOKGPGIB;

	[DebuggerNonUserCode]
	public static MessageParser<PBLCBBPBEGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsRecommendReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFHBIMLPHPG
	{
		get
		{
			return FHJCBNKIKBD;
		}
		set
		{
			FHJCBNKIKBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNLDCNNGNAA
	{
		get
		{
			return PAOHFKPIOAC;
		}
		set
		{
			PAOHFKPIOAC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEBNIHDAPAI
	{
		get
		{
			return NLBOKMKDNGO;
		}
		set
		{
			NLBOKMKDNGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDDPHDDMCFM
	{
		get
		{
			return OAPJOKGPGIB;
		}
		set
		{
			OAPJOKGPGIB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint DHGNJLHHIJN => NFHBIMLPHPG;

	public uint NNJNGGJPLEG => KNLDCNNGNAA;

	public uint FDDMJFDONPO => GEBNIHDAPAI;

	public uint GCCCPMPEPNO => PDDPHDDMCFM;

	[DebuggerNonUserCode]
	public bool Equals(PBLCBBPBEGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (NFHBIMLPHPG != FAGMGGJEEDO.NFHBIMLPHPG)
		{
			return false;
		}
		if (KNLDCNNGNAA != FAGMGGJEEDO.KNLDCNNGNAA)
		{
			return false;
		}
		if (GEBNIHDAPAI != FAGMGGJEEDO.GEBNIHDAPAI)
		{
			return false;
		}
		if (PDDPHDDMCFM != FAGMGGJEEDO.PDDPHDDMCFM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (NFHBIMLPHPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFHBIMLPHPG);
		}
		if (KNLDCNNGNAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNLDCNNGNAA);
		}
		if (GEBNIHDAPAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEBNIHDAPAI);
		}
		if (PDDPHDDMCFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDDPHDDMCFM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PBLCBBPBEGJ(PBLCBBPBEGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		FHJCBNKIKBD = FAGMGGJEEDO.FHJCBNKIKBD;
		PAOHFKPIOAC = FAGMGGJEEDO.PAOHFKPIOAC;
		NLBOKMKDNGO = FAGMGGJEEDO.NLBOKMKDNGO;
		OAPJOKGPGIB = FAGMGGJEEDO.OAPJOKGPGIB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFHBIMLPHPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KNLDCNNGNAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GEBNIHDAPAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PDDPHDDMCFM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PBLCBBPBEGJ Clone()
	{
		return new PBLCBBPBEGJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBLCBBPBEGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
			{
				NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
			}
			if (FAGMGGJEEDO.NFHBIMLPHPG != 0)
			{
				NFHBIMLPHPG = FAGMGGJEEDO.NFHBIMLPHPG;
			}
			if (FAGMGGJEEDO.KNLDCNNGNAA != 0)
			{
				KNLDCNNGNAA = FAGMGGJEEDO.KNLDCNNGNAA;
			}
			if (FAGMGGJEEDO.GEBNIHDAPAI != 0)
			{
				GEBNIHDAPAI = FAGMGGJEEDO.GEBNIHDAPAI;
			}
			if (FAGMGGJEEDO.PDDPHDDMCFM != 0)
			{
				PDDPHDDMCFM = FAGMGGJEEDO.PDDPHDDMCFM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBLCBBPBEGJ);
	}

	[DebuggerNonUserCode]
	public PBLCBBPBEGJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (NFHBIMLPHPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NFHBIMLPHPG);
		}
		if (KNLDCNNGNAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KNLDCNNGNAA);
		}
		if (GEBNIHDAPAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GEBNIHDAPAI);
		}
		if (PDDPHDDMCFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PDDPHDDMCFM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (NFHBIMLPHPG != 0)
		{
			num ^= NFHBIMLPHPG.GetHashCode();
		}
		if (KNLDCNNGNAA != 0)
		{
			num ^= KNLDCNNGNAA.GetHashCode();
		}
		if (GEBNIHDAPAI != 0)
		{
			num ^= GEBNIHDAPAI.GetHashCode();
		}
		if (PDDPHDDMCFM != 0)
		{
			num ^= PDDPHDDMCFM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
