using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LOBOHHCJIFM : FNJFJGIKAEC, IMessage<LOBOHHCJIFM>, IMessage, IEquatable<LOBOHHCJIFM>, IDeepCloneable<LOBOHHCJIFM>
{
	private static readonly MessageParser<LOBOHHCJIFM> MMNJJHHIGGP = new MessageParser<LOBOHHCJIFM>(() => new LOBOHHCJIFM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int ECLHHJMNBAA = 3;

	private JPKBLHJDOAI KLBLOBEFHED;

	public const int FGHBIEJGPAL = 4;

	private JPKBLHJDOAI PNAEENDMOFE;

	[DebuggerNonUserCode]
	public static MessageParser<LOBOHHCJIFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemSouvenirListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OEDBMKNOLAF
	{
		get
		{
			return KLBLOBEFHED;
		}
		set
		{
			KLBLOBEFHED = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI GIMFCCCJFAN => OEDBMKNOLAF;

	public JPKBLHJDOAI FCMKJABEDAA => NGKDJOAJPGD;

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
		if (KLBLOBEFHED != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOBOHHCJIFM);
	}

	[DebuggerNonUserCode]
	public LOBOHHCJIFM Clone()
	{
		return new LOBOHHCJIFM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOBOHHCJIFM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.KLBLOBEFHED != null)
		{
			if (KLBLOBEFHED == null)
			{
				KLBLOBEFHED = new JPKBLHJDOAI();
			}
			OEDBMKNOLAF.MergeFrom(FAGMGGJEEDO.OEDBMKNOLAF);
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				PNAEENDMOFE = new JPKBLHJDOAI();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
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
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (KLBLOBEFHED != null)
		{
			num ^= OEDBMKNOLAF.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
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
			case 18u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				if (KLBLOBEFHED == null)
				{
					KLBLOBEFHED = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KLBLOBEFHED);
				break;
			case 34u:
				if (PNAEENDMOFE == null)
				{
					PNAEENDMOFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PNAEENDMOFE);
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
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (KLBLOBEFHED != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OEDBMKNOLAF);
		}
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LOBOHHCJIFM FAGMGGJEEDO)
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
		if (!object.Equals(OEDBMKNOLAF, FAGMGGJEEDO.OEDBMKNOLAF))
		{
			return false;
		}
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LOBOHHCJIFM()
	{
	}

	[DebuggerNonUserCode]
	public LOBOHHCJIFM(LOBOHHCJIFM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		OEDBMKNOLAF = ((FAGMGGJEEDO.KLBLOBEFHED != null) ? FAGMGGJEEDO.OEDBMKNOLAF.Clone() : null);
		NGKDJOAJPGD = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.NGKDJOAJPGD.Clone() : null);
	}
}
