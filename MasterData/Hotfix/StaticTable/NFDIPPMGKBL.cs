using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFDIPPMGKBL : FNJFJGIKAEC, IMessage<NFDIPPMGKBL>, IMessage, IEquatable<NFDIPPMGKBL>, IDeepCloneable<NFDIPPMGKBL>
{
	private static readonly MessageParser<NFDIPPMGKBL> MMNJJHHIGGP = new MessageParser<NFDIPPMGKBL>(() => new NFDIPPMGKBL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int GPAHCEKJFDJ = 3;

	private uint KNKIHEFAGNA;

	public const int OIOIAIJKDPD = 4;

	private static readonly MapField<uint, uint>.Codec DJPIEEKCEPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> PBIAOLFIJOP = new MapField<uint, uint>();

	public const int AEAOGOCDAFK = 5;

	private uint PHDMEAKOOFO;

	[DebuggerNonUserCode]
	public static MessageParser<NFDIPPMGKBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpUnlockRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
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
	public MapField<uint, uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public uint NOHOBCPNLCB
	{
		get
		{
			return PHDMEAKOOFO;
		}
		set
		{
			PHDMEAKOOFO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint LDEGPPKONFJ => PCILPNCKCPP;

	public MapField<uint, uint> CICBJAGANKJ => HFECNFHCGGM;

	public uint DHHFGFLMJFF => NOHOBCPNLCB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (PCILPNCKCPP != 0)
		{
			num ^= PCILPNCKCPP.GetHashCode();
		}
		num ^= HFECNFHCGGM.GetHashCode();
		if (NOHOBCPNLCB != 0)
		{
			num ^= NOHOBCPNLCB.GetHashCode();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, DJPIEEKCEPK);
				break;
			case 40u:
				NOHOBCPNLCB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFDIPPMGKBL);
	}

	[DebuggerNonUserCode]
	public NFDIPPMGKBL Clone()
	{
		return new NFDIPPMGKBL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (PCILPNCKCPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
		}
		num += PBIAOLFIJOP.CalculateSize(DJPIEEKCEPK);
		if (NOHOBCPNLCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHOBCPNLCB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NFDIPPMGKBL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFDIPPMGKBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.PCILPNCKCPP != 0)
			{
				PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
			}
			PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
			if (FAGMGGJEEDO.NOHOBCPNLCB != 0)
			{
				NOHOBCPNLCB = FAGMGGJEEDO.NOHOBCPNLCB;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NFDIPPMGKBL FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
		{
			return false;
		}
		if (!HFECNFHCGGM.Equals(FAGMGGJEEDO.HFECNFHCGGM))
		{
			return false;
		}
		if (NOHOBCPNLCB != FAGMGGJEEDO.NOHOBCPNLCB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NFDIPPMGKBL(NFDIPPMGKBL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		PHDMEAKOOFO = FAGMGGJEEDO.PHDMEAKOOFO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (PCILPNCKCPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, DJPIEEKCEPK);
		if (NOHOBCPNLCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NOHOBCPNLCB);
		}
	}
}
