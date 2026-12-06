using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMONOMMLEJI : FNJFJGIKAEC, IMessage<AMONOMMLEJI>, IMessage, IEquatable<AMONOMMLEJI>, IDeepCloneable<AMONOMMLEJI>
{
	private static readonly MessageParser<AMONOMMLEJI> MMNJJHHIGGP = new MessageParser<AMONOMMLEJI>(() => new AMONOMMLEJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KAIEEOIJJLI = 3;

	private JPKBLHJDOAI JLDLJADMKEM;

	public const int PAAJIHLNFPO = 4;

	private JPKBLHJDOAI PCNBIBKJLHL;

	public const int OCDOCLKFIBM = 5;

	private JPKBLHJDOAI LPGFGENCDBE;

	public const int DGGGMMDLHCE = 6;

	private uint NONMHGHFFIC;

	public const int KGIOBLPPIMB = 7;

	private uint GKMMOJBGELA;

	public const int NBFJNMELDCD = 8;

	private uint ACLHJDGEIBN;

	public const int EEKNOFPCPBP = 9;

	private static readonly MapField<uint, uint>.Codec AEFIKEPNFNM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> MDILLEJKOKH = new MapField<uint, uint>();

	public const int BHGMGMBAPHC = 10;

	private static readonly MapField<uint, uint>.Codec BJGACHLPGCI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> AEMGNLBAICJ = new MapField<uint, uint>();

	public const int GPAHCEKJFDJ = 11;

	private uint KNKIHEFAGNA;

	public const int EPJEPKPLPGI = 12;

	private uint GDMFDLOJJIA;

	public const int FHFFKACOPEI = 13;

	private string JJNIFALOBBE = "";

	public const int KOIEHDIIEEG = 14;

	private string OMNADIGDMJP = "";

	public const int LMPJMEHJNPK = 15;

	private uint EDNCINPLOGM;

	public const int DJBKBDCPAJP = 16;

	private uint EMGNMLJGIIB;

	public const int OJBKFCEOLEF = 17;

	private uint AHAECOLONJN;

	public const int HMKMKMEDAEA = 18;

	private uint CBFDIKAIPLM;

	public const int DFBCCPFACNE = 19;

	private uint EMGAPBHCLFM;

	public const int MBKDANLEPDK = 20;

	private uint GCMIOPOCHGH;

	public const int DFPOHCEMPHL = 21;

	private uint IKKOELLJELJ;

	[DebuggerNonUserCode]
	public static MessageParser<AMONOMMLEJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpSeasonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI PGBBKGABKFO
	{
		get
		{
			return JLDLJADMKEM;
		}
		set
		{
			JLDLJADMKEM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EOBIEGONHMH
	{
		get
		{
			return PCNBIBKJLHL;
		}
		set
		{
			PCNBIBKJLHL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KCIIGLOBNIK
	{
		get
		{
			return LPGFGENCDBE;
		}
		set
		{
			LPGFGENCDBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLJJGAPPFFH
	{
		get
		{
			return GKMMOJBGELA;
		}
		set
		{
			GKMMOJBGELA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGKGOLIALCN
	{
		get
		{
			return ACLHJDGEIBN;
		}
		set
		{
			ACLHJDGEIBN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GICJJDPCHNE => MDILLEJKOKH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGNCOIHEMFO => AEMGNLBAICJ;

	[DebuggerNonUserCode]
	public uint PCILPNCKCPP
	{
		get
		{
			return KNKIHEFAGNA;
		}
		set
		{
			KNKIHEFAGNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBPIAOGCMFA
	{
		get
		{
			return GDMFDLOJJIA;
		}
		set
		{
			GDMFDLOJJIA = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHKPNICICFJ
	{
		get
		{
			return JJNIFALOBBE;
		}
		set
		{
			JJNIFALOBBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HMPFDBLNPOG
	{
		get
		{
			return OMNADIGDMJP;
		}
		set
		{
			OMNADIGDMJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IGHEDGIKLDA
	{
		get
		{
			return EDNCINPLOGM;
		}
		set
		{
			EDNCINPLOGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JLAFJELPOHM
	{
		get
		{
			return EMGNMLJGIIB;
		}
		set
		{
			EMGNMLJGIIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOIIKNBKLFM
	{
		get
		{
			return AHAECOLONJN;
		}
		set
		{
			AHAECOLONJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FCBOHMEELBF
	{
		get
		{
			return CBFDIKAIPLM;
		}
		set
		{
			CBFDIKAIPLM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLBCJGMNILB
	{
		get
		{
			return EMGAPBHCLFM;
		}
		set
		{
			EMGAPBHCLFM = value;
		}
	}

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
	public uint PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JOFALFADDFL => PGBBKGABKFO;

	public JPKBLHJDOAI HEMGPJOFHHP => EOBIEGONHMH;

	public JPKBLHJDOAI DKBGIGGMKEP => KCIIGLOBNIK;

	public uint BNMOFKOHMOO => PCMMOEJPPCC;

	public uint POHKEEJENDH => BLJJGAPPFFH;

	public uint HNJKBGPGMCB => PGKGOLIALCN;

	public MapField<uint, uint> MHCMBJDGLPF => GICJJDPCHNE;

	public MapField<uint, uint> PMDIMCANGEL => AGNCOIHEMFO;

	public uint LDEGPPKONFJ => PCILPNCKCPP;

	public uint DAFFLHBBLIM => BBPIAOGCMFA;

	public string MLBCNIFLDOB => BHKPNICICFJ;

	public string KEPMCHGAHIE => HMPFDBLNPOG;

	public uint CABDPFHGBFC => IGHEDGIKLDA;

	public uint EFLLBMCNNLC => JLAFJELPOHM;

	public uint GADMGIBMMOA => AOIIKNBKLFM;

	public uint EBBEGHBFHKI => FCBOHMEELBF;

	public uint LLDEJBHFFOD => KLBCJGMNILB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	[DebuggerNonUserCode]
	public AMONOMMLEJI(AMONOMMLEJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PGBBKGABKFO = ((FAGMGGJEEDO.JLDLJADMKEM != null) ? FAGMGGJEEDO.PGBBKGABKFO.Clone() : null);
		EOBIEGONHMH = ((FAGMGGJEEDO.PCNBIBKJLHL != null) ? FAGMGGJEEDO.EOBIEGONHMH.Clone() : null);
		KCIIGLOBNIK = ((FAGMGGJEEDO.LPGFGENCDBE != null) ? FAGMGGJEEDO.KCIIGLOBNIK.Clone() : null);
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		GKMMOJBGELA = FAGMGGJEEDO.GKMMOJBGELA;
		ACLHJDGEIBN = FAGMGGJEEDO.ACLHJDGEIBN;
		MDILLEJKOKH = FAGMGGJEEDO.MDILLEJKOKH.Clone();
		AEMGNLBAICJ = FAGMGGJEEDO.AEMGNLBAICJ.Clone();
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
		GDMFDLOJJIA = FAGMGGJEEDO.GDMFDLOJJIA;
		JJNIFALOBBE = FAGMGGJEEDO.JJNIFALOBBE;
		OMNADIGDMJP = FAGMGGJEEDO.OMNADIGDMJP;
		EDNCINPLOGM = FAGMGGJEEDO.EDNCINPLOGM;
		EMGNMLJGIIB = FAGMGGJEEDO.EMGNMLJGIIB;
		AHAECOLONJN = FAGMGGJEEDO.AHAECOLONJN;
		CBFDIKAIPLM = FAGMGGJEEDO.CBFDIKAIPLM;
		EMGAPBHCLFM = FAGMGGJEEDO.EMGAPBHCLFM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMONOMMLEJI FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.JLDLJADMKEM != null)
		{
			if (JLDLJADMKEM == null)
			{
				JLDLJADMKEM = new JPKBLHJDOAI();
			}
			PGBBKGABKFO.MergeFrom(FAGMGGJEEDO.PGBBKGABKFO);
		}
		if (FAGMGGJEEDO.PCNBIBKJLHL != null)
		{
			if (PCNBIBKJLHL == null)
			{
				PCNBIBKJLHL = new JPKBLHJDOAI();
			}
			EOBIEGONHMH.MergeFrom(FAGMGGJEEDO.EOBIEGONHMH);
		}
		if (FAGMGGJEEDO.LPGFGENCDBE != null)
		{
			if (LPGFGENCDBE == null)
			{
				LPGFGENCDBE = new JPKBLHJDOAI();
			}
			KCIIGLOBNIK.MergeFrom(FAGMGGJEEDO.KCIIGLOBNIK);
		}
		if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
		{
			PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
		}
		if (FAGMGGJEEDO.BLJJGAPPFFH != 0)
		{
			BLJJGAPPFFH = FAGMGGJEEDO.BLJJGAPPFFH;
		}
		if (FAGMGGJEEDO.PGKGOLIALCN != 0)
		{
			PGKGOLIALCN = FAGMGGJEEDO.PGKGOLIALCN;
		}
		MDILLEJKOKH.Add(FAGMGGJEEDO.MDILLEJKOKH);
		AEMGNLBAICJ.Add(FAGMGGJEEDO.AEMGNLBAICJ);
		if (FAGMGGJEEDO.PCILPNCKCPP != 0)
		{
			PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
		}
		if (FAGMGGJEEDO.BBPIAOGCMFA != 0)
		{
			BBPIAOGCMFA = FAGMGGJEEDO.BBPIAOGCMFA;
		}
		if (FAGMGGJEEDO.BHKPNICICFJ.Length != 0)
		{
			BHKPNICICFJ = FAGMGGJEEDO.BHKPNICICFJ;
		}
		if (FAGMGGJEEDO.HMPFDBLNPOG.Length != 0)
		{
			HMPFDBLNPOG = FAGMGGJEEDO.HMPFDBLNPOG;
		}
		if (FAGMGGJEEDO.IGHEDGIKLDA != 0)
		{
			IGHEDGIKLDA = FAGMGGJEEDO.IGHEDGIKLDA;
		}
		if (FAGMGGJEEDO.JLAFJELPOHM != 0)
		{
			JLAFJELPOHM = FAGMGGJEEDO.JLAFJELPOHM;
		}
		if (FAGMGGJEEDO.AOIIKNBKLFM != 0)
		{
			AOIIKNBKLFM = FAGMGGJEEDO.AOIIKNBKLFM;
		}
		if (FAGMGGJEEDO.FCBOHMEELBF != 0)
		{
			FCBOHMEELBF = FAGMGGJEEDO.FCBOHMEELBF;
		}
		if (FAGMGGJEEDO.KLBCJGMNILB != 0)
		{
			KLBCJGMNILB = FAGMGGJEEDO.KLBCJGMNILB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PPENAMBEDPK != 0)
		{
			PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMONOMMLEJI);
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
		if (JLDLJADMKEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGBBKGABKFO);
		}
		if (PCNBIBKJLHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOBIEGONHMH);
		}
		if (LPGFGENCDBE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KCIIGLOBNIK);
		}
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJJGAPPFFH);
		}
		if (PGKGOLIALCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGKGOLIALCN);
		}
		num += MDILLEJKOKH.CalculateSize(AEFIKEPNFNM);
		num += AEMGNLBAICJ.CalculateSize(BJGACHLPGCI);
		if (PCILPNCKCPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
		}
		if (BBPIAOGCMFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBPIAOGCMFA);
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHKPNICICFJ);
		}
		if (HMPFDBLNPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMPFDBLNPOG);
		}
		if (IGHEDGIKLDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGHEDGIKLDA);
		}
		if (JLAFJELPOHM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JLAFJELPOHM);
		}
		if (AOIIKNBKLFM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AOIIKNBKLFM);
		}
		if (FCBOHMEELBF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FCBOHMEELBF);
		}
		if (KLBCJGMNILB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KLBCJGMNILB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PPENAMBEDPK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		return num;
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
				if (JLDLJADMKEM == null)
				{
					JLDLJADMKEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JLDLJADMKEM);
				break;
			case 34u:
				if (PCNBIBKJLHL == null)
				{
					PCNBIBKJLHL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PCNBIBKJLHL);
				break;
			case 42u:
				if (LPGFGENCDBE == null)
				{
					LPGFGENCDBE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LPGFGENCDBE);
				break;
			case 48u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BLJJGAPPFFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PGKGOLIALCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				MDILLEJKOKH.AddEntriesFrom(NJLELAOLJLP, AEFIKEPNFNM);
				break;
			case 82u:
				AEMGNLBAICJ.AddEntriesFrom(NJLELAOLJLP, BJGACHLPGCI);
				break;
			case 88u:
				PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BBPIAOGCMFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				BHKPNICICFJ = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				HMPFDBLNPOG = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				IGHEDGIKLDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				JLAFJELPOHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				AOIIKNBKLFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				FCBOHMEELBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				KLBCJGMNILB = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMONOMMLEJI()
	{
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
		if (JLDLJADMKEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PGBBKGABKFO);
		}
		if (PCNBIBKJLHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EOBIEGONHMH);
		}
		if (LPGFGENCDBE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KCIIGLOBNIK);
		}
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BLJJGAPPFFH);
		}
		if (PGKGOLIALCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PGKGOLIALCN);
		}
		MDILLEJKOKH.WriteTo(PIDKCNDGKEF, AEFIKEPNFNM);
		AEMGNLBAICJ.WriteTo(PIDKCNDGKEF, BJGACHLPGCI);
		if (PCILPNCKCPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
		}
		if (BBPIAOGCMFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BBPIAOGCMFA);
		}
		if (BHKPNICICFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(BHKPNICICFJ);
		}
		if (HMPFDBLNPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(HMPFDBLNPOG);
		}
		if (IGHEDGIKLDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(IGHEDGIKLDA);
		}
		if (JLAFJELPOHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(JLAFJELPOHM);
		}
		if (AOIIKNBKLFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(AOIIKNBKLFM);
		}
		if (FCBOHMEELBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(FCBOHMEELBF);
		}
		if (KLBCJGMNILB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(KLBCJGMNILB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
	}

	[DebuggerNonUserCode]
	public AMONOMMLEJI Clone()
	{
		return new AMONOMMLEJI(this);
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
		if (JLDLJADMKEM != null)
		{
			num ^= PGBBKGABKFO.GetHashCode();
		}
		if (PCNBIBKJLHL != null)
		{
			num ^= EOBIEGONHMH.GetHashCode();
		}
		if (LPGFGENCDBE != null)
		{
			num ^= KCIIGLOBNIK.GetHashCode();
		}
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (BLJJGAPPFFH != 0)
		{
			num ^= BLJJGAPPFFH.GetHashCode();
		}
		if (PGKGOLIALCN != 0)
		{
			num ^= PGKGOLIALCN.GetHashCode();
		}
		num ^= GICJJDPCHNE.GetHashCode();
		num ^= AGNCOIHEMFO.GetHashCode();
		if (PCILPNCKCPP != 0)
		{
			num ^= PCILPNCKCPP.GetHashCode();
		}
		if (BBPIAOGCMFA != 0)
		{
			num ^= BBPIAOGCMFA.GetHashCode();
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num ^= BHKPNICICFJ.GetHashCode();
		}
		if (HMPFDBLNPOG.Length != 0)
		{
			num ^= HMPFDBLNPOG.GetHashCode();
		}
		if (IGHEDGIKLDA != 0)
		{
			num ^= IGHEDGIKLDA.GetHashCode();
		}
		if (JLAFJELPOHM != 0)
		{
			num ^= JLAFJELPOHM.GetHashCode();
		}
		if (AOIIKNBKLFM != 0)
		{
			num ^= AOIIKNBKLFM.GetHashCode();
		}
		if (FCBOHMEELBF != 0)
		{
			num ^= FCBOHMEELBF.GetHashCode();
		}
		if (KLBCJGMNILB != 0)
		{
			num ^= KLBCJGMNILB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AMONOMMLEJI FAGMGGJEEDO)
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
		if (!object.Equals(PGBBKGABKFO, FAGMGGJEEDO.PGBBKGABKFO))
		{
			return false;
		}
		if (!object.Equals(EOBIEGONHMH, FAGMGGJEEDO.EOBIEGONHMH))
		{
			return false;
		}
		if (!object.Equals(KCIIGLOBNIK, FAGMGGJEEDO.KCIIGLOBNIK))
		{
			return false;
		}
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (BLJJGAPPFFH != FAGMGGJEEDO.BLJJGAPPFFH)
		{
			return false;
		}
		if (PGKGOLIALCN != FAGMGGJEEDO.PGKGOLIALCN)
		{
			return false;
		}
		if (!GICJJDPCHNE.Equals(FAGMGGJEEDO.GICJJDPCHNE))
		{
			return false;
		}
		if (!AGNCOIHEMFO.Equals(FAGMGGJEEDO.AGNCOIHEMFO))
		{
			return false;
		}
		if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
		{
			return false;
		}
		if (BBPIAOGCMFA != FAGMGGJEEDO.BBPIAOGCMFA)
		{
			return false;
		}
		if (BHKPNICICFJ != FAGMGGJEEDO.BHKPNICICFJ)
		{
			return false;
		}
		if (HMPFDBLNPOG != FAGMGGJEEDO.HMPFDBLNPOG)
		{
			return false;
		}
		if (IGHEDGIKLDA != FAGMGGJEEDO.IGHEDGIKLDA)
		{
			return false;
		}
		if (JLAFJELPOHM != FAGMGGJEEDO.JLAFJELPOHM)
		{
			return false;
		}
		if (AOIIKNBKLFM != FAGMGGJEEDO.AOIIKNBKLFM)
		{
			return false;
		}
		if (FCBOHMEELBF != FAGMGGJEEDO.FCBOHMEELBF)
		{
			return false;
		}
		if (KLBCJGMNILB != FAGMGGJEEDO.KLBCJGMNILB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PPENAMBEDPK != FAGMGGJEEDO.PPENAMBEDPK)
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
