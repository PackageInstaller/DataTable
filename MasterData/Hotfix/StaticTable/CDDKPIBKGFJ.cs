using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CDDKPIBKGFJ : FNJFJGIKAEC, IMessage<CDDKPIBKGFJ>, IMessage, IEquatable<CDDKPIBKGFJ>, IDeepCloneable<CDDKPIBKGFJ>
{
	private static readonly MessageParser<CDDKPIBKGFJ> MMNJJHHIGGP = new MessageParser<CDDKPIBKGFJ>(() => new CDDKPIBKGFJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DOCHKNOMADI = 2;

	private uint AIPNPGJLHDO;

	[DebuggerNonUserCode]
	public static MessageParser<CDDKPIBKGFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoAvatarReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AKFJJPOBKKG
	{
		get
		{
			return AIPNPGJLHDO;
		}
		set
		{
			AIPNPGJLHDO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AFCNNBHAJKO => AKFJJPOBKKG;

	[DebuggerNonUserCode]
	public CDDKPIBKGFJ Clone()
	{
		return new CDDKPIBKGFJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDDKPIBKGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AKFJJPOBKKG != 0)
			{
				AKFJJPOBKKG = FAGMGGJEEDO.AKFJJPOBKKG;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AKFJJPOBKKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKFJJPOBKKG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CDDKPIBKGFJ FAGMGGJEEDO)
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
		if (AKFJJPOBKKG != FAGMGGJEEDO.AKFJJPOBKKG)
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
		if (AKFJJPOBKKG != 0)
		{
			num ^= AKFJJPOBKKG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDDKPIBKGFJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AKFJJPOBKKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKFJJPOBKKG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CDDKPIBKGFJ()
	{
	}

	[DebuggerNonUserCode]
	public CDDKPIBKGFJ(CDDKPIBKGFJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIPNPGJLHDO = FAGMGGJEEDO.AIPNPGJLHDO;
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
				AKFJJPOBKKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
