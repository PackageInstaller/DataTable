using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DJJDJDPOFEP : FNJFJGIKAEC, IMessage<DJJDJDPOFEP>, IMessage, IEquatable<DJJDJDPOFEP>, IDeepCloneable<DJJDJDPOFEP>
{
	private static readonly MessageParser<DJJDJDPOFEP> MMNJJHHIGGP = new MessageParser<DJJDJDPOFEP>(() => new DJJDJDPOFEP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JOCJLIIFEKL = 2;

	private string JDGHCDEJDMK = "";

	[DebuggerNonUserCode]
	public static MessageParser<DJJDJDPOFEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BEDKNNMLHEO
	{
		get
		{
			return JDGHCDEJDMK;
		}
		set
		{
			JDGHCDEJDMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MFGGMCDBMPC => BEDKNNMLHEO;

	[DebuggerNonUserCode]
	public DJJDJDPOFEP()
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
			case 18u:
				BEDKNNMLHEO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DJJDJDPOFEP FAGMGGJEEDO)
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
		if (BEDKNNMLHEO != FAGMGGJEEDO.BEDKNNMLHEO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BEDKNNMLHEO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BEDKNNMLHEO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJJDJDPOFEP);
	}

	[DebuggerNonUserCode]
	public DJJDJDPOFEP(DJJDJDPOFEP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JDGHCDEJDMK = FAGMGGJEEDO.JDGHCDEJDMK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BEDKNNMLHEO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEDKNNMLHEO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJJDJDPOFEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BEDKNNMLHEO.Length != 0)
			{
				BEDKNNMLHEO = FAGMGGJEEDO.BEDKNNMLHEO;
			}
		}
	}

	[DebuggerNonUserCode]
	public DJJDJDPOFEP Clone()
	{
		return new DJJDJDPOFEP(this);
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
		if (BEDKNNMLHEO.Length != 0)
		{
			num ^= BEDKNNMLHEO.GetHashCode();
		}
		return num;
	}
}
