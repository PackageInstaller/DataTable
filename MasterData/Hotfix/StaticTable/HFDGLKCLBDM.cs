using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFDGLKCLBDM : FNJFJGIKAEC, IMessage<HFDGLKCLBDM>, IMessage, IEquatable<HFDGLKCLBDM>, IDeepCloneable<HFDGLKCLBDM>
{
	private static readonly MessageParser<HFDGLKCLBDM> MMNJJHHIGGP = new MessageParser<HFDGLKCLBDM>(() => new HFDGLKCLBDM());

	public const int OGLAIJFCCMC = 1;

	private uint DKPKAHOMFFC;

	public const int BMBJMKADNCP = 2;

	private uint FNCGAALIBCJ;

	public const int JKNGEFMMEKE = 3;

	private uint JMMGCBKOIMJ;

	public const int FAFGMOHLFHJ = 4;

	private static readonly MapField<uint, uint>.Codec EJOIACMKJCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OGICNBJGEJK = new MapField<uint, uint>();

	public const int MFEPFFEJDIK = 5;

	private static readonly MapField<uint, uint>.Codec FDJOCMPFCEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> IILNIDPAONB = new MapField<uint, uint>();

	public const int KJDFIGMLJAD = 6;

	private static readonly MapField<uint, uint>.Codec ACPDCLJFEAK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LKEEGJDMIOJ = new MapField<uint, uint>();

	public const int PGLIBBMMKJN = 7;

	private static readonly FieldCodec<uint> AGEIJELKGBB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OHMCJCFPMGF = new RepeatedField<uint>();

	public const int IAOFLLPJAMF = 8;

	private uint HDIDJGAKPKE;

	public const int INHJDOPPKOB = 9;

	private uint FKAEOECEOGA;

	public const int PFKOAJOBEFA = 10;

	private uint CLBLCAINLEE;

	public const int KGIHMOLLCNE = 11;

	private static readonly MapField<uint, uint>.Codec HINCLJOJAFJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> ONDHIHFJABL = new MapField<uint, uint>();

	public const int DHHAMKFBHKK = 12;

	private uint CCCLGEICKHN;

	public const int ADCDEIPGOFK = 13;

	private static readonly MapField<uint, uint>.Codec HNHMGGNLLPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> JBHJJHGFIOP = new MapField<uint, uint>();

	public const int HLDILEKCGFA = 14;

	private uint CKLAPBJFGDO;

	public const int PNOCIIHCFNH = 15;

	private uint DLBEEGMHMLN;

	public const int IIFHBCDBAGJ = 16;

	private static readonly FieldCodec<string> CGFLBKIBEDJ = FieldCodec.ForString(130u);

	private readonly RepeatedField<string> DHPBHAIKEMB = new RepeatedField<string>();

	public const int NFMHJADACJO = 17;

	private static readonly FieldCodec<string> ICONKIHDAAO = FieldCodec.ForString(138u);

	private readonly RepeatedField<string> NMIAEDBLAEN = new RepeatedField<string>();

	public const int KBLEOHHBNNK = 18;

	private uint ILBODFMGKNL;

	public const int LAEKFOKHFLP = 19;

	private JPKBLHJDOAI EDAEKFJPMAH;

	public const int BAKNFKLNJEI = 20;

	private JPKBLHJDOAI JMIGJCDAHLI;

	public const int FNIKGLJBINM = 21;

	private uint ANNPOJIIKJM;

	public const int LDEFFPKEJPF = 22;

	private JPKBLHJDOAI HHHDJJEHJAA;

	public const int MHGOGLFFFHN = 23;

	private string PJOHLPGCAHE = "";

	public const int DHGAKHKIHGK = 24;

	private string IEKAIONPPFH = "";

	public const int NKHAEENHLIL = 25;

	private static readonly MapField<uint, uint>.Codec NIDALKNAFCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 202u);

	private readonly MapField<uint, uint> OPOIPPDNAAI = new MapField<uint, uint>();

	public const int MOAOEECEBAI = 26;

	private static readonly FieldCodec<uint> EAJNIDHFGPM = FieldCodec.ForUInt32(210u);

	private readonly RepeatedField<uint> KGAPHPGNAFJ = new RepeatedField<uint>();

	public const int PPDJODLLDLN = 27;

	private static readonly FieldCodec<uint> NFICDNOEIBH = FieldCodec.ForUInt32(218u);

	private readonly RepeatedField<uint> CHFPNKOKJOM = new RepeatedField<uint>();

	public const int DGPJEOKKLML = 28;

	private bool DOJBPDOHAKF;

	public const int PMIHJNPHKFP = 29;

	private uint PCFDPENPLPO;

	public const int CBNDBPPKEMP = 30;

	private uint IFBHHBDLCLG;

	[DebuggerNonUserCode]
	public static MessageParser<HFDGLKCLBDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzActivityQuestReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPHNGCBCCGF
	{
		get
		{
			return FNCGAALIBCJ;
		}
		set
		{
			FNCGAALIBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDABJGLPGHP
	{
		get
		{
			return JMMGCBKOIMJ;
		}
		set
		{
			JMMGCBKOIMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NEEGBCONOLO => OGICNBJGEJK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> KIFJDIMMMIA => IILNIDPAONB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEHGMPEGIGK => LKEEGJDMIOJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KIGHPHBHGGK => OHMCJCFPMGF;

	[DebuggerNonUserCode]
	public uint JMNACLGKKMM
	{
		get
		{
			return HDIDJGAKPKE;
		}
		set
		{
			HDIDJGAKPKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJKBPPEICOO
	{
		get
		{
			return FKAEOECEOGA;
		}
		set
		{
			FKAEOECEOGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONFNMGJKICG
	{
		get
		{
			return CLBLCAINLEE;
		}
		set
		{
			CLBLCAINLEE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HAOKAKLLOOP => ONDHIHFJABL;

	[DebuggerNonUserCode]
	public uint DADEBLGAHLN
	{
		get
		{
			return CCCLGEICKHN;
		}
		set
		{
			CCCLGEICKHN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EDGMBFKBMFN => JBHJJHGFIOP;

	[DebuggerNonUserCode]
	public uint HBHBBMFHHKF
	{
		get
		{
			return CKLAPBJFGDO;
		}
		set
		{
			CKLAPBJFGDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFJMLFNJJIF
	{
		get
		{
			return DLBEEGMHMLN;
		}
		set
		{
			DLBEEGMHMLN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> NHMNAJNEKON => DHPBHAIKEMB;

	[DebuggerNonUserCode]
	public RepeatedField<string> KOMHGPPJCFN => NMIAEDBLAEN;

	[DebuggerNonUserCode]
	public uint MDPMOCLIFMJ
	{
		get
		{
			return ILBODFMGKNL;
		}
		set
		{
			ILBODFMGKNL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HAIIPDPCCKP
	{
		get
		{
			return EDAEKFJPMAH;
		}
		set
		{
			EDAEKFJPMAH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FPOOBNFFAHG
	{
		get
		{
			return JMIGJCDAHLI;
		}
		set
		{
			JMIGJCDAHLI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJFAPBMNDPB
	{
		get
		{
			return ANNPOJIIKJM;
		}
		set
		{
			ANNPOJIIKJM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PNFAMLODCCC
	{
		get
		{
			return HHHDJJEHJAA;
		}
		set
		{
			HHHDJJEHJAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string AJOAAFGFKFO
	{
		get
		{
			return PJOHLPGCAHE;
		}
		set
		{
			PJOHLPGCAHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AELBDFPPOJN
	{
		get
		{
			return IEKAIONPPFH;
		}
		set
		{
			IEKAIONPPFH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FDCLACJBJDE => OPOIPPDNAAI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HNGGKAIPMCA => KGAPHPGNAFJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KHKCNDBKBKL => CHFPNKOKJOM;

	[DebuggerNonUserCode]
	public bool KAKBEGOAHMI
	{
		get
		{
			return DOJBPDOHAKF;
		}
		set
		{
			DOJBPDOHAKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MICAMLHDIDA
	{
		get
		{
			return PCFDPENPLPO;
		}
		set
		{
			PCFDPENPLPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KAHGOFHJFLE
	{
		get
		{
			return IFBHHBDLCLG;
		}
		set
		{
			IFBHHBDLCLG = value;
		}
	}

	public uint JBCIIOFOBAC => BJJDGJBHGNC;

	public uint EPCMIGONPDI => OPHNGCBCCGF;

	public uint DHCEEHJFLIE => DDABJGLPGHP;

	public MapField<uint, uint> MDJHILNNELL => NEEGBCONOLO;

	public MapField<uint, uint> HKACCLHHLGP => KIFJDIMMMIA;

	public MapField<uint, uint> EBCBACLDIMF => GEHGMPEGIGK;

	public RepeatedField<uint> NPAMBJOHHGM => KIGHPHBHGGK;

	public uint OEKCBFBBABG => JMNACLGKKMM;

	public uint BLOPDHKHBJI => LJKBPPEICOO;

	public uint JFDKJNOIIAE => ONFNMGJKICG;

	public MapField<uint, uint> CHCEKKALECG => HAOKAKLLOOP;

	public uint OLDJBOELFOL => DADEBLGAHLN;

	public MapField<uint, uint> BMKDJGIBHEL => EDGMBFKBMFN;

	public uint GMEGHKLNOLH => HBHBBMFHHKF;

	public uint NAFGBCMLMKL => JFJMLFNJJIF;

	public RepeatedField<string> KJPIMPBNGOE => NHMNAJNEKON;

	public RepeatedField<string> NGKCDCLLKAL => KOMHGPPJCFN;

	public uint PJAMBKHFEFN => MDPMOCLIFMJ;

	public JPKBLHJDOAI JPILNODLIPB => HAIIPDPCCKP;

	public JPKBLHJDOAI MJGFNLNAMIA => FPOOBNFFAHG;

	public uint OAPGFKHAMJG => LJFAPBMNDPB;

	public JPKBLHJDOAI LPGGDAGEACI => PNFAMLODCCC;

	public string NLKDPOIHLDO => AJOAAFGFKFO;

	public string AIBOPHLGNCP => AELBDFPPOJN;

	public MapField<uint, uint> OHCAABFLBFJ => FDCLACJBJDE;

	public RepeatedField<uint> PNDIKPCJCOL => HNGGKAIPMCA;

	public RepeatedField<uint> LBFLHFMNINC => KHKCNDBKBKL;

	public bool ENAIKFILJPD => KAKBEGOAHMI;

	public uint GBBPCMABDFA => MICAMLHDIDA;

	public uint PCOAONPJDBM => KAHGOFHJFLE;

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
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OPHNGCBCCGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DDABJGLPGHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				OGICNBJGEJK.AddEntriesFrom(NJLELAOLJLP, EJOIACMKJCL);
				break;
			case 42u:
				IILNIDPAONB.AddEntriesFrom(NJLELAOLJLP, FDJOCMPFCEL);
				break;
			case 50u:
				LKEEGJDMIOJ.AddEntriesFrom(NJLELAOLJLP, ACPDCLJFEAK);
				break;
			case 56u:
			case 58u:
				OHMCJCFPMGF.AddEntriesFrom(NJLELAOLJLP, AGEIJELKGBB);
				break;
			case 64u:
				JMNACLGKKMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LJKBPPEICOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ONFNMGJKICG = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				ONDHIHFJABL.AddEntriesFrom(NJLELAOLJLP, HINCLJOJAFJ);
				break;
			case 96u:
				DADEBLGAHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				JBHJJHGFIOP.AddEntriesFrom(NJLELAOLJLP, HNHMGGNLLPD);
				break;
			case 112u:
				HBHBBMFHHKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				JFJMLFNJJIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				DHPBHAIKEMB.AddEntriesFrom(NJLELAOLJLP, CGFLBKIBEDJ);
				break;
			case 138u:
				NMIAEDBLAEN.AddEntriesFrom(NJLELAOLJLP, ICONKIHDAAO);
				break;
			case 144u:
				MDPMOCLIFMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				if (EDAEKFJPMAH == null)
				{
					EDAEKFJPMAH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EDAEKFJPMAH);
				break;
			case 162u:
				if (JMIGJCDAHLI == null)
				{
					JMIGJCDAHLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMIGJCDAHLI);
				break;
			case 168u:
				LJFAPBMNDPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 178u:
				if (HHHDJJEHJAA == null)
				{
					HHHDJJEHJAA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HHHDJJEHJAA);
				break;
			case 186u:
				AJOAAFGFKFO = NJLELAOLJLP.ReadString();
				break;
			case 194u:
				AELBDFPPOJN = NJLELAOLJLP.ReadString();
				break;
			case 202u:
				OPOIPPDNAAI.AddEntriesFrom(NJLELAOLJLP, NIDALKNAFCE);
				break;
			case 208u:
			case 210u:
				KGAPHPGNAFJ.AddEntriesFrom(NJLELAOLJLP, EAJNIDHFGPM);
				break;
			case 216u:
			case 218u:
				CHFPNKOKJOM.AddEntriesFrom(NJLELAOLJLP, NFICDNOEIBH);
				break;
			case 224u:
				KAKBEGOAHMI = NJLELAOLJLP.ReadBool();
				break;
			case 232u:
				MICAMLHDIDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				KAHGOFHJFLE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HFDGLKCLBDM Clone()
	{
		return new HFDGLKCLBDM(this);
	}

	[DebuggerNonUserCode]
	public HFDGLKCLBDM(HFDGLKCLBDM FAGMGGJEEDO)
		: this()
	{
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		FNCGAALIBCJ = FAGMGGJEEDO.FNCGAALIBCJ;
		JMMGCBKOIMJ = FAGMGGJEEDO.JMMGCBKOIMJ;
		OGICNBJGEJK = FAGMGGJEEDO.OGICNBJGEJK.Clone();
		IILNIDPAONB = FAGMGGJEEDO.IILNIDPAONB.Clone();
		LKEEGJDMIOJ = FAGMGGJEEDO.LKEEGJDMIOJ.Clone();
		OHMCJCFPMGF = FAGMGGJEEDO.OHMCJCFPMGF.Clone();
		HDIDJGAKPKE = FAGMGGJEEDO.HDIDJGAKPKE;
		FKAEOECEOGA = FAGMGGJEEDO.FKAEOECEOGA;
		CLBLCAINLEE = FAGMGGJEEDO.CLBLCAINLEE;
		ONDHIHFJABL = FAGMGGJEEDO.ONDHIHFJABL.Clone();
		CCCLGEICKHN = FAGMGGJEEDO.CCCLGEICKHN;
		JBHJJHGFIOP = FAGMGGJEEDO.JBHJJHGFIOP.Clone();
		CKLAPBJFGDO = FAGMGGJEEDO.CKLAPBJFGDO;
		DLBEEGMHMLN = FAGMGGJEEDO.DLBEEGMHMLN;
		DHPBHAIKEMB = FAGMGGJEEDO.DHPBHAIKEMB.Clone();
		NMIAEDBLAEN = FAGMGGJEEDO.NMIAEDBLAEN.Clone();
		ILBODFMGKNL = FAGMGGJEEDO.ILBODFMGKNL;
		HAIIPDPCCKP = ((FAGMGGJEEDO.EDAEKFJPMAH != null) ? FAGMGGJEEDO.HAIIPDPCCKP.Clone() : null);
		FPOOBNFFAHG = ((FAGMGGJEEDO.JMIGJCDAHLI != null) ? FAGMGGJEEDO.FPOOBNFFAHG.Clone() : null);
		ANNPOJIIKJM = FAGMGGJEEDO.ANNPOJIIKJM;
		PNFAMLODCCC = ((FAGMGGJEEDO.HHHDJJEHJAA != null) ? FAGMGGJEEDO.PNFAMLODCCC.Clone() : null);
		PJOHLPGCAHE = FAGMGGJEEDO.PJOHLPGCAHE;
		IEKAIONPPFH = FAGMGGJEEDO.IEKAIONPPFH;
		OPOIPPDNAAI = FAGMGGJEEDO.OPOIPPDNAAI.Clone();
		KGAPHPGNAFJ = FAGMGGJEEDO.KGAPHPGNAFJ.Clone();
		CHFPNKOKJOM = FAGMGGJEEDO.CHFPNKOKJOM.Clone();
		DOJBPDOHAKF = FAGMGGJEEDO.DOJBPDOHAKF;
		PCFDPENPLPO = FAGMGGJEEDO.PCFDPENPLPO;
		IFBHHBDLCLG = FAGMGGJEEDO.IFBHHBDLCLG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OPHNGCBCCGF != 0)
		{
			num ^= OPHNGCBCCGF.GetHashCode();
		}
		if (DDABJGLPGHP != 0)
		{
			num ^= DDABJGLPGHP.GetHashCode();
		}
		num ^= NEEGBCONOLO.GetHashCode();
		num ^= KIFJDIMMMIA.GetHashCode();
		num ^= GEHGMPEGIGK.GetHashCode();
		num ^= OHMCJCFPMGF.GetHashCode();
		if (JMNACLGKKMM != 0)
		{
			num ^= JMNACLGKKMM.GetHashCode();
		}
		if (LJKBPPEICOO != 0)
		{
			num ^= LJKBPPEICOO.GetHashCode();
		}
		if (ONFNMGJKICG != 0)
		{
			num ^= ONFNMGJKICG.GetHashCode();
		}
		num ^= HAOKAKLLOOP.GetHashCode();
		if (DADEBLGAHLN != 0)
		{
			num ^= DADEBLGAHLN.GetHashCode();
		}
		num ^= EDGMBFKBMFN.GetHashCode();
		if (HBHBBMFHHKF != 0)
		{
			num ^= HBHBBMFHHKF.GetHashCode();
		}
		if (JFJMLFNJJIF != 0)
		{
			num ^= JFJMLFNJJIF.GetHashCode();
		}
		num ^= DHPBHAIKEMB.GetHashCode();
		num ^= NMIAEDBLAEN.GetHashCode();
		if (MDPMOCLIFMJ != 0)
		{
			num ^= MDPMOCLIFMJ.GetHashCode();
		}
		if (EDAEKFJPMAH != null)
		{
			num ^= HAIIPDPCCKP.GetHashCode();
		}
		if (JMIGJCDAHLI != null)
		{
			num ^= FPOOBNFFAHG.GetHashCode();
		}
		if (LJFAPBMNDPB != 0)
		{
			num ^= LJFAPBMNDPB.GetHashCode();
		}
		if (HHHDJJEHJAA != null)
		{
			num ^= PNFAMLODCCC.GetHashCode();
		}
		if (AJOAAFGFKFO.Length != 0)
		{
			num ^= AJOAAFGFKFO.GetHashCode();
		}
		if (AELBDFPPOJN.Length != 0)
		{
			num ^= AELBDFPPOJN.GetHashCode();
		}
		num ^= FDCLACJBJDE.GetHashCode();
		num ^= KGAPHPGNAFJ.GetHashCode();
		num ^= CHFPNKOKJOM.GetHashCode();
		if (KAKBEGOAHMI)
		{
			num ^= KAKBEGOAHMI.GetHashCode();
		}
		if (MICAMLHDIDA != 0)
		{
			num ^= MICAMLHDIDA.GetHashCode();
		}
		if (KAHGOFHJFLE != 0)
		{
			num ^= KAHGOFHJFLE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OPHNGCBCCGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPHNGCBCCGF);
		}
		if (DDABJGLPGHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DDABJGLPGHP);
		}
		OGICNBJGEJK.WriteTo(PIDKCNDGKEF, EJOIACMKJCL);
		IILNIDPAONB.WriteTo(PIDKCNDGKEF, FDJOCMPFCEL);
		LKEEGJDMIOJ.WriteTo(PIDKCNDGKEF, ACPDCLJFEAK);
		OHMCJCFPMGF.WriteTo(PIDKCNDGKEF, AGEIJELKGBB);
		if (JMNACLGKKMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JMNACLGKKMM);
		}
		if (LJKBPPEICOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LJKBPPEICOO);
		}
		if (ONFNMGJKICG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ONFNMGJKICG);
		}
		ONDHIHFJABL.WriteTo(PIDKCNDGKEF, HINCLJOJAFJ);
		if (DADEBLGAHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DADEBLGAHLN);
		}
		JBHJJHGFIOP.WriteTo(PIDKCNDGKEF, HNHMGGNLLPD);
		if (HBHBBMFHHKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HBHBBMFHHKF);
		}
		if (JFJMLFNJJIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JFJMLFNJJIF);
		}
		DHPBHAIKEMB.WriteTo(PIDKCNDGKEF, CGFLBKIBEDJ);
		NMIAEDBLAEN.WriteTo(PIDKCNDGKEF, ICONKIHDAAO);
		if (MDPMOCLIFMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(MDPMOCLIFMJ);
		}
		if (EDAEKFJPMAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(HAIIPDPCCKP);
		}
		if (JMIGJCDAHLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(FPOOBNFFAHG);
		}
		if (LJFAPBMNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(LJFAPBMNDPB);
		}
		if (HHHDJJEHJAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(PNFAMLODCCC);
		}
		if (AJOAAFGFKFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(AJOAAFGFKFO);
		}
		if (AELBDFPPOJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteString(AELBDFPPOJN);
		}
		OPOIPPDNAAI.WriteTo(PIDKCNDGKEF, NIDALKNAFCE);
		KGAPHPGNAFJ.WriteTo(PIDKCNDGKEF, EAJNIDHFGPM);
		CHFPNKOKJOM.WriteTo(PIDKCNDGKEF, NFICDNOEIBH);
		if (KAKBEGOAHMI)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteBool(KAKBEGOAHMI);
		}
		if (MICAMLHDIDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(MICAMLHDIDA);
		}
		if (KAHGOFHJFLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(KAHGOFHJFLE);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFDGLKCLBDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.OPHNGCBCCGF != 0)
		{
			OPHNGCBCCGF = FAGMGGJEEDO.OPHNGCBCCGF;
		}
		if (FAGMGGJEEDO.DDABJGLPGHP != 0)
		{
			DDABJGLPGHP = FAGMGGJEEDO.DDABJGLPGHP;
		}
		OGICNBJGEJK.Add(FAGMGGJEEDO.OGICNBJGEJK);
		IILNIDPAONB.Add(FAGMGGJEEDO.IILNIDPAONB);
		LKEEGJDMIOJ.Add(FAGMGGJEEDO.LKEEGJDMIOJ);
		OHMCJCFPMGF.Add(FAGMGGJEEDO.OHMCJCFPMGF);
		if (FAGMGGJEEDO.JMNACLGKKMM != 0)
		{
			JMNACLGKKMM = FAGMGGJEEDO.JMNACLGKKMM;
		}
		if (FAGMGGJEEDO.LJKBPPEICOO != 0)
		{
			LJKBPPEICOO = FAGMGGJEEDO.LJKBPPEICOO;
		}
		if (FAGMGGJEEDO.ONFNMGJKICG != 0)
		{
			ONFNMGJKICG = FAGMGGJEEDO.ONFNMGJKICG;
		}
		ONDHIHFJABL.Add(FAGMGGJEEDO.ONDHIHFJABL);
		if (FAGMGGJEEDO.DADEBLGAHLN != 0)
		{
			DADEBLGAHLN = FAGMGGJEEDO.DADEBLGAHLN;
		}
		JBHJJHGFIOP.Add(FAGMGGJEEDO.JBHJJHGFIOP);
		if (FAGMGGJEEDO.HBHBBMFHHKF != 0)
		{
			HBHBBMFHHKF = FAGMGGJEEDO.HBHBBMFHHKF;
		}
		if (FAGMGGJEEDO.JFJMLFNJJIF != 0)
		{
			JFJMLFNJJIF = FAGMGGJEEDO.JFJMLFNJJIF;
		}
		DHPBHAIKEMB.Add(FAGMGGJEEDO.DHPBHAIKEMB);
		NMIAEDBLAEN.Add(FAGMGGJEEDO.NMIAEDBLAEN);
		if (FAGMGGJEEDO.MDPMOCLIFMJ != 0)
		{
			MDPMOCLIFMJ = FAGMGGJEEDO.MDPMOCLIFMJ;
		}
		if (FAGMGGJEEDO.EDAEKFJPMAH != null)
		{
			if (EDAEKFJPMAH == null)
			{
				EDAEKFJPMAH = new JPKBLHJDOAI();
			}
			HAIIPDPCCKP.MergeFrom(FAGMGGJEEDO.HAIIPDPCCKP);
		}
		if (FAGMGGJEEDO.JMIGJCDAHLI != null)
		{
			if (JMIGJCDAHLI == null)
			{
				JMIGJCDAHLI = new JPKBLHJDOAI();
			}
			FPOOBNFFAHG.MergeFrom(FAGMGGJEEDO.FPOOBNFFAHG);
		}
		if (FAGMGGJEEDO.LJFAPBMNDPB != 0)
		{
			LJFAPBMNDPB = FAGMGGJEEDO.LJFAPBMNDPB;
		}
		if (FAGMGGJEEDO.HHHDJJEHJAA != null)
		{
			if (HHHDJJEHJAA == null)
			{
				HHHDJJEHJAA = new JPKBLHJDOAI();
			}
			PNFAMLODCCC.MergeFrom(FAGMGGJEEDO.PNFAMLODCCC);
		}
		if (FAGMGGJEEDO.AJOAAFGFKFO.Length != 0)
		{
			AJOAAFGFKFO = FAGMGGJEEDO.AJOAAFGFKFO;
		}
		if (FAGMGGJEEDO.AELBDFPPOJN.Length != 0)
		{
			AELBDFPPOJN = FAGMGGJEEDO.AELBDFPPOJN;
		}
		OPOIPPDNAAI.Add(FAGMGGJEEDO.OPOIPPDNAAI);
		KGAPHPGNAFJ.Add(FAGMGGJEEDO.KGAPHPGNAFJ);
		CHFPNKOKJOM.Add(FAGMGGJEEDO.CHFPNKOKJOM);
		if (FAGMGGJEEDO.KAKBEGOAHMI)
		{
			KAKBEGOAHMI = FAGMGGJEEDO.KAKBEGOAHMI;
		}
		if (FAGMGGJEEDO.MICAMLHDIDA != 0)
		{
			MICAMLHDIDA = FAGMGGJEEDO.MICAMLHDIDA;
		}
		if (FAGMGGJEEDO.KAHGOFHJFLE != 0)
		{
			KAHGOFHJFLE = FAGMGGJEEDO.KAHGOFHJFLE;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HFDGLKCLBDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OPHNGCBCCGF != FAGMGGJEEDO.OPHNGCBCCGF)
		{
			return false;
		}
		if (DDABJGLPGHP != FAGMGGJEEDO.DDABJGLPGHP)
		{
			return false;
		}
		if (!NEEGBCONOLO.Equals(FAGMGGJEEDO.NEEGBCONOLO))
		{
			return false;
		}
		if (!KIFJDIMMMIA.Equals(FAGMGGJEEDO.KIFJDIMMMIA))
		{
			return false;
		}
		if (!GEHGMPEGIGK.Equals(FAGMGGJEEDO.GEHGMPEGIGK))
		{
			return false;
		}
		if (!OHMCJCFPMGF.Equals(FAGMGGJEEDO.OHMCJCFPMGF))
		{
			return false;
		}
		if (JMNACLGKKMM != FAGMGGJEEDO.JMNACLGKKMM)
		{
			return false;
		}
		if (LJKBPPEICOO != FAGMGGJEEDO.LJKBPPEICOO)
		{
			return false;
		}
		if (ONFNMGJKICG != FAGMGGJEEDO.ONFNMGJKICG)
		{
			return false;
		}
		if (!HAOKAKLLOOP.Equals(FAGMGGJEEDO.HAOKAKLLOOP))
		{
			return false;
		}
		if (DADEBLGAHLN != FAGMGGJEEDO.DADEBLGAHLN)
		{
			return false;
		}
		if (!EDGMBFKBMFN.Equals(FAGMGGJEEDO.EDGMBFKBMFN))
		{
			return false;
		}
		if (HBHBBMFHHKF != FAGMGGJEEDO.HBHBBMFHHKF)
		{
			return false;
		}
		if (JFJMLFNJJIF != FAGMGGJEEDO.JFJMLFNJJIF)
		{
			return false;
		}
		if (!DHPBHAIKEMB.Equals(FAGMGGJEEDO.DHPBHAIKEMB))
		{
			return false;
		}
		if (!NMIAEDBLAEN.Equals(FAGMGGJEEDO.NMIAEDBLAEN))
		{
			return false;
		}
		if (MDPMOCLIFMJ != FAGMGGJEEDO.MDPMOCLIFMJ)
		{
			return false;
		}
		if (!object.Equals(HAIIPDPCCKP, FAGMGGJEEDO.HAIIPDPCCKP))
		{
			return false;
		}
		if (!object.Equals(FPOOBNFFAHG, FAGMGGJEEDO.FPOOBNFFAHG))
		{
			return false;
		}
		if (LJFAPBMNDPB != FAGMGGJEEDO.LJFAPBMNDPB)
		{
			return false;
		}
		if (!object.Equals(PNFAMLODCCC, FAGMGGJEEDO.PNFAMLODCCC))
		{
			return false;
		}
		if (AJOAAFGFKFO != FAGMGGJEEDO.AJOAAFGFKFO)
		{
			return false;
		}
		if (AELBDFPPOJN != FAGMGGJEEDO.AELBDFPPOJN)
		{
			return false;
		}
		if (!FDCLACJBJDE.Equals(FAGMGGJEEDO.FDCLACJBJDE))
		{
			return false;
		}
		if (!KGAPHPGNAFJ.Equals(FAGMGGJEEDO.KGAPHPGNAFJ))
		{
			return false;
		}
		if (!CHFPNKOKJOM.Equals(FAGMGGJEEDO.CHFPNKOKJOM))
		{
			return false;
		}
		if (KAKBEGOAHMI != FAGMGGJEEDO.KAKBEGOAHMI)
		{
			return false;
		}
		if (MICAMLHDIDA != FAGMGGJEEDO.MICAMLHDIDA)
		{
			return false;
		}
		if (KAHGOFHJFLE != FAGMGGJEEDO.KAHGOFHJFLE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OPHNGCBCCGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPHNGCBCCGF);
		}
		if (DDABJGLPGHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDABJGLPGHP);
		}
		num += OGICNBJGEJK.CalculateSize(EJOIACMKJCL);
		num += IILNIDPAONB.CalculateSize(FDJOCMPFCEL);
		num += LKEEGJDMIOJ.CalculateSize(ACPDCLJFEAK);
		num += OHMCJCFPMGF.CalculateSize(AGEIJELKGBB);
		if (JMNACLGKKMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMNACLGKKMM);
		}
		if (LJKBPPEICOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJKBPPEICOO);
		}
		if (ONFNMGJKICG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONFNMGJKICG);
		}
		num += ONDHIHFJABL.CalculateSize(HINCLJOJAFJ);
		if (DADEBLGAHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DADEBLGAHLN);
		}
		num += JBHJJHGFIOP.CalculateSize(HNHMGGNLLPD);
		if (HBHBBMFHHKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBHBBMFHHKF);
		}
		if (JFJMLFNJJIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFJMLFNJJIF);
		}
		num += DHPBHAIKEMB.CalculateSize(CGFLBKIBEDJ);
		num += NMIAEDBLAEN.CalculateSize(ICONKIHDAAO);
		if (MDPMOCLIFMJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MDPMOCLIFMJ);
		}
		if (EDAEKFJPMAH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HAIIPDPCCKP);
		}
		if (JMIGJCDAHLI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPOOBNFFAHG);
		}
		if (LJFAPBMNDPB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LJFAPBMNDPB);
		}
		if (HHHDJJEHJAA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PNFAMLODCCC);
		}
		if (AJOAAFGFKFO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AJOAAFGFKFO);
		}
		if (AELBDFPPOJN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AELBDFPPOJN);
		}
		num += OPOIPPDNAAI.CalculateSize(NIDALKNAFCE);
		num += KGAPHPGNAFJ.CalculateSize(EAJNIDHFGPM);
		num += CHFPNKOKJOM.CalculateSize(NFICDNOEIBH);
		if (KAKBEGOAHMI)
		{
			num += 3;
		}
		if (MICAMLHDIDA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MICAMLHDIDA);
		}
		if (KAHGOFHJFLE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KAHGOFHJFLE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJJDGJBHGNC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFDGLKCLBDM);
	}

	[DebuggerNonUserCode]
	public HFDGLKCLBDM()
	{
	}
}
