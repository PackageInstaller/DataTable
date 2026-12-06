using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KIMAKJIBDFO : FNJFJGIKAEC, IMessage<KIMAKJIBDFO>, IMessage, IEquatable<KIMAKJIBDFO>, IDeepCloneable<KIMAKJIBDFO>
{
	private static readonly MessageParser<KIMAKJIBDFO> MMNJJHHIGGP = new MessageParser<KIMAKJIBDFO>(() => new KIMAKJIBDFO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PMMMDFOIHNI = 2;

	private uint HMGIEDNLHGD;

	public const int POMDDNMAOEJ = 3;

	private double PAOCHOIJEEH;

	public const int ABADPPLKHKI = 4;

	private double PJKPKAONIJI;

	public const int BNJPFNFPEMN = 5;

	private double FJJBDCDEEKA;

	public const int DOPOCNEFFOI = 6;

	private double HMFKOABJLON;

	public const int NDANGFKJBKP = 7;

	private double BEKMIFCDOKD;

	public const int FOIDLKGNOBC = 8;

	private uint OEPMEJGAFJF;

	public const int FFCPIDGEPDP = 9;

	private uint GCHKNNPLHFK;

	public const int OCICDCBKDOB = 10;

	private uint DEOOOBLAGMO;

	public const int KICNNICFPCC = 11;

	private string BELNMDCNBDA = "";

	[DebuggerNonUserCode]
	public static MessageParser<KIMAKJIBDFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpPlayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DBDHBLGKOII
	{
		get
		{
			return HMGIEDNLHGD;
		}
		set
		{
			HMGIEDNLHGD = value;
		}
	}

	[DebuggerNonUserCode]
	public double NDFHFDIBGHK
	{
		get
		{
			return PAOCHOIJEEH;
		}
		set
		{
			PAOCHOIJEEH = value;
		}
	}

	[DebuggerNonUserCode]
	public double BNEHIAMAICP
	{
		get
		{
			return PJKPKAONIJI;
		}
		set
		{
			PJKPKAONIJI = value;
		}
	}

	[DebuggerNonUserCode]
	public double NLOLFJDBFPI
	{
		get
		{
			return FJJBDCDEEKA;
		}
		set
		{
			FJJBDCDEEKA = value;
		}
	}

	[DebuggerNonUserCode]
	public double HKBNHODHPNN
	{
		get
		{
			return HMFKOABJLON;
		}
		set
		{
			HMFKOABJLON = value;
		}
	}

	[DebuggerNonUserCode]
	public double PGEEJMHDHCC
	{
		get
		{
			return BEKMIFCDOKD;
		}
		set
		{
			BEKMIFCDOKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEAEKJHBNLA
	{
		get
		{
			return OEPMEJGAFJF;
		}
		set
		{
			OEPMEJGAFJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMJJNIILGMI
	{
		get
		{
			return GCHKNNPLHFK;
		}
		set
		{
			GCHKNNPLHFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIEPODIAKLI
	{
		get
		{
			return DEOOOBLAGMO;
		}
		set
		{
			DEOOOBLAGMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKEIIJNEKNJ
	{
		get
		{
			return BELNMDCNBDA;
		}
		set
		{
			BELNMDCNBDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HJHDBGNNLJO => DBDHBLGKOII;

	public double GKLIAEHJENM => NDFHFDIBGHK;

	public double BEJAGNIPPLE => BNEHIAMAICP;

	public double HIOEPMFLIEE => NLOLFJDBFPI;

	public double OMBHGLCCMJH => HKBNHODHPNN;

	public double BDOFGMFDDFP => PGEEJMHDHCC;

	public uint BBBCLKELJJA => GEAEKJHBNLA;

	public uint PBAHFPFODCG => PMJJNIILGMI;

	public uint NKAFEFGPHPC => CIEPODIAKLI;

	public string ACMNPNCDAEN => EKEIIJNEKNJ;

	[DebuggerNonUserCode]
	public KIMAKJIBDFO Clone()
	{
		return new KIMAKJIBDFO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIMAKJIBDFO);
	}

	[DebuggerNonUserCode]
	public bool Equals(KIMAKJIBDFO FAGMGGJEEDO)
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
		if (DBDHBLGKOII != FAGMGGJEEDO.DBDHBLGKOII)
		{
			return false;
		}
		if (NDFHFDIBGHK != FAGMGGJEEDO.NDFHFDIBGHK)
		{
			return false;
		}
		if (BNEHIAMAICP != FAGMGGJEEDO.BNEHIAMAICP)
		{
			return false;
		}
		if (NLOLFJDBFPI != FAGMGGJEEDO.NLOLFJDBFPI)
		{
			return false;
		}
		if (HKBNHODHPNN != FAGMGGJEEDO.HKBNHODHPNN)
		{
			return false;
		}
		if (PGEEJMHDHCC != FAGMGGJEEDO.PGEEJMHDHCC)
		{
			return false;
		}
		if (GEAEKJHBNLA != FAGMGGJEEDO.GEAEKJHBNLA)
		{
			return false;
		}
		if (PMJJNIILGMI != FAGMGGJEEDO.PMJJNIILGMI)
		{
			return false;
		}
		if (CIEPODIAKLI != FAGMGGJEEDO.CIEPODIAKLI)
		{
			return false;
		}
		if (EKEIIJNEKNJ != FAGMGGJEEDO.EKEIIJNEKNJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DBDHBLGKOII != 0)
		{
			num ^= DBDHBLGKOII.GetHashCode();
		}
		if (NDFHFDIBGHK != 0.0)
		{
			num ^= NDFHFDIBGHK.GetHashCode();
		}
		if (BNEHIAMAICP != 0.0)
		{
			num ^= BNEHIAMAICP.GetHashCode();
		}
		if (NLOLFJDBFPI != 0.0)
		{
			num ^= NLOLFJDBFPI.GetHashCode();
		}
		if (HKBNHODHPNN != 0.0)
		{
			num ^= HKBNHODHPNN.GetHashCode();
		}
		if (PGEEJMHDHCC != 0.0)
		{
			num ^= PGEEJMHDHCC.GetHashCode();
		}
		if (GEAEKJHBNLA != 0)
		{
			num ^= GEAEKJHBNLA.GetHashCode();
		}
		if (PMJJNIILGMI != 0)
		{
			num ^= PMJJNIILGMI.GetHashCode();
		}
		if (CIEPODIAKLI != 0)
		{
			num ^= CIEPODIAKLI.GetHashCode();
		}
		if (EKEIIJNEKNJ.Length != 0)
		{
			num ^= EKEIIJNEKNJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIMAKJIBDFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DBDHBLGKOII != 0)
			{
				DBDHBLGKOII = FAGMGGJEEDO.DBDHBLGKOII;
			}
			if (FAGMGGJEEDO.NDFHFDIBGHK != 0.0)
			{
				NDFHFDIBGHK = FAGMGGJEEDO.NDFHFDIBGHK;
			}
			if (FAGMGGJEEDO.BNEHIAMAICP != 0.0)
			{
				BNEHIAMAICP = FAGMGGJEEDO.BNEHIAMAICP;
			}
			if (FAGMGGJEEDO.NLOLFJDBFPI != 0.0)
			{
				NLOLFJDBFPI = FAGMGGJEEDO.NLOLFJDBFPI;
			}
			if (FAGMGGJEEDO.HKBNHODHPNN != 0.0)
			{
				HKBNHODHPNN = FAGMGGJEEDO.HKBNHODHPNN;
			}
			if (FAGMGGJEEDO.PGEEJMHDHCC != 0.0)
			{
				PGEEJMHDHCC = FAGMGGJEEDO.PGEEJMHDHCC;
			}
			if (FAGMGGJEEDO.GEAEKJHBNLA != 0)
			{
				GEAEKJHBNLA = FAGMGGJEEDO.GEAEKJHBNLA;
			}
			if (FAGMGGJEEDO.PMJJNIILGMI != 0)
			{
				PMJJNIILGMI = FAGMGGJEEDO.PMJJNIILGMI;
			}
			if (FAGMGGJEEDO.CIEPODIAKLI != 0)
			{
				CIEPODIAKLI = FAGMGGJEEDO.CIEPODIAKLI;
			}
			if (FAGMGGJEEDO.EKEIIJNEKNJ.Length != 0)
			{
				EKEIIJNEKNJ = FAGMGGJEEDO.EKEIIJNEKNJ;
			}
		}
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
				DBDHBLGKOII = NJLELAOLJLP.ReadUInt32();
				break;
			case 25u:
				NDFHFDIBGHK = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				BNEHIAMAICP = NJLELAOLJLP.ReadDouble();
				break;
			case 41u:
				NLOLFJDBFPI = NJLELAOLJLP.ReadDouble();
				break;
			case 49u:
				HKBNHODHPNN = NJLELAOLJLP.ReadDouble();
				break;
			case 57u:
				PGEEJMHDHCC = NJLELAOLJLP.ReadDouble();
				break;
			case 64u:
				GEAEKJHBNLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PMJJNIILGMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				CIEPODIAKLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				EKEIIJNEKNJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KIMAKJIBDFO()
	{
	}

	[DebuggerNonUserCode]
	public KIMAKJIBDFO(KIMAKJIBDFO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMGIEDNLHGD = FAGMGGJEEDO.HMGIEDNLHGD;
		PAOCHOIJEEH = FAGMGGJEEDO.PAOCHOIJEEH;
		PJKPKAONIJI = FAGMGGJEEDO.PJKPKAONIJI;
		FJJBDCDEEKA = FAGMGGJEEDO.FJJBDCDEEKA;
		HMFKOABJLON = FAGMGGJEEDO.HMFKOABJLON;
		BEKMIFCDOKD = FAGMGGJEEDO.BEKMIFCDOKD;
		OEPMEJGAFJF = FAGMGGJEEDO.OEPMEJGAFJF;
		GCHKNNPLHFK = FAGMGGJEEDO.GCHKNNPLHFK;
		DEOOOBLAGMO = FAGMGGJEEDO.DEOOOBLAGMO;
		BELNMDCNBDA = FAGMGGJEEDO.BELNMDCNBDA;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DBDHBLGKOII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBDHBLGKOII);
		}
		if (NDFHFDIBGHK != 0.0)
		{
			num += 9;
		}
		if (BNEHIAMAICP != 0.0)
		{
			num += 9;
		}
		if (NLOLFJDBFPI != 0.0)
		{
			num += 9;
		}
		if (HKBNHODHPNN != 0.0)
		{
			num += 9;
		}
		if (PGEEJMHDHCC != 0.0)
		{
			num += 9;
		}
		if (GEAEKJHBNLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEAEKJHBNLA);
		}
		if (PMJJNIILGMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJJNIILGMI);
		}
		if (CIEPODIAKLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIEPODIAKLI);
		}
		if (EKEIIJNEKNJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKEIIJNEKNJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DBDHBLGKOII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DBDHBLGKOII);
		}
		if (NDFHFDIBGHK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(NDFHFDIBGHK);
		}
		if (BNEHIAMAICP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(BNEHIAMAICP);
		}
		if (NLOLFJDBFPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(NLOLFJDBFPI);
		}
		if (HKBNHODHPNN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(HKBNHODHPNN);
		}
		if (PGEEJMHDHCC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(PGEEJMHDHCC);
		}
		if (GEAEKJHBNLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GEAEKJHBNLA);
		}
		if (PMJJNIILGMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PMJJNIILGMI);
		}
		if (CIEPODIAKLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CIEPODIAKLI);
		}
		if (EKEIIJNEKNJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(EKEIIJNEKNJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
