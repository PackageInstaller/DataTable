using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGEACLJDDHN : FNJFJGIKAEC, IMessage<PGEACLJDDHN>, IMessage, IEquatable<PGEACLJDDHN>, IDeepCloneable<PGEACLJDDHN>, OCKHJIPBLAO
{
	private static readonly MessageParser<PGEACLJDDHN> MMNJJHHIGGP = new MessageParser<PGEACLJDDHN>(() => new PGEACLJDDHN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IELLCPAEPDJ = 2;

	private int LGJPPFIFKDN;

	[DebuggerNonUserCode]
	public static MessageParser<PGEACLJDDHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleHealReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DIEIEKHNMMP
	{
		get
		{
			return LGJPPFIFKDN;
		}
		set
		{
			LGJPPFIFKDN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int DIFFFIPGIOO => DIEIEKHNMMP;

	[DebuggerNonUserCode]
	public bool Equals(PGEACLJDDHN FAGMGGJEEDO)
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
		if (DIEIEKHNMMP != FAGMGGJEEDO.DIEIEKHNMMP)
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
		if (DIEIEKHNMMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DIEIEKHNMMP);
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
		if (DIEIEKHNMMP != 0)
		{
			num ^= DIEIEKHNMMP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PGEACLJDDHN(PGEACLJDDHN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LGJPPFIFKDN = FAGMGGJEEDO.LGJPPFIFKDN;
	}

	[DebuggerNonUserCode]
	public PGEACLJDDHN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGEACLJDDHN);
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
		if (DIEIEKHNMMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DIEIEKHNMMP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				DIEIEKHNMMP = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGEACLJDDHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DIEIEKHNMMP != 0)
			{
				DIEIEKHNMMP = FAGMGGJEEDO.DIEIEKHNMMP;
			}
		}
	}

	[DebuggerNonUserCode]
	public PGEACLJDDHN Clone()
	{
		return new PGEACLJDDHN(this);
	}

	public void Init()
	{
	}
}
