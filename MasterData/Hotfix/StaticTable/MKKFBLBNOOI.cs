using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKKFBLBNOOI : FNJFJGIKAEC, IMessage<MKKFBLBNOOI>, IMessage, IEquatable<MKKFBLBNOOI>, IDeepCloneable<MKKFBLBNOOI>
{
	private static readonly MessageParser<MKKFBLBNOOI> MMNJJHHIGGP = new MessageParser<MKKFBLBNOOI>(() => new MKKFBLBNOOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int FMLKPPBOGKH = 4;

	private string BEOMCLPGLJC = "";

	public const int ANLDDPCFHJA = 5;

	private string MAGIMEHJIPI = "";

	public const int HBLNKNKMMNH = 6;

	private string EGLEDELKIPA = "";

	public const int BIIOANBINGD = 7;

	private string BMNHCAPCCKI = "";

	public const int DOBONPOHPKE = 8;

	private uint OLGEKMIJDJJ;

	public const int HGNFHOOFGMD = 9;

	private static readonly MapField<uint, uint>.Codec IKKJNNMEIPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> MHGLGBAJKOK = new MapField<uint, uint>();

	public const int MBKDANLEPDK = 10;

	private uint GCMIOPOCHGH;

	public const int EBHGMEPAPMN = 11;

	private uint DBDOIAELDGB;

	public const int JHBJMPOHLPI = 12;

	private uint NOLABMPDGOC;

	public const int FMEMGGALIKE = 13;

	private uint JEFCDHDLOOK;

	public const int CCBNAFCODNB = 14;

	private uint EAGHOAJIIFB;

	public const int GCPDLIEBPPJ = 15;

	private uint IBBEICPHGFM;

	public const int ECNGAFGJHKA = 16;

	private static readonly FieldCodec<uint> ALNPOPDPLEB = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> EBEFLBENJCM = new RepeatedField<uint>();

	public const int OGCDJKPMHHO = 17;

	private uint PDEIPFCEKHH;

	public const int IAJAOHDCFAI = 18;

	private uint OABEMNFNPNP;

	public const int HBKBPIAMLEK = 19;

	private uint OGMDPLKAOCG;

	public const int PCDOAOEANOC = 20;

	private uint ODKHGHNDNIH;

	public const int EOINECKBADL = 21;

	private uint ENOELMCADMI;

	public const int OGFPONGPKPL = 22;

	private bool OIFCHFBBCJN;

	public const int CCFJLFNJKJK = 23;

	private bool PJPPLCEJPFO;

	public const int JKDOKFAJOOI = 24;

	private uint HHLFNHKMFKI;

	public const int EKBMLOEGHPH = 25;

	private bool CICBKBLCAKN;

	public const int LKIJIDDHCKG = 26;

	private uint AMNOKHGPHMK;

	public const int PNFCILNKIHF = 27;

	private uint BPNJHLHPKEH;

	public const int LCGOFPKJCAE = 28;

	private uint OAMLGKGLPGL;

	public const int BLKGNILMEDG = 29;

	private bool PBKIOIKLDCC;

	public const int IJDPEDOLNOD = 30;

	private bool BANHDABFAFL;

	public const int LAJALFJENKH = 31;

	private uint PIHDDFKBLJN;

	[DebuggerNonUserCode]
	public static MessageParser<MKKFBLBNOOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightIndexReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string EIPOANPLGHL
	{
		get
		{
			return BEOMCLPGLJC;
		}
		set
		{
			BEOMCLPGLJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NGLAIHELGOE
	{
		get
		{
			return MAGIMEHJIPI;
		}
		set
		{
			MAGIMEHJIPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PHDALECIGMP
	{
		get
		{
			return EGLEDELKIPA;
		}
		set
		{
			EGLEDELKIPA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BPMPCJGFGAH
	{
		get
		{
			return BMNHCAPCCKI;
		}
		set
		{
			BMNHCAPCCKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GHNANCLMLEJ => MHGLGBAJKOK;

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KPHNDBDKJAB
	{
		get
		{
			return DBDOIAELDGB;
		}
		set
		{
			DBDOIAELDGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDJPNFGGGFE
	{
		get
		{
			return NOLABMPDGOC;
		}
		set
		{
			NOLABMPDGOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJHLDJMMOCH
	{
		get
		{
			return JEFCDHDLOOK;
		}
		set
		{
			JEFCDHDLOOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEDLEJAAFMH
	{
		get
		{
			return IBBEICPHGFM;
		}
		set
		{
			IBBEICPHGFM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KEIIHOGOKAI => EBEFLBENJCM;

	[DebuggerNonUserCode]
	public uint NOEDJOGOIAD
	{
		get
		{
			return PDEIPFCEKHH;
		}
		set
		{
			PDEIPFCEKHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHAJPJNBPGD
	{
		get
		{
			return OABEMNFNPNP;
		}
		set
		{
			OABEMNFNPNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNBJOIMEMDL
	{
		get
		{
			return OGMDPLKAOCG;
		}
		set
		{
			OGMDPLKAOCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHMEFNKMCMB
	{
		get
		{
			return ODKHGHNDNIH;
		}
		set
		{
			ODKHGHNDNIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBHMNIEFNAN
	{
		get
		{
			return ENOELMCADMI;
		}
		set
		{
			ENOELMCADMI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OPLEPAMMMMK
	{
		get
		{
			return OIFCHFBBCJN;
		}
		set
		{
			OIFCHFBBCJN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CDNMGOFJLJB
	{
		get
		{
			return PJPPLCEJPFO;
		}
		set
		{
			PJPPLCEJPFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDNIBBPBPMK
	{
		get
		{
			return HHLFNHKMFKI;
		}
		set
		{
			HHLFNHKMFKI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GPEIBKIDEAB
	{
		get
		{
			return CICBKBLCAKN;
		}
		set
		{
			CICBKBLCAKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNFKMOPKNJL
	{
		get
		{
			return AMNOKHGPHMK;
		}
		set
		{
			AMNOKHGPHMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCJNGANJCLI
	{
		get
		{
			return BPNJHLHPKEH;
		}
		set
		{
			BPNJHLHPKEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICNEKOJJHDF
	{
		get
		{
			return OAMLGKGLPGL;
		}
		set
		{
			OAMLGKGLPGL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ELLHJGEMNNM
	{
		get
		{
			return PBKIOIKLDCC;
		}
		set
		{
			PBKIOIKLDCC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CIEHEBMIHBE
	{
		get
		{
			return BANHDABFAFL;
		}
		set
		{
			BANHDABFAFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string CKGHOOIHFIB => EIPOANPLGHL;

	public string JEICCIGOGNK => NGLAIHELGOE;

	public string IJENMACEFFO => PHDALECIGMP;

	public string GLDBFLCFFIE => BPMPCJGFGAH;

	public uint ACFFDNHHDGH => OLFFCCHBKAN;

	public MapField<uint, uint> BNALPFJKOHN => GHNANCLMLEJ;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint BMHEJHPANMB => KPHNDBDKJAB;

	public uint JJFOJLFDOEH => DDJPNFGGGFE;

	public uint BDOOCAKFKIC => EJHLDJMMOCH;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint OMAEKOCIGOI => FEDLEJAAFMH;

	public RepeatedField<uint> ECLOKOJPDDG => KEIIHOGOKAI;

	public uint PPOGPHCGIHC => NOEDJOGOIAD;

	public uint MNMANMJNBKP => BHAJPJNBPGD;

	public uint ENJBJEKBMNM => NNBJOIMEMDL;

	public uint HHPDPFJPJFH => KHMEFNKMCMB;

	public uint FKEPEAIKAPE => MBHMNIEFNAN;

	public bool KLLDNBEMMOM => OPLEPAMMMMK;

	public bool ECEOMBDGKLI => CDNMGOFJLJB;

	public uint DEBFFGCKBAB => DDNIBBPBPMK;

	public bool BMCFDAJCPBI => GPEIBKIDEAB;

	public uint OKDFICKGNMO => LNFKMOPKNJL;

	public uint JJIECOGPIHC => DCJNGANJCLI;

	public uint NDLDGEDHNLE => ICNEKOJJHDF;

	public bool PHLNOABEDMK => ELLHJGEMNNM;

	public bool GIDHBDHFDNM => CIEHEBMIHBE;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MKKFBLBNOOI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MKKFBLBNOOI FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (EIPOANPLGHL != FAGMGGJEEDO.EIPOANPLGHL)
		{
			return false;
		}
		if (NGLAIHELGOE != FAGMGGJEEDO.NGLAIHELGOE)
		{
			return false;
		}
		if (PHDALECIGMP != FAGMGGJEEDO.PHDALECIGMP)
		{
			return false;
		}
		if (BPMPCJGFGAH != FAGMGGJEEDO.BPMPCJGFGAH)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (!GHNANCLMLEJ.Equals(FAGMGGJEEDO.GHNANCLMLEJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (KPHNDBDKJAB != FAGMGGJEEDO.KPHNDBDKJAB)
		{
			return false;
		}
		if (DDJPNFGGGFE != FAGMGGJEEDO.DDJPNFGGGFE)
		{
			return false;
		}
		if (EJHLDJMMOCH != FAGMGGJEEDO.EJHLDJMMOCH)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (FEDLEJAAFMH != FAGMGGJEEDO.FEDLEJAAFMH)
		{
			return false;
		}
		if (!EBEFLBENJCM.Equals(FAGMGGJEEDO.EBEFLBENJCM))
		{
			return false;
		}
		if (NOEDJOGOIAD != FAGMGGJEEDO.NOEDJOGOIAD)
		{
			return false;
		}
		if (BHAJPJNBPGD != FAGMGGJEEDO.BHAJPJNBPGD)
		{
			return false;
		}
		if (NNBJOIMEMDL != FAGMGGJEEDO.NNBJOIMEMDL)
		{
			return false;
		}
		if (KHMEFNKMCMB != FAGMGGJEEDO.KHMEFNKMCMB)
		{
			return false;
		}
		if (MBHMNIEFNAN != FAGMGGJEEDO.MBHMNIEFNAN)
		{
			return false;
		}
		if (OPLEPAMMMMK != FAGMGGJEEDO.OPLEPAMMMMK)
		{
			return false;
		}
		if (CDNMGOFJLJB != FAGMGGJEEDO.CDNMGOFJLJB)
		{
			return false;
		}
		if (DDNIBBPBPMK != FAGMGGJEEDO.DDNIBBPBPMK)
		{
			return false;
		}
		if (GPEIBKIDEAB != FAGMGGJEEDO.GPEIBKIDEAB)
		{
			return false;
		}
		if (LNFKMOPKNJL != FAGMGGJEEDO.LNFKMOPKNJL)
		{
			return false;
		}
		if (DCJNGANJCLI != FAGMGGJEEDO.DCJNGANJCLI)
		{
			return false;
		}
		if (ICNEKOJJHDF != FAGMGGJEEDO.ICNEKOJJHDF)
		{
			return false;
		}
		if (ELLHJGEMNNM != FAGMGGJEEDO.ELLHJGEMNNM)
		{
			return false;
		}
		if (CIEHEBMIHBE != FAGMGGJEEDO.CIEHEBMIHBE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKKFBLBNOOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.EIPOANPLGHL.Length != 0)
		{
			EIPOANPLGHL = FAGMGGJEEDO.EIPOANPLGHL;
		}
		if (FAGMGGJEEDO.NGLAIHELGOE.Length != 0)
		{
			NGLAIHELGOE = FAGMGGJEEDO.NGLAIHELGOE;
		}
		if (FAGMGGJEEDO.PHDALECIGMP.Length != 0)
		{
			PHDALECIGMP = FAGMGGJEEDO.PHDALECIGMP;
		}
		if (FAGMGGJEEDO.BPMPCJGFGAH.Length != 0)
		{
			BPMPCJGFGAH = FAGMGGJEEDO.BPMPCJGFGAH;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		MHGLGBAJKOK.Add(FAGMGGJEEDO.MHGLGBAJKOK);
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.KPHNDBDKJAB != 0)
		{
			KPHNDBDKJAB = FAGMGGJEEDO.KPHNDBDKJAB;
		}
		if (FAGMGGJEEDO.DDJPNFGGGFE != 0)
		{
			DDJPNFGGGFE = FAGMGGJEEDO.DDJPNFGGGFE;
		}
		if (FAGMGGJEEDO.EJHLDJMMOCH != 0)
		{
			EJHLDJMMOCH = FAGMGGJEEDO.EJHLDJMMOCH;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.FEDLEJAAFMH != 0)
		{
			FEDLEJAAFMH = FAGMGGJEEDO.FEDLEJAAFMH;
		}
		EBEFLBENJCM.Add(FAGMGGJEEDO.EBEFLBENJCM);
		if (FAGMGGJEEDO.NOEDJOGOIAD != 0)
		{
			NOEDJOGOIAD = FAGMGGJEEDO.NOEDJOGOIAD;
		}
		if (FAGMGGJEEDO.BHAJPJNBPGD != 0)
		{
			BHAJPJNBPGD = FAGMGGJEEDO.BHAJPJNBPGD;
		}
		if (FAGMGGJEEDO.NNBJOIMEMDL != 0)
		{
			NNBJOIMEMDL = FAGMGGJEEDO.NNBJOIMEMDL;
		}
		if (FAGMGGJEEDO.KHMEFNKMCMB != 0)
		{
			KHMEFNKMCMB = FAGMGGJEEDO.KHMEFNKMCMB;
		}
		if (FAGMGGJEEDO.MBHMNIEFNAN != 0)
		{
			MBHMNIEFNAN = FAGMGGJEEDO.MBHMNIEFNAN;
		}
		if (FAGMGGJEEDO.OPLEPAMMMMK)
		{
			OPLEPAMMMMK = FAGMGGJEEDO.OPLEPAMMMMK;
		}
		if (FAGMGGJEEDO.CDNMGOFJLJB)
		{
			CDNMGOFJLJB = FAGMGGJEEDO.CDNMGOFJLJB;
		}
		if (FAGMGGJEEDO.DDNIBBPBPMK != 0)
		{
			DDNIBBPBPMK = FAGMGGJEEDO.DDNIBBPBPMK;
		}
		if (FAGMGGJEEDO.GPEIBKIDEAB)
		{
			GPEIBKIDEAB = FAGMGGJEEDO.GPEIBKIDEAB;
		}
		if (FAGMGGJEEDO.LNFKMOPKNJL != 0)
		{
			LNFKMOPKNJL = FAGMGGJEEDO.LNFKMOPKNJL;
		}
		if (FAGMGGJEEDO.DCJNGANJCLI != 0)
		{
			DCJNGANJCLI = FAGMGGJEEDO.DCJNGANJCLI;
		}
		if (FAGMGGJEEDO.ICNEKOJJHDF != 0)
		{
			ICNEKOJJHDF = FAGMGGJEEDO.ICNEKOJJHDF;
		}
		if (FAGMGGJEEDO.ELLHJGEMNNM)
		{
			ELLHJGEMNNM = FAGMGGJEEDO.ELLHJGEMNNM;
		}
		if (FAGMGGJEEDO.CIEHEBMIHBE)
		{
			CIEHEBMIHBE = FAGMGGJEEDO.CIEHEBMIHBE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (EIPOANPLGHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIPOANPLGHL);
		}
		if (NGLAIHELGOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGLAIHELGOE);
		}
		if (PHDALECIGMP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PHDALECIGMP);
		}
		if (BPMPCJGFGAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BPMPCJGFGAH);
		}
		if (OLFFCCHBKAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLFFCCHBKAN);
		}
		num += MHGLGBAJKOK.CalculateSize(IKKJNNMEIPK);
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KPHNDBDKJAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHNDBDKJAB);
		}
		if (DDJPNFGGGFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDJPNFGGGFE);
		}
		if (EJHLDJMMOCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJHLDJMMOCH);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (FEDLEJAAFMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEDLEJAAFMH);
		}
		num += EBEFLBENJCM.CalculateSize(ALNPOPDPLEB);
		if (NOEDJOGOIAD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NOEDJOGOIAD);
		}
		if (BHAJPJNBPGD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BHAJPJNBPGD);
		}
		if (NNBJOIMEMDL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NNBJOIMEMDL);
		}
		if (KHMEFNKMCMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KHMEFNKMCMB);
		}
		if (MBHMNIEFNAN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MBHMNIEFNAN);
		}
		if (OPLEPAMMMMK)
		{
			num += 3;
		}
		if (CDNMGOFJLJB)
		{
			num += 3;
		}
		if (DDNIBBPBPMK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DDNIBBPBPMK);
		}
		if (GPEIBKIDEAB)
		{
			num += 3;
		}
		if (LNFKMOPKNJL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LNFKMOPKNJL);
		}
		if (DCJNGANJCLI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DCJNGANJCLI);
		}
		if (ICNEKOJJHDF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ICNEKOJJHDF);
		}
		if (ELLHJGEMNNM)
		{
			num += 3;
		}
		if (CIEHEBMIHBE)
		{
			num += 3;
		}
		if (IILPPJKCLIO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MKKFBLBNOOI(MKKFBLBNOOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		BEOMCLPGLJC = FAGMGGJEEDO.BEOMCLPGLJC;
		MAGIMEHJIPI = FAGMGGJEEDO.MAGIMEHJIPI;
		EGLEDELKIPA = FAGMGGJEEDO.EGLEDELKIPA;
		BMNHCAPCCKI = FAGMGGJEEDO.BMNHCAPCCKI;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		MHGLGBAJKOK = FAGMGGJEEDO.MHGLGBAJKOK.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DBDOIAELDGB = FAGMGGJEEDO.DBDOIAELDGB;
		NOLABMPDGOC = FAGMGGJEEDO.NOLABMPDGOC;
		JEFCDHDLOOK = FAGMGGJEEDO.JEFCDHDLOOK;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		IBBEICPHGFM = FAGMGGJEEDO.IBBEICPHGFM;
		EBEFLBENJCM = FAGMGGJEEDO.EBEFLBENJCM.Clone();
		PDEIPFCEKHH = FAGMGGJEEDO.PDEIPFCEKHH;
		OABEMNFNPNP = FAGMGGJEEDO.OABEMNFNPNP;
		OGMDPLKAOCG = FAGMGGJEEDO.OGMDPLKAOCG;
		ODKHGHNDNIH = FAGMGGJEEDO.ODKHGHNDNIH;
		ENOELMCADMI = FAGMGGJEEDO.ENOELMCADMI;
		OIFCHFBBCJN = FAGMGGJEEDO.OIFCHFBBCJN;
		PJPPLCEJPFO = FAGMGGJEEDO.PJPPLCEJPFO;
		HHLFNHKMFKI = FAGMGGJEEDO.HHLFNHKMFKI;
		CICBKBLCAKN = FAGMGGJEEDO.CICBKBLCAKN;
		AMNOKHGPHMK = FAGMGGJEEDO.AMNOKHGPHMK;
		BPNJHLHPKEH = FAGMGGJEEDO.BPNJHLHPKEH;
		OAMLGKGLPGL = FAGMGGJEEDO.OAMLGKGLPGL;
		PBKIOIKLDCC = FAGMGGJEEDO.PBKIOIKLDCC;
		BANHDABFAFL = FAGMGGJEEDO.BANHDABFAFL;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 34u:
				EIPOANPLGHL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NGLAIHELGOE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				PHDALECIGMP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BPMPCJGFGAH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				MHGLGBAJKOK.AddEntriesFrom(NJLELAOLJLP, IKKJNNMEIPK);
				break;
			case 80u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KPHNDBDKJAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DDJPNFGGGFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				EJHLDJMMOCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				FEDLEJAAFMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
			case 130u:
				EBEFLBENJCM.AddEntriesFrom(NJLELAOLJLP, ALNPOPDPLEB);
				break;
			case 136u:
				NOEDJOGOIAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				BHAJPJNBPGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				NNBJOIMEMDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				KHMEFNKMCMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				MBHMNIEFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				OPLEPAMMMMK = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				CDNMGOFJLJB = NJLELAOLJLP.ReadBool();
				break;
			case 192u:
				DDNIBBPBPMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				GPEIBKIDEAB = NJLELAOLJLP.ReadBool();
				break;
			case 208u:
				LNFKMOPKNJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				DCJNGANJCLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				ICNEKOJJHDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				ELLHJGEMNNM = NJLELAOLJLP.ReadBool();
				break;
			case 240u:
				CIEHEBMIHBE = NJLELAOLJLP.ReadBool();
				break;
			case 248u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MKKFBLBNOOI Clone()
	{
		return new MKKFBLBNOOI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (EIPOANPLGHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EIPOANPLGHL);
		}
		if (NGLAIHELGOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NGLAIHELGOE);
		}
		if (PHDALECIGMP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(PHDALECIGMP);
		}
		if (BPMPCJGFGAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BPMPCJGFGAH);
		}
		if (OLFFCCHBKAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OLFFCCHBKAN);
		}
		MHGLGBAJKOK.WriteTo(PIDKCNDGKEF, IKKJNNMEIPK);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KPHNDBDKJAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KPHNDBDKJAB);
		}
		if (DDJPNFGGGFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DDJPNFGGGFE);
		}
		if (EJHLDJMMOCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(EJHLDJMMOCH);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (FEDLEJAAFMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(FEDLEJAAFMH);
		}
		EBEFLBENJCM.WriteTo(PIDKCNDGKEF, ALNPOPDPLEB);
		if (NOEDJOGOIAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(NOEDJOGOIAD);
		}
		if (BHAJPJNBPGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(BHAJPJNBPGD);
		}
		if (NNBJOIMEMDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(NNBJOIMEMDL);
		}
		if (KHMEFNKMCMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(KHMEFNKMCMB);
		}
		if (MBHMNIEFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(MBHMNIEFNAN);
		}
		if (OPLEPAMMMMK)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(OPLEPAMMMMK);
		}
		if (CDNMGOFJLJB)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteBool(CDNMGOFJLJB);
		}
		if (DDNIBBPBPMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(DDNIBBPBPMK);
		}
		if (GPEIBKIDEAB)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteBool(GPEIBKIDEAB);
		}
		if (LNFKMOPKNJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(LNFKMOPKNJL);
		}
		if (DCJNGANJCLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(DCJNGANJCLI);
		}
		if (ICNEKOJJHDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(ICNEKOJJHDF);
		}
		if (ELLHJGEMNNM)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteBool(ELLHJGEMNNM);
		}
		if (CIEHEBMIHBE)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteBool(CIEHEBMIHBE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKKFBLBNOOI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (EIPOANPLGHL.Length != 0)
		{
			num ^= EIPOANPLGHL.GetHashCode();
		}
		if (NGLAIHELGOE.Length != 0)
		{
			num ^= NGLAIHELGOE.GetHashCode();
		}
		if (PHDALECIGMP.Length != 0)
		{
			num ^= PHDALECIGMP.GetHashCode();
		}
		if (BPMPCJGFGAH.Length != 0)
		{
			num ^= BPMPCJGFGAH.GetHashCode();
		}
		if (OLFFCCHBKAN != 0)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		num ^= GHNANCLMLEJ.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KPHNDBDKJAB != 0)
		{
			num ^= KPHNDBDKJAB.GetHashCode();
		}
		if (DDJPNFGGGFE != 0)
		{
			num ^= DDJPNFGGGFE.GetHashCode();
		}
		if (EJHLDJMMOCH != 0)
		{
			num ^= EJHLDJMMOCH.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (FEDLEJAAFMH != 0)
		{
			num ^= FEDLEJAAFMH.GetHashCode();
		}
		num ^= EBEFLBENJCM.GetHashCode();
		if (NOEDJOGOIAD != 0)
		{
			num ^= NOEDJOGOIAD.GetHashCode();
		}
		if (BHAJPJNBPGD != 0)
		{
			num ^= BHAJPJNBPGD.GetHashCode();
		}
		if (NNBJOIMEMDL != 0)
		{
			num ^= NNBJOIMEMDL.GetHashCode();
		}
		if (KHMEFNKMCMB != 0)
		{
			num ^= KHMEFNKMCMB.GetHashCode();
		}
		if (MBHMNIEFNAN != 0)
		{
			num ^= MBHMNIEFNAN.GetHashCode();
		}
		if (OPLEPAMMMMK)
		{
			num ^= OPLEPAMMMMK.GetHashCode();
		}
		if (CDNMGOFJLJB)
		{
			num ^= CDNMGOFJLJB.GetHashCode();
		}
		if (DDNIBBPBPMK != 0)
		{
			num ^= DDNIBBPBPMK.GetHashCode();
		}
		if (GPEIBKIDEAB)
		{
			num ^= GPEIBKIDEAB.GetHashCode();
		}
		if (LNFKMOPKNJL != 0)
		{
			num ^= LNFKMOPKNJL.GetHashCode();
		}
		if (DCJNGANJCLI != 0)
		{
			num ^= DCJNGANJCLI.GetHashCode();
		}
		if (ICNEKOJJHDF != 0)
		{
			num ^= ICNEKOJJHDF.GetHashCode();
		}
		if (ELLHJGEMNNM)
		{
			num ^= ELLHJGEMNNM.GetHashCode();
		}
		if (CIEHEBMIHBE)
		{
			num ^= CIEHEBMIHBE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		return num;
	}
}
