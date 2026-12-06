using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPKCLGJDHJM : FNJFJGIKAEC, IMessage<EPKCLGJDHJM>, IMessage, IEquatable<EPKCLGJDHJM>, IDeepCloneable<EPKCLGJDHJM>
{
	private static readonly MessageParser<EPKCLGJDHJM> MMNJJHHIGGP = new MessageParser<EPKCLGJDHJM>(() => new EPKCLGJDHJM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PGEBIDDMLBP = 2;

	private uint FJNIOCBBOJI;

	public const int PHNCBOKILEF = 3;

	private string ICEJGMCDNAD = "";

	public const int HGPKKHGFDGN = 4;

	private string LDMLFOCOBOO = "";

	public const int MCADJLAHCEB = 5;

	private string NBIDOJGIHLL = "";

	public const int CIFJFEGOMEL = 6;

	private string MOJOFJLJAKC = "";

	public const int GNKBFDBKOBP = 7;

	private uint GGEHBHAODEP;

	public const int OALIGLEOAHG = 8;

	private string LLBEGGKKCBE = "";

	public const int GDKFDDCMCGA = 9;

	private string FJMIEOOOMEC = "";

	public const int CIKCONNKFHJ = 10;

	private string EGFJCJMAMJE = "";

	public const int DJJGDPODOJC = 11;

	private string KIHCBBPBNOB = "";

	public const int NPCHOHIOOKG = 12;

	private bool NBDOHJBKNLL;

	public const int NDPJAKIEGIM = 13;

	private string EINEGMNCJCN = "";

	[DebuggerNonUserCode]
	public static MessageParser<EPKCLGJDHJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsModelConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HGNEHDNOFMH
	{
		get
		{
			return FJNIOCBBOJI;
		}
		set
		{
			FJNIOCBBOJI = value;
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
	public string GMLPFFILDFK
	{
		get
		{
			return LDMLFOCOBOO;
		}
		set
		{
			LDMLFOCOBOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MPJEJAKBPIH
	{
		get
		{
			return NBIDOJGIHLL;
		}
		set
		{
			NBIDOJGIHLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LOPMLHACGON
	{
		get
		{
			return MOJOFJLJAKC;
		}
		set
		{
			MOJOFJLJAKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OPEILMDEOON
	{
		get
		{
			return GGEHBHAODEP;
		}
		set
		{
			GGEHBHAODEP = value;
		}
	}

	[DebuggerNonUserCode]
	public string INEDJLGBPHF
	{
		get
		{
			return LLBEGGKKCBE;
		}
		set
		{
			LLBEGGKKCBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDBCMADFLGA
	{
		get
		{
			return FJMIEOOOMEC;
		}
		set
		{
			FJMIEOOOMEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BIBECHCPKID
	{
		get
		{
			return EGFJCJMAMJE;
		}
		set
		{
			EGFJCJMAMJE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CJIMEEDNNDB
	{
		get
		{
			return KIHCBBPBNOB;
		}
		set
		{
			KIHCBBPBNOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool GCPANNOOBDF
	{
		get
		{
			return NBDOHJBKNLL;
		}
		set
		{
			NBDOHJBKNLL = value;
		}
	}

	[DebuggerNonUserCode]
	public string NODAFCJHBBO
	{
		get
		{
			return EINEGMNCJCN;
		}
		set
		{
			EINEGMNCJCN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MFECNBGKIPE => HGNEHDNOFMH;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public string BEEEBCFONMP => GMLPFFILDFK;

	public string KGBHAIGECNO => MPJEJAKBPIH;

	public string AMMOCGINMNM => LOPMLHACGON;

	public uint EHEMNOHPNOM => OPEILMDEOON;

	public string BGBBEOAFHIB => INEDJLGBPHF;

	public string IPFPBFAPPCF => DDBCMADFLGA;

	public string OAEIICFFKOE => BIBECHCPKID;

	public string NEDOLGGDBED => CJIMEEDNNDB;

	public bool GFGPIBBIIJJ => GCPANNOOBDF;

	public string LEPFNOBMMAA => NODAFCJHBBO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HGNEHDNOFMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGNEHDNOFMH);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (GMLPFFILDFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GMLPFFILDFK);
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPJEJAKBPIH);
		}
		if (LOPMLHACGON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LOPMLHACGON);
		}
		if (OPEILMDEOON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPEILMDEOON);
		}
		if (INEDJLGBPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(INEDJLGBPHF);
		}
		if (DDBCMADFLGA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDBCMADFLGA);
		}
		if (BIBECHCPKID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BIBECHCPKID);
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJIMEEDNNDB);
		}
		if (GCPANNOOBDF)
		{
			num += 2;
		}
		if (NODAFCJHBBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NODAFCJHBBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HGNEHDNOFMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGNEHDNOFMH);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (GMLPFFILDFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GMLPFFILDFK);
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MPJEJAKBPIH);
		}
		if (LOPMLHACGON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LOPMLHACGON);
		}
		if (OPEILMDEOON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OPEILMDEOON);
		}
		if (INEDJLGBPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(INEDJLGBPHF);
		}
		if (DDBCMADFLGA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(DDBCMADFLGA);
		}
		if (BIBECHCPKID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BIBECHCPKID);
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(CJIMEEDNNDB);
		}
		if (GCPANNOOBDF)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(GCPANNOOBDF);
		}
		if (NODAFCJHBBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(NODAFCJHBBO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPKCLGJDHJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HGNEHDNOFMH != 0)
			{
				HGNEHDNOFMH = FAGMGGJEEDO.HGNEHDNOFMH;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.GMLPFFILDFK.Length != 0)
			{
				GMLPFFILDFK = FAGMGGJEEDO.GMLPFFILDFK;
			}
			if (FAGMGGJEEDO.MPJEJAKBPIH.Length != 0)
			{
				MPJEJAKBPIH = FAGMGGJEEDO.MPJEJAKBPIH;
			}
			if (FAGMGGJEEDO.LOPMLHACGON.Length != 0)
			{
				LOPMLHACGON = FAGMGGJEEDO.LOPMLHACGON;
			}
			if (FAGMGGJEEDO.OPEILMDEOON != 0)
			{
				OPEILMDEOON = FAGMGGJEEDO.OPEILMDEOON;
			}
			if (FAGMGGJEEDO.INEDJLGBPHF.Length != 0)
			{
				INEDJLGBPHF = FAGMGGJEEDO.INEDJLGBPHF;
			}
			if (FAGMGGJEEDO.DDBCMADFLGA.Length != 0)
			{
				DDBCMADFLGA = FAGMGGJEEDO.DDBCMADFLGA;
			}
			if (FAGMGGJEEDO.BIBECHCPKID.Length != 0)
			{
				BIBECHCPKID = FAGMGGJEEDO.BIBECHCPKID;
			}
			if (FAGMGGJEEDO.CJIMEEDNNDB.Length != 0)
			{
				CJIMEEDNNDB = FAGMGGJEEDO.CJIMEEDNNDB;
			}
			if (FAGMGGJEEDO.GCPANNOOBDF)
			{
				GCPANNOOBDF = FAGMGGJEEDO.GCPANNOOBDF;
			}
			if (FAGMGGJEEDO.NODAFCJHBBO.Length != 0)
			{
				NODAFCJHBBO = FAGMGGJEEDO.NODAFCJHBBO;
			}
		}
	}

	[DebuggerNonUserCode]
	public EPKCLGJDHJM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EPKCLGJDHJM FAGMGGJEEDO)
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
		if (HGNEHDNOFMH != FAGMGGJEEDO.HGNEHDNOFMH)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (GMLPFFILDFK != FAGMGGJEEDO.GMLPFFILDFK)
		{
			return false;
		}
		if (MPJEJAKBPIH != FAGMGGJEEDO.MPJEJAKBPIH)
		{
			return false;
		}
		if (LOPMLHACGON != FAGMGGJEEDO.LOPMLHACGON)
		{
			return false;
		}
		if (OPEILMDEOON != FAGMGGJEEDO.OPEILMDEOON)
		{
			return false;
		}
		if (INEDJLGBPHF != FAGMGGJEEDO.INEDJLGBPHF)
		{
			return false;
		}
		if (DDBCMADFLGA != FAGMGGJEEDO.DDBCMADFLGA)
		{
			return false;
		}
		if (BIBECHCPKID != FAGMGGJEEDO.BIBECHCPKID)
		{
			return false;
		}
		if (CJIMEEDNNDB != FAGMGGJEEDO.CJIMEEDNNDB)
		{
			return false;
		}
		if (GCPANNOOBDF != FAGMGGJEEDO.GCPANNOOBDF)
		{
			return false;
		}
		if (NODAFCJHBBO != FAGMGGJEEDO.NODAFCJHBBO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPKCLGJDHJM);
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
				HGNEHDNOFMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GMLPFFILDFK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MPJEJAKBPIH = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LOPMLHACGON = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OPEILMDEOON = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				INEDJLGBPHF = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				DDBCMADFLGA = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				BIBECHCPKID = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				CJIMEEDNNDB = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				GCPANNOOBDF = NJLELAOLJLP.ReadBool();
				break;
			case 106u:
				NODAFCJHBBO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EPKCLGJDHJM Clone()
	{
		return new EPKCLGJDHJM(this);
	}

	[DebuggerNonUserCode]
	public EPKCLGJDHJM(EPKCLGJDHJM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FJNIOCBBOJI = FAGMGGJEEDO.FJNIOCBBOJI;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		LDMLFOCOBOO = FAGMGGJEEDO.LDMLFOCOBOO;
		NBIDOJGIHLL = FAGMGGJEEDO.NBIDOJGIHLL;
		MOJOFJLJAKC = FAGMGGJEEDO.MOJOFJLJAKC;
		GGEHBHAODEP = FAGMGGJEEDO.GGEHBHAODEP;
		LLBEGGKKCBE = FAGMGGJEEDO.LLBEGGKKCBE;
		FJMIEOOOMEC = FAGMGGJEEDO.FJMIEOOOMEC;
		EGFJCJMAMJE = FAGMGGJEEDO.EGFJCJMAMJE;
		KIHCBBPBNOB = FAGMGGJEEDO.KIHCBBPBNOB;
		NBDOHJBKNLL = FAGMGGJEEDO.NBDOHJBKNLL;
		EINEGMNCJCN = FAGMGGJEEDO.EINEGMNCJCN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HGNEHDNOFMH != 0)
		{
			num ^= HGNEHDNOFMH.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (GMLPFFILDFK.Length != 0)
		{
			num ^= GMLPFFILDFK.GetHashCode();
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			num ^= MPJEJAKBPIH.GetHashCode();
		}
		if (LOPMLHACGON.Length != 0)
		{
			num ^= LOPMLHACGON.GetHashCode();
		}
		if (OPEILMDEOON != 0)
		{
			num ^= OPEILMDEOON.GetHashCode();
		}
		if (INEDJLGBPHF.Length != 0)
		{
			num ^= INEDJLGBPHF.GetHashCode();
		}
		if (DDBCMADFLGA.Length != 0)
		{
			num ^= DDBCMADFLGA.GetHashCode();
		}
		if (BIBECHCPKID.Length != 0)
		{
			num ^= BIBECHCPKID.GetHashCode();
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			num ^= CJIMEEDNNDB.GetHashCode();
		}
		if (GCPANNOOBDF)
		{
			num ^= GCPANNOOBDF.GetHashCode();
		}
		if (NODAFCJHBBO.Length != 0)
		{
			num ^= NODAFCJHBBO.GetHashCode();
		}
		return num;
	}
}
