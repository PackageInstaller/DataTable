using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MKBIFEPDEBO : FNJFJGIKAEC, IMessage<MKBIFEPDEBO>, IMessage, IEquatable<MKBIFEPDEBO>, IDeepCloneable<MKBIFEPDEBO>
{
	private static readonly MessageParser<MKBIFEPDEBO> MMNJJHHIGGP = new MessageParser<MKBIFEPDEBO>(() => new MKBIFEPDEBO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IFJGFKKDAKM = 2;

	private uint DGOBJFPMELK;

	public const int KCBAIPNBLGI = 3;

	private uint AMGHIBHPPFN;

	[DebuggerNonUserCode]
	public static MessageParser<MKBIFEPDEBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpMatchinglimitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DDEOJOEALLN
	{
		get
		{
			return DGOBJFPMELK;
		}
		set
		{
			DGOBJFPMELK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOHBMGOILNA
	{
		get
		{
			return AMGHIBHPPFN;
		}
		set
		{
			AMGHIBHPPFN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BEEIGKJIFBD => DDEOJOEALLN;

	public uint DJDKHBPEJKK => DOHBMGOILNA;

	[DebuggerNonUserCode]
	public MKBIFEPDEBO(MKBIFEPDEBO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DGOBJFPMELK = FAGMGGJEEDO.DGOBJFPMELK;
		AMGHIBHPPFN = FAGMGGJEEDO.AMGHIBHPPFN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKBIFEPDEBO);
	}

	[DebuggerNonUserCode]
	public MKBIFEPDEBO Clone()
	{
		return new MKBIFEPDEBO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DDEOJOEALLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DDEOJOEALLN);
		}
		if (DOHBMGOILNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DOHBMGOILNA);
		}
	}

	[DebuggerNonUserCode]
	public MKBIFEPDEBO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MKBIFEPDEBO FAGMGGJEEDO)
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
		if (DDEOJOEALLN != FAGMGGJEEDO.DDEOJOEALLN)
		{
			return false;
		}
		if (DOHBMGOILNA != FAGMGGJEEDO.DOHBMGOILNA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (DDEOJOEALLN != 0)
		{
			num ^= DDEOJOEALLN.GetHashCode();
		}
		if (DOHBMGOILNA != 0)
		{
			num ^= DOHBMGOILNA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DDEOJOEALLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDEOJOEALLN);
		}
		if (DOHBMGOILNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOHBMGOILNA);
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
				DDEOJOEALLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DOHBMGOILNA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKBIFEPDEBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DDEOJOEALLN != 0)
			{
				DDEOJOEALLN = FAGMGGJEEDO.DDEOJOEALLN;
			}
			if (FAGMGGJEEDO.DOHBMGOILNA != 0)
			{
				DOHBMGOILNA = FAGMGGJEEDO.DOHBMGOILNA;
			}
		}
	}
}
