using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNBAPPOCIFG : FNJFJGIKAEC, IMessage<LNBAPPOCIFG>, IMessage, IEquatable<LNBAPPOCIFG>, IDeepCloneable<LNBAPPOCIFG>
{
	private static readonly MessageParser<LNBAPPOCIFG> MMNJJHHIGGP = new MessageParser<LNBAPPOCIFG>(() => new LNBAPPOCIFG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GAFEFBHAMMB = 2;

	private uint FHCFOCIGPMD;

	public const int AJMNFJONGLE = 3;

	private uint HMNDEJPFFAE;

	[DebuggerNonUserCode]
	public static MessageParser<LNBAPPOCIFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PriceOffBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FDFHHJIPMLA
	{
		get
		{
			return FHCFOCIGPMD;
		}
		set
		{
			FHCFOCIGPMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBCBNPACHGJ
	{
		get
		{
			return HMNDEJPFFAE;
		}
		set
		{
			HMNDEJPFFAE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GHAACHCIJCJ => FDFHHJIPMLA;

	public uint BDNBLOEGKKA => HBCBNPACHGJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FDFHHJIPMLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FDFHHJIPMLA);
		}
		if (HBCBNPACHGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBCBNPACHGJ);
		}
	}

	[DebuggerNonUserCode]
	public LNBAPPOCIFG Clone()
	{
		return new LNBAPPOCIFG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBAPPOCIFG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBAPPOCIFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FDFHHJIPMLA != 0)
			{
				FDFHHJIPMLA = FAGMGGJEEDO.FDFHHJIPMLA;
			}
			if (FAGMGGJEEDO.HBCBNPACHGJ != 0)
			{
				HBCBNPACHGJ = FAGMGGJEEDO.HBCBNPACHGJ;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LNBAPPOCIFG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LNBAPPOCIFG FAGMGGJEEDO)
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
		if (FDFHHJIPMLA != FAGMGGJEEDO.FDFHHJIPMLA)
		{
			return false;
		}
		if (HBCBNPACHGJ != FAGMGGJEEDO.HBCBNPACHGJ)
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
		if (FDFHHJIPMLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDFHHJIPMLA);
		}
		if (HBCBNPACHGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBCBNPACHGJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FDFHHJIPMLA != 0)
		{
			num ^= FDFHHJIPMLA.GetHashCode();
		}
		if (HBCBNPACHGJ != 0)
		{
			num ^= HBCBNPACHGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LNBAPPOCIFG(LNBAPPOCIFG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FHCFOCIGPMD = FAGMGGJEEDO.FHCFOCIGPMD;
		HMNDEJPFFAE = FAGMGGJEEDO.HMNDEJPFFAE;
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
				FDFHHJIPMLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HBCBNPACHGJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
