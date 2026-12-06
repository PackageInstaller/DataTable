using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCOKOAOPEEF : FNJFJGIKAEC, IMessage<HCOKOAOPEEF>, IMessage, IEquatable<HCOKOAOPEEF>, IDeepCloneable<HCOKOAOPEEF>, OCKHJIPBLAO
{
	private static readonly MessageParser<HCOKOAOPEEF> MMNJJHHIGGP = new MessageParser<HCOKOAOPEEF>(() => new HCOKOAOPEEF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EKAHPCPACPC = 2;

	private int AFBCGCCHJCP;

	public const int LIALLJIHLGK = 3;

	private uint EKKCCJIIHJP;

	public const int CPBCJMCIKGL = 4;

	private string FGHLHCLAFED = "";

	public const int MFFGCKLDDID = 5;

	private int KEJCLNIJLOA;

	public const int FEGPAECAJIJ = 6;

	private uint ODCGABHAHOH;

	public const int PFIEIPGBJBM = 7;

	private int OEKFEGOKADK;

	public const int IBDANEAIKPI = 8;

	private double JFCMEMECAFO;

	public const int IPOJGNBOLKO = 9;

	private double AMOAMEOGFEN;

	public const int KHEAOKKIAAN = 10;

	private int DCOJMKMLGCG;

	public const int CDAMAIEMFOG = 11;

	private uint ONKBHOFPKFD;

	[DebuggerNonUserCode]
	public static MessageParser<HCOKOAOPEEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleRouteReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BHILIJODJMK
	{
		get
		{
			return AFBCGCCHJCP;
		}
		set
		{
			AFBCGCCHJCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMPENDHPAEO
	{
		get
		{
			return EKKCCJIIHJP;
		}
		set
		{
			EKKCCJIIHJP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BKPMOFCJAEF
	{
		get
		{
			return FGHLHCLAFED;
		}
		set
		{
			FGHLHCLAFED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KKLIMMGMLBA
	{
		get
		{
			return KEJCLNIJLOA;
		}
		set
		{
			KEJCLNIJLOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAGAMGJGANA
	{
		get
		{
			return ODCGABHAHOH;
		}
		set
		{
			ODCGABHAHOH = value;
		}
	}

	[DebuggerNonUserCode]
	public int GLCCAEEKDAI
	{
		get
		{
			return OEKFEGOKADK;
		}
		set
		{
			OEKFEGOKADK = value;
		}
	}

	[DebuggerNonUserCode]
	public double JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public double CBOGHHLBGFG
	{
		get
		{
			return AMOAMEOGFEN;
		}
		set
		{
			AMOAMEOGFEN = value;
		}
	}

	[DebuggerNonUserCode]
	public int DMNCLOJLOCJ
	{
		get
		{
			return DCOJMKMLGCG;
		}
		set
		{
			DCOJMKMLGCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOMKHCMKMCH
	{
		get
		{
			return ONKBHOFPKFD;
		}
		set
		{
			ONKBHOFPKFD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int EKAAFLJODPN => BHILIJODJMK;

	public uint EHHMKBBPCLN => IMPENDHPAEO;

	public string LLPNAJLNDNP => BKPMOFCJAEF;

	public int BJFPFPKDDGF => KKLIMMGMLBA;

	public uint AKAIPGIFOBK => MAGAMGJGANA;

	public int LOANINCGPCC => GLCCAEEKDAI;

	public double GMLNMKJCLGK => JENMMJFKBCO;

	public double LPKPMBGKIDN => CBOGHHLBGFG;

	public int NJACIAOIIGJ => DMNCLOJLOCJ;

	public uint DFAPIBGOFEG => HOMKHCMKMCH;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCOKOAOPEEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BHILIJODJMK != 0)
			{
				BHILIJODJMK = FAGMGGJEEDO.BHILIJODJMK;
			}
			if (FAGMGGJEEDO.IMPENDHPAEO != 0)
			{
				IMPENDHPAEO = FAGMGGJEEDO.IMPENDHPAEO;
			}
			if (FAGMGGJEEDO.BKPMOFCJAEF.Length != 0)
			{
				BKPMOFCJAEF = FAGMGGJEEDO.BKPMOFCJAEF;
			}
			if (FAGMGGJEEDO.KKLIMMGMLBA != 0)
			{
				KKLIMMGMLBA = FAGMGGJEEDO.KKLIMMGMLBA;
			}
			if (FAGMGGJEEDO.MAGAMGJGANA != 0)
			{
				MAGAMGJGANA = FAGMGGJEEDO.MAGAMGJGANA;
			}
			if (FAGMGGJEEDO.GLCCAEEKDAI != 0)
			{
				GLCCAEEKDAI = FAGMGGJEEDO.GLCCAEEKDAI;
			}
			if (FAGMGGJEEDO.JENMMJFKBCO != 0.0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.CBOGHHLBGFG != 0.0)
			{
				CBOGHHLBGFG = FAGMGGJEEDO.CBOGHHLBGFG;
			}
			if (FAGMGGJEEDO.DMNCLOJLOCJ != 0)
			{
				DMNCLOJLOCJ = FAGMGGJEEDO.DMNCLOJLOCJ;
			}
			if (FAGMGGJEEDO.HOMKHCMKMCH != 0)
			{
				HOMKHCMKMCH = FAGMGGJEEDO.HOMKHCMKMCH;
			}
		}
	}

	[DebuggerNonUserCode]
	public HCOKOAOPEEF(HCOKOAOPEEF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AFBCGCCHJCP = FAGMGGJEEDO.AFBCGCCHJCP;
		EKKCCJIIHJP = FAGMGGJEEDO.EKKCCJIIHJP;
		FGHLHCLAFED = FAGMGGJEEDO.FGHLHCLAFED;
		KEJCLNIJLOA = FAGMGGJEEDO.KEJCLNIJLOA;
		ODCGABHAHOH = FAGMGGJEEDO.ODCGABHAHOH;
		OEKFEGOKADK = FAGMGGJEEDO.OEKFEGOKADK;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		AMOAMEOGFEN = FAGMGGJEEDO.AMOAMEOGFEN;
		DCOJMKMLGCG = FAGMGGJEEDO.DCOJMKMLGCG;
		ONKBHOFPKFD = FAGMGGJEEDO.ONKBHOFPKFD;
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
				BHILIJODJMK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IMPENDHPAEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BKPMOFCJAEF = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				KKLIMMGMLBA = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MAGAMGJGANA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GLCCAEEKDAI = NJLELAOLJLP.ReadInt32();
				break;
			case 65u:
				JENMMJFKBCO = NJLELAOLJLP.ReadDouble();
				break;
			case 73u:
				CBOGHHLBGFG = NJLELAOLJLP.ReadDouble();
				break;
			case 80u:
				DMNCLOJLOCJ = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				HOMKHCMKMCH = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BHILIJODJMK != 0)
		{
			num ^= BHILIJODJMK.GetHashCode();
		}
		if (IMPENDHPAEO != 0)
		{
			num ^= IMPENDHPAEO.GetHashCode();
		}
		if (BKPMOFCJAEF.Length != 0)
		{
			num ^= BKPMOFCJAEF.GetHashCode();
		}
		if (KKLIMMGMLBA != 0)
		{
			num ^= KKLIMMGMLBA.GetHashCode();
		}
		if (MAGAMGJGANA != 0)
		{
			num ^= MAGAMGJGANA.GetHashCode();
		}
		if (GLCCAEEKDAI != 0)
		{
			num ^= GLCCAEEKDAI.GetHashCode();
		}
		if (JENMMJFKBCO != 0.0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (CBOGHHLBGFG != 0.0)
		{
			num ^= CBOGHHLBGFG.GetHashCode();
		}
		if (DMNCLOJLOCJ != 0)
		{
			num ^= DMNCLOJLOCJ.GetHashCode();
		}
		if (HOMKHCMKMCH != 0)
		{
			num ^= HOMKHCMKMCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HCOKOAOPEEF Clone()
	{
		return new HCOKOAOPEEF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HCOKOAOPEEF FAGMGGJEEDO)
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
		if (BHILIJODJMK != FAGMGGJEEDO.BHILIJODJMK)
		{
			return false;
		}
		if (IMPENDHPAEO != FAGMGGJEEDO.IMPENDHPAEO)
		{
			return false;
		}
		if (BKPMOFCJAEF != FAGMGGJEEDO.BKPMOFCJAEF)
		{
			return false;
		}
		if (KKLIMMGMLBA != FAGMGGJEEDO.KKLIMMGMLBA)
		{
			return false;
		}
		if (MAGAMGJGANA != FAGMGGJEEDO.MAGAMGJGANA)
		{
			return false;
		}
		if (GLCCAEEKDAI != FAGMGGJEEDO.GLCCAEEKDAI)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (CBOGHHLBGFG != FAGMGGJEEDO.CBOGHHLBGFG)
		{
			return false;
		}
		if (DMNCLOJLOCJ != FAGMGGJEEDO.DMNCLOJLOCJ)
		{
			return false;
		}
		if (HOMKHCMKMCH != FAGMGGJEEDO.HOMKHCMKMCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BHILIJODJMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BHILIJODJMK);
		}
		if (IMPENDHPAEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMPENDHPAEO);
		}
		if (BKPMOFCJAEF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKPMOFCJAEF);
		}
		if (KKLIMMGMLBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKLIMMGMLBA);
		}
		if (MAGAMGJGANA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGAMGJGANA);
		}
		if (GLCCAEEKDAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GLCCAEEKDAI);
		}
		if (JENMMJFKBCO != 0.0)
		{
			num += 9;
		}
		if (CBOGHHLBGFG != 0.0)
		{
			num += 9;
		}
		if (DMNCLOJLOCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DMNCLOJLOCJ);
		}
		if (HOMKHCMKMCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOMKHCMKMCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public HCOKOAOPEEF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCOKOAOPEEF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BHILIJODJMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BHILIJODJMK);
		}
		if (IMPENDHPAEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IMPENDHPAEO);
		}
		if (BKPMOFCJAEF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BKPMOFCJAEF);
		}
		if (KKLIMMGMLBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KKLIMMGMLBA);
		}
		if (MAGAMGJGANA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MAGAMGJGANA);
		}
		if (GLCCAEEKDAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(GLCCAEEKDAI);
		}
		if (JENMMJFKBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(JENMMJFKBCO);
		}
		if (CBOGHHLBGFG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(CBOGHHLBGFG);
		}
		if (DMNCLOJLOCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(DMNCLOJLOCJ);
		}
		if (HOMKHCMKMCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HOMKHCMKMCH);
		}
	}
}
