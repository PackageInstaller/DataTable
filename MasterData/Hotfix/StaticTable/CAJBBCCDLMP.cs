using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAJBBCCDLMP : FNJFJGIKAEC, IMessage<CAJBBCCDLMP>, IMessage, IEquatable<CAJBBCCDLMP>, IDeepCloneable<CAJBBCCDLMP>
{
	private static readonly MessageParser<CAJBBCCDLMP> MMNJJHHIGGP = new MessageParser<CAJBBCCDLMP>(() => new CAJBBCCDLMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BADHNPBLCED = 2;

	private uint LJCIAGCAIDH;

	public const int CNAKOOHGKGC = 3;

	private uint LBCIKIHJOFI;

	public const int MHNDFALICAG = 4;

	private bool MKLGKNIFGOI;

	public const int IFLAIJMBCOE = 5;

	private uint DJNNLILANDA;

	[DebuggerNonUserCode]
	public static MessageParser<CAJBBCCDLMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DaynightWeatherReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJNKMNDPAGE
	{
		get
		{
			return LBCIKIHJOFI;
		}
		set
		{
			LBCIKIHJOFI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CKLDEEMEOLH
	{
		get
		{
			return MKLGKNIFGOI;
		}
		set
		{
			MKLGKNIFGOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICBMOLFPHOF
	{
		get
		{
			return DJNNLILANDA;
		}
		set
		{
			DJNNLILANDA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBMOLPPDAGM => KCLNHFELMPA;

	public uint NLIAADIHNPK => CJNKMNDPAGE;

	public bool DNCFDNLIBKJ => CKLDEEMEOLH;

	public uint MLIFPOFBLAD => ICBMOLFPHOF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (CJNKMNDPAGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CJNKMNDPAGE);
		}
		if (CKLDEEMEOLH)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(CKLDEEMEOLH);
		}
		if (ICBMOLFPHOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ICBMOLFPHOF);
		}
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
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CJNKMNDPAGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CKLDEEMEOLH = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				ICBMOLFPHOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAJBBCCDLMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KCLNHFELMPA != 0)
			{
				KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
			}
			if (FAGMGGJEEDO.CJNKMNDPAGE != 0)
			{
				CJNKMNDPAGE = FAGMGGJEEDO.CJNKMNDPAGE;
			}
			if (FAGMGGJEEDO.CKLDEEMEOLH)
			{
				CKLDEEMEOLH = FAGMGGJEEDO.CKLDEEMEOLH;
			}
			if (FAGMGGJEEDO.ICBMOLFPHOF != 0)
			{
				ICBMOLFPHOF = FAGMGGJEEDO.ICBMOLFPHOF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (CJNKMNDPAGE != 0)
		{
			num ^= CJNKMNDPAGE.GetHashCode();
		}
		if (CKLDEEMEOLH)
		{
			num ^= CKLDEEMEOLH.GetHashCode();
		}
		if (ICBMOLFPHOF != 0)
		{
			num ^= ICBMOLFPHOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CAJBBCCDLMP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (CJNKMNDPAGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJNKMNDPAGE);
		}
		if (CKLDEEMEOLH)
		{
			num += 2;
		}
		if (ICBMOLFPHOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICBMOLFPHOF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CAJBBCCDLMP(CAJBBCCDLMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		LBCIKIHJOFI = FAGMGGJEEDO.LBCIKIHJOFI;
		MKLGKNIFGOI = FAGMGGJEEDO.MKLGKNIFGOI;
		DJNNLILANDA = FAGMGGJEEDO.DJNNLILANDA;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAJBBCCDLMP FAGMGGJEEDO)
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
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (CJNKMNDPAGE != FAGMGGJEEDO.CJNKMNDPAGE)
		{
			return false;
		}
		if (CKLDEEMEOLH != FAGMGGJEEDO.CKLDEEMEOLH)
		{
			return false;
		}
		if (ICBMOLFPHOF != FAGMGGJEEDO.ICBMOLFPHOF)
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
	public CAJBBCCDLMP Clone()
	{
		return new CAJBBCCDLMP(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAJBBCCDLMP);
	}
}
