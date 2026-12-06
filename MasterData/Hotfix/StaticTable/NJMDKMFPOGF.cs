using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NJMDKMFPOGF : FNJFJGIKAEC, IMessage<NJMDKMFPOGF>, IMessage, IEquatable<NJMDKMFPOGF>, IDeepCloneable<NJMDKMFPOGF>
{
	private static readonly MessageParser<NJMDKMFPOGF> MMNJJHHIGGP = new MessageParser<NJMDKMFPOGF>(() => new NJMDKMFPOGF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MPGNHELLGNO = 2;

	private string KPNHAFNHGGB = "";

	public const int KDLELNJGPBH = 3;

	private string ONENEDLMEIL = "";

	public const int ILOPDAGBNMM = 4;

	private string CKALHEIOCEC = "";

	public const int CNOJDHPOKMJ = 5;

	private double MCEBJMBHFOE;

	[DebuggerNonUserCode]
	public static MessageParser<NJMDKMFPOGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IEGEOGOLGGD
	{
		get
		{
			return KPNHAFNHGGB;
		}
		set
		{
			KPNHAFNHGGB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IOAHDOMAJCD
	{
		get
		{
			return ONENEDLMEIL;
		}
		set
		{
			ONENEDLMEIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DJHMKFMJFMA
	{
		get
		{
			return CKALHEIOCEC;
		}
		set
		{
			CKALHEIOCEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double MFBCNFCGABP
	{
		get
		{
			return MCEBJMBHFOE;
		}
		set
		{
			MCEBJMBHFOE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string JKDOJMIPCBE => IEGEOGOLGGD;

	public string DHBPDDJPIEC => IOAHDOMAJCD;

	public string MKLKBKDAMOC => DJHMKFMJFMA;

	public double OAJOKLKHADH => MFBCNFCGABP;

	[DebuggerNonUserCode]
	public NJMDKMFPOGF Clone()
	{
		return new NJMDKMFPOGF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IEGEOGOLGGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEGEOGOLGGD);
		}
		if (IOAHDOMAJCD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOAHDOMAJCD);
		}
		if (DJHMKFMJFMA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJHMKFMJFMA);
		}
		if (MFBCNFCGABP != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJMDKMFPOGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IEGEOGOLGGD.Length != 0)
			{
				IEGEOGOLGGD = FAGMGGJEEDO.IEGEOGOLGGD;
			}
			if (FAGMGGJEEDO.IOAHDOMAJCD.Length != 0)
			{
				IOAHDOMAJCD = FAGMGGJEEDO.IOAHDOMAJCD;
			}
			if (FAGMGGJEEDO.DJHMKFMJFMA.Length != 0)
			{
				DJHMKFMJFMA = FAGMGGJEEDO.DJHMKFMJFMA;
			}
			if (FAGMGGJEEDO.MFBCNFCGABP != 0.0)
			{
				MFBCNFCGABP = FAGMGGJEEDO.MFBCNFCGABP;
			}
		}
	}

	[DebuggerNonUserCode]
	public NJMDKMFPOGF(NJMDKMFPOGF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KPNHAFNHGGB = FAGMGGJEEDO.KPNHAFNHGGB;
		ONENEDLMEIL = FAGMGGJEEDO.ONENEDLMEIL;
		CKALHEIOCEC = FAGMGGJEEDO.CKALHEIOCEC;
		MCEBJMBHFOE = FAGMGGJEEDO.MCEBJMBHFOE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IEGEOGOLGGD.Length != 0)
		{
			num ^= IEGEOGOLGGD.GetHashCode();
		}
		if (IOAHDOMAJCD.Length != 0)
		{
			num ^= IOAHDOMAJCD.GetHashCode();
		}
		if (DJHMKFMJFMA.Length != 0)
		{
			num ^= DJHMKFMJFMA.GetHashCode();
		}
		if (MFBCNFCGABP != 0.0)
		{
			num ^= MFBCNFCGABP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IEGEOGOLGGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IEGEOGOLGGD);
		}
		if (IOAHDOMAJCD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IOAHDOMAJCD);
		}
		if (DJHMKFMJFMA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DJHMKFMJFMA);
		}
		if (MFBCNFCGABP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(MFBCNFCGABP);
		}
	}

	[DebuggerNonUserCode]
	public NJMDKMFPOGF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NJMDKMFPOGF FAGMGGJEEDO)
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
		if (IEGEOGOLGGD != FAGMGGJEEDO.IEGEOGOLGGD)
		{
			return false;
		}
		if (IOAHDOMAJCD != FAGMGGJEEDO.IOAHDOMAJCD)
		{
			return false;
		}
		if (DJHMKFMJFMA != FAGMGGJEEDO.DJHMKFMJFMA)
		{
			return false;
		}
		if (MFBCNFCGABP != FAGMGGJEEDO.MFBCNFCGABP)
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
			case 18u:
				IEGEOGOLGGD = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				IOAHDOMAJCD = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DJHMKFMJFMA = NJLELAOLJLP.ReadString();
				break;
			case 41u:
				MFBCNFCGABP = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJMDKMFPOGF);
	}
}
