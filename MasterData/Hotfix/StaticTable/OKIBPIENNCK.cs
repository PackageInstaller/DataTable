using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OKIBPIENNCK : FNJFJGIKAEC, IMessage<OKIBPIENNCK>, IMessage, IEquatable<OKIBPIENNCK>, IDeepCloneable<OKIBPIENNCK>
{
	private static readonly MessageParser<OKIBPIENNCK> MMNJJHHIGGP = new MessageParser<OKIBPIENNCK>(() => new OKIBPIENNCK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IMMFAAIIDJN = 2;

	private uint AHELOBNOBLB;

	public const int DCNBANAOAKK = 3;

	private string IPDJINPGDJC = "";

	public const int DPGGCGCAGCG = 4;

	private string CPLNINMNBDK = "";

	public const int LCANJHODBCC = 5;

	private uint ILBNCDGCNNE;

	public const int EHEEAPOGEDI = 6;

	private string GIBCPPEPKHG = "";

	public const int JAOCFMEFLNO = 7;

	private string EFIKBFEKJCP = "";

	public const int PCMHIILABIG = 8;

	private uint KOACPLKIILG;

	public const int AEIPHGFFHMC = 9;

	private uint OECEJEKBLOI;

	public const int JBLCPJPJLAC = 10;

	private uint PNIHBDDICJF;

	[DebuggerNonUserCode]
	public static MessageParser<OKIBPIENNCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageFeatureReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NCIKOFAOFMC
	{
		get
		{
			return AHELOBNOBLB;
		}
		set
		{
			AHELOBNOBLB = value;
		}
	}

	[DebuggerNonUserCode]
	public string DAKBAEENACN
	{
		get
		{
			return IPDJINPGDJC;
		}
		set
		{
			IPDJINPGDJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HGKBAKOEPDI
	{
		get
		{
			return CPLNINMNBDK;
		}
		set
		{
			CPLNINMNBDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DFENAHAFAMN
	{
		get
		{
			return ILBNCDGCNNE;
		}
		set
		{
			ILBNCDGCNNE = value;
		}
	}

	[DebuggerNonUserCode]
	public string ENFFBJEAIDP
	{
		get
		{
			return GIBCPPEPKHG;
		}
		set
		{
			GIBCPPEPKHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NDLECBCLBDP
	{
		get
		{
			return EFIKBFEKJCP;
		}
		set
		{
			EFIKBFEKJCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IGDDGNJNIFD
	{
		get
		{
			return KOACPLKIILG;
		}
		set
		{
			KOACPLKIILG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OEEMCFIKHOM
	{
		get
		{
			return OECEJEKBLOI;
		}
		set
		{
			OECEJEKBLOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPOBALDAOAG
	{
		get
		{
			return PNIHBDDICJF;
		}
		set
		{
			PNIHBDDICJF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ODCAMKLOOIJ => NCIKOFAOFMC;

	public string LLDMDNLIJIN => DAKBAEENACN;

	public string JNMEIDGGOOA => HGKBAKOEPDI;

	public uint NNHDEPGBHNP => DFENAHAFAMN;

	public string IHAGLOMNLHH => ENFFBJEAIDP;

	public string FFBMLOKOEDL => NDLECBCLBDP;

	public uint ANAHLCEPAKE => IGDDGNJNIFD;

	public uint DJKMEPDLHDA => OEEMCFIKHOM;

	public uint CBNCMDFJELC => DPOBALDAOAG;

	[DebuggerNonUserCode]
	public OKIBPIENNCK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKIBPIENNCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NCIKOFAOFMC != 0)
			{
				NCIKOFAOFMC = FAGMGGJEEDO.NCIKOFAOFMC;
			}
			if (FAGMGGJEEDO.DAKBAEENACN.Length != 0)
			{
				DAKBAEENACN = FAGMGGJEEDO.DAKBAEENACN;
			}
			if (FAGMGGJEEDO.HGKBAKOEPDI.Length != 0)
			{
				HGKBAKOEPDI = FAGMGGJEEDO.HGKBAKOEPDI;
			}
			if (FAGMGGJEEDO.DFENAHAFAMN != 0)
			{
				DFENAHAFAMN = FAGMGGJEEDO.DFENAHAFAMN;
			}
			if (FAGMGGJEEDO.ENFFBJEAIDP.Length != 0)
			{
				ENFFBJEAIDP = FAGMGGJEEDO.ENFFBJEAIDP;
			}
			if (FAGMGGJEEDO.NDLECBCLBDP.Length != 0)
			{
				NDLECBCLBDP = FAGMGGJEEDO.NDLECBCLBDP;
			}
			if (FAGMGGJEEDO.IGDDGNJNIFD != 0)
			{
				IGDDGNJNIFD = FAGMGGJEEDO.IGDDGNJNIFD;
			}
			if (FAGMGGJEEDO.OEEMCFIKHOM != 0)
			{
				OEEMCFIKHOM = FAGMGGJEEDO.OEEMCFIKHOM;
			}
			if (FAGMGGJEEDO.DPOBALDAOAG != 0)
			{
				DPOBALDAOAG = FAGMGGJEEDO.DPOBALDAOAG;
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
		if (NCIKOFAOFMC != 0)
		{
			num ^= NCIKOFAOFMC.GetHashCode();
		}
		if (DAKBAEENACN.Length != 0)
		{
			num ^= DAKBAEENACN.GetHashCode();
		}
		if (HGKBAKOEPDI.Length != 0)
		{
			num ^= HGKBAKOEPDI.GetHashCode();
		}
		if (DFENAHAFAMN != 0)
		{
			num ^= DFENAHAFAMN.GetHashCode();
		}
		if (ENFFBJEAIDP.Length != 0)
		{
			num ^= ENFFBJEAIDP.GetHashCode();
		}
		if (NDLECBCLBDP.Length != 0)
		{
			num ^= NDLECBCLBDP.GetHashCode();
		}
		if (IGDDGNJNIFD != 0)
		{
			num ^= IGDDGNJNIFD.GetHashCode();
		}
		if (OEEMCFIKHOM != 0)
		{
			num ^= OEEMCFIKHOM.GetHashCode();
		}
		if (DPOBALDAOAG != 0)
		{
			num ^= DPOBALDAOAG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OKIBPIENNCK Clone()
	{
		return new OKIBPIENNCK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OKIBPIENNCK FAGMGGJEEDO)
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
		if (NCIKOFAOFMC != FAGMGGJEEDO.NCIKOFAOFMC)
		{
			return false;
		}
		if (DAKBAEENACN != FAGMGGJEEDO.DAKBAEENACN)
		{
			return false;
		}
		if (HGKBAKOEPDI != FAGMGGJEEDO.HGKBAKOEPDI)
		{
			return false;
		}
		if (DFENAHAFAMN != FAGMGGJEEDO.DFENAHAFAMN)
		{
			return false;
		}
		if (ENFFBJEAIDP != FAGMGGJEEDO.ENFFBJEAIDP)
		{
			return false;
		}
		if (NDLECBCLBDP != FAGMGGJEEDO.NDLECBCLBDP)
		{
			return false;
		}
		if (IGDDGNJNIFD != FAGMGGJEEDO.IGDDGNJNIFD)
		{
			return false;
		}
		if (OEEMCFIKHOM != FAGMGGJEEDO.OEEMCFIKHOM)
		{
			return false;
		}
		if (DPOBALDAOAG != FAGMGGJEEDO.DPOBALDAOAG)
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
			case 16u:
				NCIKOFAOFMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DAKBAEENACN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HGKBAKOEPDI = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				DFENAHAFAMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				ENFFBJEAIDP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NDLECBCLBDP = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				IGDDGNJNIFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OEEMCFIKHOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DPOBALDAOAG = NJLELAOLJLP.ReadUInt32();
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
		if (NCIKOFAOFMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCIKOFAOFMC);
		}
		if (DAKBAEENACN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DAKBAEENACN);
		}
		if (HGKBAKOEPDI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGKBAKOEPDI);
		}
		if (DFENAHAFAMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFENAHAFAMN);
		}
		if (ENFFBJEAIDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ENFFBJEAIDP);
		}
		if (NDLECBCLBDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NDLECBCLBDP);
		}
		if (IGDDGNJNIFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGDDGNJNIFD);
		}
		if (OEEMCFIKHOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEEMCFIKHOM);
		}
		if (DPOBALDAOAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPOBALDAOAG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OKIBPIENNCK(OKIBPIENNCK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AHELOBNOBLB = FAGMGGJEEDO.AHELOBNOBLB;
		IPDJINPGDJC = FAGMGGJEEDO.IPDJINPGDJC;
		CPLNINMNBDK = FAGMGGJEEDO.CPLNINMNBDK;
		ILBNCDGCNNE = FAGMGGJEEDO.ILBNCDGCNNE;
		GIBCPPEPKHG = FAGMGGJEEDO.GIBCPPEPKHG;
		EFIKBFEKJCP = FAGMGGJEEDO.EFIKBFEKJCP;
		KOACPLKIILG = FAGMGGJEEDO.KOACPLKIILG;
		OECEJEKBLOI = FAGMGGJEEDO.OECEJEKBLOI;
		PNIHBDDICJF = FAGMGGJEEDO.PNIHBDDICJF;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NCIKOFAOFMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NCIKOFAOFMC);
		}
		if (DAKBAEENACN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DAKBAEENACN);
		}
		if (HGKBAKOEPDI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HGKBAKOEPDI);
		}
		if (DFENAHAFAMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DFENAHAFAMN);
		}
		if (ENFFBJEAIDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ENFFBJEAIDP);
		}
		if (NDLECBCLBDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NDLECBCLBDP);
		}
		if (IGDDGNJNIFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IGDDGNJNIFD);
		}
		if (OEEMCFIKHOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OEEMCFIKHOM);
		}
		if (DPOBALDAOAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DPOBALDAOAG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKIBPIENNCK);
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
}
