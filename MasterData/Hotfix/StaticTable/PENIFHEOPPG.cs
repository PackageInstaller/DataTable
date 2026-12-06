using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PENIFHEOPPG : FNJFJGIKAEC, IMessage<PENIFHEOPPG>, IMessage, IEquatable<PENIFHEOPPG>, IDeepCloneable<PENIFHEOPPG>
{
	private static readonly MessageParser<PENIFHEOPPG> MMNJJHHIGGP = new MessageParser<PENIFHEOPPG>(() => new PENIFHEOPPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FFOCCEGHLCB = 2;

	private uint KAPJLKLAOFJ;

	public const int MMIFKHEDEMN = 3;

	private uint ANDJEOKFLIM;

	public const int FAEINPKOPJO = 4;

	private uint FJCPCNICLLF;

	public const int FJBOMKBLEMJ = 5;

	private double HJMBINFFLAC;

	[DebuggerNonUserCode]
	public static MessageParser<PENIFHEOPPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MBGCGHNLCCB
	{
		get
		{
			return KAPJLKLAOFJ;
		}
		set
		{
			KAPJLKLAOFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAGJOGKMMNO
	{
		get
		{
			return FJCPCNICLLF;
		}
		set
		{
			FJCPCNICLLF = value;
		}
	}

	[DebuggerNonUserCode]
	public double FDFNMPCNEHC
	{
		get
		{
			return HJMBINFFLAC;
		}
		set
		{
			HJMBINFFLAC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJKIBICLLHK => MBGCGHNLCCB;

	public uint AFBCAAPGAIL => CIFOEEDKKJG;

	public uint LMIOHLDEPHG => MAGJOGKMMNO;

	public double GJKMLANHGDD => FDFNMPCNEHC;

	[DebuggerNonUserCode]
	public bool Equals(PENIFHEOPPG FAGMGGJEEDO)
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
		if (MBGCGHNLCCB != FAGMGGJEEDO.MBGCGHNLCCB)
		{
			return false;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (MAGJOGKMMNO != FAGMGGJEEDO.MAGJOGKMMNO)
		{
			return false;
		}
		if (FDFNMPCNEHC != FAGMGGJEEDO.FDFNMPCNEHC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PENIFHEOPPG(PENIFHEOPPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAPJLKLAOFJ = FAGMGGJEEDO.KAPJLKLAOFJ;
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		FJCPCNICLLF = FAGMGGJEEDO.FJCPCNICLLF;
		HJMBINFFLAC = FAGMGGJEEDO.HJMBINFFLAC;
	}

	[DebuggerNonUserCode]
	public PENIFHEOPPG Clone()
	{
		return new PENIFHEOPPG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MBGCGHNLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFOEEDKKJG);
		}
		if (MAGJOGKMMNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGJOGKMMNO);
		}
		if (FDFNMPCNEHC != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PENIFHEOPPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MBGCGHNLCCB != 0)
			{
				MBGCGHNLCCB = FAGMGGJEEDO.MBGCGHNLCCB;
			}
			if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
			{
				CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
			}
			if (FAGMGGJEEDO.MAGJOGKMMNO != 0)
			{
				MAGJOGKMMNO = FAGMGGJEEDO.MAGJOGKMMNO;
			}
			if (FAGMGGJEEDO.FDFNMPCNEHC != 0.0)
			{
				FDFNMPCNEHC = FAGMGGJEEDO.FDFNMPCNEHC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PENIFHEOPPG);
	}

	[DebuggerNonUserCode]
	public PENIFHEOPPG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MBGCGHNLCCB != 0)
		{
			num ^= MBGCGHNLCCB.GetHashCode();
		}
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (MAGJOGKMMNO != 0)
		{
			num ^= MAGJOGKMMNO.GetHashCode();
		}
		if (FDFNMPCNEHC != 0.0)
		{
			num ^= FDFNMPCNEHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MBGCGHNLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CIFOEEDKKJG);
		}
		if (MAGJOGKMMNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MAGJOGKMMNO);
		}
		if (FDFNMPCNEHC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(FDFNMPCNEHC);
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
				MBGCGHNLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CIFOEEDKKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MAGJOGKMMNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
				FDFNMPCNEHC = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}
}
