using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DDOPBDJEJGF : FNJFJGIKAEC, IMessage<DDOPBDJEJGF>, IMessage, IEquatable<DDOPBDJEJGF>, IDeepCloneable<DDOPBDJEJGF>
{
	private static readonly MessageParser<DDOPBDJEJGF> MMNJJHHIGGP = new MessageParser<DDOPBDJEJGF>(() => new DDOPBDJEJGF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OJNDPJGIAGH = 2;

	private string BIBNCFILIKI = "";

	public const int JGBAAJDJIOI = 3;

	private string HEBEBFMDEHO = "";

	[DebuggerNonUserCode]
	public static MessageParser<DDOPBDJEJGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCalculateConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MFOJLLIMNIN
	{
		get
		{
			return BIBNCFILIKI;
		}
		set
		{
			BIBNCFILIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OKGDADKEBFL
	{
		get
		{
			return HEBEBFMDEHO;
		}
		set
		{
			HEBEBFMDEHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string AJKMGHMPGPO => MFOJLLIMNIN;

	public string OHONBAIHFMB => OKGDADKEBFL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num ^= MFOJLLIMNIN.GetHashCode();
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num ^= OKGDADKEBFL.GetHashCode();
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
		if (MFOJLLIMNIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFOJLLIMNIN);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKGDADKEBFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DDOPBDJEJGF FAGMGGJEEDO)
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
		if (MFOJLLIMNIN != FAGMGGJEEDO.MFOJLLIMNIN)
		{
			return false;
		}
		if (OKGDADKEBFL != FAGMGGJEEDO.OKGDADKEBFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDOPBDJEJGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MFOJLLIMNIN.Length != 0)
			{
				MFOJLLIMNIN = FAGMGGJEEDO.MFOJLLIMNIN;
			}
			if (FAGMGGJEEDO.OKGDADKEBFL.Length != 0)
			{
				OKGDADKEBFL = FAGMGGJEEDO.OKGDADKEBFL;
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
		if (MFOJLLIMNIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MFOJLLIMNIN);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OKGDADKEBFL);
		}
	}

	[DebuggerNonUserCode]
	public DDOPBDJEJGF()
	{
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
				MFOJLLIMNIN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OKGDADKEBFL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DDOPBDJEJGF Clone()
	{
		return new DDOPBDJEJGF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDOPBDJEJGF);
	}

	[DebuggerNonUserCode]
	public DDOPBDJEJGF(DDOPBDJEJGF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIBNCFILIKI = FAGMGGJEEDO.BIBNCFILIKI;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO;
	}
}
