using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MDJHLEGLEKI : FNJFJGIKAEC, IMessage<MDJHLEGLEKI>, IMessage, IEquatable<MDJHLEGLEKI>, IDeepCloneable<MDJHLEGLEKI>
{
	private static readonly MessageParser<MDJHLEGLEKI> MMNJJHHIGGP = new MessageParser<MDJHLEGLEKI>(() => new MDJHLEGLEKI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOJOCCODOF = 2;

	private uint OKCIGEFNANL;

	public const int DKOAKKCADLN = 3;

	private uint IDELMENLGFH;

	public const int EPLJBJDIPBM = 4;

	private uint FJDCENHEGFK;

	[DebuggerNonUserCode]
	public static MessageParser<MDJHLEGLEKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspWarningReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint POLIDOEFEMO
	{
		get
		{
			return IDELMENLGFH;
		}
		set
		{
			IDELMENLGFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHKMMIGNLGM
	{
		get
		{
			return FJDCENHEGFK;
		}
		set
		{
			FJDCENHEGFK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint OHFIHPNOKHA => POLIDOEFEMO;

	public uint FLHBNICOEMH => DHKMMIGNLGM;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MDJHLEGLEKI()
	{
	}

	[DebuggerNonUserCode]
	public MDJHLEGLEKI(MDJHLEGLEKI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		IDELMENLGFH = FAGMGGJEEDO.IDELMENLGFH;
		FJDCENHEGFK = FAGMGGJEEDO.FJDCENHEGFK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDJHLEGLEKI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MDJHLEGLEKI Clone()
	{
		return new MDJHLEGLEKI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MDJHLEGLEKI FAGMGGJEEDO)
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
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (POLIDOEFEMO != FAGMGGJEEDO.POLIDOEFEMO)
		{
			return false;
		}
		if (DHKMMIGNLGM != FAGMGGJEEDO.DHKMMIGNLGM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (POLIDOEFEMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POLIDOEFEMO);
		}
		if (DHKMMIGNLGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHKMMIGNLGM);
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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				POLIDOEFEMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DHKMMIGNLGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (POLIDOEFEMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(POLIDOEFEMO);
		}
		if (DHKMMIGNLGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DHKMMIGNLGM);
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
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (POLIDOEFEMO != 0)
		{
			num ^= POLIDOEFEMO.GetHashCode();
		}
		if (DHKMMIGNLGM != 0)
		{
			num ^= DHKMMIGNLGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MDJHLEGLEKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
			{
				MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
			}
			if (FAGMGGJEEDO.POLIDOEFEMO != 0)
			{
				POLIDOEFEMO = FAGMGGJEEDO.POLIDOEFEMO;
			}
			if (FAGMGGJEEDO.DHKMMIGNLGM != 0)
			{
				DHKMMIGNLGM = FAGMGGJEEDO.DHKMMIGNLGM;
			}
		}
	}
}
