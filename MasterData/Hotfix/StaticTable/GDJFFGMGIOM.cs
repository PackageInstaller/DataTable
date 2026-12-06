using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GDJFFGMGIOM : FNJFJGIKAEC, IMessage<GDJFFGMGIOM>, IMessage, IEquatable<GDJFFGMGIOM>, IDeepCloneable<GDJFFGMGIOM>
{
	private static readonly MessageParser<GDJFFGMGIOM> MMNJJHHIGGP = new MessageParser<GDJFFGMGIOM>(() => new GDJFFGMGIOM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int ECLHHJMNBAA = 3;

	private string KLBLOBEFHED = "";

	public const int FGHBIEJGPAL = 4;

	private JPKBLHJDOAI PNAEENDMOFE;

	public const int BEADHDCEFCG = 5;

	private string LLDMEAIHFPP = "";

	[DebuggerNonUserCode]
	public static MessageParser<GDJFFGMGIOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityYuzhongReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public string OEDBMKNOLAF
	{
		get
		{
			return KLBLOBEFHED;
		}
		set
		{
			KLBLOBEFHED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public string PMHNCLKBNPG
	{
		get
		{
			return LLDMEAIHFPP;
		}
		set
		{
			LLDMEAIHFPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string GIMFCCCJFAN => OEDBMKNOLAF;

	public JPKBLHJDOAI FCMKJABEDAA => NGKDJOAJPGD;

	public string CMNEKKIPHJM => PMHNCLKBNPG;

	[DebuggerNonUserCode]
	public bool Equals(GDJFFGMGIOM FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (OEDBMKNOLAF != FAGMGGJEEDO.OEDBMKNOLAF)
		{
			return false;
		}
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		if (PMHNCLKBNPG != FAGMGGJEEDO.PMHNCLKBNPG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GDJFFGMGIOM(GDJFFGMGIOM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		KLBLOBEFHED = FAGMGGJEEDO.KLBLOBEFHED;
		NGKDJOAJPGD = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.NGKDJOAJPGD.Clone() : null);
		LLDMEAIHFPP = FAGMGGJEEDO.LLDMEAIHFPP;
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
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				OEDBMKNOLAF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (PNAEENDMOFE == null)
				{
					PNAEENDMOFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PNAEENDMOFE);
				break;
			case 42u:
				PMHNCLKBNPG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDJFFGMGIOM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
		if (PMHNCLKBNPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PMHNCLKBNPG);
		}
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
	public GDJFFGMGIOM Clone()
	{
		return new GDJFFGMGIOM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDJFFGMGIOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.OEDBMKNOLAF.Length != 0)
		{
			OEDBMKNOLAF = FAGMGGJEEDO.OEDBMKNOLAF;
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				PNAEENDMOFE = new JPKBLHJDOAI();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
		}
		if (FAGMGGJEEDO.PMHNCLKBNPG.Length != 0)
		{
			PMHNCLKBNPG = FAGMGGJEEDO.PMHNCLKBNPG;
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
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		if (PMHNCLKBNPG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PMHNCLKBNPG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GDJFFGMGIOM()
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
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (OEDBMKNOLAF.Length != 0)
		{
			num ^= OEDBMKNOLAF.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (PMHNCLKBNPG.Length != 0)
		{
			num ^= PMHNCLKBNPG.GetHashCode();
		}
		return num;
	}
}
