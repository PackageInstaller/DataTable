using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CENFLCBEMEH : FNJFJGIKAEC, IMessage<CENFLCBEMEH>, IMessage, IEquatable<CENFLCBEMEH>, IDeepCloneable<CENFLCBEMEH>
{
	private static readonly MessageParser<CENFLCBEMEH> MMNJJHHIGGP = new MessageParser<CENFLCBEMEH>(() => new CENFLCBEMEH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MNEPODNEFBP = 2;

	private uint FHIGLDEHKGB;

	public const int OPOMIMPFNHI = 3;

	private uint CPMEEIPPOEH;

	[DebuggerNonUserCode]
	public static MessageParser<CENFLCBEMEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BCEFHHGKEGD
	{
		get
		{
			return FHIGLDEHKGB;
		}
		set
		{
			FHIGLDEHKGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOLPHLKCLKJ
	{
		get
		{
			return CPMEEIPPOEH;
		}
		set
		{
			CPMEEIPPOEH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HFOPLGPBFOI => BCEFHHGKEGD;

	public uint DGOKKNPPEGN => MOLPHLKCLKJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CENFLCBEMEH Clone()
	{
		return new CENFLCBEMEH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BCEFHHGKEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCEFHHGKEGD);
		}
		if (MOLPHLKCLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLPHLKCLKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CENFLCBEMEH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BCEFHHGKEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BCEFHHGKEGD);
		}
		if (MOLPHLKCLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MOLPHLKCLKJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CENFLCBEMEH FAGMGGJEEDO)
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
		if (BCEFHHGKEGD != FAGMGGJEEDO.BCEFHHGKEGD)
		{
			return false;
		}
		if (MOLPHLKCLKJ != FAGMGGJEEDO.MOLPHLKCLKJ)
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
				BCEFHHGKEGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MOLPHLKCLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CENFLCBEMEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BCEFHHGKEGD != 0)
			{
				BCEFHHGKEGD = FAGMGGJEEDO.BCEFHHGKEGD;
			}
			if (FAGMGGJEEDO.MOLPHLKCLKJ != 0)
			{
				MOLPHLKCLKJ = FAGMGGJEEDO.MOLPHLKCLKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public CENFLCBEMEH(CENFLCBEMEH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FHIGLDEHKGB = FAGMGGJEEDO.FHIGLDEHKGB;
		CPMEEIPPOEH = FAGMGGJEEDO.CPMEEIPPOEH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BCEFHHGKEGD != 0)
		{
			num ^= BCEFHHGKEGD.GetHashCode();
		}
		if (MOLPHLKCLKJ != 0)
		{
			num ^= MOLPHLKCLKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CENFLCBEMEH()
	{
	}
}
