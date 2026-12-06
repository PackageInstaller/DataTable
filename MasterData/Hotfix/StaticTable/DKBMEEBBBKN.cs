using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DKBMEEBBBKN : FNJFJGIKAEC, IMessage<DKBMEEBBBKN>, IMessage, IEquatable<DKBMEEBBBKN>, IDeepCloneable<DKBMEEBBBKN>, OCKHJIPBLAO
{
	private static readonly MessageParser<DKBMEEBBBKN> MMNJJHHIGGP = new MessageParser<DKBMEEBBBKN>(() => new DKBMEEBBBKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MFMAAEIEPFG = 2;

	private uint MPBIDBFBGEJ;

	public const int OOBPGEKPEJB = 3;

	private bool BFEJLBDNOAD;

	public const int BGJFOJGBMLF = 4;

	private bool OLDOPJDKCBG;

	[DebuggerNonUserCode]
	public static MessageParser<DKBMEEBBBKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleLogicScriptReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CPBEBGONNPC
	{
		get
		{
			return MPBIDBFBGEJ;
		}
		set
		{
			MPBIDBFBGEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LACIDFCCPGN
	{
		get
		{
			return BFEJLBDNOAD;
		}
		set
		{
			BFEJLBDNOAD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FBNGPDLOGJI
	{
		get
		{
			return OLDOPJDKCBG;
		}
		set
		{
			OLDOPJDKCBG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NIICMLKCHLI => CPBEBGONNPC;

	public bool CJJHOOGMOHI => LACIDFCCPGN;

	public bool KLKJIMHJBNK => FBNGPDLOGJI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKBMEEBBBKN);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKBMEEBBBKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CPBEBGONNPC != 0)
			{
				CPBEBGONNPC = FAGMGGJEEDO.CPBEBGONNPC;
			}
			if (FAGMGGJEEDO.LACIDFCCPGN)
			{
				LACIDFCCPGN = FAGMGGJEEDO.LACIDFCCPGN;
			}
			if (FAGMGGJEEDO.FBNGPDLOGJI)
			{
				FBNGPDLOGJI = FAGMGGJEEDO.FBNGPDLOGJI;
			}
		}
	}

	[DebuggerNonUserCode]
	public DKBMEEBBBKN(DKBMEEBBBKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPBIDBFBGEJ = FAGMGGJEEDO.MPBIDBFBGEJ;
		BFEJLBDNOAD = FAGMGGJEEDO.BFEJLBDNOAD;
		OLDOPJDKCBG = FAGMGGJEEDO.OLDOPJDKCBG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CPBEBGONNPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CPBEBGONNPC);
		}
		if (LACIDFCCPGN)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(LACIDFCCPGN);
		}
		if (FBNGPDLOGJI)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(FBNGPDLOGJI);
		}
	}

	[DebuggerNonUserCode]
	public DKBMEEBBBKN Clone()
	{
		return new DKBMEEBBBKN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CPBEBGONNPC != 0)
		{
			num ^= CPBEBGONNPC.GetHashCode();
		}
		if (LACIDFCCPGN)
		{
			num ^= LACIDFCCPGN.GetHashCode();
		}
		if (FBNGPDLOGJI)
		{
			num ^= FBNGPDLOGJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DKBMEEBBBKN()
	{
	}

	public void Init()
	{
		LKPKEOCIFAI.LHHBCFDAMDA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DKBMEEBBBKN FAGMGGJEEDO)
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
		if (CPBEBGONNPC != FAGMGGJEEDO.CPBEBGONNPC)
		{
			return false;
		}
		if (LACIDFCCPGN != FAGMGGJEEDO.LACIDFCCPGN)
		{
			return false;
		}
		if (FBNGPDLOGJI != FAGMGGJEEDO.FBNGPDLOGJI)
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
				CPBEBGONNPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LACIDFCCPGN = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				FBNGPDLOGJI = NJLELAOLJLP.ReadBool();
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
		if (CPBEBGONNPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPBEBGONNPC);
		}
		if (LACIDFCCPGN)
		{
			num += 2;
		}
		if (FBNGPDLOGJI)
		{
			num += 2;
		}
		return num;
	}
}
