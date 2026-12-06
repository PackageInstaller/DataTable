using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KDDFIMOJALL : FNJFJGIKAEC, IMessage<KDDFIMOJALL>, IMessage, IEquatable<KDDFIMOJALL>, IDeepCloneable<KDDFIMOJALL>
{
	private static readonly MessageParser<KDDFIMOJALL> MMNJJHHIGGP = new MessageParser<KDDFIMOJALL>(() => new KDDFIMOJALL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AIKNDDGBIDL = 2;

	private uint EKHGKBKCIMK;

	public const int KABMLCBBEMG = 3;

	private uint FLKLKIFGNNH;

	public const int LKLGFFBMGNN = 4;

	private uint BLBHJKJBAKM;

	public const int IBBIHMDJMON = 5;

	private uint PCFPMIJGFPO;

	public const int BPFHBNEFGNO = 6;

	private double LGAAFAJPLEE;

	[DebuggerNonUserCode]
	public static MessageParser<KDDFIMOJALL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleWeaponBreakReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HHCCPINIOMA
	{
		get
		{
			return EKHGKBKCIMK;
		}
		set
		{
			EKHGKBKCIMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLDPNDHMGMO
	{
		get
		{
			return FLKLKIFGNNH;
		}
		set
		{
			FLKLKIFGNNH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public double OIONPMGFGGK
	{
		get
		{
			return LGAAFAJPLEE;
		}
		set
		{
			LGAAFAJPLEE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JFAPFGPBLIB => HHCCPINIOMA;

	public uint GFIJHLCFOMD => HLDPNDHMGMO;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public double HGBFLAPDKOG => OIONPMGFGGK;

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
				HHCCPINIOMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HLDPNDHMGMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 49u:
				OIONPMGFGGK = NJLELAOLJLP.ReadDouble();
				break;
			}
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
		if (HHCCPINIOMA != 0)
		{
			num ^= HHCCPINIOMA.GetHashCode();
		}
		if (HLDPNDHMGMO != 0)
		{
			num ^= HLDPNDHMGMO.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (OIONPMGFGGK != 0.0)
		{
			num ^= OIONPMGFGGK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDDFIMOJALL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HHCCPINIOMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HHCCPINIOMA);
		}
		if (HLDPNDHMGMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HLDPNDHMGMO);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (OIONPMGFGGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(OIONPMGFGGK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KDDFIMOJALL(KDDFIMOJALL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EKHGKBKCIMK = FAGMGGJEEDO.EKHGKBKCIMK;
		FLKLKIFGNNH = FAGMGGJEEDO.FLKLKIFGNNH;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		LGAAFAJPLEE = FAGMGGJEEDO.LGAAFAJPLEE;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KDDFIMOJALL()
	{
	}

	[DebuggerNonUserCode]
	public KDDFIMOJALL Clone()
	{
		return new KDDFIMOJALL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDDFIMOJALL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HHCCPINIOMA != 0)
			{
				HHCCPINIOMA = FAGMGGJEEDO.HHCCPINIOMA;
			}
			if (FAGMGGJEEDO.HLDPNDHMGMO != 0)
			{
				HLDPNDHMGMO = FAGMGGJEEDO.HLDPNDHMGMO;
			}
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
			if (FAGMGGJEEDO.OIONPMGFGGK != 0.0)
			{
				OIONPMGFGGK = FAGMGGJEEDO.OIONPMGFGGK;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KDDFIMOJALL FAGMGGJEEDO)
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
		if (HHCCPINIOMA != FAGMGGJEEDO.HHCCPINIOMA)
		{
			return false;
		}
		if (HLDPNDHMGMO != FAGMGGJEEDO.HLDPNDHMGMO)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (OIONPMGFGGK != FAGMGGJEEDO.OIONPMGFGGK)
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
		if (HHCCPINIOMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHCCPINIOMA);
		}
		if (HLDPNDHMGMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLDPNDHMGMO);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (OIONPMGFGGK != 0.0)
		{
			num += 9;
		}
		return num;
	}
}
