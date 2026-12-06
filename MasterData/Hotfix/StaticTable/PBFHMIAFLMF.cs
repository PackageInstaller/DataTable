using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBFHMIAFLMF : FNJFJGIKAEC, IMessage<PBFHMIAFLMF>, IMessage, IEquatable<PBFHMIAFLMF>, IDeepCloneable<PBFHMIAFLMF>, OCKHJIPBLAO
{
	private static readonly MessageParser<PBFHMIAFLMF> MMNJJHHIGGP = new MessageParser<PBFHMIAFLMF>(() => new PBFHMIAFLMF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OMLFMAMJJKB = 2;

	private uint MABMAJMAHEO;

	public const int JHOAGLPPCNE = 3;

	private string MNHIHCCGLBN = "";

	public GOOHDNDEOJK NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public static MessageParser<PBFHMIAFLMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLDHJCNFKCF
	{
		get
		{
			return MABMAJMAHEO;
		}
		set
		{
			MABMAJMAHEO = value;
		}
	}

	[DebuggerNonUserCode]
	public string BBDOLBLPCNO
	{
		get
		{
			return MNHIHCCGLBN;
		}
		set
		{
			MNHIHCCGLBN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DNJKIJKGJMI => NLDHJCNFKCF;

	public string OALBLBHCHJH => BBDOLBLPCNO;

	[DebuggerNonUserCode]
	public void MergeFrom(PBFHMIAFLMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLDHJCNFKCF != 0)
			{
				NLDHJCNFKCF = FAGMGGJEEDO.NLDHJCNFKCF;
			}
			if (FAGMGGJEEDO.BBDOLBLPCNO.Length != 0)
			{
				BBDOLBLPCNO = FAGMGGJEEDO.BBDOLBLPCNO;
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
		if (NLDHJCNFKCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDHJCNFKCF);
		}
		if (BBDOLBLPCNO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBDOLBLPCNO);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public void Init()
	{
		NLCEOGLCJCH = (GOOHDNDEOJK)DNJKIJKGJMI;
	}

	[DebuggerNonUserCode]
	public PBFHMIAFLMF()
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
			case 16u:
				NLDHJCNFKCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BBDOLBLPCNO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PBFHMIAFLMF FAGMGGJEEDO)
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
		if (NLDHJCNFKCF != FAGMGGJEEDO.NLDHJCNFKCF)
		{
			return false;
		}
		if (BBDOLBLPCNO != FAGMGGJEEDO.BBDOLBLPCNO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PBFHMIAFLMF(PBFHMIAFLMF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MABMAJMAHEO = FAGMGGJEEDO.MABMAJMAHEO;
		MNHIHCCGLBN = FAGMGGJEEDO.MNHIHCCGLBN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PBFHMIAFLMF Clone()
	{
		return new PBFHMIAFLMF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLDHJCNFKCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLDHJCNFKCF);
		}
		if (BBDOLBLPCNO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BBDOLBLPCNO);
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
		if (NLDHJCNFKCF != 0)
		{
			num ^= NLDHJCNFKCF.GetHashCode();
		}
		if (BBDOLBLPCNO.Length != 0)
		{
			num ^= BBDOLBLPCNO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBFHMIAFLMF);
	}
}
