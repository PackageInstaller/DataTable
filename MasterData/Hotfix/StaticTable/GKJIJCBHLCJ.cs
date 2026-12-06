using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GKJIJCBHLCJ : FNJFJGIKAEC, IMessage<GKJIJCBHLCJ>, IMessage, IEquatable<GKJIJCBHLCJ>, IDeepCloneable<GKJIJCBHLCJ>
{
	private static readonly MessageParser<GKJIJCBHLCJ> MMNJJHHIGGP = new MessageParser<GKJIJCBHLCJ>(() => new GKJIJCBHLCJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int MPKBPMGNOCF = 3;

	private uint KOCLEFDIPJE;

	[DebuggerNonUserCode]
	public static MessageParser<GKJIJCBHLCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemSouvenirReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DFEKCBIBJAI
	{
		get
		{
			return KOCLEFDIPJE;
		}
		set
		{
			KOCLEFDIPJE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint OPLCEEHMELG => DFEKCBIBJAI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GKJIJCBHLCJ FAGMGGJEEDO)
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
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (DFEKCBIBJAI != FAGMGGJEEDO.DFEKCBIBJAI)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GKJIJCBHLCJ(GKJIJCBHLCJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		KOCLEFDIPJE = FAGMGGJEEDO.KOCLEFDIPJE;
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DFEKCBIBJAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GKJIJCBHLCJ Clone()
	{
		return new GKJIJCBHLCJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (DFEKCBIBJAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFEKCBIBJAI);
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
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (DFEKCBIBJAI != 0)
		{
			num ^= DFEKCBIBJAI.GetHashCode();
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
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (DFEKCBIBJAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DFEKCBIBJAI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKJIJCBHLCJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKJIJCBHLCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.DFEKCBIBJAI != 0)
			{
				DFEKCBIBJAI = FAGMGGJEEDO.DFEKCBIBJAI;
			}
		}
	}

	[DebuggerNonUserCode]
	public GKJIJCBHLCJ()
	{
	}
}
