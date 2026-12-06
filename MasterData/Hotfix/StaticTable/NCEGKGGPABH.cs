using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NCEGKGGPABH : FNJFJGIKAEC, IMessage<NCEGKGGPABH>, IMessage, IEquatable<NCEGKGGPABH>, IDeepCloneable<NCEGKGGPABH>
{
	private static readonly MessageParser<NCEGKGGPABH> MMNJJHHIGGP = new MessageParser<NCEGKGGPABH>(() => new NCEGKGGPABH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int GOCABLONJGE = 3;

	private uint NMCDJMIBPHK;

	public const int OHLDKHEOLCB = 4;

	private uint BNNEAOPPBPE;

	public const int JEFMOHINGNG = 5;

	private uint LHEOIENIFNH;

	public const int KKHPFDMOLCH = 6;

	private string GLJNAIKPLEC = "";

	[DebuggerNonUserCode]
	public static MessageParser<NCEGKGGPABH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummonedModelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EIMNPBLDLPH
	{
		get
		{
			return NMCDJMIBPHK;
		}
		set
		{
			NMCDJMIBPHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJDNAGJKMMN
	{
		get
		{
			return BNNEAOPPBPE;
		}
		set
		{
			BNNEAOPPBPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCAPPLMMMCK
	{
		get
		{
			return LHEOIENIFNH;
		}
		set
		{
			LHEOIENIFNH = value;
		}
	}

	[DebuggerNonUserCode]
	public string AFKMEKNNCEA
	{
		get
		{
			return GLJNAIKPLEC;
		}
		set
		{
			GLJNAIKPLEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint AKOPHPBPBAB => EIMNPBLDLPH;

	public uint JKMMDHIIAMO => AJDNAGJKMMN;

	public uint DMIGDKLKFAE => GCAPPLMMMCK;

	public string GDOBHFDPAFI => AFKMEKNNCEA;

	[DebuggerNonUserCode]
	public void MergeFrom(NCEGKGGPABH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.EIMNPBLDLPH != 0)
			{
				EIMNPBLDLPH = FAGMGGJEEDO.EIMNPBLDLPH;
			}
			if (FAGMGGJEEDO.AJDNAGJKMMN != 0)
			{
				AJDNAGJKMMN = FAGMGGJEEDO.AJDNAGJKMMN;
			}
			if (FAGMGGJEEDO.GCAPPLMMMCK != 0)
			{
				GCAPPLMMMCK = FAGMGGJEEDO.GCAPPLMMMCK;
			}
			if (FAGMGGJEEDO.AFKMEKNNCEA.Length != 0)
			{
				AFKMEKNNCEA = FAGMGGJEEDO.AFKMEKNNCEA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCEGKGGPABH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (EIMNPBLDLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIMNPBLDLPH);
		}
		if (AJDNAGJKMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJDNAGJKMMN);
		}
		if (GCAPPLMMMCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCAPPLMMMCK);
		}
		if (AFKMEKNNCEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFKMEKNNCEA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NCEGKGGPABH FAGMGGJEEDO)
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
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (EIMNPBLDLPH != FAGMGGJEEDO.EIMNPBLDLPH)
		{
			return false;
		}
		if (AJDNAGJKMMN != FAGMGGJEEDO.AJDNAGJKMMN)
		{
			return false;
		}
		if (GCAPPLMMMCK != FAGMGGJEEDO.GCAPPLMMMCK)
		{
			return false;
		}
		if (AFKMEKNNCEA != FAGMGGJEEDO.AFKMEKNNCEA)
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
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				EIMNPBLDLPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AJDNAGJKMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GCAPPLMMMCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				AFKMEKNNCEA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NCEGKGGPABH(NCEGKGGPABH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		NMCDJMIBPHK = FAGMGGJEEDO.NMCDJMIBPHK;
		BNNEAOPPBPE = FAGMGGJEEDO.BNNEAOPPBPE;
		LHEOIENIFNH = FAGMGGJEEDO.LHEOIENIFNH;
		GLJNAIKPLEC = FAGMGGJEEDO.GLJNAIKPLEC;
	}

	[DebuggerNonUserCode]
	public NCEGKGGPABH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (EIMNPBLDLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EIMNPBLDLPH);
		}
		if (AJDNAGJKMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AJDNAGJKMMN);
		}
		if (GCAPPLMMMCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GCAPPLMMMCK);
		}
		if (AFKMEKNNCEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AFKMEKNNCEA);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NCEGKGGPABH Clone()
	{
		return new NCEGKGGPABH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (EIMNPBLDLPH != 0)
		{
			num ^= EIMNPBLDLPH.GetHashCode();
		}
		if (AJDNAGJKMMN != 0)
		{
			num ^= AJDNAGJKMMN.GetHashCode();
		}
		if (GCAPPLMMMCK != 0)
		{
			num ^= GCAPPLMMMCK.GetHashCode();
		}
		if (AFKMEKNNCEA.Length != 0)
		{
			num ^= AFKMEKNNCEA.GetHashCode();
		}
		return num;
	}
}
