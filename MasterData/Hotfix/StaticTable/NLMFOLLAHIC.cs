using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NLMFOLLAHIC : FNJFJGIKAEC, IMessage<NLMFOLLAHIC>, IMessage, IEquatable<NLMFOLLAHIC>, IDeepCloneable<NLMFOLLAHIC>
{
	private static readonly MessageParser<NLMFOLLAHIC> MMNJJHHIGGP = new MessageParser<NLMFOLLAHIC>(() => new NLMFOLLAHIC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAGMJJIGLHF = 2;

	private string EMPOALIKOMG = "";

	public const int BGJGNDJACND = 3;

	private int MLKDFCNMOEK;

	public const int COEICFDMPHC = 4;

	private string JDIMGIAKDJM = "";

	public const int GFNCKLKPPBC = 5;

	private int AHMEABAINFD;

	public const int IBJHAAMNBHF = 6;

	private int DCDLDFIHPKD;

	public const int LBHOIKPCIMG = 7;

	private int OEEFBCJLICJ;

	[DebuggerNonUserCode]
	public static MessageParser<NLMFOLLAHIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEnergySpecialReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HNABDENGKDE
	{
		get
		{
			return MLKDFCNMOEK;
		}
		set
		{
			MLKDFCNMOEK = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCFCHHOMIGN
	{
		get
		{
			return JDIMGIAKDJM;
		}
		set
		{
			JDIMGIAKDJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LHBHOPPFPMG
	{
		get
		{
			return AHMEABAINFD;
		}
		set
		{
			AHMEABAINFD = value;
		}
	}

	[DebuggerNonUserCode]
	public int IOCIDCAFODD
	{
		get
		{
			return DCDLDFIHPKD;
		}
		set
		{
			DCDLDFIHPKD = value;
		}
	}

	[DebuggerNonUserCode]
	public int NAKFAGCFHAK
	{
		get
		{
			return OEEFBCJLICJ;
		}
		set
		{
			OEEFBCJLICJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MOELFJNGPDD => MCECGOJNAPA;

	public int CFMMMKMPPAE => HNABDENGKDE;

	public string NEFBFPENBNA => BCFCHHOMIGN;

	public int IHDFBIAIDIE => LHBHOPPFPMG;

	public int CCBBAKKBOKI => IOCIDCAFODD;

	public int GPMGIGHBOID => NAKFAGCFHAK;

	[DebuggerNonUserCode]
	public NLMFOLLAHIC Clone()
	{
		return new NLMFOLLAHIC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MCECGOJNAPA);
		}
		if (HNABDENGKDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HNABDENGKDE);
		}
		if (BCFCHHOMIGN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BCFCHHOMIGN);
		}
		if (LHBHOPPFPMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(LHBHOPPFPMG);
		}
		if (IOCIDCAFODD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IOCIDCAFODD);
		}
		if (NAKFAGCFHAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(NAKFAGCFHAK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLMFOLLAHIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA.Length != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.HNABDENGKDE != 0)
			{
				HNABDENGKDE = FAGMGGJEEDO.HNABDENGKDE;
			}
			if (FAGMGGJEEDO.BCFCHHOMIGN.Length != 0)
			{
				BCFCHHOMIGN = FAGMGGJEEDO.BCFCHHOMIGN;
			}
			if (FAGMGGJEEDO.LHBHOPPFPMG != 0)
			{
				LHBHOPPFPMG = FAGMGGJEEDO.LHBHOPPFPMG;
			}
			if (FAGMGGJEEDO.IOCIDCAFODD != 0)
			{
				IOCIDCAFODD = FAGMGGJEEDO.IOCIDCAFODD;
			}
			if (FAGMGGJEEDO.NAKFAGCFHAK != 0)
			{
				NAKFAGCFHAK = FAGMGGJEEDO.NAKFAGCFHAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLMFOLLAHIC);
	}

	[DebuggerNonUserCode]
	public NLMFOLLAHIC(NLMFOLLAHIC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		MLKDFCNMOEK = FAGMGGJEEDO.MLKDFCNMOEK;
		JDIMGIAKDJM = FAGMGGJEEDO.JDIMGIAKDJM;
		AHMEABAINFD = FAGMGGJEEDO.AHMEABAINFD;
		DCDLDFIHPKD = FAGMGGJEEDO.DCDLDFIHPKD;
		OEEFBCJLICJ = FAGMGGJEEDO.OEEFBCJLICJ;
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
				MCECGOJNAPA = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				HNABDENGKDE = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				BCFCHHOMIGN = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LHBHOPPFPMG = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				IOCIDCAFODD = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				NAKFAGCFHAK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NLMFOLLAHIC FAGMGGJEEDO)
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
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (HNABDENGKDE != FAGMGGJEEDO.HNABDENGKDE)
		{
			return false;
		}
		if (BCFCHHOMIGN != FAGMGGJEEDO.BCFCHHOMIGN)
		{
			return false;
		}
		if (LHBHOPPFPMG != FAGMGGJEEDO.LHBHOPPFPMG)
		{
			return false;
		}
		if (IOCIDCAFODD != FAGMGGJEEDO.IOCIDCAFODD)
		{
			return false;
		}
		if (NAKFAGCFHAK != FAGMGGJEEDO.NAKFAGCFHAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NLMFOLLAHIC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCECGOJNAPA);
		}
		if (HNABDENGKDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HNABDENGKDE);
		}
		if (BCFCHHOMIGN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCFCHHOMIGN);
		}
		if (LHBHOPPFPMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHBHOPPFPMG);
		}
		if (IOCIDCAFODD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IOCIDCAFODD);
		}
		if (NAKFAGCFHAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NAKFAGCFHAK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (HNABDENGKDE != 0)
		{
			num ^= HNABDENGKDE.GetHashCode();
		}
		if (BCFCHHOMIGN.Length != 0)
		{
			num ^= BCFCHHOMIGN.GetHashCode();
		}
		if (LHBHOPPFPMG != 0)
		{
			num ^= LHBHOPPFPMG.GetHashCode();
		}
		if (IOCIDCAFODD != 0)
		{
			num ^= IOCIDCAFODD.GetHashCode();
		}
		if (NAKFAGCFHAK != 0)
		{
			num ^= NAKFAGCFHAK.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
