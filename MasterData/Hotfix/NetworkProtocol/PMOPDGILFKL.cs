using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PMOPDGILFKL : IMessage<PMOPDGILFKL>, IMessage, IEquatable<PMOPDGILFKL>, IDeepCloneable<PMOPDGILFKL>, IBufferMessage
{
	private static readonly MessageParser<PMOPDGILFKL> MMNJJHHIGGP = new MessageParser<PMOPDGILFKL>(() => new PMOPDGILFKL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int MONDHPCNJKI = 2;

	private CAEGLBFAMDG CEKLNLFLDNM;

	public const int KENMCMOHGLD = 3;

	private CHFAHGALBGD DIKJFGNCKIM;

	public const int DGCFEKDPCGF = 4;

	private uint KFJGJLMFAFP;

	public const int JCJOABIDPPM = 5;

	private uint ILKIBLGFBHE;

	public const int JMCJEGIBDFJ = 6;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int MIOFLKBHLDN = 8;

	private OJMHOAEIGGP OJICPADLFGC;

	public const int LIBANPBHOCE = 9;

	private string JAJJKNBLKKM = "";

	public const int LEIELNEENLP = 10;

	private string PPGHJIPJJCG = "";

	public const int DONENAMGJOF = 11;

	private string OKAHPFHGICI = "";

	public const int JHIGGKGDABI = 12;

	private string BABGACACLHI = "";

	public const int LFCNFINBELN = 13;

	private string MJNGCJFFEKE = "";

	public const int EGMMAFAEJOB = 14;

	private string FNJAFDIBDLK = "";

	public const int GHLPGLMLKEG = 15;

	private uint AFIEKLAFENK;

	public const int IDDNPEIEHDO = 16;

	private uint CMKHAPCDGJO;

	public const int GMFPOEBMEOP = 17;

	private int LHPGKOOHJLE;

	public const int LKMBKAAOIPK = 18;

	private int ONMEJPHDOOE;

	public const int FDFKBHBOOIE = 19;

	private int AHHNGKPIILF;

	public const int NBEDJHGLICA = 20;

	private EGMGADLHCKP AKMCAOAKOPC;

	public const int KIAOGPNDHEG = 21;

	private FAKAOGGEFPN FHMNLMKOPOC;

	public const int DLHJJACKHHE = 22;

	private ODNBGGKMOPJ IDKPFOOAKGM;

	public const int GNCPMHCGKPA = 23;

	private EKMDAFPJNFC NDBFFNCEBCE;

	public const int NLCFCDBLDOM = 24;

	private EAEGDPPNDIP FJKEHPOJMMH;

	public const int AAHFLAGEEGH = 25;

	private HKCJMMKJLOG DANADNGAOFA;

	public const int EDJBCEBEPJI = 26;

	private IEFDGCOJEMH DNJMIGIBNPO;

	public const int GNPOGMNJLGF = 27;

	private static readonly MapField<uint, int>.Codec DNDBBIHIGMG = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 218u);

	private readonly MapField<uint, int> PNLBGOIANHI = new MapField<uint, int>();

	public const int JPIDHACPFGK = 28;

	private CNBHDHJFNKP LOHKCKJENOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PMOPDGILFKL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFAHGALBGD DPFEACHMAFD
	{
		get
		{
			return DIKJFGNCKIM;
		}
		set
		{
			DIKJFGNCKIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NJPHIOHJBJJ
	{
		get
		{
			return KFJGJLMFAFP;
		}
		set
		{
			KFJGJLMFAFP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHOAEIGGP EPAFPMPPHOE
	{
		get
		{
			return OJICPADLFGC;
		}
		set
		{
			OJICPADLFGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string PIAIAMFOEND
	{
		get
		{
			return JAJJKNBLKKM;
		}
		set
		{
			JAJJKNBLKKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NBKKKJBMHMI
	{
		get
		{
			return PPGHJIPJJCG;
		}
		set
		{
			PPGHJIPJJCG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NBPPJHMEIBG
	{
		get
		{
			return OKAHPFHGICI;
		}
		set
		{
			OKAHPFHGICI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OKAALDIBBNG
	{
		get
		{
			return BABGACACLHI;
		}
		set
		{
			BABGACACLHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EENNFMCDAIE
	{
		get
		{
			return MJNGCJFFEKE;
		}
		set
		{
			MJNGCJFFEKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HBGMBEPNEAE
	{
		get
		{
			return FNJAFDIBDLK;
		}
		set
		{
			FNJAFDIBDLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JAKBEEPLLGA
	{
		get
		{
			return CMKHAPCDGJO;
		}
		set
		{
			CMKHAPCDGJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NCOHKANKFLD
	{
		get
		{
			return LHPGKOOHJLE;
		}
		set
		{
			LHPGKOOHJLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OOJBHIDABJL
	{
		get
		{
			return ONMEJPHDOOE;
		}
		set
		{
			ONMEJPHDOOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGMGADLHCKP DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN CEGOMBCLFEM
	{
		get
		{
			return FHMNLMKOPOC;
		}
		set
		{
			FHMNLMKOPOC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODNBGGKMOPJ AALKBLFIMHA
	{
		get
		{
			return IDKPFOOAKGM;
		}
		set
		{
			IDKPFOOAKGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKMDAFPJNFC JECFLJOHKCP
	{
		get
		{
			return NDBFFNCEBCE;
		}
		set
		{
			NDBFFNCEBCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAEGDPPNDIP HOHOBPPBMGA
	{
		get
		{
			return FJKEHPOJMMH;
		}
		set
		{
			FJKEHPOJMMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKCJMMKJLOG AAEFPNPCKAA
	{
		get
		{
			return DANADNGAOFA;
		}
		set
		{
			DANADNGAOFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEFDGCOJEMH BCMCIOCHGAE
	{
		get
		{
			return DNJMIGIBNPO;
		}
		set
		{
			DNJMIGIBNPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> MNLOBDNHMLN => PNLBGOIANHI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNBHDHJFNKP MGPPBBEBIFC
	{
		get
		{
			return LOHKCKJENOF;
		}
		set
		{
			LOHKCKJENOF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMOPDGILFKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new CAEGLBFAMDG();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.DIKJFGNCKIM != null)
		{
			if (DIKJFGNCKIM == null)
			{
				DPFEACHMAFD = new CHFAHGALBGD();
			}
			DPFEACHMAFD.MergeFrom(FAGMGGJEEDO.DPFEACHMAFD);
		}
		if (FAGMGGJEEDO.NJPHIOHJBJJ != 0)
		{
			NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
		}
		if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
		{
			DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.OJICPADLFGC != null)
		{
			if (OJICPADLFGC == null)
			{
				EPAFPMPPHOE = new OJMHOAEIGGP();
			}
			EPAFPMPPHOE.MergeFrom(FAGMGGJEEDO.EPAFPMPPHOE);
		}
		if (FAGMGGJEEDO.PIAIAMFOEND.Length != 0)
		{
			PIAIAMFOEND = FAGMGGJEEDO.PIAIAMFOEND;
		}
		if (FAGMGGJEEDO.NBKKKJBMHMI.Length != 0)
		{
			NBKKKJBMHMI = FAGMGGJEEDO.NBKKKJBMHMI;
		}
		if (FAGMGGJEEDO.NBPPJHMEIBG.Length != 0)
		{
			NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG;
		}
		if (FAGMGGJEEDO.OKAALDIBBNG.Length != 0)
		{
			OKAALDIBBNG = FAGMGGJEEDO.OKAALDIBBNG;
		}
		if (FAGMGGJEEDO.EENNFMCDAIE.Length != 0)
		{
			EENNFMCDAIE = FAGMGGJEEDO.EENNFMCDAIE;
		}
		if (FAGMGGJEEDO.HBGMBEPNEAE.Length != 0)
		{
			HBGMBEPNEAE = FAGMGGJEEDO.HBGMBEPNEAE;
		}
		if (FAGMGGJEEDO.APCHGALNNDA != 0)
		{
			APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
		}
		if (FAGMGGJEEDO.JAKBEEPLLGA != 0)
		{
			JAKBEEPLLGA = FAGMGGJEEDO.JAKBEEPLLGA;
		}
		if (FAGMGGJEEDO.NCOHKANKFLD != 0)
		{
			NCOHKANKFLD = FAGMGGJEEDO.NCOHKANKFLD;
		}
		if (FAGMGGJEEDO.OOJBHIDABJL != 0)
		{
			OOJBHIDABJL = FAGMGGJEEDO.OOJBHIDABJL;
		}
		if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
		{
			MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new EGMGADLHCKP();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.FHMNLMKOPOC != null)
		{
			if (FHMNLMKOPOC == null)
			{
				CEGOMBCLFEM = new FAKAOGGEFPN();
			}
			CEGOMBCLFEM.MergeFrom(FAGMGGJEEDO.CEGOMBCLFEM);
		}
		if (FAGMGGJEEDO.IDKPFOOAKGM != null)
		{
			if (IDKPFOOAKGM == null)
			{
				AALKBLFIMHA = new ODNBGGKMOPJ();
			}
			AALKBLFIMHA.MergeFrom(FAGMGGJEEDO.AALKBLFIMHA);
		}
		if (FAGMGGJEEDO.NDBFFNCEBCE != null)
		{
			if (NDBFFNCEBCE == null)
			{
				JECFLJOHKCP = new EKMDAFPJNFC();
			}
			JECFLJOHKCP.MergeFrom(FAGMGGJEEDO.JECFLJOHKCP);
		}
		if (FAGMGGJEEDO.FJKEHPOJMMH != null)
		{
			if (FJKEHPOJMMH == null)
			{
				HOHOBPPBMGA = new EAEGDPPNDIP();
			}
			HOHOBPPBMGA.MergeFrom(FAGMGGJEEDO.HOHOBPPBMGA);
		}
		if (FAGMGGJEEDO.DANADNGAOFA != null)
		{
			if (DANADNGAOFA == null)
			{
				AAEFPNPCKAA = new HKCJMMKJLOG();
			}
			AAEFPNPCKAA.MergeFrom(FAGMGGJEEDO.AAEFPNPCKAA);
		}
		if (FAGMGGJEEDO.DNJMIGIBNPO != null)
		{
			if (DNJMIGIBNPO == null)
			{
				BCMCIOCHGAE = new IEFDGCOJEMH();
			}
			BCMCIOCHGAE.MergeFrom(FAGMGGJEEDO.BCMCIOCHGAE);
		}
		PNLBGOIANHI.Add(FAGMGGJEEDO.PNLBGOIANHI);
		if (FAGMGGJEEDO.LOHKCKJENOF != null)
		{
			if (LOHKCKJENOF == null)
			{
				MGPPBBEBIFC = new CNBHDHJFNKP();
			}
			MGPPBBEBIFC.MergeFrom(FAGMGGJEEDO.MGPPBBEBIFC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMOPDGILFKL(PMOPDGILFKL FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		DIKJFGNCKIM = ((FAGMGGJEEDO.DIKJFGNCKIM != null) ? FAGMGGJEEDO.DIKJFGNCKIM.Clone() : null);
		KFJGJLMFAFP = FAGMGGJEEDO.KFJGJLMFAFP;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		OJICPADLFGC = ((FAGMGGJEEDO.OJICPADLFGC != null) ? FAGMGGJEEDO.OJICPADLFGC.Clone() : null);
		JAJJKNBLKKM = FAGMGGJEEDO.JAJJKNBLKKM;
		PPGHJIPJJCG = FAGMGGJEEDO.PPGHJIPJJCG;
		OKAHPFHGICI = FAGMGGJEEDO.OKAHPFHGICI;
		BABGACACLHI = FAGMGGJEEDO.BABGACACLHI;
		MJNGCJFFEKE = FAGMGGJEEDO.MJNGCJFFEKE;
		FNJAFDIBDLK = FAGMGGJEEDO.FNJAFDIBDLK;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		LHPGKOOHJLE = FAGMGGJEEDO.LHPGKOOHJLE;
		ONMEJPHDOOE = FAGMGGJEEDO.ONMEJPHDOOE;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		FHMNLMKOPOC = ((FAGMGGJEEDO.FHMNLMKOPOC != null) ? FAGMGGJEEDO.FHMNLMKOPOC.Clone() : null);
		IDKPFOOAKGM = ((FAGMGGJEEDO.IDKPFOOAKGM != null) ? FAGMGGJEEDO.IDKPFOOAKGM.Clone() : null);
		NDBFFNCEBCE = ((FAGMGGJEEDO.NDBFFNCEBCE != null) ? FAGMGGJEEDO.NDBFFNCEBCE.Clone() : null);
		FJKEHPOJMMH = ((FAGMGGJEEDO.FJKEHPOJMMH != null) ? FAGMGGJEEDO.FJKEHPOJMMH.Clone() : null);
		DANADNGAOFA = ((FAGMGGJEEDO.DANADNGAOFA != null) ? FAGMGGJEEDO.DANADNGAOFA.Clone() : null);
		DNJMIGIBNPO = ((FAGMGGJEEDO.DNJMIGIBNPO != null) ? FAGMGGJEEDO.DNJMIGIBNPO.Clone() : null);
		PNLBGOIANHI = FAGMGGJEEDO.PNLBGOIANHI.Clone();
		LOHKCKJENOF = ((FAGMGGJEEDO.LOHKCKJENOF != null) ? FAGMGGJEEDO.LOHKCKJENOF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (DIKJFGNCKIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DPFEACHMAFD);
		}
		if (NJPHIOHJBJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NJPHIOHJBJJ);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (OJICPADLFGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(EPAFPMPPHOE);
		}
		if (PIAIAMFOEND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PIAIAMFOEND);
		}
		if (NBKKKJBMHMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (JAKBEEPLLGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(JAKBEEPLLGA);
		}
		if (NCOHKANKFLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteInt32(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt32(MNLPMGLNLEE);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (FHMNLMKOPOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(CEGOMBCLFEM);
		}
		if (IDKPFOOAKGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(AALKBLFIMHA);
		}
		if (NDBFFNCEBCE != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(JECFLJOHKCP);
		}
		if (FJKEHPOJMMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(HOHOBPPBMGA);
		}
		if (DANADNGAOFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(AAEFPNPCKAA);
		}
		if (DNJMIGIBNPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(BCMCIOCHGAE);
		}
		PNLBGOIANHI.WriteTo(ref PIDKCNDGKEF, DNDBBIHIGMG);
		if (LOHKCKJENOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(MGPPBBEBIFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMOPDGILFKL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMOPDGILFKL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMOPDGILFKL Clone()
	{
		return new PMOPDGILFKL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PMOPDGILFKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (!object.Equals(DPFEACHMAFD, FAGMGGJEEDO.DPFEACHMAFD))
		{
			return false;
		}
		if (NJPHIOHJBJJ != FAGMGGJEEDO.NJPHIOHJBJJ)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(EPAFPMPPHOE, FAGMGGJEEDO.EPAFPMPPHOE))
		{
			return false;
		}
		if (PIAIAMFOEND != FAGMGGJEEDO.PIAIAMFOEND)
		{
			return false;
		}
		if (NBKKKJBMHMI != FAGMGGJEEDO.NBKKKJBMHMI)
		{
			return false;
		}
		if (NBPPJHMEIBG != FAGMGGJEEDO.NBPPJHMEIBG)
		{
			return false;
		}
		if (OKAALDIBBNG != FAGMGGJEEDO.OKAALDIBBNG)
		{
			return false;
		}
		if (EENNFMCDAIE != FAGMGGJEEDO.EENNFMCDAIE)
		{
			return false;
		}
		if (HBGMBEPNEAE != FAGMGGJEEDO.HBGMBEPNEAE)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (JAKBEEPLLGA != FAGMGGJEEDO.JAKBEEPLLGA)
		{
			return false;
		}
		if (NCOHKANKFLD != FAGMGGJEEDO.NCOHKANKFLD)
		{
			return false;
		}
		if (OOJBHIDABJL != FAGMGGJEEDO.OOJBHIDABJL)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (!object.Equals(CEGOMBCLFEM, FAGMGGJEEDO.CEGOMBCLFEM))
		{
			return false;
		}
		if (!object.Equals(AALKBLFIMHA, FAGMGGJEEDO.AALKBLFIMHA))
		{
			return false;
		}
		if (!object.Equals(JECFLJOHKCP, FAGMGGJEEDO.JECFLJOHKCP))
		{
			return false;
		}
		if (!object.Equals(HOHOBPPBMGA, FAGMGGJEEDO.HOHOBPPBMGA))
		{
			return false;
		}
		if (!object.Equals(AAEFPNPCKAA, FAGMGGJEEDO.AAEFPNPCKAA))
		{
			return false;
		}
		if (!object.Equals(BCMCIOCHGAE, FAGMGGJEEDO.BCMCIOCHGAE))
		{
			return false;
		}
		if (!MNLOBDNHMLN.Equals(FAGMGGJEEDO.MNLOBDNHMLN))
		{
			return false;
		}
		if (!object.Equals(MGPPBBEBIFC, FAGMGGJEEDO.MGPPBBEBIFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (DIKJFGNCKIM != null)
		{
			num ^= DPFEACHMAFD.GetHashCode();
		}
		if (NJPHIOHJBJJ != 0)
		{
			num ^= NJPHIOHJBJJ.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (OJICPADLFGC != null)
		{
			num ^= EPAFPMPPHOE.GetHashCode();
		}
		if (PIAIAMFOEND.Length != 0)
		{
			num ^= PIAIAMFOEND.GetHashCode();
		}
		if (NBKKKJBMHMI.Length != 0)
		{
			num ^= NBKKKJBMHMI.GetHashCode();
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num ^= NBPPJHMEIBG.GetHashCode();
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num ^= OKAALDIBBNG.GetHashCode();
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num ^= EENNFMCDAIE.GetHashCode();
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num ^= HBGMBEPNEAE.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (JAKBEEPLLGA != 0)
		{
			num ^= JAKBEEPLLGA.GetHashCode();
		}
		if (NCOHKANKFLD != 0)
		{
			num ^= NCOHKANKFLD.GetHashCode();
		}
		if (OOJBHIDABJL != 0)
		{
			num ^= OOJBHIDABJL.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (FHMNLMKOPOC != null)
		{
			num ^= CEGOMBCLFEM.GetHashCode();
		}
		if (IDKPFOOAKGM != null)
		{
			num ^= AALKBLFIMHA.GetHashCode();
		}
		if (NDBFFNCEBCE != null)
		{
			num ^= JECFLJOHKCP.GetHashCode();
		}
		if (FJKEHPOJMMH != null)
		{
			num ^= HOHOBPPBMGA.GetHashCode();
		}
		if (DANADNGAOFA != null)
		{
			num ^= AAEFPNPCKAA.GetHashCode();
		}
		if (DNJMIGIBNPO != null)
		{
			num ^= BCMCIOCHGAE.GetHashCode();
		}
		num ^= MNLOBDNHMLN.GetHashCode();
		if (LOHKCKJENOF != null)
		{
			num ^= MGPPBBEBIFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (DIKJFGNCKIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPFEACHMAFD);
		}
		if (NJPHIOHJBJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJPHIOHJBJJ);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (OJICPADLFGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPAFPMPPHOE);
		}
		if (PIAIAMFOEND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIAIAMFOEND);
		}
		if (NBKKKJBMHMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBKKKJBMHMI);
		}
		if (NBPPJHMEIBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBPPJHMEIBG);
		}
		if (OKAALDIBBNG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKAALDIBBNG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EENNFMCDAIE);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (JAKBEEPLLGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JAKBEEPLLGA);
		}
		if (NCOHKANKFLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MNLPMGLNLEE);
		}
		if (AKMCAOAKOPC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (FHMNLMKOPOC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CEGOMBCLFEM);
		}
		if (IDKPFOOAKGM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AALKBLFIMHA);
		}
		if (NDBFFNCEBCE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JECFLJOHKCP);
		}
		if (FJKEHPOJMMH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HOHOBPPBMGA);
		}
		if (DANADNGAOFA != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AAEFPNPCKAA);
		}
		if (DNJMIGIBNPO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BCMCIOCHGAE);
		}
		num += PNLBGOIANHI.CalculateSize(DNDBBIHIGMG);
		if (LOHKCKJENOF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGPPBBEBIFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 26u:
				if (DIKJFGNCKIM == null)
				{
					DPFEACHMAFD = new CHFAHGALBGD();
				}
				NJLELAOLJLP.ReadMessage(DPFEACHMAFD);
				break;
			case 32u:
				NJPHIOHJBJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 66u:
				if (OJICPADLFGC == null)
				{
					EPAFPMPPHOE = new OJMHOAEIGGP();
				}
				NJLELAOLJLP.ReadMessage(EPAFPMPPHOE);
				break;
			case 74u:
				PIAIAMFOEND = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				NBKKKJBMHMI = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				NBPPJHMEIBG = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				OKAALDIBBNG = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				EENNFMCDAIE = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				HBGMBEPNEAE = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				JAKBEEPLLGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				NCOHKANKFLD = NJLELAOLJLP.ReadInt32();
				break;
			case 144u:
				OOJBHIDABJL = NJLELAOLJLP.ReadInt32();
				break;
			case 152u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadInt32();
				break;
			case 162u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new EGMGADLHCKP();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 170u:
				if (FHMNLMKOPOC == null)
				{
					CEGOMBCLFEM = new FAKAOGGEFPN();
				}
				NJLELAOLJLP.ReadMessage(CEGOMBCLFEM);
				break;
			case 178u:
				if (IDKPFOOAKGM == null)
				{
					AALKBLFIMHA = new ODNBGGKMOPJ();
				}
				NJLELAOLJLP.ReadMessage(AALKBLFIMHA);
				break;
			case 186u:
				if (NDBFFNCEBCE == null)
				{
					JECFLJOHKCP = new EKMDAFPJNFC();
				}
				NJLELAOLJLP.ReadMessage(JECFLJOHKCP);
				break;
			case 194u:
				if (FJKEHPOJMMH == null)
				{
					HOHOBPPBMGA = new EAEGDPPNDIP();
				}
				NJLELAOLJLP.ReadMessage(HOHOBPPBMGA);
				break;
			case 202u:
				if (DANADNGAOFA == null)
				{
					AAEFPNPCKAA = new HKCJMMKJLOG();
				}
				NJLELAOLJLP.ReadMessage(AAEFPNPCKAA);
				break;
			case 210u:
				if (DNJMIGIBNPO == null)
				{
					BCMCIOCHGAE = new IEFDGCOJEMH();
				}
				NJLELAOLJLP.ReadMessage(BCMCIOCHGAE);
				break;
			case 218u:
				PNLBGOIANHI.AddEntriesFrom(ref NJLELAOLJLP, DNDBBIHIGMG);
				break;
			case 226u:
				if (LOHKCKJENOF == null)
				{
					MGPPBBEBIFC = new CNBHDHJFNKP();
				}
				NJLELAOLJLP.ReadMessage(MGPPBBEBIFC);
				break;
			}
		}
	}
}
