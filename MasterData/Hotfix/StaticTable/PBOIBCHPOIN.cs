using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBOIBCHPOIN : FNJFJGIKAEC, IMessage<PBOIBCHPOIN>, IMessage, IEquatable<PBOIBCHPOIN>, IDeepCloneable<PBOIBCHPOIN>
{
	private static readonly MessageParser<PBOIBCHPOIN> MMNJJHHIGGP = new MessageParser<PBOIBCHPOIN>(() => new PBOIBCHPOIN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MPHAKEKDLKF = 2;

	private uint NDENKBKHNPD;

	[DebuggerNonUserCode]
	public static MessageParser<PBOIBCHPOIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryByDateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MGKLKPAPDAB
	{
		get
		{
			return NDENKBKHNPD;
		}
		set
		{
			NDENKBKHNPD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IPKAPGCLKJA => MGKLKPAPDAB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MGKLKPAPDAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MGKLKPAPDAB);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBOIBCHPOIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MGKLKPAPDAB != 0)
			{
				MGKLKPAPDAB = FAGMGGJEEDO.MGKLKPAPDAB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBOIBCHPOIN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MGKLKPAPDAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGKLKPAPDAB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PBOIBCHPOIN FAGMGGJEEDO)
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
		if (MGKLKPAPDAB != FAGMGGJEEDO.MGKLKPAPDAB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MGKLKPAPDAB != 0)
		{
			num ^= MGKLKPAPDAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PBOIBCHPOIN()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				MGKLKPAPDAB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PBOIBCHPOIN(PBOIBCHPOIN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NDENKBKHNPD = FAGMGGJEEDO.NDENKBKHNPD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PBOIBCHPOIN Clone()
	{
		return new PBOIBCHPOIN(this);
	}
}
