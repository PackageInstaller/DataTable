using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNFCELPEEBJ : FNJFJGIKAEC, IMessage<NNFCELPEEBJ>, IMessage, IEquatable<NNFCELPEEBJ>, IDeepCloneable<NNFCELPEEBJ>
{
	private static readonly MessageParser<NNFCELPEEBJ> MMNJJHHIGGP = new MessageParser<NNFCELPEEBJ>(() => new NNFCELPEEBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int LKBDIFEDJGH = 4;

	private static readonly FieldCodec<string> ONGKMGDABFM = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> HLLGNAOLJHN = new RepeatedField<string>();

	public const int BPLPNAIIPJL = 5;

	private static readonly FieldCodec<string> IEJHGHHOOMJ = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> BLIMOEJOJGN = new RepeatedField<string>();

	public const int OCCKDENGBFJ = 6;

	private static readonly FieldCodec<uint> NAMFIOGPEHE = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KNINCNNGGLL = new RepeatedField<uint>();

	public const int PMDAAPLHDFG = 7;

	private static readonly FieldCodec<uint> FMFOGAEFJJN = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> ODPIMEKBMPB = new RepeatedField<uint>();

	public const int ANJGPGDMOIM = 8;

	private static readonly FieldCodec<uint> KDGJCJBEPJC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> IBKHPJIIGID = new RepeatedField<uint>();

	public const int GPAAICNOLMJ = 9;

	private uint ODNFPNCOBPA;

	public const int LAMNCKMPBNN = 10;

	private uint FKJFEMJKOPK;

	public const int OMIEPGBOHGC = 11;

	private double MCGPONIAIMG;

	public const int INOIHMEOHDK = 12;

	private double APGKACJDNFI;

	public const int CKGCGCNNGGF = 13;

	private double CEMGLAOGIFO;

	public const int GMPPBFGHFAG = 14;

	private double JIIONJJJKBD;

	public const int BGJHCOKDEIC = 15;

	private double COJHAKPFIML;

	public const int OMEGHHJCHBL = 16;

	private double BJOOJBOGLNK;

	public const int AMNNNLDANJO = 17;

	private double HELOJANFOFM;

	public const int EMFNHAAPCAI = 18;

	private double AOEFHGJOBPN;

	public const int IBDANEAIKPI = 19;

	private double JFCMEMECAFO;

	public const int DOPOCNEFFOI = 20;

	private double HMFKOABJLON;

	public const int PGIGLGJGHED = 21;

	private double CDMNHLBCDLO;

	[DebuggerNonUserCode]
	public static MessageParser<NNFCELPEEBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormCharacterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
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
	public RepeatedField<string> KFODGMDADGO => HLLGNAOLJHN;

	[DebuggerNonUserCode]
	public RepeatedField<string> AKEOFMDIKGP => BLIMOEJOJGN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BDMJIKFEPGI => KNINCNNGGLL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BKIIPAIGADG => ODPIMEKBMPB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KHOBGFLGKOO => IBKHPJIIGID;

	[DebuggerNonUserCode]
	public uint NHADBJBNGHE
	{
		get
		{
			return ODNFPNCOBPA;
		}
		set
		{
			ODNFPNCOBPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPLKFOLOLFB
	{
		get
		{
			return FKJFEMJKOPK;
		}
		set
		{
			FKJFEMJKOPK = value;
		}
	}

	[DebuggerNonUserCode]
	public double ABADCHGBCIG
	{
		get
		{
			return MCGPONIAIMG;
		}
		set
		{
			MCGPONIAIMG = value;
		}
	}

	[DebuggerNonUserCode]
	public double PJHHCDFGAAC
	{
		get
		{
			return APGKACJDNFI;
		}
		set
		{
			APGKACJDNFI = value;
		}
	}

	[DebuggerNonUserCode]
	public double EOHNLAPGKLL
	{
		get
		{
			return CEMGLAOGIFO;
		}
		set
		{
			CEMGLAOGIFO = value;
		}
	}

	[DebuggerNonUserCode]
	public double NPPAAKJHJIJ
	{
		get
		{
			return JIIONJJJKBD;
		}
		set
		{
			JIIONJJJKBD = value;
		}
	}

	[DebuggerNonUserCode]
	public double NHAEFBCMDKH
	{
		get
		{
			return COJHAKPFIML;
		}
		set
		{
			COJHAKPFIML = value;
		}
	}

	[DebuggerNonUserCode]
	public double MEJPEGIFFMI
	{
		get
		{
			return BJOOJBOGLNK;
		}
		set
		{
			BJOOJBOGLNK = value;
		}
	}

	[DebuggerNonUserCode]
	public double ICFBENCDALN
	{
		get
		{
			return HELOJANFOFM;
		}
		set
		{
			HELOJANFOFM = value;
		}
	}

	[DebuggerNonUserCode]
	public double FFKAANAOCFA
	{
		get
		{
			return AOEFHGJOBPN;
		}
		set
		{
			AOEFHGJOBPN = value;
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
	public double LGIHEJKLFPI
	{
		get
		{
			return CDMNHLBCDLO;
		}
		set
		{
			CDMNHLBCDLO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<string> JLDPLAKMPJN => KFODGMDADGO;

	public RepeatedField<string> BKHCMHHDCOO => AKEOFMDIKGP;

	public RepeatedField<uint> IDBCAKBKFMN => BDMJIKFEPGI;

	public RepeatedField<uint> NNMMEPDOHAB => BKIIPAIGADG;

	public RepeatedField<uint> CEGLEPDPKCO => KHOBGFLGKOO;

	public uint HGCGKCIBPFE => NHADBJBNGHE;

	public uint EHABGCDGIHH => IPLKFOLOLFB;

	public double GGFDHFPCJFO => ABADCHGBCIG;

	public double JIEHCFMLDDO => PJHHCDFGAAC;

	public double MAKGKKOFPDF => EOHNLAPGKLL;

	public double GIHPBIJMJJG => NPPAAKJHJIJ;

	public double KABCNHLEEKB => NHAEFBCMDKH;

	public double KCOHNGHBLEK => MEJPEGIFFMI;

	public double AILNDOPMBKF => ICFBENCDALN;

	public double DAKGNEKHONF => FFKAANAOCFA;

	public double GMLNMKJCLGK => JENMMJFKBCO;

	public double OMBHGLCCMJH => HKBNHODHPNN;

	public double CCEPLKKJNDA => LGIHEJKLFPI;

	[DebuggerNonUserCode]
	public bool Equals(NNFCELPEEBJ FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!HLLGNAOLJHN.Equals(FAGMGGJEEDO.HLLGNAOLJHN))
		{
			return false;
		}
		if (!BLIMOEJOJGN.Equals(FAGMGGJEEDO.BLIMOEJOJGN))
		{
			return false;
		}
		if (!KNINCNNGGLL.Equals(FAGMGGJEEDO.KNINCNNGGLL))
		{
			return false;
		}
		if (!ODPIMEKBMPB.Equals(FAGMGGJEEDO.ODPIMEKBMPB))
		{
			return false;
		}
		if (!IBKHPJIIGID.Equals(FAGMGGJEEDO.IBKHPJIIGID))
		{
			return false;
		}
		if (NHADBJBNGHE != FAGMGGJEEDO.NHADBJBNGHE)
		{
			return false;
		}
		if (IPLKFOLOLFB != FAGMGGJEEDO.IPLKFOLOLFB)
		{
			return false;
		}
		if (ABADCHGBCIG != FAGMGGJEEDO.ABADCHGBCIG)
		{
			return false;
		}
		if (PJHHCDFGAAC != FAGMGGJEEDO.PJHHCDFGAAC)
		{
			return false;
		}
		if (EOHNLAPGKLL != FAGMGGJEEDO.EOHNLAPGKLL)
		{
			return false;
		}
		if (NPPAAKJHJIJ != FAGMGGJEEDO.NPPAAKJHJIJ)
		{
			return false;
		}
		if (NHAEFBCMDKH != FAGMGGJEEDO.NHAEFBCMDKH)
		{
			return false;
		}
		if (MEJPEGIFFMI != FAGMGGJEEDO.MEJPEGIFFMI)
		{
			return false;
		}
		if (ICFBENCDALN != FAGMGGJEEDO.ICFBENCDALN)
		{
			return false;
		}
		if (FFKAANAOCFA != FAGMGGJEEDO.FFKAANAOCFA)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (HKBNHODHPNN != FAGMGGJEEDO.HKBNHODHPNN)
		{
			return false;
		}
		if (LGIHEJKLFPI != FAGMGGJEEDO.LGIHEJKLFPI)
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
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= HLLGNAOLJHN.GetHashCode();
		num ^= BLIMOEJOJGN.GetHashCode();
		num ^= KNINCNNGGLL.GetHashCode();
		num ^= ODPIMEKBMPB.GetHashCode();
		num ^= IBKHPJIIGID.GetHashCode();
		if (NHADBJBNGHE != 0)
		{
			num ^= NHADBJBNGHE.GetHashCode();
		}
		if (IPLKFOLOLFB != 0)
		{
			num ^= IPLKFOLOLFB.GetHashCode();
		}
		if (ABADCHGBCIG != 0.0)
		{
			num ^= ABADCHGBCIG.GetHashCode();
		}
		if (PJHHCDFGAAC != 0.0)
		{
			num ^= PJHHCDFGAAC.GetHashCode();
		}
		if (EOHNLAPGKLL != 0.0)
		{
			num ^= EOHNLAPGKLL.GetHashCode();
		}
		if (NPPAAKJHJIJ != 0.0)
		{
			num ^= NPPAAKJHJIJ.GetHashCode();
		}
		if (NHAEFBCMDKH != 0.0)
		{
			num ^= NHAEFBCMDKH.GetHashCode();
		}
		if (MEJPEGIFFMI != 0.0)
		{
			num ^= MEJPEGIFFMI.GetHashCode();
		}
		if (ICFBENCDALN != 0.0)
		{
			num ^= ICFBENCDALN.GetHashCode();
		}
		if (FFKAANAOCFA != 0.0)
		{
			num ^= FFKAANAOCFA.GetHashCode();
		}
		if (JENMMJFKBCO != 0.0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (HKBNHODHPNN != 0.0)
		{
			num ^= HKBNHODHPNN.GetHashCode();
		}
		if (LGIHEJKLFPI != 0.0)
		{
			num ^= LGIHEJKLFPI.GetHashCode();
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
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		HLLGNAOLJHN.WriteTo(PIDKCNDGKEF, ONGKMGDABFM);
		BLIMOEJOJGN.WriteTo(PIDKCNDGKEF, IEJHGHHOOMJ);
		KNINCNNGGLL.WriteTo(PIDKCNDGKEF, NAMFIOGPEHE);
		ODPIMEKBMPB.WriteTo(PIDKCNDGKEF, FMFOGAEFJJN);
		IBKHPJIIGID.WriteTo(PIDKCNDGKEF, KDGJCJBEPJC);
		if (NHADBJBNGHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NHADBJBNGHE);
		}
		if (IPLKFOLOLFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IPLKFOLOLFB);
		}
		if (ABADCHGBCIG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(ABADCHGBCIG);
		}
		if (PJHHCDFGAAC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(PJHHCDFGAAC);
		}
		if (EOHNLAPGKLL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(105);
			PIDKCNDGKEF.WriteDouble(EOHNLAPGKLL);
		}
		if (NPPAAKJHJIJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(113);
			PIDKCNDGKEF.WriteDouble(NPPAAKJHJIJ);
		}
		if (NHAEFBCMDKH != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(121);
			PIDKCNDGKEF.WriteDouble(NHAEFBCMDKH);
		}
		if (MEJPEGIFFMI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(129, 1);
			PIDKCNDGKEF.WriteDouble(MEJPEGIFFMI);
		}
		if (ICFBENCDALN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(137, 1);
			PIDKCNDGKEF.WriteDouble(ICFBENCDALN);
		}
		if (FFKAANAOCFA != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(145, 1);
			PIDKCNDGKEF.WriteDouble(FFKAANAOCFA);
		}
		if (JENMMJFKBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(153, 1);
			PIDKCNDGKEF.WriteDouble(JENMMJFKBCO);
		}
		if (HKBNHODHPNN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(161, 1);
			PIDKCNDGKEF.WriteDouble(HKBNHODHPNN);
		}
		if (LGIHEJKLFPI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(169, 1);
			PIDKCNDGKEF.WriteDouble(LGIHEJKLFPI);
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HLLGNAOLJHN.AddEntriesFrom(NJLELAOLJLP, ONGKMGDABFM);
				break;
			case 42u:
				BLIMOEJOJGN.AddEntriesFrom(NJLELAOLJLP, IEJHGHHOOMJ);
				break;
			case 48u:
			case 50u:
				KNINCNNGGLL.AddEntriesFrom(NJLELAOLJLP, NAMFIOGPEHE);
				break;
			case 56u:
			case 58u:
				ODPIMEKBMPB.AddEntriesFrom(NJLELAOLJLP, FMFOGAEFJJN);
				break;
			case 64u:
			case 66u:
				IBKHPJIIGID.AddEntriesFrom(NJLELAOLJLP, KDGJCJBEPJC);
				break;
			case 72u:
				NHADBJBNGHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IPLKFOLOLFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 89u:
				ABADCHGBCIG = NJLELAOLJLP.ReadDouble();
				break;
			case 97u:
				PJHHCDFGAAC = NJLELAOLJLP.ReadDouble();
				break;
			case 105u:
				EOHNLAPGKLL = NJLELAOLJLP.ReadDouble();
				break;
			case 113u:
				NPPAAKJHJIJ = NJLELAOLJLP.ReadDouble();
				break;
			case 121u:
				NHAEFBCMDKH = NJLELAOLJLP.ReadDouble();
				break;
			case 129u:
				MEJPEGIFFMI = NJLELAOLJLP.ReadDouble();
				break;
			case 137u:
				ICFBENCDALN = NJLELAOLJLP.ReadDouble();
				break;
			case 145u:
				FFKAANAOCFA = NJLELAOLJLP.ReadDouble();
				break;
			case 153u:
				JENMMJFKBCO = NJLELAOLJLP.ReadDouble();
				break;
			case 161u:
				HKBNHODHPNN = NJLELAOLJLP.ReadDouble();
				break;
			case 169u:
				LGIHEJKLFPI = NJLELAOLJLP.ReadDouble();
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
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += HLLGNAOLJHN.CalculateSize(ONGKMGDABFM);
		num += BLIMOEJOJGN.CalculateSize(IEJHGHHOOMJ);
		num += KNINCNNGGLL.CalculateSize(NAMFIOGPEHE);
		num += ODPIMEKBMPB.CalculateSize(FMFOGAEFJJN);
		num += IBKHPJIIGID.CalculateSize(KDGJCJBEPJC);
		if (NHADBJBNGHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHADBJBNGHE);
		}
		if (IPLKFOLOLFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPLKFOLOLFB);
		}
		if (ABADCHGBCIG != 0.0)
		{
			num += 9;
		}
		if (PJHHCDFGAAC != 0.0)
		{
			num += 9;
		}
		if (EOHNLAPGKLL != 0.0)
		{
			num += 9;
		}
		if (NPPAAKJHJIJ != 0.0)
		{
			num += 9;
		}
		if (NHAEFBCMDKH != 0.0)
		{
			num += 9;
		}
		if (MEJPEGIFFMI != 0.0)
		{
			num += 10;
		}
		if (ICFBENCDALN != 0.0)
		{
			num += 10;
		}
		if (FFKAANAOCFA != 0.0)
		{
			num += 10;
		}
		if (JENMMJFKBCO != 0.0)
		{
			num += 10;
		}
		if (HKBNHODHPNN != 0.0)
		{
			num += 10;
		}
		if (LGIHEJKLFPI != 0.0)
		{
			num += 10;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NNFCELPEEBJ(NNFCELPEEBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		HLLGNAOLJHN = FAGMGGJEEDO.HLLGNAOLJHN.Clone();
		BLIMOEJOJGN = FAGMGGJEEDO.BLIMOEJOJGN.Clone();
		KNINCNNGGLL = FAGMGGJEEDO.KNINCNNGGLL.Clone();
		ODPIMEKBMPB = FAGMGGJEEDO.ODPIMEKBMPB.Clone();
		IBKHPJIIGID = FAGMGGJEEDO.IBKHPJIIGID.Clone();
		ODNFPNCOBPA = FAGMGGJEEDO.ODNFPNCOBPA;
		FKJFEMJKOPK = FAGMGGJEEDO.FKJFEMJKOPK;
		MCGPONIAIMG = FAGMGGJEEDO.MCGPONIAIMG;
		APGKACJDNFI = FAGMGGJEEDO.APGKACJDNFI;
		CEMGLAOGIFO = FAGMGGJEEDO.CEMGLAOGIFO;
		JIIONJJJKBD = FAGMGGJEEDO.JIIONJJJKBD;
		COJHAKPFIML = FAGMGGJEEDO.COJHAKPFIML;
		BJOOJBOGLNK = FAGMGGJEEDO.BJOOJBOGLNK;
		HELOJANFOFM = FAGMGGJEEDO.HELOJANFOFM;
		AOEFHGJOBPN = FAGMGGJEEDO.AOEFHGJOBPN;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		HMFKOABJLON = FAGMGGJEEDO.HMFKOABJLON;
		CDMNHLBCDLO = FAGMGGJEEDO.CDMNHLBCDLO;
	}

	[DebuggerNonUserCode]
	public NNFCELPEEBJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NNFCELPEEBJ Clone()
	{
		return new NNFCELPEEBJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNFCELPEEBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			HLLGNAOLJHN.Add(FAGMGGJEEDO.HLLGNAOLJHN);
			BLIMOEJOJGN.Add(FAGMGGJEEDO.BLIMOEJOJGN);
			KNINCNNGGLL.Add(FAGMGGJEEDO.KNINCNNGGLL);
			ODPIMEKBMPB.Add(FAGMGGJEEDO.ODPIMEKBMPB);
			IBKHPJIIGID.Add(FAGMGGJEEDO.IBKHPJIIGID);
			if (FAGMGGJEEDO.NHADBJBNGHE != 0)
			{
				NHADBJBNGHE = FAGMGGJEEDO.NHADBJBNGHE;
			}
			if (FAGMGGJEEDO.IPLKFOLOLFB != 0)
			{
				IPLKFOLOLFB = FAGMGGJEEDO.IPLKFOLOLFB;
			}
			if (FAGMGGJEEDO.ABADCHGBCIG != 0.0)
			{
				ABADCHGBCIG = FAGMGGJEEDO.ABADCHGBCIG;
			}
			if (FAGMGGJEEDO.PJHHCDFGAAC != 0.0)
			{
				PJHHCDFGAAC = FAGMGGJEEDO.PJHHCDFGAAC;
			}
			if (FAGMGGJEEDO.EOHNLAPGKLL != 0.0)
			{
				EOHNLAPGKLL = FAGMGGJEEDO.EOHNLAPGKLL;
			}
			if (FAGMGGJEEDO.NPPAAKJHJIJ != 0.0)
			{
				NPPAAKJHJIJ = FAGMGGJEEDO.NPPAAKJHJIJ;
			}
			if (FAGMGGJEEDO.NHAEFBCMDKH != 0.0)
			{
				NHAEFBCMDKH = FAGMGGJEEDO.NHAEFBCMDKH;
			}
			if (FAGMGGJEEDO.MEJPEGIFFMI != 0.0)
			{
				MEJPEGIFFMI = FAGMGGJEEDO.MEJPEGIFFMI;
			}
			if (FAGMGGJEEDO.ICFBENCDALN != 0.0)
			{
				ICFBENCDALN = FAGMGGJEEDO.ICFBENCDALN;
			}
			if (FAGMGGJEEDO.FFKAANAOCFA != 0.0)
			{
				FFKAANAOCFA = FAGMGGJEEDO.FFKAANAOCFA;
			}
			if (FAGMGGJEEDO.JENMMJFKBCO != 0.0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.HKBNHODHPNN != 0.0)
			{
				HKBNHODHPNN = FAGMGGJEEDO.HKBNHODHPNN;
			}
			if (FAGMGGJEEDO.LGIHEJKLFPI != 0.0)
			{
				LGIHEJKLFPI = FAGMGGJEEDO.LGIHEJKLFPI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNFCELPEEBJ);
	}
}
