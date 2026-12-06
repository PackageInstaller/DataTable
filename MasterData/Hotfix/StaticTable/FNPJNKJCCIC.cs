using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNPJNKJCCIC : FNJFJGIKAEC, IMessage<FNPJNKJCCIC>, IMessage, IEquatable<FNPJNKJCCIC>, IDeepCloneable<FNPJNKJCCIC>
{
	private static readonly MessageParser<FNPJNKJCCIC> MMNJJHHIGGP = new MessageParser<FNPJNKJCCIC>(() => new FNPJNKJCCIC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int JDLDKLKNKOC = 3;

	private uint JHKDLEKAJKO;

	public const int PMDAAPLHDFG = 4;

	private string ODPIMEKBMPB = "";

	public const int JAILFHFEKEO = 5;

	private string PCKEKJMGDOJ = "";

	public const int CJLACIIIDCD = 6;

	private string IEJHEILNMPK = "";

	public const int BFNNBCEAKKN = 7;

	private string MPPLNAMJNOG = "";

	public const int MFEIMPBPFDG = 8;

	private uint DANNGMOMDMH;

	public const int ENKEAJJFBOI = 9;

	private string LMEHGECIPPP = "";

	public const int OINIJKCCAOC = 10;

	private uint HGGBCBMHKGE;

	public const int CDHAHFHMKMJ = 11;

	private string KAEDFKPDEKH = "";

	public const int AAFLMJLEHCK = 12;

	private static readonly FieldCodec<uint> NDIGHFDHNOB = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> OPNNHCGJNBJ = new RepeatedField<uint>();

	public const int KKMIFCNAHEK = 13;

	private string KBCDADAOALN = "";

	public const int DPKBJGLGBBE = 14;

	private static readonly FieldCodec<double> NFHANNPJNAO = FieldCodec.ForDouble(114u);

	private readonly RepeatedField<double> GGMLMMFIAJD = new RepeatedField<double>();

	public const int PHNENLELBGP = 15;

	private static readonly FieldCodec<uint> NNDFHLPECON = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> IGIMPBBGAPC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FNPJNKJCCIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeClothesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CCOJLPCHDJC
	{
		get
		{
			return JHKDLEKAJKO;
		}
		set
		{
			JHKDLEKAJKO = value;
		}
	}

	[DebuggerNonUserCode]
	public string BKIIPAIGADG
	{
		get
		{
			return ODPIMEKBMPB;
		}
		set
		{
			ODPIMEKBMPB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FAHHDBLNOBM
	{
		get
		{
			return PCKEKJMGDOJ;
		}
		set
		{
			PCKEKJMGDOJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NIENPICBAHG
	{
		get
		{
			return IEJHEILNMPK;
		}
		set
		{
			IEJHEILNMPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GLPNEBOOPKP
	{
		get
		{
			return MPPLNAMJNOG;
		}
		set
		{
			MPPLNAMJNOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BHHGAOODPKH
	{
		get
		{
			return HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
		}
	}

	[DebuggerNonUserCode]
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DPDJOFEMJFE => OPNNHCGJNBJ;

	[DebuggerNonUserCode]
	public string GBIECFBLGON
	{
		get
		{
			return KBCDADAOALN;
		}
		set
		{
			KBCDADAOALN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> FPHBLBOMIPJ => GGMLMMFIAJD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHMOHKJFIAL => IGIMPBBGAPC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	public string NNMMEPDOHAB => BKIIPAIGADG;

	public string GNNNDOEBKNB => FAHHDBLNOBM;

	public string FBOFPJOHAPP => NIENPICBAHG;

	public string BBMNEBPFMPL => GLPNEBOOPKP;

	public uint HOLIGFLIEDK => CGGDBKDMMPF;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public uint EKKHGACDHMG => BHHGAOODPKH;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public RepeatedField<uint> MEEEPLDGHBJ => DPDJOFEMJFE;

	public string ODAOOAPPEPN => GBIECFBLGON;

	public RepeatedField<double> DFJECEHFKNF => FPHBLBOMIPJ;

	public RepeatedField<uint> KJKLMMMNADA => CHMOHKJFIAL;

	[DebuggerNonUserCode]
	public FNPJNKJCCIC Clone()
	{
		return new FNPJNKJCCIC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CCOJLPCHDJC != 0)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		if (BKIIPAIGADG.Length != 0)
		{
			num ^= BKIIPAIGADG.GetHashCode();
		}
		if (FAHHDBLNOBM.Length != 0)
		{
			num ^= FAHHDBLNOBM.GetHashCode();
		}
		if (NIENPICBAHG.Length != 0)
		{
			num ^= NIENPICBAHG.GetHashCode();
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num ^= GLPNEBOOPKP.GetHashCode();
		}
		if (CGGDBKDMMPF != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BHHGAOODPKH != 0)
		{
			num ^= BHHGAOODPKH.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		num ^= OPNNHCGJNBJ.GetHashCode();
		if (GBIECFBLGON.Length != 0)
		{
			num ^= GBIECFBLGON.GetHashCode();
		}
		num ^= GGMLMMFIAJD.GetHashCode();
		return num ^ IGIMPBBGAPC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CCOJLPCHDJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOJLPCHDJC);
		}
		if (BKIIPAIGADG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKIIPAIGADG);
		}
		if (FAHHDBLNOBM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FAHHDBLNOBM);
		}
		if (NIENPICBAHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NIENPICBAHG);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLPNEBOOPKP);
		}
		if (CGGDBKDMMPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGGDBKDMMPF);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (BHHGAOODPKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHGAOODPKH);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		num += OPNNHCGJNBJ.CalculateSize(NDIGHFDHNOB);
		if (GBIECFBLGON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBIECFBLGON);
		}
		num += GGMLMMFIAJD.CalculateSize(NFHANNPJNAO);
		return num + IGIMPBBGAPC.CalculateSize(NNDFHLPECON);
	}

	[DebuggerNonUserCode]
	public bool Equals(FNPJNKJCCIC FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
		{
			return false;
		}
		if (BKIIPAIGADG != FAGMGGJEEDO.BKIIPAIGADG)
		{
			return false;
		}
		if (FAHHDBLNOBM != FAGMGGJEEDO.FAHHDBLNOBM)
		{
			return false;
		}
		if (NIENPICBAHG != FAGMGGJEEDO.NIENPICBAHG)
		{
			return false;
		}
		if (GLPNEBOOPKP != FAGMGGJEEDO.GLPNEBOOPKP)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (BHHGAOODPKH != FAGMGGJEEDO.BHHGAOODPKH)
		{
			return false;
		}
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (!OPNNHCGJNBJ.Equals(FAGMGGJEEDO.OPNNHCGJNBJ))
		{
			return false;
		}
		if (GBIECFBLGON != FAGMGGJEEDO.GBIECFBLGON)
		{
			return false;
		}
		if (!GGMLMMFIAJD.Equals(FAGMGGJEEDO.GGMLMMFIAJD))
		{
			return false;
		}
		if (!IGIMPBBGAPC.Equals(FAGMGGJEEDO.IGIMPBBGAPC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CCOJLPCHDJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CCOJLPCHDJC);
		}
		if (BKIIPAIGADG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BKIIPAIGADG);
		}
		if (FAHHDBLNOBM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FAHHDBLNOBM);
		}
		if (NIENPICBAHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NIENPICBAHG);
		}
		if (GLPNEBOOPKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GLPNEBOOPKP);
		}
		if (CGGDBKDMMPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CGGDBKDMMPF);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (BHHGAOODPKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BHHGAOODPKH);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		OPNNHCGJNBJ.WriteTo(PIDKCNDGKEF, NDIGHFDHNOB);
		if (GBIECFBLGON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(GBIECFBLGON);
		}
		GGMLMMFIAJD.WriteTo(PIDKCNDGKEF, NFHANNPJNAO);
		IGIMPBBGAPC.WriteTo(PIDKCNDGKEF, NNDFHLPECON);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BKIIPAIGADG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FAHHDBLNOBM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NIENPICBAHG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				GLPNEBOOPKP = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				BHHGAOODPKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				OPNNHCGJNBJ.AddEntriesFrom(NJLELAOLJLP, NDIGHFDHNOB);
				break;
			case 106u:
				GBIECFBLGON = NJLELAOLJLP.ReadString();
				break;
			case 113u:
			case 114u:
				GGMLMMFIAJD.AddEntriesFrom(NJLELAOLJLP, NFHANNPJNAO);
				break;
			case 120u:
			case 122u:
				IGIMPBBGAPC.AddEntriesFrom(NJLELAOLJLP, NNDFHLPECON);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNPJNKJCCIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CCOJLPCHDJC != 0)
			{
				CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
			}
			if (FAGMGGJEEDO.BKIIPAIGADG.Length != 0)
			{
				BKIIPAIGADG = FAGMGGJEEDO.BKIIPAIGADG;
			}
			if (FAGMGGJEEDO.FAHHDBLNOBM.Length != 0)
			{
				FAHHDBLNOBM = FAGMGGJEEDO.FAHHDBLNOBM;
			}
			if (FAGMGGJEEDO.NIENPICBAHG.Length != 0)
			{
				NIENPICBAHG = FAGMGGJEEDO.NIENPICBAHG;
			}
			if (FAGMGGJEEDO.GLPNEBOOPKP.Length != 0)
			{
				GLPNEBOOPKP = FAGMGGJEEDO.GLPNEBOOPKP;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.BHHGAOODPKH != 0)
			{
				BHHGAOODPKH = FAGMGGJEEDO.BHHGAOODPKH;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			OPNNHCGJNBJ.Add(FAGMGGJEEDO.OPNNHCGJNBJ);
			if (FAGMGGJEEDO.GBIECFBLGON.Length != 0)
			{
				GBIECFBLGON = FAGMGGJEEDO.GBIECFBLGON;
			}
			GGMLMMFIAJD.Add(FAGMGGJEEDO.GGMLMMFIAJD);
			IGIMPBBGAPC.Add(FAGMGGJEEDO.IGIMPBBGAPC);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNPJNKJCCIC);
	}

	[DebuggerNonUserCode]
	public FNPJNKJCCIC()
	{
	}

	[DebuggerNonUserCode]
	public FNPJNKJCCIC(FNPJNKJCCIC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		ODPIMEKBMPB = FAGMGGJEEDO.ODPIMEKBMPB;
		PCKEKJMGDOJ = FAGMGGJEEDO.PCKEKJMGDOJ;
		IEJHEILNMPK = FAGMGGJEEDO.IEJHEILNMPK;
		MPPLNAMJNOG = FAGMGGJEEDO.MPPLNAMJNOG;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		HGGBCBMHKGE = FAGMGGJEEDO.HGGBCBMHKGE;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		OPNNHCGJNBJ = FAGMGGJEEDO.OPNNHCGJNBJ.Clone();
		KBCDADAOALN = FAGMGGJEEDO.KBCDADAOALN;
		GGMLMMFIAJD = FAGMGGJEEDO.GGMLMMFIAJD.Clone();
		IGIMPBBGAPC = FAGMGGJEEDO.IGIMPBBGAPC.Clone();
	}
}
