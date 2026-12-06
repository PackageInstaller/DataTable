using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OJJFHANCMMH : FNJFJGIKAEC, IMessage<OJJFHANCMMH>, IMessage, IEquatable<OJJFHANCMMH>, IDeepCloneable<OJJFHANCMMH>
{
	private static readonly MessageParser<OJJFHANCMMH> MMNJJHHIGGP = new MessageParser<OJJFHANCMMH>(() => new OJJFHANCMMH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CIFNEPFFAGK = 2;

	private uint HLMOOHMGLKF;

	public const int PFNJJBIFMEH = 3;

	private uint KGHONPLFLHP;

	public const int OAGMJJIGLHF = 4;

	private uint EMPOALIKOMG;

	[DebuggerNonUserCode]
	public static MessageParser<OJJFHANCMMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TicketRaidBuffCReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HFKCHKILLKL
	{
		get
		{
			return HLMOOHMGLKF;
		}
		set
		{
			HLMOOHMGLKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMBOOCAKKOK
	{
		get
		{
			return KGHONPLFLHP;
		}
		set
		{
			KGHONPLFLHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NPFGEPBGDKH => HFKCHKILLKL;

	public uint BFMADEDGIKL => EMBOOCAKKOK;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	[DebuggerNonUserCode]
	public OJJFHANCMMH(OJJFHANCMMH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HLMOOHMGLKF = FAGMGGJEEDO.HLMOOHMGLKF;
		KGHONPLFLHP = FAGMGGJEEDO.KGHONPLFLHP;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
	}

	[DebuggerNonUserCode]
	public OJJFHANCMMH Clone()
	{
		return new OJJFHANCMMH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OJJFHANCMMH FAGMGGJEEDO)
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
		if (HFKCHKILLKL != FAGMGGJEEDO.HFKCHKILLKL)
		{
			return false;
		}
		if (EMBOOCAKKOK != FAGMGGJEEDO.EMBOOCAKKOK)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OJJFHANCMMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFKCHKILLKL != 0)
			{
				HFKCHKILLKL = FAGMGGJEEDO.HFKCHKILLKL;
			}
			if (FAGMGGJEEDO.EMBOOCAKKOK != 0)
			{
				EMBOOCAKKOK = FAGMGGJEEDO.EMBOOCAKKOK;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OJJFHANCMMH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HFKCHKILLKL != 0)
		{
			num ^= HFKCHKILLKL.GetHashCode();
		}
		if (EMBOOCAKKOK != 0)
		{
			num ^= EMBOOCAKKOK.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		return num;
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
				HFKCHKILLKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EMBOOCAKKOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HFKCHKILLKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFKCHKILLKL);
		}
		if (EMBOOCAKKOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMBOOCAKKOK);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJJFHANCMMH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HFKCHKILLKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFKCHKILLKL);
		}
		if (EMBOOCAKKOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EMBOOCAKKOK);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
	}
}
