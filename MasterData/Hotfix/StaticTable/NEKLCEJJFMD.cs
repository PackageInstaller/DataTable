using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NEKLCEJJFMD : FNJFJGIKAEC, IMessage<NEKLCEJJFMD>, IMessage, IEquatable<NEKLCEJJFMD>, IDeepCloneable<NEKLCEJJFMD>
{
	private static readonly MessageParser<NEKLCEJJFMD> MMNJJHHIGGP = new MessageParser<NEKLCEJJFMD>(() => new NEKLCEJJFMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IHNECAPJAMM = 2;

	private uint BKCBPDGAIAF;

	public const int BCNMNFKIJEA = 3;

	private uint IKLJJBNDPHP;

	public const int OPFMAIHIBBN = 4;

	private uint BKCCNFJGMBC;

	public const int PFOOHJKPIMO = 5;

	private string FIBJDNELIJK = "";

	public const int ONLDJEJNHAN = 6;

	private string LADNKEOFKAD = "";

	public const int GEHHKPADAHL = 7;

	private uint JCIIJLAFOPL;

	[DebuggerNonUserCode]
	public static MessageParser<NEKLCEJJFMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TreasureMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FKIOEOAJBEB
	{
		get
		{
			return BKCBPDGAIAF;
		}
		set
		{
			BKCBPDGAIAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBCILEGCOFH
	{
		get
		{
			return IKLJJBNDPHP;
		}
		set
		{
			IKLJJBNDPHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
		}
	}

	[DebuggerNonUserCode]
	public string ADKPHFIPDJL
	{
		get
		{
			return FIBJDNELIJK;
		}
		set
		{
			FIBJDNELIJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JAACIIIBFJH
	{
		get
		{
			return LADNKEOFKAD;
		}
		set
		{
			LADNKEOFKAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EGJKNOGPIGC
	{
		get
		{
			return JCIIJLAFOPL;
		}
		set
		{
			JCIIJLAFOPL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FKPGHKAGIDK => FKIOEOAJBEB;

	public uint MHMGHGGKIBE => LBCILEGCOFH;

	public uint FGLOBCFHEAG => CNOHJEEMEFI;

	public string ILCNAJNIEBL => ADKPHFIPDJL;

	public string GOPIFCDDBPN => JAACIIIBFJH;

	public uint PLIDOIJMECJ => EGJKNOGPIGC;

	[DebuggerNonUserCode]
	public NEKLCEJJFMD(NEKLCEJJFMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BKCBPDGAIAF = FAGMGGJEEDO.BKCBPDGAIAF;
		IKLJJBNDPHP = FAGMGGJEEDO.IKLJJBNDPHP;
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		FIBJDNELIJK = FAGMGGJEEDO.FIBJDNELIJK;
		LADNKEOFKAD = FAGMGGJEEDO.LADNKEOFKAD;
		JCIIJLAFOPL = FAGMGGJEEDO.JCIIJLAFOPL;
	}

	[DebuggerNonUserCode]
	public NEKLCEJJFMD()
	{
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
		if (FKIOEOAJBEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKIOEOAJBEB);
		}
		if (LBCILEGCOFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LBCILEGCOFH);
		}
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (ADKPHFIPDJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ADKPHFIPDJL);
		}
		if (JAACIIIBFJH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JAACIIIBFJH);
		}
		if (EGJKNOGPIGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EGJKNOGPIGC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NEKLCEJJFMD FAGMGGJEEDO)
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
		if (FKIOEOAJBEB != FAGMGGJEEDO.FKIOEOAJBEB)
		{
			return false;
		}
		if (LBCILEGCOFH != FAGMGGJEEDO.LBCILEGCOFH)
		{
			return false;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (ADKPHFIPDJL != FAGMGGJEEDO.ADKPHFIPDJL)
		{
			return false;
		}
		if (JAACIIIBFJH != FAGMGGJEEDO.JAACIIIBFJH)
		{
			return false;
		}
		if (EGJKNOGPIGC != FAGMGGJEEDO.EGJKNOGPIGC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEKLCEJJFMD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEKLCEJJFMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FKIOEOAJBEB != 0)
			{
				FKIOEOAJBEB = FAGMGGJEEDO.FKIOEOAJBEB;
			}
			if (FAGMGGJEEDO.LBCILEGCOFH != 0)
			{
				LBCILEGCOFH = FAGMGGJEEDO.LBCILEGCOFH;
			}
			if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
			{
				CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
			}
			if (FAGMGGJEEDO.ADKPHFIPDJL.Length != 0)
			{
				ADKPHFIPDJL = FAGMGGJEEDO.ADKPHFIPDJL;
			}
			if (FAGMGGJEEDO.JAACIIIBFJH.Length != 0)
			{
				JAACIIIBFJH = FAGMGGJEEDO.JAACIIIBFJH;
			}
			if (FAGMGGJEEDO.EGJKNOGPIGC != 0)
			{
				EGJKNOGPIGC = FAGMGGJEEDO.EGJKNOGPIGC;
			}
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
		if (FKIOEOAJBEB != 0)
		{
			num ^= FKIOEOAJBEB.GetHashCode();
		}
		if (LBCILEGCOFH != 0)
		{
			num ^= LBCILEGCOFH.GetHashCode();
		}
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (ADKPHFIPDJL.Length != 0)
		{
			num ^= ADKPHFIPDJL.GetHashCode();
		}
		if (JAACIIIBFJH.Length != 0)
		{
			num ^= JAACIIIBFJH.GetHashCode();
		}
		if (EGJKNOGPIGC != 0)
		{
			num ^= EGJKNOGPIGC.GetHashCode();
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
		if (FKIOEOAJBEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOEOAJBEB);
		}
		if (LBCILEGCOFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBCILEGCOFH);
		}
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (ADKPHFIPDJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ADKPHFIPDJL);
		}
		if (JAACIIIBFJH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JAACIIIBFJH);
		}
		if (EGJKNOGPIGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGJKNOGPIGC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NEKLCEJJFMD Clone()
	{
		return new NEKLCEJJFMD(this);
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
				FKIOEOAJBEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LBCILEGCOFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ADKPHFIPDJL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JAACIIIBFJH = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				EGJKNOGPIGC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
