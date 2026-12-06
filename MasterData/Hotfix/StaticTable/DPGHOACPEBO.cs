using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DPGHOACPEBO : FNJFJGIKAEC, IMessage<DPGHOACPEBO>, IMessage, IEquatable<DPGHOACPEBO>, IDeepCloneable<DPGHOACPEBO>
{
	private static readonly MessageParser<DPGHOACPEBO> MMNJJHHIGGP = new MessageParser<DPGHOACPEBO>(() => new DPGHOACPEBO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EFFAKACLKBP = 2;

	private uint DAFGHFCHCCF;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int FCGDNGLCAJM = 4;

	private double CMLBBOBEMGC;

	public const int KPANKLPCHNA = 5;

	private double BJECOCDHHCH;

	public const int MCGNLAPJHGG = 6;

	private double BFMDNACOIHC;

	public const int EGBPFFHJOHE = 7;

	private double CIHNCJMDHIG;

	public const int AEJOIBLHMBD = 8;

	private double HOCEAMCOKNK;

	public const int FPOKLNLJBIA = 9;

	private double HDCBKNDHIIL;

	public const int GFAOLIADFGN = 10;

	private double DJIDCOFNGFG;

	public const int NLBPPDCCGAC = 11;

	private double DONLNJLPFIN;

	public const int EJJMECPIDCG = 12;

	private uint POFLAHCBLAP;

	[DebuggerNonUserCode]
	public static MessageParser<DPGHOACPEBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFacialexpressReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CCBCDAPNLNG
	{
		get
		{
			return DAFGHFCHCCF;
		}
		set
		{
			DAFGHFCHCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double PHHDCPMAMHH
	{
		get
		{
			return CMLBBOBEMGC;
		}
		set
		{
			CMLBBOBEMGC = value;
		}
	}

	[DebuggerNonUserCode]
	public double NNKOJLGMEJD
	{
		get
		{
			return BJECOCDHHCH;
		}
		set
		{
			BJECOCDHHCH = value;
		}
	}

	[DebuggerNonUserCode]
	public double LKLFMJGKLGK
	{
		get
		{
			return BFMDNACOIHC;
		}
		set
		{
			BFMDNACOIHC = value;
		}
	}

	[DebuggerNonUserCode]
	public double EECGHKANIJJ
	{
		get
		{
			return CIHNCJMDHIG;
		}
		set
		{
			CIHNCJMDHIG = value;
		}
	}

	[DebuggerNonUserCode]
	public double IFGCMNGMHJN
	{
		get
		{
			return HOCEAMCOKNK;
		}
		set
		{
			HOCEAMCOKNK = value;
		}
	}

	[DebuggerNonUserCode]
	public double NNEFNDLKFJD
	{
		get
		{
			return HDCBKNDHIIL;
		}
		set
		{
			HDCBKNDHIIL = value;
		}
	}

	[DebuggerNonUserCode]
	public double DPCNPHJMLFA
	{
		get
		{
			return DJIDCOFNGFG;
		}
		set
		{
			DJIDCOFNGFG = value;
		}
	}

	[DebuggerNonUserCode]
	public double PMPOCCHNMIA
	{
		get
		{
			return DONLNJLPFIN;
		}
		set
		{
			DONLNJLPFIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEAHDCFIMOK
	{
		get
		{
			return POFLAHCBLAP;
		}
		set
		{
			POFLAHCBLAP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JOJAIKLDBBL => CCBCDAPNLNG;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public double NJBPOHOFGIO => PHHDCPMAMHH;

	public double PEIEHKPFKBP => NNKOJLGMEJD;

	public double JHFLBEICOCE => LKLFMJGKLGK;

	public double JPBKCPODEKF => EECGHKANIJJ;

	public double NPHOCAGIMKN => IFGCMNGMHJN;

	public double DAFMNBOJPGF => NNEFNDLKFJD;

	public double EEGAPBALNMI => DPCNPHJMLFA;

	public double IJDAINNHKOJ => PMPOCCHNMIA;

	public uint FHMKODAMJGC => NEAHDCFIMOK;

	[DebuggerNonUserCode]
	public bool Equals(DPGHOACPEBO FAGMGGJEEDO)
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
		if (CCBCDAPNLNG != FAGMGGJEEDO.CCBCDAPNLNG)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (PHHDCPMAMHH != FAGMGGJEEDO.PHHDCPMAMHH)
		{
			return false;
		}
		if (NNKOJLGMEJD != FAGMGGJEEDO.NNKOJLGMEJD)
		{
			return false;
		}
		if (LKLFMJGKLGK != FAGMGGJEEDO.LKLFMJGKLGK)
		{
			return false;
		}
		if (EECGHKANIJJ != FAGMGGJEEDO.EECGHKANIJJ)
		{
			return false;
		}
		if (IFGCMNGMHJN != FAGMGGJEEDO.IFGCMNGMHJN)
		{
			return false;
		}
		if (NNEFNDLKFJD != FAGMGGJEEDO.NNEFNDLKFJD)
		{
			return false;
		}
		if (DPCNPHJMLFA != FAGMGGJEEDO.DPCNPHJMLFA)
		{
			return false;
		}
		if (PMPOCCHNMIA != FAGMGGJEEDO.PMPOCCHNMIA)
		{
			return false;
		}
		if (NEAHDCFIMOK != FAGMGGJEEDO.NEAHDCFIMOK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DPGHOACPEBO Clone()
	{
		return new DPGHOACPEBO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPGHOACPEBO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CCBCDAPNLNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CCBCDAPNLNG);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (PHHDCPMAMHH != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(PHHDCPMAMHH);
		}
		if (NNKOJLGMEJD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(NNKOJLGMEJD);
		}
		if (LKLFMJGKLGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(LKLFMJGKLGK);
		}
		if (EECGHKANIJJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(EECGHKANIJJ);
		}
		if (IFGCMNGMHJN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(IFGCMNGMHJN);
		}
		if (NNEFNDLKFJD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(NNEFNDLKFJD);
		}
		if (DPCNPHJMLFA != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(81);
			PIDKCNDGKEF.WriteDouble(DPCNPHJMLFA);
		}
		if (PMPOCCHNMIA != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(PMPOCCHNMIA);
		}
		if (NEAHDCFIMOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NEAHDCFIMOK);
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
		if (CCBCDAPNLNG != 0)
		{
			num ^= CCBCDAPNLNG.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PHHDCPMAMHH != 0.0)
		{
			num ^= PHHDCPMAMHH.GetHashCode();
		}
		if (NNKOJLGMEJD != 0.0)
		{
			num ^= NNKOJLGMEJD.GetHashCode();
		}
		if (LKLFMJGKLGK != 0.0)
		{
			num ^= LKLFMJGKLGK.GetHashCode();
		}
		if (EECGHKANIJJ != 0.0)
		{
			num ^= EECGHKANIJJ.GetHashCode();
		}
		if (IFGCMNGMHJN != 0.0)
		{
			num ^= IFGCMNGMHJN.GetHashCode();
		}
		if (NNEFNDLKFJD != 0.0)
		{
			num ^= NNEFNDLKFJD.GetHashCode();
		}
		if (DPCNPHJMLFA != 0.0)
		{
			num ^= DPCNPHJMLFA.GetHashCode();
		}
		if (PMPOCCHNMIA != 0.0)
		{
			num ^= PMPOCCHNMIA.GetHashCode();
		}
		if (NEAHDCFIMOK != 0)
		{
			num ^= NEAHDCFIMOK.GetHashCode();
		}
		return num;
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
				CCBCDAPNLNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				PHHDCPMAMHH = NJLELAOLJLP.ReadDouble();
				break;
			case 41u:
				NNKOJLGMEJD = NJLELAOLJLP.ReadDouble();
				break;
			case 49u:
				LKLFMJGKLGK = NJLELAOLJLP.ReadDouble();
				break;
			case 57u:
				EECGHKANIJJ = NJLELAOLJLP.ReadDouble();
				break;
			case 65u:
				IFGCMNGMHJN = NJLELAOLJLP.ReadDouble();
				break;
			case 73u:
				NNEFNDLKFJD = NJLELAOLJLP.ReadDouble();
				break;
			case 81u:
				DPCNPHJMLFA = NJLELAOLJLP.ReadDouble();
				break;
			case 89u:
				PMPOCCHNMIA = NJLELAOLJLP.ReadDouble();
				break;
			case 96u:
				NEAHDCFIMOK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DPGHOACPEBO(DPGHOACPEBO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DAFGHFCHCCF = FAGMGGJEEDO.DAFGHFCHCCF;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		CMLBBOBEMGC = FAGMGGJEEDO.CMLBBOBEMGC;
		BJECOCDHHCH = FAGMGGJEEDO.BJECOCDHHCH;
		BFMDNACOIHC = FAGMGGJEEDO.BFMDNACOIHC;
		CIHNCJMDHIG = FAGMGGJEEDO.CIHNCJMDHIG;
		HOCEAMCOKNK = FAGMGGJEEDO.HOCEAMCOKNK;
		HDCBKNDHIIL = FAGMGGJEEDO.HDCBKNDHIIL;
		DJIDCOFNGFG = FAGMGGJEEDO.DJIDCOFNGFG;
		DONLNJLPFIN = FAGMGGJEEDO.DONLNJLPFIN;
		POFLAHCBLAP = FAGMGGJEEDO.POFLAHCBLAP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPGHOACPEBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CCBCDAPNLNG != 0)
			{
				CCBCDAPNLNG = FAGMGGJEEDO.CCBCDAPNLNG;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.PHHDCPMAMHH != 0.0)
			{
				PHHDCPMAMHH = FAGMGGJEEDO.PHHDCPMAMHH;
			}
			if (FAGMGGJEEDO.NNKOJLGMEJD != 0.0)
			{
				NNKOJLGMEJD = FAGMGGJEEDO.NNKOJLGMEJD;
			}
			if (FAGMGGJEEDO.LKLFMJGKLGK != 0.0)
			{
				LKLFMJGKLGK = FAGMGGJEEDO.LKLFMJGKLGK;
			}
			if (FAGMGGJEEDO.EECGHKANIJJ != 0.0)
			{
				EECGHKANIJJ = FAGMGGJEEDO.EECGHKANIJJ;
			}
			if (FAGMGGJEEDO.IFGCMNGMHJN != 0.0)
			{
				IFGCMNGMHJN = FAGMGGJEEDO.IFGCMNGMHJN;
			}
			if (FAGMGGJEEDO.NNEFNDLKFJD != 0.0)
			{
				NNEFNDLKFJD = FAGMGGJEEDO.NNEFNDLKFJD;
			}
			if (FAGMGGJEEDO.DPCNPHJMLFA != 0.0)
			{
				DPCNPHJMLFA = FAGMGGJEEDO.DPCNPHJMLFA;
			}
			if (FAGMGGJEEDO.PMPOCCHNMIA != 0.0)
			{
				PMPOCCHNMIA = FAGMGGJEEDO.PMPOCCHNMIA;
			}
			if (FAGMGGJEEDO.NEAHDCFIMOK != 0)
			{
				NEAHDCFIMOK = FAGMGGJEEDO.NEAHDCFIMOK;
			}
		}
	}

	[DebuggerNonUserCode]
	public DPGHOACPEBO()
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
		if (CCBCDAPNLNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCBCDAPNLNG);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (PHHDCPMAMHH != 0.0)
		{
			num += 9;
		}
		if (NNKOJLGMEJD != 0.0)
		{
			num += 9;
		}
		if (LKLFMJGKLGK != 0.0)
		{
			num += 9;
		}
		if (EECGHKANIJJ != 0.0)
		{
			num += 9;
		}
		if (IFGCMNGMHJN != 0.0)
		{
			num += 9;
		}
		if (NNEFNDLKFJD != 0.0)
		{
			num += 9;
		}
		if (DPCNPHJMLFA != 0.0)
		{
			num += 9;
		}
		if (PMPOCCHNMIA != 0.0)
		{
			num += 9;
		}
		if (NEAHDCFIMOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEAHDCFIMOK);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
