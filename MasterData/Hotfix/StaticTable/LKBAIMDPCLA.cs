using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKBAIMDPCLA : FNJFJGIKAEC, IMessage<LKBAIMDPCLA>, IMessage, IEquatable<LKBAIMDPCLA>, IDeepCloneable<LKBAIMDPCLA>
{
	private static readonly MessageParser<LKBAIMDPCLA> MMNJJHHIGGP = new MessageParser<LKBAIMDPCLA>(() => new LKBAIMDPCLA());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int OAGMJJIGLHF = 2;

	private int EMPOALIKOMG;

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int NHHODFNMDPI = 4;

	private int MOGOBOFNLAN;

	public const int LKNKEKPLOMI = 5;

	private int NKMJIPEMKEG;

	public const int OEBLAHGCOIK = 6;

	private static readonly FieldCodec<int> PBGDKEGGMCD = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> DLIJOKCGGOG = new RepeatedField<int>();

	public const int ILLALDAEEPM = 7;

	private int MCILIDPBKHI;

	public const int OOJANDEFGJF = 8;

	private string EOOGCKAFCJF = "";

	public const int AKFNNPNKHNP = 9;

	private int KIGGDFLPHOC;

	public const int GFKBBJKJLNE = 10;

	private static readonly FieldCodec<string> PIEGDOADBON = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> NEGEGJBCMIF = new RepeatedField<string>();

	public const int CPDKAGICMMI = 11;

	private bool LFENJLECKLK;

	public const int FPEBDCPDLBH = 12;

	private bool JLCMOGFJHNJ;

	public const int CALBDMPBPCF = 13;

	private static readonly FieldCodec<int> LBCAOEBDANE = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> NDNCLEMCIPP = new RepeatedField<int>();

	public const int ONDBDMNBJLM = 14;

	private static readonly FieldCodec<int> PFHLBPAOFLG = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> KJNLHPJOIAL = new RepeatedField<int>();

	public const int EOFBDDCNGMC = 15;

	private int NLADPBKOAJL;

	public const int IAOHNJNMNHE = 16;

	private string FEABEDNECNB = "";

	public const int JJLMDDNPIKG = 17;

	private int IGPBMCCLFOI;

	public const int DKKDGDAKICK = 18;

	private string GAEHMFPECLG = "";

	public const int GCDCNINHDLK = 19;

	private string NCCJBCAHCEL = "";

	public const int KFEGMMIIMPA = 20;

	private string OOCALHAAGOP = "";

	public const int HKDAIGKLFCA = 21;

	private string ELNMENADLPI = "";

	public const int MMBJFEEGKIB = 22;

	private string OAJLNKIDCHL = "";

	[DebuggerNonUserCode]
	public static MessageParser<LKBAIMDPCLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspBuffLayersReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int KDPKGABPBMP
	{
		get
		{
			return NKMJIPEMKEG;
		}
		set
		{
			NKMJIPEMKEG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GHNIPGEEMII => DLIJOKCGGOG;

	[DebuggerNonUserCode]
	public int MFNJDMDKFLP
	{
		get
		{
			return MCILIDPBKHI;
		}
		set
		{
			MCILIDPBKHI = value;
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
	public int CCECLLHLEBO
	{
		get
		{
			return KIGGDFLPHOC;
		}
		set
		{
			KIGGDFLPHOC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JLOMKLDEJEK => NEGEGJBCMIF;

	[DebuggerNonUserCode]
	public bool DMIGEIKIBNO
	{
		get
		{
			return LFENJLECKLK;
		}
		set
		{
			LFENJLECKLK = value;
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
	public RepeatedField<int> BKPBFAHEHOI => NDNCLEMCIPP;

	[DebuggerNonUserCode]
	public RepeatedField<int> GIJACPNFDLI => KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public int NAABFNGMJBN
	{
		get
		{
			return NLADPBKOAJL;
		}
		set
		{
			NLADPBKOAJL = value;
		}
	}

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
	public string JMLFEOIBMOF
	{
		get
		{
			return GAEHMFPECLG;
		}
		set
		{
			GAEHMFPECLG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BDBBDGIFGAD
	{
		get
		{
			return NCCJBCAHCEL;
		}
		set
		{
			NCCJBCAHCEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ECLNIKFIALJ
	{
		get
		{
			return OOCALHAAGOP;
		}
		set
		{
			OOCALHAAGOP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BJJKCGLLLEP
	{
		get
		{
			return ELNMENADLPI;
		}
		set
		{
			ELNMENADLPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GBBBKCMLHAG
	{
		get
		{
			return OAJLNKIDCHL;
		}
		set
		{
			OAJLNKIDCHL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public int MOELFJNGPDD => MCECGOJNAPA;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public int AKPDMDMOEBL => KNNLEEGHJAI;

	public int IHGMFHGJJCE => KDPKGABPBMP;

	public RepeatedField<int> FFKJGOCOIIE => GHNIPGEEMII;

	public int JKNJPNHNFMA => MFNJDMDKFLP;

	public string IICGPCLBPMP => HNJEMMDPLOI;

	public int HGPHMJOHICK => CCECLLHLEBO;

	public RepeatedField<string> JKPJPLAGDBH => JLOMKLDEJEK;

	public bool MPAHPNHLAOD => DMIGEIKIBNO;

	public bool GCMAEJGPGNP => DDLCEIHIBFF;

	public RepeatedField<int> LGAAHFEPEML => BKPBFAHEHOI;

	public RepeatedField<int> AOILIMPLLND => GIJACPNFDLI;

	public int KINBENHEMIM => NAABFNGMJBN;

	public string AFPLGHGFEIO => KFEDBNIBDNK;

	public int MGECHKNIMJO => BHJJHABHLIL;

	public string AEHDFDFNECA => JMLFEOIBMOF;

	public string KDEKPGGHBPH => BDBBDGIFGAD;

	public string HGGOILBKEMM => ECLNIKFIALJ;

	public string CKOIDAIMLAH => BJJKCGLLLEP;

	public string ECDCJCCBFPE => GBBBKCMLHAG;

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
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KNNLEEGHJAI = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KDPKGABPBMP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
			case 50u:
				DLIJOKCGGOG.AddEntriesFrom(NJLELAOLJLP, PBGDKEGGMCD);
				break;
			case 56u:
				MFNJDMDKFLP = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				HNJEMMDPLOI = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				CCECLLHLEBO = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
				NEGEGJBCMIF.AddEntriesFrom(NJLELAOLJLP, PIEGDOADBON);
				break;
			case 88u:
				DMIGEIKIBNO = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				DDLCEIHIBFF = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
			case 106u:
				NDNCLEMCIPP.AddEntriesFrom(NJLELAOLJLP, LBCAOEBDANE);
				break;
			case 112u:
			case 114u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, PFHLBPAOFLG);
				break;
			case 120u:
				NAABFNGMJBN = NJLELAOLJLP.ReadInt32();
				break;
			case 130u:
				KFEDBNIBDNK = NJLELAOLJLP.ReadString();
				break;
			case 136u:
				BHJJHABHLIL = NJLELAOLJLP.ReadInt32();
				break;
			case 146u:
				JMLFEOIBMOF = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				BDBBDGIFGAD = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				ECLNIKFIALJ = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				BJJKCGLLLEP = NJLELAOLJLP.ReadString();
				break;
			case 178u:
				GBBBKCMLHAG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LKBAIMDPCLA Clone()
	{
		return new LKBAIMDPCLA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKBAIMDPCLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.KNNLEEGHJAI != 0)
			{
				KNNLEEGHJAI = FAGMGGJEEDO.KNNLEEGHJAI;
			}
			if (FAGMGGJEEDO.KDPKGABPBMP != 0)
			{
				KDPKGABPBMP = FAGMGGJEEDO.KDPKGABPBMP;
			}
			DLIJOKCGGOG.Add(FAGMGGJEEDO.DLIJOKCGGOG);
			if (FAGMGGJEEDO.MFNJDMDKFLP != 0)
			{
				MFNJDMDKFLP = FAGMGGJEEDO.MFNJDMDKFLP;
			}
			if (FAGMGGJEEDO.HNJEMMDPLOI.Length != 0)
			{
				HNJEMMDPLOI = FAGMGGJEEDO.HNJEMMDPLOI;
			}
			if (FAGMGGJEEDO.CCECLLHLEBO != 0)
			{
				CCECLLHLEBO = FAGMGGJEEDO.CCECLLHLEBO;
			}
			NEGEGJBCMIF.Add(FAGMGGJEEDO.NEGEGJBCMIF);
			if (FAGMGGJEEDO.DMIGEIKIBNO)
			{
				DMIGEIKIBNO = FAGMGGJEEDO.DMIGEIKIBNO;
			}
			if (FAGMGGJEEDO.DDLCEIHIBFF)
			{
				DDLCEIHIBFF = FAGMGGJEEDO.DDLCEIHIBFF;
			}
			NDNCLEMCIPP.Add(FAGMGGJEEDO.NDNCLEMCIPP);
			KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
			if (FAGMGGJEEDO.NAABFNGMJBN != 0)
			{
				NAABFNGMJBN = FAGMGGJEEDO.NAABFNGMJBN;
			}
			if (FAGMGGJEEDO.KFEDBNIBDNK.Length != 0)
			{
				KFEDBNIBDNK = FAGMGGJEEDO.KFEDBNIBDNK;
			}
			if (FAGMGGJEEDO.BHJJHABHLIL != 0)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.JMLFEOIBMOF.Length != 0)
			{
				JMLFEOIBMOF = FAGMGGJEEDO.JMLFEOIBMOF;
			}
			if (FAGMGGJEEDO.BDBBDGIFGAD.Length != 0)
			{
				BDBBDGIFGAD = FAGMGGJEEDO.BDBBDGIFGAD;
			}
			if (FAGMGGJEEDO.ECLNIKFIALJ.Length != 0)
			{
				ECLNIKFIALJ = FAGMGGJEEDO.ECLNIKFIALJ;
			}
			if (FAGMGGJEEDO.BJJKCGLLLEP.Length != 0)
			{
				BJJKCGLLLEP = FAGMGGJEEDO.BJJKCGLLLEP;
			}
			if (FAGMGGJEEDO.GBBBKCMLHAG.Length != 0)
			{
				GBBBKCMLHAG = FAGMGGJEEDO.GBBBKCMLHAG;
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
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (KNNLEEGHJAI != 0)
		{
			num ^= KNNLEEGHJAI.GetHashCode();
		}
		if (KDPKGABPBMP != 0)
		{
			num ^= KDPKGABPBMP.GetHashCode();
		}
		num ^= DLIJOKCGGOG.GetHashCode();
		if (MFNJDMDKFLP != 0)
		{
			num ^= MFNJDMDKFLP.GetHashCode();
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			num ^= HNJEMMDPLOI.GetHashCode();
		}
		if (CCECLLHLEBO != 0)
		{
			num ^= CCECLLHLEBO.GetHashCode();
		}
		num ^= NEGEGJBCMIF.GetHashCode();
		if (DMIGEIKIBNO)
		{
			num ^= DMIGEIKIBNO.GetHashCode();
		}
		if (DDLCEIHIBFF)
		{
			num ^= DDLCEIHIBFF.GetHashCode();
		}
		num ^= NDNCLEMCIPP.GetHashCode();
		num ^= KJNLHPJOIAL.GetHashCode();
		if (NAABFNGMJBN != 0)
		{
			num ^= NAABFNGMJBN.GetHashCode();
		}
		if (KFEDBNIBDNK.Length != 0)
		{
			num ^= KFEDBNIBDNK.GetHashCode();
		}
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (JMLFEOIBMOF.Length != 0)
		{
			num ^= JMLFEOIBMOF.GetHashCode();
		}
		if (BDBBDGIFGAD.Length != 0)
		{
			num ^= BDBBDGIFGAD.GetHashCode();
		}
		if (ECLNIKFIALJ.Length != 0)
		{
			num ^= ECLNIKFIALJ.GetHashCode();
		}
		if (BJJKCGLLLEP.Length != 0)
		{
			num ^= BJJKCGLLLEP.GetHashCode();
		}
		if (GBBBKCMLHAG.Length != 0)
		{
			num ^= GBBBKCMLHAG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LKBAIMDPCLA FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (KNNLEEGHJAI != FAGMGGJEEDO.KNNLEEGHJAI)
		{
			return false;
		}
		if (KDPKGABPBMP != FAGMGGJEEDO.KDPKGABPBMP)
		{
			return false;
		}
		if (!DLIJOKCGGOG.Equals(FAGMGGJEEDO.DLIJOKCGGOG))
		{
			return false;
		}
		if (MFNJDMDKFLP != FAGMGGJEEDO.MFNJDMDKFLP)
		{
			return false;
		}
		if (HNJEMMDPLOI != FAGMGGJEEDO.HNJEMMDPLOI)
		{
			return false;
		}
		if (CCECLLHLEBO != FAGMGGJEEDO.CCECLLHLEBO)
		{
			return false;
		}
		if (!NEGEGJBCMIF.Equals(FAGMGGJEEDO.NEGEGJBCMIF))
		{
			return false;
		}
		if (DMIGEIKIBNO != FAGMGGJEEDO.DMIGEIKIBNO)
		{
			return false;
		}
		if (DDLCEIHIBFF != FAGMGGJEEDO.DDLCEIHIBFF)
		{
			return false;
		}
		if (!NDNCLEMCIPP.Equals(FAGMGGJEEDO.NDNCLEMCIPP))
		{
			return false;
		}
		if (!KJNLHPJOIAL.Equals(FAGMGGJEEDO.KJNLHPJOIAL))
		{
			return false;
		}
		if (NAABFNGMJBN != FAGMGGJEEDO.NAABFNGMJBN)
		{
			return false;
		}
		if (KFEDBNIBDNK != FAGMGGJEEDO.KFEDBNIBDNK)
		{
			return false;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (JMLFEOIBMOF != FAGMGGJEEDO.JMLFEOIBMOF)
		{
			return false;
		}
		if (BDBBDGIFGAD != FAGMGGJEEDO.BDBBDGIFGAD)
		{
			return false;
		}
		if (ECLNIKFIALJ != FAGMGGJEEDO.ECLNIKFIALJ)
		{
			return false;
		}
		if (BJJKCGLLLEP != FAGMGGJEEDO.BJJKCGLLLEP)
		{
			return false;
		}
		if (GBBBKCMLHAG != FAGMGGJEEDO.GBBBKCMLHAG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LKBAIMDPCLA(LKBAIMDPCLA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN;
		NKMJIPEMKEG = FAGMGGJEEDO.NKMJIPEMKEG;
		DLIJOKCGGOG = FAGMGGJEEDO.DLIJOKCGGOG.Clone();
		MCILIDPBKHI = FAGMGGJEEDO.MCILIDPBKHI;
		EOOGCKAFCJF = FAGMGGJEEDO.EOOGCKAFCJF;
		KIGGDFLPHOC = FAGMGGJEEDO.KIGGDFLPHOC;
		NEGEGJBCMIF = FAGMGGJEEDO.NEGEGJBCMIF.Clone();
		LFENJLECKLK = FAGMGGJEEDO.LFENJLECKLK;
		JLCMOGFJHNJ = FAGMGGJEEDO.JLCMOGFJHNJ;
		NDNCLEMCIPP = FAGMGGJEEDO.NDNCLEMCIPP.Clone();
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
		NLADPBKOAJL = FAGMGGJEEDO.NLADPBKOAJL;
		FEABEDNECNB = FAGMGGJEEDO.FEABEDNECNB;
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		GAEHMFPECLG = FAGMGGJEEDO.GAEHMFPECLG;
		NCCJBCAHCEL = FAGMGGJEEDO.NCCJBCAHCEL;
		OOCALHAAGOP = FAGMGGJEEDO.OOCALHAAGOP;
		ELNMENADLPI = FAGMGGJEEDO.ELNMENADLPI;
		OAJLNKIDCHL = FAGMGGJEEDO.OAJLNKIDCHL;
	}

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
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (KNNLEEGHJAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KNNLEEGHJAI);
		}
		if (KDPKGABPBMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KDPKGABPBMP);
		}
		DLIJOKCGGOG.WriteTo(PIDKCNDGKEF, PBGDKEGGMCD);
		if (MFNJDMDKFLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(MFNJDMDKFLP);
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HNJEMMDPLOI);
		}
		if (CCECLLHLEBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(CCECLLHLEBO);
		}
		NEGEGJBCMIF.WriteTo(PIDKCNDGKEF, PIEGDOADBON);
		if (DMIGEIKIBNO)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(DMIGEIKIBNO);
		}
		if (DDLCEIHIBFF)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(DDLCEIHIBFF);
		}
		NDNCLEMCIPP.WriteTo(PIDKCNDGKEF, LBCAOEBDANE);
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, PFHLBPAOFLG);
		if (NAABFNGMJBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(NAABFNGMJBN);
		}
		if (KFEDBNIBDNK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(KFEDBNIBDNK);
		}
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(BHJJHABHLIL);
		}
		if (JMLFEOIBMOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(JMLFEOIBMOF);
		}
		if (BDBBDGIFGAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(BDBBDGIFGAD);
		}
		if (ECLNIKFIALJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(ECLNIKFIALJ);
		}
		if (BJJKCGLLLEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(BJJKCGLLLEP);
		}
		if (GBBBKCMLHAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(GBBBKCMLHAG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LKBAIMDPCLA()
	{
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
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (KNNLEEGHJAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KNNLEEGHJAI);
		}
		if (KDPKGABPBMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KDPKGABPBMP);
		}
		num += DLIJOKCGGOG.CalculateSize(PBGDKEGGMCD);
		if (MFNJDMDKFLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MFNJDMDKFLP);
		}
		if (HNJEMMDPLOI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNJEMMDPLOI);
		}
		if (CCECLLHLEBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CCECLLHLEBO);
		}
		num += NEGEGJBCMIF.CalculateSize(PIEGDOADBON);
		if (DMIGEIKIBNO)
		{
			num += 2;
		}
		if (DDLCEIHIBFF)
		{
			num += 2;
		}
		num += NDNCLEMCIPP.CalculateSize(LBCAOEBDANE);
		num += KJNLHPJOIAL.CalculateSize(PFHLBPAOFLG);
		if (NAABFNGMJBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NAABFNGMJBN);
		}
		if (KFEDBNIBDNK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KFEDBNIBDNK);
		}
		if (BHJJHABHLIL != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BHJJHABHLIL);
		}
		if (JMLFEOIBMOF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JMLFEOIBMOF);
		}
		if (BDBBDGIFGAD.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BDBBDGIFGAD);
		}
		if (ECLNIKFIALJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ECLNIKFIALJ);
		}
		if (BJJKCGLLLEP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BJJKCGLLLEP);
		}
		if (GBBBKCMLHAG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GBBBKCMLHAG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKBAIMDPCLA);
	}
}
