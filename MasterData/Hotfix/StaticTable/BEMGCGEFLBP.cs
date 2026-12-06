using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEMGCGEFLBP : FNJFJGIKAEC, IMessage<BEMGCGEFLBP>, IMessage, IEquatable<BEMGCGEFLBP>, IDeepCloneable<BEMGCGEFLBP>
{
	private static readonly MessageParser<BEMGCGEFLBP> MMNJJHHIGGP = new MessageParser<BEMGCGEFLBP>(() => new BEMGCGEFLBP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FPDDNOCOGNP = 2;

	private uint FLICMDNLAFG;

	public const int ILGNCEKLDCI = 3;

	private uint JNLKMFNAODC;

	public const int HEEDOKBNAPB = 4;

	private static readonly MapField<uint, uint>.Codec LLBBCIJCELK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> CDFMHOKGNGI = new MapField<uint, uint>();

	public const int DBKDACHADKP = 5;

	private JPKBLHJDOAI GLKHLILLAFB;

	public const int HFNEDOLDPOE = 6;

	private uint JCJCNHJNLHA;

	public const int EGNOKAJBKAK = 7;

	private uint LECJLIPPBEB;

	public const int GDKHBOOJABM = 8;

	private uint AGOIOPCCHFG;

	public const int PCCPJNEHDHA = 9;

	private uint KJBFFBHMGGB;

	public const int CHPIJMEJDFP = 10;

	private static readonly FieldCodec<double> KLBKLEHGPOO = FieldCodec.ForDouble(82u);

	private readonly RepeatedField<double> IGKPCOJAOEP = new RepeatedField<double>();

	public const int LPDMKABEHLJ = 11;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	public const int IIKELDLOOFM = 12;

	private uint IHHBEMMENOH;

	public const int CANHJCAFNNL = 13;

	private string HNFILEKIIPG = "";

	public const int MHOOCJGHLKG = 14;

	private JPKBLHJDOAI DPBKMHDEEFD;

	public const int OJGCAIAFECM = 15;

	private JPKBLHJDOAI GBLPLHALPAP;

	public const int CIEEACFBDNI = 16;

	private JPKBLHJDOAI OCEHDJKGILC;

	public const int CGMCCOPFOCD = 17;

	private string LEHKPLLNBFO = "";

	public const int ABHOOLFALNM = 18;

	private string LICKALGNHNH = "";

	public const int HAHEFFAJCAE = 19;

	private static readonly FieldCodec<double> EDOCIALADEC = FieldCodec.ForDouble(154u);

	private readonly RepeatedField<double> DLCGCABADGC = new RepeatedField<double>();

	public const int LMDIMOPFNDI = 20;

	private double LMJMKMOGPNN;

	public const int BLJCFFEIEBC = 21;

	private string DOOLACODGGH = "";

	public const int LKLGFFBMGNN = 22;

	private uint BLBHJKJBAKM;

	public const int JIFIJPKFHPC = 23;

	private uint LIILJKAHPLF;

	[DebuggerNonUserCode]
	public static MessageParser<BEMGCGEFLBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootCharReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MPFHIJHNEIP
	{
		get
		{
			return FLICMDNLAFG;
		}
		set
		{
			FLICMDNLAFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OPJPDCEEFEP => CDFMHOKGNGI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KNIMFAEBCEF
	{
		get
		{
			return GLKHLILLAFB;
		}
		set
		{
			GLKHLILLAFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIHDLBLFKJJ
	{
		get
		{
			return LECJLIPPBEB;
		}
		set
		{
			LECJLIPPBEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GDINNFLFIBD
	{
		get
		{
			return KJBFFBHMGGB;
		}
		set
		{
			KJBFFBHMGGB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> IJIBOGMDHBL => IGKPCOJAOEP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public string KENCAHHFCJN
	{
		get
		{
			return HNFILEKIIPG;
		}
		set
		{
			HNFILEKIIPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HGJBCPGJJIC
	{
		get
		{
			return DPBKMHDEEFD;
		}
		set
		{
			DPBKMHDEEFD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MEJIFIEJKFE
	{
		get
		{
			return GBLPLHALPAP;
		}
		set
		{
			GBLPLHALPAP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JHGGJMKMPEN
	{
		get
		{
			return OCEHDJKGILC;
		}
		set
		{
			OCEHDJKGILC = value;
		}
	}

	[DebuggerNonUserCode]
	public string EABCGMNIBLB
	{
		get
		{
			return LEHKPLLNBFO;
		}
		set
		{
			LEHKPLLNBFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHKGPLBMCFK
	{
		get
		{
			return LICKALGNHNH;
		}
		set
		{
			LICKALGNHNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> KMPDEPDBOCL => DLCGCABADGC;

	[DebuggerNonUserCode]
	public double CKLFBEOGBMC
	{
		get
		{
			return LMJMKMOGPNN;
		}
		set
		{
			LMJMKMOGPNN = value;
		}
	}

	[DebuggerNonUserCode]
	public string NFGOEEDCNCN
	{
		get
		{
			return DOOLACODGGH;
		}
		set
		{
			DOOLACODGGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMHDPNJNAKP
	{
		get
		{
			return LIILJKAHPLF;
		}
		set
		{
			LIILJKAHPLF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DMNKAJIIKHO => MPFHIJHNEIP;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public MapField<uint, uint> MEEKAOBIINM => OPJPDCEEFEP;

	public JPKBLHJDOAI PIDFFHNKGKK => KNIMFAEBCEF;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint LNEDAIBACKJ => NIHDLBLFKJJ;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint LCHFINGILBK => GDINNFLFIBD;

	public RepeatedField<double> MHMOEJALDNF => IJIBOGMDHBL;

	public RepeatedField<uint> KOPEKKOAHAD => OMPKIALFHKL;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public string OINGEAGOEFI => KENCAHHFCJN;

	public JPKBLHJDOAI MMKJPNHGPMA => HGJBCPGJJIC;

	public JPKBLHJDOAI DIJIPOAJJNH => MEJIFIEJKFE;

	public JPKBLHJDOAI NLDBPEHFEAK => JHGGJMKMPEN;

	public string KNBCDLOOFGN => EABCGMNIBLB;

	public string HBJMHBGNDOG => NHKGPLBMCFK;

	public RepeatedField<double> BEOAKDKGIMN => KMPDEPDBOCL;

	public double NBCLAPJPKFK => CKLFBEOGBMC;

	public string BHKHODBGHJJ => NFGOEEDCNCN;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint HECGJFLDFIN => MMHDPNJNAKP;

	[DebuggerNonUserCode]
	public BEMGCGEFLBP(BEMGCGEFLBP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FLICMDNLAFG = FAGMGGJEEDO.FLICMDNLAFG;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		CDFMHOKGNGI = FAGMGGJEEDO.CDFMHOKGNGI.Clone();
		KNIMFAEBCEF = ((FAGMGGJEEDO.GLKHLILLAFB != null) ? FAGMGGJEEDO.KNIMFAEBCEF.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		LECJLIPPBEB = FAGMGGJEEDO.LECJLIPPBEB;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		KJBFFBHMGGB = FAGMGGJEEDO.KJBFFBHMGGB;
		IGKPCOJAOEP = FAGMGGJEEDO.IGKPCOJAOEP.Clone();
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		HNFILEKIIPG = FAGMGGJEEDO.HNFILEKIIPG;
		HGJBCPGJJIC = ((FAGMGGJEEDO.DPBKMHDEEFD != null) ? FAGMGGJEEDO.HGJBCPGJJIC.Clone() : null);
		MEJIFIEJKFE = ((FAGMGGJEEDO.GBLPLHALPAP != null) ? FAGMGGJEEDO.MEJIFIEJKFE.Clone() : null);
		JHGGJMKMPEN = ((FAGMGGJEEDO.OCEHDJKGILC != null) ? FAGMGGJEEDO.JHGGJMKMPEN.Clone() : null);
		LEHKPLLNBFO = FAGMGGJEEDO.LEHKPLLNBFO;
		LICKALGNHNH = FAGMGGJEEDO.LICKALGNHNH;
		DLCGCABADGC = FAGMGGJEEDO.DLCGCABADGC.Clone();
		LMJMKMOGPNN = FAGMGGJEEDO.LMJMKMOGPNN;
		DOOLACODGGH = FAGMGGJEEDO.DOOLACODGGH;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		LIILJKAHPLF = FAGMGGJEEDO.LIILJKAHPLF;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MPFHIJHNEIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MPFHIJHNEIP);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		CDFMHOKGNGI.WriteTo(PIDKCNDGKEF, LLBBCIJCELK);
		if (GLKHLILLAFB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KNIMFAEBCEF);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NIHDLBLFKJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NIHDLBLFKJJ);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (GDINNFLFIBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GDINNFLFIBD);
		}
		IGKPCOJAOEP.WriteTo(PIDKCNDGKEF, KLBKLEHGPOO);
		PPEKMLDDNND.WriteTo(PIDKCNDGKEF, MNAIPCFIFFB);
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (KENCAHHFCJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(KENCAHHFCJN);
		}
		if (DPBKMHDEEFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(HGJBCPGJJIC);
		}
		if (GBLPLHALPAP != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(MEJIFIEJKFE);
		}
		if (OCEHDJKGILC != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(JHGGJMKMPEN);
		}
		if (EABCGMNIBLB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(EABCGMNIBLB);
		}
		if (NHKGPLBMCFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(NHKGPLBMCFK);
		}
		DLCGCABADGC.WriteTo(PIDKCNDGKEF, EDOCIALADEC);
		if (CKLFBEOGBMC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(161, 1);
			PIDKCNDGKEF.WriteDouble(CKLFBEOGBMC);
		}
		if (NFGOEEDCNCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(NFGOEEDCNCN);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (MMHDPNJNAKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(MMHDPNJNAKP);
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
				MPFHIJHNEIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CDFMHOKGNGI.AddEntriesFrom(NJLELAOLJLP, LLBBCIJCELK);
				break;
			case 42u:
				if (GLKHLILLAFB == null)
				{
					GLKHLILLAFB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GLKHLILLAFB);
				break;
			case 48u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NIHDLBLFKJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GDINNFLFIBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 81u:
			case 82u:
				IGKPCOJAOEP.AddEntriesFrom(NJLELAOLJLP, KLBKLEHGPOO);
				break;
			case 88u:
			case 90u:
				PPEKMLDDNND.AddEntriesFrom(NJLELAOLJLP, MNAIPCFIFFB);
				break;
			case 96u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				KENCAHHFCJN = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				if (DPBKMHDEEFD == null)
				{
					DPBKMHDEEFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DPBKMHDEEFD);
				break;
			case 122u:
				if (GBLPLHALPAP == null)
				{
					GBLPLHALPAP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GBLPLHALPAP);
				break;
			case 130u:
				if (OCEHDJKGILC == null)
				{
					OCEHDJKGILC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OCEHDJKGILC);
				break;
			case 138u:
				EABCGMNIBLB = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				NHKGPLBMCFK = NJLELAOLJLP.ReadString();
				break;
			case 153u:
			case 154u:
				DLCGCABADGC.AddEntriesFrom(NJLELAOLJLP, EDOCIALADEC);
				break;
			case 161u:
				CKLFBEOGBMC = NJLELAOLJLP.ReadDouble();
				break;
			case 170u:
				NFGOEEDCNCN = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				MMHDPNJNAKP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BEMGCGEFLBP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BEMGCGEFLBP Clone()
	{
		return new BEMGCGEFLBP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MPFHIJHNEIP != 0)
		{
			num ^= MPFHIJHNEIP.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		num ^= OPJPDCEEFEP.GetHashCode();
		if (GLKHLILLAFB != null)
		{
			num ^= KNIMFAEBCEF.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NIHDLBLFKJJ != 0)
		{
			num ^= NIHDLBLFKJJ.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (GDINNFLFIBD != 0)
		{
			num ^= GDINNFLFIBD.GetHashCode();
		}
		num ^= IGKPCOJAOEP.GetHashCode();
		num ^= PPEKMLDDNND.GetHashCode();
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (KENCAHHFCJN.Length != 0)
		{
			num ^= KENCAHHFCJN.GetHashCode();
		}
		if (DPBKMHDEEFD != null)
		{
			num ^= HGJBCPGJJIC.GetHashCode();
		}
		if (GBLPLHALPAP != null)
		{
			num ^= MEJIFIEJKFE.GetHashCode();
		}
		if (OCEHDJKGILC != null)
		{
			num ^= JHGGJMKMPEN.GetHashCode();
		}
		if (EABCGMNIBLB.Length != 0)
		{
			num ^= EABCGMNIBLB.GetHashCode();
		}
		if (NHKGPLBMCFK.Length != 0)
		{
			num ^= NHKGPLBMCFK.GetHashCode();
		}
		num ^= DLCGCABADGC.GetHashCode();
		if (CKLFBEOGBMC != 0.0)
		{
			num ^= CKLFBEOGBMC.GetHashCode();
		}
		if (NFGOEEDCNCN.Length != 0)
		{
			num ^= NFGOEEDCNCN.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (MMHDPNJNAKP != 0)
		{
			num ^= MMHDPNJNAKP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MPFHIJHNEIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPFHIJHNEIP);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		num += CDFMHOKGNGI.CalculateSize(LLBBCIJCELK);
		if (GLKHLILLAFB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KNIMFAEBCEF);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NIHDLBLFKJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIHDLBLFKJJ);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (GDINNFLFIBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDINNFLFIBD);
		}
		num += IGKPCOJAOEP.CalculateSize(KLBKLEHGPOO);
		num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (KENCAHHFCJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KENCAHHFCJN);
		}
		if (DPBKMHDEEFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGJBCPGJJIC);
		}
		if (GBLPLHALPAP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MEJIFIEJKFE);
		}
		if (OCEHDJKGILC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JHGGJMKMPEN);
		}
		if (EABCGMNIBLB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EABCGMNIBLB);
		}
		if (NHKGPLBMCFK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NHKGPLBMCFK);
		}
		num += DLCGCABADGC.CalculateSize(EDOCIALADEC);
		if (CKLFBEOGBMC != 0.0)
		{
			num += 10;
		}
		if (NFGOEEDCNCN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NFGOEEDCNCN);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (MMHDPNJNAKP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MMHDPNJNAKP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEMGCGEFLBP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEMGCGEFLBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MPFHIJHNEIP != 0)
		{
			MPFHIJHNEIP = FAGMGGJEEDO.MPFHIJHNEIP;
		}
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
		CDFMHOKGNGI.Add(FAGMGGJEEDO.CDFMHOKGNGI);
		if (FAGMGGJEEDO.GLKHLILLAFB != null)
		{
			if (GLKHLILLAFB == null)
			{
				GLKHLILLAFB = new JPKBLHJDOAI();
			}
			KNIMFAEBCEF.MergeFrom(FAGMGGJEEDO.KNIMFAEBCEF);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NIHDLBLFKJJ != 0)
		{
			NIHDLBLFKJJ = FAGMGGJEEDO.NIHDLBLFKJJ;
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.GDINNFLFIBD != 0)
		{
			GDINNFLFIBD = FAGMGGJEEDO.GDINNFLFIBD;
		}
		IGKPCOJAOEP.Add(FAGMGGJEEDO.IGKPCOJAOEP);
		PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.KENCAHHFCJN.Length != 0)
		{
			KENCAHHFCJN = FAGMGGJEEDO.KENCAHHFCJN;
		}
		if (FAGMGGJEEDO.DPBKMHDEEFD != null)
		{
			if (DPBKMHDEEFD == null)
			{
				DPBKMHDEEFD = new JPKBLHJDOAI();
			}
			HGJBCPGJJIC.MergeFrom(FAGMGGJEEDO.HGJBCPGJJIC);
		}
		if (FAGMGGJEEDO.GBLPLHALPAP != null)
		{
			if (GBLPLHALPAP == null)
			{
				GBLPLHALPAP = new JPKBLHJDOAI();
			}
			MEJIFIEJKFE.MergeFrom(FAGMGGJEEDO.MEJIFIEJKFE);
		}
		if (FAGMGGJEEDO.OCEHDJKGILC != null)
		{
			if (OCEHDJKGILC == null)
			{
				OCEHDJKGILC = new JPKBLHJDOAI();
			}
			JHGGJMKMPEN.MergeFrom(FAGMGGJEEDO.JHGGJMKMPEN);
		}
		if (FAGMGGJEEDO.EABCGMNIBLB.Length != 0)
		{
			EABCGMNIBLB = FAGMGGJEEDO.EABCGMNIBLB;
		}
		if (FAGMGGJEEDO.NHKGPLBMCFK.Length != 0)
		{
			NHKGPLBMCFK = FAGMGGJEEDO.NHKGPLBMCFK;
		}
		DLCGCABADGC.Add(FAGMGGJEEDO.DLCGCABADGC);
		if (FAGMGGJEEDO.CKLFBEOGBMC != 0.0)
		{
			CKLFBEOGBMC = FAGMGGJEEDO.CKLFBEOGBMC;
		}
		if (FAGMGGJEEDO.NFGOEEDCNCN.Length != 0)
		{
			NFGOEEDCNCN = FAGMGGJEEDO.NFGOEEDCNCN;
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
		if (FAGMGGJEEDO.MMHDPNJNAKP != 0)
		{
			MMHDPNJNAKP = FAGMGGJEEDO.MMHDPNJNAKP;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BEMGCGEFLBP FAGMGGJEEDO)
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
		if (MPFHIJHNEIP != FAGMGGJEEDO.MPFHIJHNEIP)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!OPJPDCEEFEP.Equals(FAGMGGJEEDO.OPJPDCEEFEP))
		{
			return false;
		}
		if (!object.Equals(KNIMFAEBCEF, FAGMGGJEEDO.KNIMFAEBCEF))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NIHDLBLFKJJ != FAGMGGJEEDO.NIHDLBLFKJJ)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (GDINNFLFIBD != FAGMGGJEEDO.GDINNFLFIBD)
		{
			return false;
		}
		if (!IGKPCOJAOEP.Equals(FAGMGGJEEDO.IGKPCOJAOEP))
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (KENCAHHFCJN != FAGMGGJEEDO.KENCAHHFCJN)
		{
			return false;
		}
		if (!object.Equals(HGJBCPGJJIC, FAGMGGJEEDO.HGJBCPGJJIC))
		{
			return false;
		}
		if (!object.Equals(MEJIFIEJKFE, FAGMGGJEEDO.MEJIFIEJKFE))
		{
			return false;
		}
		if (!object.Equals(JHGGJMKMPEN, FAGMGGJEEDO.JHGGJMKMPEN))
		{
			return false;
		}
		if (EABCGMNIBLB != FAGMGGJEEDO.EABCGMNIBLB)
		{
			return false;
		}
		if (NHKGPLBMCFK != FAGMGGJEEDO.NHKGPLBMCFK)
		{
			return false;
		}
		if (!DLCGCABADGC.Equals(FAGMGGJEEDO.DLCGCABADGC))
		{
			return false;
		}
		if (CKLFBEOGBMC != FAGMGGJEEDO.CKLFBEOGBMC)
		{
			return false;
		}
		if (NFGOEEDCNCN != FAGMGGJEEDO.NFGOEEDCNCN)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (MMHDPNJNAKP != FAGMGGJEEDO.MMHDPNJNAKP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
