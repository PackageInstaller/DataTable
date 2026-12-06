using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NOKDALEEMFG : FNJFJGIKAEC, IMessage<NOKDALEEMFG>, IMessage, IEquatable<NOKDALEEMFG>, IDeepCloneable<NOKDALEEMFG>
{
	private static readonly MessageParser<NOKDALEEMFG> MMNJJHHIGGP = new MessageParser<NOKDALEEMFG>(() => new NOKDALEEMFG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FPJJNAMKMOO = 2;

	private uint EABJONHCPHA;

	public const int MIFCFIALEAD = 3;

	private uint OAMLEMELLFD;

	public const int EKODELLJLCN = 4;

	private uint CBCKEDOJNGL;

	[DebuggerNonUserCode]
	public static MessageParser<NOKDALEEMFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunTacConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DMFENIGJEMD
	{
		get
		{
			return EABJONHCPHA;
		}
		set
		{
			EABJONHCPHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCDOMBOHNFF
	{
		get
		{
			return OAMLEMELLFD;
		}
		set
		{
			OAMLEMELLFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPOAFCFHGPN
	{
		get
		{
			return CBCKEDOJNGL;
		}
		set
		{
			CBCKEDOJNGL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MNJPNIDCOAN => DMFENIGJEMD;

	public uint KLBDBBJFIOC => BCDOMBOHNFF;

	public uint ECEOLJPEHHA => HPOAFCFHGPN;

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
	public void MergeFrom(NOKDALEEMFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DMFENIGJEMD != 0)
			{
				DMFENIGJEMD = FAGMGGJEEDO.DMFENIGJEMD;
			}
			if (FAGMGGJEEDO.BCDOMBOHNFF != 0)
			{
				BCDOMBOHNFF = FAGMGGJEEDO.BCDOMBOHNFF;
			}
			if (FAGMGGJEEDO.HPOAFCFHGPN != 0)
			{
				HPOAFCFHGPN = FAGMGGJEEDO.HPOAFCFHGPN;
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
		if (DMFENIGJEMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMFENIGJEMD);
		}
		if (BCDOMBOHNFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCDOMBOHNFF);
		}
		if (HPOAFCFHGPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPOAFCFHGPN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(NOKDALEEMFG FAGMGGJEEDO)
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
		if (DMFENIGJEMD != FAGMGGJEEDO.DMFENIGJEMD)
		{
			return false;
		}
		if (BCDOMBOHNFF != FAGMGGJEEDO.BCDOMBOHNFF)
		{
			return false;
		}
		if (HPOAFCFHGPN != FAGMGGJEEDO.HPOAFCFHGPN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NOKDALEEMFG Clone()
	{
		return new NOKDALEEMFG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOKDALEEMFG);
	}

	[DebuggerNonUserCode]
	public NOKDALEEMFG(NOKDALEEMFG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EABJONHCPHA = FAGMGGJEEDO.EABJONHCPHA;
		OAMLEMELLFD = FAGMGGJEEDO.OAMLEMELLFD;
		CBCKEDOJNGL = FAGMGGJEEDO.CBCKEDOJNGL;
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
				DMFENIGJEMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BCDOMBOHNFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HPOAFCFHGPN = NJLELAOLJLP.ReadUInt32();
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
		if (DMFENIGJEMD != 0)
		{
			num ^= DMFENIGJEMD.GetHashCode();
		}
		if (BCDOMBOHNFF != 0)
		{
			num ^= BCDOMBOHNFF.GetHashCode();
		}
		if (HPOAFCFHGPN != 0)
		{
			num ^= HPOAFCFHGPN.GetHashCode();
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
		if (DMFENIGJEMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMFENIGJEMD);
		}
		if (BCDOMBOHNFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BCDOMBOHNFF);
		}
		if (HPOAFCFHGPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HPOAFCFHGPN);
		}
	}

	[DebuggerNonUserCode]
	public NOKDALEEMFG()
	{
	}
}
