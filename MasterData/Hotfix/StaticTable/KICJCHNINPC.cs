using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KICJCHNINPC : FNJFJGIKAEC, IMessage<KICJCHNINPC>, IMessage, IEquatable<KICJCHNINPC>, IDeepCloneable<KICJCHNINPC>
{
	private static readonly MessageParser<KICJCHNINPC> MMNJJHHIGGP = new MessageParser<KICJCHNINPC>(() => new KICJCHNINPC());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int OJNDPJGIAGH = 3;

	private string BIBNCFILIKI = "";

	public const int JNEFNKFJJDM = 4;

	private bool GOGEEKCJKIM;

	public const int JGEKCOIFGLL = 5;

	private double CJNHIHMPCGK;

	public const int KKACNFHIHPL = 6;

	private bool MNBDGLPBOME;

	public const int FCFNCPIBCGF = 7;

	private double ECBJCAHEKCJ;

	public const int BNIFAEAKOFP = 8;

	private int GMODCMCGHKD;

	public const int IMLPMMCLPNI = 9;

	private static readonly FieldCodec<double> OFKCIKDJDIC = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> PPBIJJBPPED = new RepeatedField<double>();

	public const int JGBAAJDJIOI = 10;

	private static readonly FieldCodec<int> GOFGDKGDMNP = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> HEBEBFMDEHO = new RepeatedField<int>();

	public const int NGCPHLEFNMM = 11;

	private static readonly FieldCodec<int> OGDGFBGFAFG = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> GNEONJCKKKK = new RepeatedField<int>();

	public const int AFDLJKJACPF = 12;

	private static readonly FieldCodec<int> PBPPEPAPFCC = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> ENKHHFMNEDH = new RepeatedField<int>();

	public const int BADNGIEGDIN = 13;

	private static readonly FieldCodec<int> HIAOFLHHCCE = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> PDPIOLAMDLD = new RepeatedField<int>();

	public const int JLADHCGLJHE = 14;

	private static readonly FieldCodec<int> PABPCHMFNBF = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> CHMFPCOPFHH = new RepeatedField<int>();

	public const int CEEOFHFENAA = 15;

	private int POMJDLOGLLM;

	[DebuggerNonUserCode]
	public static MessageParser<KICJCHNINPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspCalculateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string MFOJLLIMNIN
	{
		get
		{
			return BIBNCFILIKI;
		}
		set
		{
			BIBNCFILIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool AEEHNMDDMAF
	{
		get
		{
			return GOGEEKCJKIM;
		}
		set
		{
			GOGEEKCJKIM = value;
		}
	}

	[DebuggerNonUserCode]
	public double ENMCPOMCPOP
	{
		get
		{
			return CJNHIHMPCGK;
		}
		set
		{
			CJNHIHMPCGK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IIHFJJGGDJJ
	{
		get
		{
			return MNBDGLPBOME;
		}
		set
		{
			MNBDGLPBOME = value;
		}
	}

	[DebuggerNonUserCode]
	public double LLPOPEKHFDJ
	{
		get
		{
			return ECBJCAHEKCJ;
		}
		set
		{
			ECBJCAHEKCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OOAFEPJDHCB
	{
		get
		{
			return GMODCMCGHKD;
		}
		set
		{
			GMODCMCGHKD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NBEHIHANDDJ => PPBIJJBPPED;

	[DebuggerNonUserCode]
	public RepeatedField<int> OKGDADKEBFL => HEBEBFMDEHO;

	[DebuggerNonUserCode]
	public RepeatedField<int> KMJELPJKBLC => GNEONJCKKKK;

	[DebuggerNonUserCode]
	public RepeatedField<int> JECALPKCGAH => ENKHHFMNEDH;

	[DebuggerNonUserCode]
	public RepeatedField<int> GEAGHPNHHOL => PDPIOLAMDLD;

	[DebuggerNonUserCode]
	public RepeatedField<int> OJAKCAPLHAF => CHMFPCOPFHH;

	[DebuggerNonUserCode]
	public int BPGBGHNBPBI
	{
		get
		{
			return POMJDLOGLLM;
		}
		set
		{
			POMJDLOGLLM = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string AJKMGHMPGPO => MFOJLLIMNIN;

	public bool APKIHEOGPJE => AEEHNMDDMAF;

	public double OEEGGGNNHGA => ENMCPOMCPOP;

	public bool PPFEBDKLGBM => IIHFJJGGDJJ;

	public double MINCGNKJJMO => LLPOPEKHFDJ;

	public int LOAGCJJNOJA => OOAFEPJDHCB;

	public RepeatedField<double> FHEFNCPJNPP => NBEHIHANDDJ;

	public RepeatedField<int> OHONBAIHFMB => OKGDADKEBFL;

	public RepeatedField<int> CNHHMDMLPNE => KMJELPJKBLC;

	public RepeatedField<int> OCHPJOOGPJG => JECALPKCGAH;

	public RepeatedField<int> JCMFHAEFOGI => GEAGHPNHHOL;

	public RepeatedField<int> KJJNNBEPGIA => OJAKCAPLHAF;

	public int FAGMGGJEEDO => BPGBGHNBPBI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KICJCHNINPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.MFOJLLIMNIN.Length != 0)
			{
				MFOJLLIMNIN = FAGMGGJEEDO.MFOJLLIMNIN;
			}
			if (FAGMGGJEEDO.AEEHNMDDMAF)
			{
				AEEHNMDDMAF = FAGMGGJEEDO.AEEHNMDDMAF;
			}
			if (FAGMGGJEEDO.ENMCPOMCPOP != 0.0)
			{
				ENMCPOMCPOP = FAGMGGJEEDO.ENMCPOMCPOP;
			}
			if (FAGMGGJEEDO.IIHFJJGGDJJ)
			{
				IIHFJJGGDJJ = FAGMGGJEEDO.IIHFJJGGDJJ;
			}
			if (FAGMGGJEEDO.LLPOPEKHFDJ != 0.0)
			{
				LLPOPEKHFDJ = FAGMGGJEEDO.LLPOPEKHFDJ;
			}
			if (FAGMGGJEEDO.OOAFEPJDHCB != 0)
			{
				OOAFEPJDHCB = FAGMGGJEEDO.OOAFEPJDHCB;
			}
			PPBIJJBPPED.Add(FAGMGGJEEDO.PPBIJJBPPED);
			HEBEBFMDEHO.Add(FAGMGGJEEDO.HEBEBFMDEHO);
			GNEONJCKKKK.Add(FAGMGGJEEDO.GNEONJCKKKK);
			ENKHHFMNEDH.Add(FAGMGGJEEDO.ENKHHFMNEDH);
			PDPIOLAMDLD.Add(FAGMGGJEEDO.PDPIOLAMDLD);
			CHMFPCOPFHH.Add(FAGMGGJEEDO.CHMFPCOPFHH);
			if (FAGMGGJEEDO.BPGBGHNBPBI != 0)
			{
				BPGBGHNBPBI = FAGMGGJEEDO.BPGBGHNBPBI;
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
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num ^= MFOJLLIMNIN.GetHashCode();
		}
		if (AEEHNMDDMAF)
		{
			num ^= AEEHNMDDMAF.GetHashCode();
		}
		if (ENMCPOMCPOP != 0.0)
		{
			num ^= ENMCPOMCPOP.GetHashCode();
		}
		if (IIHFJJGGDJJ)
		{
			num ^= IIHFJJGGDJJ.GetHashCode();
		}
		if (LLPOPEKHFDJ != 0.0)
		{
			num ^= LLPOPEKHFDJ.GetHashCode();
		}
		if (OOAFEPJDHCB != 0)
		{
			num ^= OOAFEPJDHCB.GetHashCode();
		}
		num ^= PPBIJJBPPED.GetHashCode();
		num ^= HEBEBFMDEHO.GetHashCode();
		num ^= GNEONJCKKKK.GetHashCode();
		num ^= ENKHHFMNEDH.GetHashCode();
		num ^= PDPIOLAMDLD.GetHashCode();
		num ^= CHMFPCOPFHH.GetHashCode();
		if (BPGBGHNBPBI != 0)
		{
			num ^= BPGBGHNBPBI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KICJCHNINPC);
	}

	[DebuggerNonUserCode]
	public KICJCHNINPC Clone()
	{
		return new KICJCHNINPC(this);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFOJLLIMNIN);
		}
		if (AEEHNMDDMAF)
		{
			num += 2;
		}
		if (ENMCPOMCPOP != 0.0)
		{
			num += 9;
		}
		if (IIHFJJGGDJJ)
		{
			num += 2;
		}
		if (LLPOPEKHFDJ != 0.0)
		{
			num += 9;
		}
		if (OOAFEPJDHCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOAFEPJDHCB);
		}
		num += PPBIJJBPPED.CalculateSize(OFKCIKDJDIC);
		num += HEBEBFMDEHO.CalculateSize(GOFGDKGDMNP);
		num += GNEONJCKKKK.CalculateSize(OGDGFBGFAFG);
		num += ENKHHFMNEDH.CalculateSize(PBPPEPAPFCC);
		num += PDPIOLAMDLD.CalculateSize(HIAOFLHHCCE);
		num += CHMFPCOPFHH.CalculateSize(PABPCHMFNBF);
		if (BPGBGHNBPBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPGBGHNBPBI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				MFOJLLIMNIN = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				AEEHNMDDMAF = NJLELAOLJLP.ReadBool();
				break;
			case 41u:
				ENMCPOMCPOP = NJLELAOLJLP.ReadDouble();
				break;
			case 48u:
				IIHFJJGGDJJ = NJLELAOLJLP.ReadBool();
				break;
			case 57u:
				LLPOPEKHFDJ = NJLELAOLJLP.ReadDouble();
				break;
			case 64u:
				OOAFEPJDHCB = NJLELAOLJLP.ReadInt32();
				break;
			case 73u:
			case 74u:
				PPBIJJBPPED.AddEntriesFrom(NJLELAOLJLP, OFKCIKDJDIC);
				break;
			case 80u:
			case 82u:
				HEBEBFMDEHO.AddEntriesFrom(NJLELAOLJLP, GOFGDKGDMNP);
				break;
			case 88u:
			case 90u:
				GNEONJCKKKK.AddEntriesFrom(NJLELAOLJLP, OGDGFBGFAFG);
				break;
			case 96u:
			case 98u:
				ENKHHFMNEDH.AddEntriesFrom(NJLELAOLJLP, PBPPEPAPFCC);
				break;
			case 104u:
			case 106u:
				PDPIOLAMDLD.AddEntriesFrom(NJLELAOLJLP, HIAOFLHHCCE);
				break;
			case 112u:
			case 114u:
				CHMFPCOPFHH.AddEntriesFrom(NJLELAOLJLP, PABPCHMFNBF);
				break;
			case 120u:
				BPGBGHNBPBI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MFOJLLIMNIN);
		}
		if (AEEHNMDDMAF)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AEEHNMDDMAF);
		}
		if (ENMCPOMCPOP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(ENMCPOMCPOP);
		}
		if (IIHFJJGGDJJ)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(IIHFJJGGDJJ);
		}
		if (LLPOPEKHFDJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(LLPOPEKHFDJ);
		}
		if (OOAFEPJDHCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(OOAFEPJDHCB);
		}
		PPBIJJBPPED.WriteTo(PIDKCNDGKEF, OFKCIKDJDIC);
		HEBEBFMDEHO.WriteTo(PIDKCNDGKEF, GOFGDKGDMNP);
		GNEONJCKKKK.WriteTo(PIDKCNDGKEF, OGDGFBGFAFG);
		ENKHHFMNEDH.WriteTo(PIDKCNDGKEF, PBPPEPAPFCC);
		PDPIOLAMDLD.WriteTo(PIDKCNDGKEF, HIAOFLHHCCE);
		CHMFPCOPFHH.WriteTo(PIDKCNDGKEF, PABPCHMFNBF);
		if (BPGBGHNBPBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(BPGBGHNBPBI);
		}
	}

	[DebuggerNonUserCode]
	public KICJCHNINPC()
	{
	}

	[DebuggerNonUserCode]
	public KICJCHNINPC(KICJCHNINPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		BIBNCFILIKI = FAGMGGJEEDO.BIBNCFILIKI;
		GOGEEKCJKIM = FAGMGGJEEDO.GOGEEKCJKIM;
		CJNHIHMPCGK = FAGMGGJEEDO.CJNHIHMPCGK;
		MNBDGLPBOME = FAGMGGJEEDO.MNBDGLPBOME;
		ECBJCAHEKCJ = FAGMGGJEEDO.ECBJCAHEKCJ;
		GMODCMCGHKD = FAGMGGJEEDO.GMODCMCGHKD;
		PPBIJJBPPED = FAGMGGJEEDO.PPBIJJBPPED.Clone();
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO.Clone();
		GNEONJCKKKK = FAGMGGJEEDO.GNEONJCKKKK.Clone();
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH.Clone();
		PDPIOLAMDLD = FAGMGGJEEDO.PDPIOLAMDLD.Clone();
		CHMFPCOPFHH = FAGMGGJEEDO.CHMFPCOPFHH.Clone();
		POMJDLOGLLM = FAGMGGJEEDO.POMJDLOGLLM;
	}

	[DebuggerNonUserCode]
	public bool Equals(KICJCHNINPC FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (MFOJLLIMNIN != FAGMGGJEEDO.MFOJLLIMNIN)
		{
			return false;
		}
		if (AEEHNMDDMAF != FAGMGGJEEDO.AEEHNMDDMAF)
		{
			return false;
		}
		if (ENMCPOMCPOP != FAGMGGJEEDO.ENMCPOMCPOP)
		{
			return false;
		}
		if (IIHFJJGGDJJ != FAGMGGJEEDO.IIHFJJGGDJJ)
		{
			return false;
		}
		if (LLPOPEKHFDJ != FAGMGGJEEDO.LLPOPEKHFDJ)
		{
			return false;
		}
		if (OOAFEPJDHCB != FAGMGGJEEDO.OOAFEPJDHCB)
		{
			return false;
		}
		if (!PPBIJJBPPED.Equals(FAGMGGJEEDO.PPBIJJBPPED))
		{
			return false;
		}
		if (!HEBEBFMDEHO.Equals(FAGMGGJEEDO.HEBEBFMDEHO))
		{
			return false;
		}
		if (!GNEONJCKKKK.Equals(FAGMGGJEEDO.GNEONJCKKKK))
		{
			return false;
		}
		if (!ENKHHFMNEDH.Equals(FAGMGGJEEDO.ENKHHFMNEDH))
		{
			return false;
		}
		if (!PDPIOLAMDLD.Equals(FAGMGGJEEDO.PDPIOLAMDLD))
		{
			return false;
		}
		if (!CHMFPCOPFHH.Equals(FAGMGGJEEDO.CHMFPCOPFHH))
		{
			return false;
		}
		if (BPGBGHNBPBI != FAGMGGJEEDO.BPGBGHNBPBI)
		{
			return false;
		}
		return true;
	}
}
