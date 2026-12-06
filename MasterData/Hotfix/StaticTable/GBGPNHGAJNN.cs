using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GBGPNHGAJNN : FNJFJGIKAEC, IMessage<GBGPNHGAJNN>, IMessage, IEquatable<GBGPNHGAJNN>, IDeepCloneable<GBGPNHGAJNN>
{
	private static readonly MessageParser<GBGPNHGAJNN> MMNJJHHIGGP = new MessageParser<GBGPNHGAJNN>(() => new GBGPNHGAJNN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BIHBNDJEENO = 2;

	private uint PMKBDEBNCOH;

	public const int AFJPPOGIFNI = 3;

	private uint HHIBMDDJLPI;

	public const int IHMMGMFICLK = 4;

	private uint ECGGNMJIMMH;

	public const int NPEINPHOHJF = 5;

	private uint AJDCDAOBLGC;

	public const int LCDKOGAILNM = 6;

	private uint KGMDLEPNFGO;

	public const int IGPDMKMCDHJ = 7;

	private uint DKANABDBLHK;

	[DebuggerNonUserCode]
	public static MessageParser<GBGPNHGAJNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunSimulationTurnReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EPCLKKMLIGM
	{
		get
		{
			return PMKBDEBNCOH;
		}
		set
		{
			PMKBDEBNCOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KPHOFLLPCED
	{
		get
		{
			return HHIBMDDJLPI;
		}
		set
		{
			HHIBMDDJLPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAJKINGCJIK
	{
		get
		{
			return ECGGNMJIMMH;
		}
		set
		{
			ECGGNMJIMMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPGKHIJLAOO
	{
		get
		{
			return AJDCDAOBLGC;
		}
		set
		{
			AJDCDAOBLGC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHELAJGKGPD
	{
		get
		{
			return KGMDLEPNFGO;
		}
		set
		{
			KGMDLEPNFGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMNLKPLHENL
	{
		get
		{
			return DKANABDBLHK;
		}
		set
		{
			DKANABDBLHK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PJELNKOEPGD => EPCLKKMLIGM;

	public uint HHIMMLNBLBA => KPHOFLLPCED;

	public uint COCAOEHEPHD => PAJKINGCJIK;

	public uint CLBIDLENIJB => IPGKHIJLAOO;

	public uint CLOELDFJBIA => LHELAJGKGPD;

	public uint NFNEOAFHFHI => MMNLKPLHENL;

	[DebuggerNonUserCode]
	public GBGPNHGAJNN Clone()
	{
		return new GBGPNHGAJNN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EPCLKKMLIGM != 0)
		{
			num ^= EPCLKKMLIGM.GetHashCode();
		}
		if (KPHOFLLPCED != 0)
		{
			num ^= KPHOFLLPCED.GetHashCode();
		}
		if (PAJKINGCJIK != 0)
		{
			num ^= PAJKINGCJIK.GetHashCode();
		}
		if (IPGKHIJLAOO != 0)
		{
			num ^= IPGKHIJLAOO.GetHashCode();
		}
		if (LHELAJGKGPD != 0)
		{
			num ^= LHELAJGKGPD.GetHashCode();
		}
		if (MMNLKPLHENL != 0)
		{
			num ^= MMNLKPLHENL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GBGPNHGAJNN FAGMGGJEEDO)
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
		if (EPCLKKMLIGM != FAGMGGJEEDO.EPCLKKMLIGM)
		{
			return false;
		}
		if (KPHOFLLPCED != FAGMGGJEEDO.KPHOFLLPCED)
		{
			return false;
		}
		if (PAJKINGCJIK != FAGMGGJEEDO.PAJKINGCJIK)
		{
			return false;
		}
		if (IPGKHIJLAOO != FAGMGGJEEDO.IPGKHIJLAOO)
		{
			return false;
		}
		if (LHELAJGKGPD != FAGMGGJEEDO.LHELAJGKGPD)
		{
			return false;
		}
		if (MMNLKPLHENL != FAGMGGJEEDO.MMNLKPLHENL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBGPNHGAJNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EPCLKKMLIGM != 0)
			{
				EPCLKKMLIGM = FAGMGGJEEDO.EPCLKKMLIGM;
			}
			if (FAGMGGJEEDO.KPHOFLLPCED != 0)
			{
				KPHOFLLPCED = FAGMGGJEEDO.KPHOFLLPCED;
			}
			if (FAGMGGJEEDO.PAJKINGCJIK != 0)
			{
				PAJKINGCJIK = FAGMGGJEEDO.PAJKINGCJIK;
			}
			if (FAGMGGJEEDO.IPGKHIJLAOO != 0)
			{
				IPGKHIJLAOO = FAGMGGJEEDO.IPGKHIJLAOO;
			}
			if (FAGMGGJEEDO.LHELAJGKGPD != 0)
			{
				LHELAJGKGPD = FAGMGGJEEDO.LHELAJGKGPD;
			}
			if (FAGMGGJEEDO.MMNLKPLHENL != 0)
			{
				MMNLKPLHENL = FAGMGGJEEDO.MMNLKPLHENL;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GBGPNHGAJNN(GBGPNHGAJNN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PMKBDEBNCOH = FAGMGGJEEDO.PMKBDEBNCOH;
		HHIBMDDJLPI = FAGMGGJEEDO.HHIBMDDJLPI;
		ECGGNMJIMMH = FAGMGGJEEDO.ECGGNMJIMMH;
		AJDCDAOBLGC = FAGMGGJEEDO.AJDCDAOBLGC;
		KGMDLEPNFGO = FAGMGGJEEDO.KGMDLEPNFGO;
		DKANABDBLHK = FAGMGGJEEDO.DKANABDBLHK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBGPNHGAJNN);
	}

	[DebuggerNonUserCode]
	public GBGPNHGAJNN()
	{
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
				EPCLKKMLIGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KPHOFLLPCED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PAJKINGCJIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IPGKHIJLAOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LHELAJGKGPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MMNLKPLHENL = NJLELAOLJLP.ReadUInt32();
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
		if (EPCLKKMLIGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPCLKKMLIGM);
		}
		if (KPHOFLLPCED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHOFLLPCED);
		}
		if (PAJKINGCJIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAJKINGCJIK);
		}
		if (IPGKHIJLAOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPGKHIJLAOO);
		}
		if (LHELAJGKGPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHELAJGKGPD);
		}
		if (MMNLKPLHENL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMNLKPLHENL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EPCLKKMLIGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EPCLKKMLIGM);
		}
		if (KPHOFLLPCED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KPHOFLLPCED);
		}
		if (PAJKINGCJIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PAJKINGCJIK);
		}
		if (IPGKHIJLAOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IPGKHIJLAOO);
		}
		if (LHELAJGKGPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LHELAJGKGPD);
		}
		if (MMNLKPLHENL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MMNLKPLHENL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
