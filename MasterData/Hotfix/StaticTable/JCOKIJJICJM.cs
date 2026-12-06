using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCOKIJJICJM : FNJFJGIKAEC, IMessage<JCOKIJJICJM>, IMessage, IEquatable<JCOKIJJICJM>, IDeepCloneable<JCOKIJJICJM>
{
	private static readonly MessageParser<JCOKIJJICJM> MMNJJHHIGGP = new MessageParser<JCOKIJJICJM>(() => new JCOKIJJICJM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PFFENFIKGGF = 2;

	private uint DCAOAMKOKBE;

	public const int GPJAEIMEFGG = 3;

	private uint NBNGNDFIMDL;

	public const int ANHEJGGPGEF = 4;

	private uint NJLOIHHEDON;

	[DebuggerNonUserCode]
	public static MessageParser<JCOKIJJICJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalEnemyDeckReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ANNLMINCDLC
	{
		get
		{
			return DCAOAMKOKBE;
		}
		set
		{
			DCAOAMKOKBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIJNBFHEKJB
	{
		get
		{
			return NBNGNDFIMDL;
		}
		set
		{
			NBNGNDFIMDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KPKKJEPOBKD
	{
		get
		{
			return NJLOIHHEDON;
		}
		set
		{
			NJLOIHHEDON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CAJDBGPCNEE => ANNLMINCDLC;

	public uint DAGBJJMCGKH => LIJNBFHEKJB;

	public uint JAPFFOLHDPD => KPKKJEPOBKD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ANNLMINCDLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANNLMINCDLC);
		}
		if (LIJNBFHEKJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIJNBFHEKJB);
		}
		if (KPKKJEPOBKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCOKIJJICJM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ANNLMINCDLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ANNLMINCDLC);
		}
		if (LIJNBFHEKJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LIJNBFHEKJB);
		}
		if (KPKKJEPOBKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
		}
	}

	[DebuggerNonUserCode]
	public JCOKIJJICJM(JCOKIJJICJM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DCAOAMKOKBE = FAGMGGJEEDO.DCAOAMKOKBE;
		NBNGNDFIMDL = FAGMGGJEEDO.NBNGNDFIMDL;
		NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
	}

	[DebuggerNonUserCode]
	public JCOKIJJICJM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCOKIJJICJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ANNLMINCDLC != 0)
			{
				ANNLMINCDLC = FAGMGGJEEDO.ANNLMINCDLC;
			}
			if (FAGMGGJEEDO.LIJNBFHEKJB != 0)
			{
				LIJNBFHEKJB = FAGMGGJEEDO.LIJNBFHEKJB;
			}
			if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
			{
				KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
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
		if (ANNLMINCDLC != 0)
		{
			num ^= ANNLMINCDLC.GetHashCode();
		}
		if (LIJNBFHEKJB != 0)
		{
			num ^= LIJNBFHEKJB.GetHashCode();
		}
		if (KPKKJEPOBKD != 0)
		{
			num ^= KPKKJEPOBKD.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JCOKIJJICJM FAGMGGJEEDO)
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
		if (ANNLMINCDLC != FAGMGGJEEDO.ANNLMINCDLC)
		{
			return false;
		}
		if (LIJNBFHEKJB != FAGMGGJEEDO.LIJNBFHEKJB)
		{
			return false;
		}
		if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JCOKIJJICJM Clone()
	{
		return new JCOKIJJICJM(this);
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
				ANNLMINCDLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LIJNBFHEKJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
