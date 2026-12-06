using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGMEOKPHIPD : FNJFJGIKAEC, IMessage<KGMEOKPHIPD>, IMessage, IEquatable<KGMEOKPHIPD>, IDeepCloneable<KGMEOKPHIPD>
{
	private static readonly MessageParser<KGMEOKPHIPD> MMNJJHHIGGP = new MessageParser<KGMEOKPHIPD>(() => new KGMEOKPHIPD());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int OAGMJJIGLHF = 2;

	private int EMPOALIKOMG;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int NHHODFNMDPI = 4;

	private int MOGOBOFNLAN;

	public const int JKNKJDBGCHN = 5;

	private static readonly FieldCodec<int> DMNEKAMFLGA = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CNIAABIPPLO = new RepeatedField<int>();

	public const int OHDLDDKACKN = 6;

	private static readonly FieldCodec<int> ABKHCAMOHPO = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> OHEKKFEFIIN = new RepeatedField<int>();

	public const int JJLMDDNPIKG = 7;

	private int IGPBMCCLFOI;

	public const int JGBAAJDJIOI = 8;

	private string HEBEBFMDEHO = "";

	public const int OOJANDEFGJF = 9;

	private string EOOGCKAFCJF = "";

	public const int BIKBDEIAALM = 10;

	private int AIIDJHPHAAN;

	public const int GJGLEKILADO = 11;

	private string DNMIHBPDMMO = "";

	public const int FPEBDCPDLBH = 12;

	private bool JLCMOGFJHNJ;

	public const int CALBDMPBPCF = 13;

	private string NDNCLEMCIPP = "";

	public const int ONDBDMNBJLM = 14;

	private static readonly FieldCodec<int> PFHLBPAOFLG = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> KJNLHPJOIAL = new RepeatedField<int>();

	public const int IAOHNJNMNHE = 15;

	private string FEABEDNECNB = "";

	public const int HHBMKPECFJC = 16;

	private int CLLNMGDDACI;

	public const int JPNPOLJLIGJ = 17;

	private string GCJFHLGCJEP = "";

	[DebuggerNonUserCode]
	public static MessageParser<KGMEOKPHIPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessBuffLayersReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public int KNNLEEGHJAI
	{
		get
		{
			return MOGOBOFNLAN;
		}
		set
		{
			MOGOBOFNLAN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PDOLPJECFBP => CNIAABIPPLO;

	[DebuggerNonUserCode]
	public RepeatedField<int> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public int BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string OKGDADKEBFL
	{
		get
		{
			return HEBEBFMDEHO;
		}
		set
		{
			HEBEBFMDEHO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HNJEMMDPLOI
	{
		get
		{
			return EOOGCKAFCJF;
		}
		set
		{
			EOOGCKAFCJF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IFDDAEMKHCA
	{
		get
		{
			return AIIDJHPHAAN;
		}
		set
		{
			AIIDJHPHAAN = value;
		}
	}

	[DebuggerNonUserCode]
	public string DKPDFILCBPL
	{
		get
		{
			return DNMIHBPDMMO;
		}
		set
		{
			DNMIHBPDMMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DDLCEIHIBFF
	{
		get
		{
			return JLCMOGFJHNJ;
		}
		set
		{
			JLCMOGFJHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BKPBFAHEHOI
	{
		get
		{
			return NDNCLEMCIPP;
		}
		set
		{
			NDNCLEMCIPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GIJACPNFDLI => KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public string KFEDBNIBDNK
	{
		get
		{
			return FEABEDNECNB;
		}
		set
		{
			FEABEDNECNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int APNJGHJGDPP
	{
		get
		{
			return CLLNMGDDACI;
		}
		set
		{
			CLLNMGDDACI = value;
		}
	}

	[DebuggerNonUserCode]
	public string FLCGMDDPFOL
	{
		get
		{
			return GCJFHLGCJEP;
		}
		set
		{
			GCJFHLGCJEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public int MOELFJNGPDD => MCECGOJNAPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public int AKPDMDMOEBL => KNNLEEGHJAI;

	public RepeatedField<int> JOAGHNNAEOK => PDOLPJECFBP;

	public RepeatedField<int> PLDNADKNAIA => KMJFHKHIHJC;

	public int MGECHKNIMJO => BHJJHABHLIL;

	public string OHONBAIHFMB => OKGDADKEBFL;

	public string IICGPCLBPMP => HNJEMMDPLOI;

	public int JEHLKOILBPO => IFDDAEMKHCA;

	public string IKKFHMCIDIP => DKPDFILCBPL;

	public bool GCMAEJGPGNP => DDLCEIHIBFF;

	public string LGAAHFEPEML => BKPBFAHEHOI;

	public RepeatedField<int> AOILIMPLLND => GIJACPNFDLI;

	public string AFPLGHGFEIO => KFEDBNIBDNK;

	public int OHOKMCJHPDP => APNJGHJGDPP;

	public string NOBNKIMLHNG => FLCGMDDPFOL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MCECGOJNAPA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (KNNLEEGHJAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KNNLEEGHJAI);
		}
		CNIAABIPPLO.WriteTo(PIDKCNDGKEF, DMNEKAMFLGA);
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(BHJJHABHLIL);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(OKGDADKEBFL);
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HNJEMMDPLOI);
		}
		if (IFDDAEMKHCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(IFDDAEMKHCA);
		}
		if (DKPDFILCBPL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DKPDFILCBPL);
		}
		if (DDLCEIHIBFF)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(DDLCEIHIBFF);
		}
		if (BKPBFAHEHOI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(BKPBFAHEHOI);
		}
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, PFHLBPAOFLG);
		if (KFEDBNIBDNK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(KFEDBNIBDNK);
		}
		if (APNJGHJGDPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteInt32(APNJGHJGDPP);
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(FLCGMDDPFOL);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCECGOJNAPA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (KNNLEEGHJAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KNNLEEGHJAI);
		}
		num += CNIAABIPPLO.CalculateSize(DMNEKAMFLGA);
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		if (BHJJHABHLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BHJJHABHLIL);
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKGDADKEBFL);
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNJEMMDPLOI);
		}
		if (IFDDAEMKHCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IFDDAEMKHCA);
		}
		if (DKPDFILCBPL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DKPDFILCBPL);
		}
		if (DDLCEIHIBFF)
		{
			num += 2;
		}
		if (BKPBFAHEHOI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKPBFAHEHOI);
		}
		num += KJNLHPJOIAL.CalculateSize(PFHLBPAOFLG);
		if (KFEDBNIBDNK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFEDBNIBDNK);
		}
		if (APNJGHJGDPP != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(APNJGHJGDPP);
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FLCGMDDPFOL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGMEOKPHIPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.KNNLEEGHJAI != 0)
		{
			KNNLEEGHJAI = FAGMGGJEEDO.KNNLEEGHJAI;
		}
		CNIAABIPPLO.Add(FAGMGGJEEDO.CNIAABIPPLO);
		OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
		if (FAGMGGJEEDO.BHJJHABHLIL != 0)
		{
			BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
		}
		if (FAGMGGJEEDO.OKGDADKEBFL.Length != 0)
		{
			OKGDADKEBFL = FAGMGGJEEDO.OKGDADKEBFL;
		}
		if (FAGMGGJEEDO.HNJEMMDPLOI.Length != 0)
		{
			HNJEMMDPLOI = FAGMGGJEEDO.HNJEMMDPLOI;
		}
		if (FAGMGGJEEDO.IFDDAEMKHCA != 0)
		{
			IFDDAEMKHCA = FAGMGGJEEDO.IFDDAEMKHCA;
		}
		if (FAGMGGJEEDO.DKPDFILCBPL.Length != 0)
		{
			DKPDFILCBPL = FAGMGGJEEDO.DKPDFILCBPL;
		}
		if (FAGMGGJEEDO.DDLCEIHIBFF)
		{
			DDLCEIHIBFF = FAGMGGJEEDO.DDLCEIHIBFF;
		}
		if (FAGMGGJEEDO.BKPBFAHEHOI.Length != 0)
		{
			BKPBFAHEHOI = FAGMGGJEEDO.BKPBFAHEHOI;
		}
		KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
		if (FAGMGGJEEDO.KFEDBNIBDNK.Length != 0)
		{
			KFEDBNIBDNK = FAGMGGJEEDO.KFEDBNIBDNK;
		}
		if (FAGMGGJEEDO.APNJGHJGDPP != 0)
		{
			APNJGHJGDPP = FAGMGGJEEDO.APNJGHJGDPP;
		}
		if (FAGMGGJEEDO.FLCGMDDPFOL.Length != 0)
		{
			FLCGMDDPFOL = FAGMGGJEEDO.FLCGMDDPFOL;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 16u:
				MCECGOJNAPA = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				KNNLEEGHJAI = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
			case 42u:
				CNIAABIPPLO.AddEntriesFrom(NJLELAOLJLP, DMNEKAMFLGA);
				break;
			case 48u:
			case 50u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 56u:
				BHJJHABHLIL = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				OKGDADKEBFL = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				HNJEMMDPLOI = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				IFDDAEMKHCA = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				DKPDFILCBPL = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				DDLCEIHIBFF = NJLELAOLJLP.ReadBool();
				break;
			case 106u:
				BKPBFAHEHOI = NJLELAOLJLP.ReadString();
				break;
			case 112u:
			case 114u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, PFHLBPAOFLG);
				break;
			case 122u:
				KFEDBNIBDNK = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				APNJGHJGDPP = NJLELAOLJLP.ReadInt32();
				break;
			case 138u:
				FLCGMDDPFOL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGMEOKPHIPD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (KNNLEEGHJAI != 0)
		{
			num ^= KNNLEEGHJAI.GetHashCode();
		}
		num ^= CNIAABIPPLO.GetHashCode();
		num ^= OHEKKFEFIIN.GetHashCode();
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (OKGDADKEBFL.Length != 0)
		{
			num ^= OKGDADKEBFL.GetHashCode();
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			num ^= HNJEMMDPLOI.GetHashCode();
		}
		if (IFDDAEMKHCA != 0)
		{
			num ^= IFDDAEMKHCA.GetHashCode();
		}
		if (DKPDFILCBPL.Length != 0)
		{
			num ^= DKPDFILCBPL.GetHashCode();
		}
		if (DDLCEIHIBFF)
		{
			num ^= DDLCEIHIBFF.GetHashCode();
		}
		if (BKPBFAHEHOI.Length != 0)
		{
			num ^= BKPBFAHEHOI.GetHashCode();
		}
		num ^= KJNLHPJOIAL.GetHashCode();
		if (KFEDBNIBDNK.Length != 0)
		{
			num ^= KFEDBNIBDNK.GetHashCode();
		}
		if (APNJGHJGDPP != 0)
		{
			num ^= APNJGHJGDPP.GetHashCode();
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			num ^= FLCGMDDPFOL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KGMEOKPHIPD FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (KNNLEEGHJAI != FAGMGGJEEDO.KNNLEEGHJAI)
		{
			return false;
		}
		if (!CNIAABIPPLO.Equals(FAGMGGJEEDO.CNIAABIPPLO))
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (OKGDADKEBFL != FAGMGGJEEDO.OKGDADKEBFL)
		{
			return false;
		}
		if (HNJEMMDPLOI != FAGMGGJEEDO.HNJEMMDPLOI)
		{
			return false;
		}
		if (IFDDAEMKHCA != FAGMGGJEEDO.IFDDAEMKHCA)
		{
			return false;
		}
		if (DKPDFILCBPL != FAGMGGJEEDO.DKPDFILCBPL)
		{
			return false;
		}
		if (DDLCEIHIBFF != FAGMGGJEEDO.DDLCEIHIBFF)
		{
			return false;
		}
		if (BKPBFAHEHOI != FAGMGGJEEDO.BKPBFAHEHOI)
		{
			return false;
		}
		if (!KJNLHPJOIAL.Equals(FAGMGGJEEDO.KJNLHPJOIAL))
		{
			return false;
		}
		if (KFEDBNIBDNK != FAGMGGJEEDO.KFEDBNIBDNK)
		{
			return false;
		}
		if (APNJGHJGDPP != FAGMGGJEEDO.APNJGHJGDPP)
		{
			return false;
		}
		if (FLCGMDDPFOL != FAGMGGJEEDO.FLCGMDDPFOL)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KGMEOKPHIPD Clone()
	{
		return new KGMEOKPHIPD(this);
	}

	[DebuggerNonUserCode]
	public KGMEOKPHIPD(KGMEOKPHIPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN;
		CNIAABIPPLO = FAGMGGJEEDO.CNIAABIPPLO.Clone();
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO;
		EOOGCKAFCJF = FAGMGGJEEDO.EOOGCKAFCJF;
		AIIDJHPHAAN = FAGMGGJEEDO.AIIDJHPHAAN;
		DNMIHBPDMMO = FAGMGGJEEDO.DNMIHBPDMMO;
		JLCMOGFJHNJ = FAGMGGJEEDO.JLCMOGFJHNJ;
		NDNCLEMCIPP = FAGMGGJEEDO.NDNCLEMCIPP;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
		FEABEDNECNB = FAGMGGJEEDO.FEABEDNECNB;
		CLLNMGDDACI = FAGMGGJEEDO.CLLNMGDDACI;
		GCJFHLGCJEP = FAGMGGJEEDO.GCJFHLGCJEP;
	}

	[DebuggerNonUserCode]
	public KGMEOKPHIPD()
	{
	}
}
