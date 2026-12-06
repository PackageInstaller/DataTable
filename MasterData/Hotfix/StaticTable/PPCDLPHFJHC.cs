using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PPCDLPHFJHC : FNJFJGIKAEC, IMessage<PPCDLPHFJHC>, IMessage, IEquatable<PPCDLPHFJHC>, IDeepCloneable<PPCDLPHFJHC>
{
	private static readonly MessageParser<PPCDLPHFJHC> MMNJJHHIGGP = new MessageParser<PPCDLPHFJHC>(() => new PPCDLPHFJHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IGBOPAOFCDF = 2;

	private uint BMJHDPNBAFN;

	[DebuggerNonUserCode]
	public static MessageParser<PPCDLPHFJHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGunGroupCareIdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OLOJKOEMGAK
	{
		get
		{
			return BMJHDPNBAFN;
		}
		set
		{
			BMJHDPNBAFN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IMLBKNJIBFE => OLOJKOEMGAK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OLOJKOEMGAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OLOJKOEMGAK);
		}
	}

	[DebuggerNonUserCode]
	public PPCDLPHFJHC(PPCDLPHFJHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BMJHDPNBAFN = FAGMGGJEEDO.BMJHDPNBAFN;
	}

	[DebuggerNonUserCode]
	public PPCDLPHFJHC Clone()
	{
		return new PPCDLPHFJHC(this);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OLOJKOEMGAK != 0)
		{
			num ^= OLOJKOEMGAK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPCDLPHFJHC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPCDLPHFJHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OLOJKOEMGAK != 0)
			{
				OLOJKOEMGAK = FAGMGGJEEDO.OLOJKOEMGAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PPCDLPHFJHC FAGMGGJEEDO)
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
		if (OLOJKOEMGAK != FAGMGGJEEDO.OLOJKOEMGAK)
		{
			return false;
		}
		return true;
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
				OLOJKOEMGAK = NJLELAOLJLP.ReadUInt32();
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
		if (OLOJKOEMGAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLOJKOEMGAK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PPCDLPHFJHC()
	{
	}
}
