using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LEFIPCILGAI : IMessage<LEFIPCILGAI>, IMessage, IEquatable<LEFIPCILGAI>, IDeepCloneable<LEFIPCILGAI>, IBufferMessage
{
	private static readonly MessageParser<LEFIPCILGAI> MMNJJHHIGGP = new MessageParser<LEFIPCILGAI>(() => new LEFIPCILGAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 4;

	private uint ECDFHGINCPC;

	public const int KKBIPHLLPKP = 5;

	private long AGFIBAOFPLI;

	public const int KJCHELADKCA = 6;

	private ulong AMNLHCJJDKG;

	public const int NPEAGFNMAHE = 7;

	private string LNGJOBKIILE = "";

	public const int AKMCPJMJFHH = 8;

	private string IGFNIBMPELF = "";

	public const int HGFHHCNFODA = 9;

	private bool OEIJCPAIFOM;

	public const int BIBOJALDHHK = 10;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 11;

	private uint MNCOAKOCBKF;

	public const int CGGHGLKEHKL = 12;

	private long CAKOAKOLEBO;

	public const int HGCMFECCDLE = 13;

	private uint NOGPMHOIGLF;

	public const int BENOMAMOCCM = 14;

	private ulong BJOFNHHFGCJ;

	public const int NOIIKAPCBEL = 15;

	private static readonly MapField<ulong, BIAFAFLLPDA>.Codec OAAKIAAJJLJ = new MapField<ulong, BIAFAFLLPDA>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, BIAFAFLLPDA.IDHIIDONIOL), 122u);

	private readonly MapField<ulong, BIAFAFLLPDA> OANPPFADFOK = new MapField<ulong, BIAFAFLLPDA>();

	public const int MEFLGCHBACO = 16;

	private static readonly FieldCodec<uint> GLNLBEFCDDM = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> CKACONHNDPE = new RepeatedField<uint>();

	public const int EGCIIOAOFNF = 17;

	private static readonly FieldCodec<uint> FHFDCCEIJNB = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> BCCPECNKIMD = new RepeatedField<uint>();

	public const int DMNLMFOIFOG = 18;

	private static readonly FieldCodec<FIHLKJIMELC> KHNALNCKEBB = FieldCodec.ForMessage(146u, FIHLKJIMELC.IDHIIDONIOL);

	private readonly RepeatedField<FIHLKJIMELC> FAFLIBDLNPM = new RepeatedField<FIHLKJIMELC>();

	public const int AHMGOHHPIBE = 19;

	private static readonly FieldCodec<PBBHFOOBACP> HMAEGCFHMDK = FieldCodec.ForMessage(154u, PBBHFOOBACP.IDHIIDONIOL);

	private readonly RepeatedField<PBBHFOOBACP> EANAOEPOCFD = new RepeatedField<PBBHFOOBACP>();

	public const int FHBGCOHCMKI = 20;

	private static readonly FieldCodec<LMKEDNLDINO> AKODGGLBODI = FieldCodec.ForMessage(162u, LMKEDNLDINO.IDHIIDONIOL);

	private readonly RepeatedField<LMKEDNLDINO> NBLMHDGKPAN = new RepeatedField<LMKEDNLDINO>();

	public const int POKPLNFFNDO = 21;

	private static readonly FieldCodec<PDONFMJOJOK> PJAGMGCHDGP = FieldCodec.ForMessage(170u, PDONFMJOJOK.IDHIIDONIOL);

	private readonly RepeatedField<PDONFMJOJOK> ELEFIPBHDAK = new RepeatedField<PDONFMJOJOK>();

	public const int LHPEDIJOPHE = 22;

	private static readonly FieldCodec<BEIMLKJIBBL> DGCLFHCMDBF = FieldCodec.ForMessage(178u, BEIMLKJIBBL.IDHIIDONIOL);

	private readonly RepeatedField<BEIMLKJIBBL> GOLEDEBAECO = new RepeatedField<BEIMLKJIBBL>();

	public const int BAFJHBFLPMC = 24;

	private uint GBGLHAHNPKL;

	public const int LGJGEALGIBK = 25;

	private ulong JCGGNJMJEHE;

	public const int IFHLGJKLHDG = 26;

	private long JIJOIBBHOOO;

	public const int NHDHOJKIBMN = 27;

	private uint EOPCIPGDHIH;

	public const int KOOLACCFGAA = 28;

	private uint LDBKJPMBKBA;

	public const int DJNIODLHPHK = 29;

	private uint LOFNGFJCPDC;

	public const int OKNPBMCLGCN = 30;

	private uint LMJNKKNLBLP;

	public const int INPMBPCGEKF = 40;

	private bool NHMKEMOHDLH;

	public const int PCMHLLOPNCH = 41;

	private static readonly MapField<uint, ECHPPEHPJPA>.Codec MGBAOMFIPJP = new MapField<uint, ECHPPEHPJPA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ECHPPEHPJPA.IDHIIDONIOL), 330u);

	private readonly MapField<uint, ECHPPEHPJPA> EEJOBANCCCJ = new MapField<uint, ECHPPEHPJPA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LEFIPCILGAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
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
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JCHABLBMLBD
	{
		get
		{
			return AGFIBAOFPLI;
		}
		set
		{
			AGFIBAOFPLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DBLFEIEKAPH
	{
		get
		{
			return AMNLHCJJDKG;
		}
		set
		{
			AMNLHCJJDKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MGONDDALDKG
	{
		get
		{
			return LNGJOBKIILE;
		}
		set
		{
			LNGJOBKIILE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JJOCFLFDMEB
	{
		get
		{
			return IGFNIBMPELF;
		}
		set
		{
			IGFNIBMPELF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PCEABPNNHDP
	{
		get
		{
			return OEIJCPAIFOM;
		}
		set
		{
			OEIJCPAIFOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NIKINOLDLCJ
	{
		get
		{
			return CAKOAKOLEBO;
		}
		set
		{
			CAKOAKOLEBO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IKHPFCLOIJJ
	{
		get
		{
			return NOGPMHOIGLF;
		}
		set
		{
			NOGPMHOIGLF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DJHFMJCDLHJ
	{
		get
		{
			return BJOFNHHFGCJ;
		}
		set
		{
			BJOFNHHFGCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, BIAFAFLLPDA> FGKHHNLKPNI => OANPPFADFOK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ABFBMMMEEHJ => CKACONHNDPE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LMDGJGBIIGF => BCCPECNKIMD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FIHLKJIMELC> FDKDANOLAJH => FAFLIBDLNPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PBBHFOOBACP> KNEDMFJMJHA => EANAOEPOCFD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LMKEDNLDINO> DOEDMHPDCJC => NBLMHDGKPAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PDONFMJOJOK> DBJCJDCFJKH => ELEFIPBHDAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BEIMLKJIBBL> EDKOKJPAPCN => GOLEDEBAECO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IGADLIMGCHG
	{
		get
		{
			return GBGLHAHNPKL;
		}
		set
		{
			GBGLHAHNPKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IBJCLLFBMNK
	{
		get
		{
			return JIJOIBBHOOO;
		}
		set
		{
			JIJOIBBHOOO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KIOOPNAGMFF
	{
		get
		{
			return EOPCIPGDHIH;
		}
		set
		{
			EOPCIPGDHIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GJIPNHOPKMB
	{
		get
		{
			return LDBKJPMBKBA;
		}
		set
		{
			LDBKJPMBKBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BFKHPFGDIPG
	{
		get
		{
			return LOFNGFJCPDC;
		}
		set
		{
			LOFNGFJCPDC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PNGKODCFBEF
	{
		get
		{
			return LMJNKKNLBLP;
		}
		set
		{
			LMJNKKNLBLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ADAKIJAJFDO
	{
		get
		{
			return NHMKEMOHDLH;
		}
		set
		{
			NHMKEMOHDLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ECHPPEHPJPA> PADLEPDHEAF => EEJOBANCCCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEFIPCILGAI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEFIPCILGAI(LEFIPCILGAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		AGFIBAOFPLI = FAGMGGJEEDO.AGFIBAOFPLI;
		AMNLHCJJDKG = FAGMGGJEEDO.AMNLHCJJDKG;
		LNGJOBKIILE = FAGMGGJEEDO.LNGJOBKIILE;
		IGFNIBMPELF = FAGMGGJEEDO.IGFNIBMPELF;
		OEIJCPAIFOM = FAGMGGJEEDO.OEIJCPAIFOM;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		CAKOAKOLEBO = FAGMGGJEEDO.CAKOAKOLEBO;
		NOGPMHOIGLF = FAGMGGJEEDO.NOGPMHOIGLF;
		BJOFNHHFGCJ = FAGMGGJEEDO.BJOFNHHFGCJ;
		OANPPFADFOK = FAGMGGJEEDO.OANPPFADFOK.Clone();
		CKACONHNDPE = FAGMGGJEEDO.CKACONHNDPE.Clone();
		BCCPECNKIMD = FAGMGGJEEDO.BCCPECNKIMD.Clone();
		FAFLIBDLNPM = FAGMGGJEEDO.FAFLIBDLNPM.Clone();
		EANAOEPOCFD = FAGMGGJEEDO.EANAOEPOCFD.Clone();
		NBLMHDGKPAN = FAGMGGJEEDO.NBLMHDGKPAN.Clone();
		ELEFIPBHDAK = FAGMGGJEEDO.ELEFIPBHDAK.Clone();
		GOLEDEBAECO = FAGMGGJEEDO.GOLEDEBAECO.Clone();
		GBGLHAHNPKL = FAGMGGJEEDO.GBGLHAHNPKL;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		JIJOIBBHOOO = FAGMGGJEEDO.JIJOIBBHOOO;
		EOPCIPGDHIH = FAGMGGJEEDO.EOPCIPGDHIH;
		LDBKJPMBKBA = FAGMGGJEEDO.LDBKJPMBKBA;
		LOFNGFJCPDC = FAGMGGJEEDO.LOFNGFJCPDC;
		LMJNKKNLBLP = FAGMGGJEEDO.LMJNKKNLBLP;
		NHMKEMOHDLH = FAGMGGJEEDO.NHMKEMOHDLH;
		EEJOBANCCCJ = FAGMGGJEEDO.EEJOBANCCCJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JCHABLBMLBD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JCHABLBMLBD);
		}
		if (DBLFEIEKAPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DBLFEIEKAPH);
		}
		if (MGONDDALDKG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MGONDDALDKG);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJOCFLFDMEB);
		}
		if (PCEABPNNHDP)
		{
			num += 2;
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (NIKINOLDLCJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NIKINOLDLCJ);
		}
		if (IKHPFCLOIJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKHPFCLOIJJ);
		}
		if (DJHFMJCDLHJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DJHFMJCDLHJ);
		}
		num += OANPPFADFOK.CalculateSize(OAAKIAAJJLJ);
		num += CKACONHNDPE.CalculateSize(GLNLBEFCDDM);
		num += BCCPECNKIMD.CalculateSize(FHFDCCEIJNB);
		num += FAFLIBDLNPM.CalculateSize(KHNALNCKEBB);
		num += EANAOEPOCFD.CalculateSize(HMAEGCFHMDK);
		num += NBLMHDGKPAN.CalculateSize(AKODGGLBODI);
		num += ELEFIPBHDAK.CalculateSize(PJAGMGCHDGP);
		num += GOLEDEBAECO.CalculateSize(DGCLFHCMDBF);
		if (IGADLIMGCHG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IGADLIMGCHG);
		}
		if (OOPCDMFNNIE != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(OOPCDMFNNIE);
		}
		if (IBJCLLFBMNK != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(IBJCLLFBMNK);
		}
		if (KIOOPNAGMFF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KIOOPNAGMFF);
		}
		if (GJIPNHOPKMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GJIPNHOPKMB);
		}
		if (BFKHPFGDIPG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BFKHPFGDIPG);
		}
		if (PNGKODCFBEF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PNGKODCFBEF);
		}
		if (ADAKIJAJFDO)
		{
			num += 3;
		}
		num += EEJOBANCCCJ.CalculateSize(MGBAOMFIPJP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JCHABLBMLBD != 0L)
		{
			num ^= JCHABLBMLBD.GetHashCode();
		}
		if (DBLFEIEKAPH != 0L)
		{
			num ^= DBLFEIEKAPH.GetHashCode();
		}
		if (MGONDDALDKG.Length != 0)
		{
			num ^= MGONDDALDKG.GetHashCode();
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num ^= JJOCFLFDMEB.GetHashCode();
		}
		if (PCEABPNNHDP)
		{
			num ^= PCEABPNNHDP.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (NIKINOLDLCJ != 0L)
		{
			num ^= NIKINOLDLCJ.GetHashCode();
		}
		if (IKHPFCLOIJJ != 0)
		{
			num ^= IKHPFCLOIJJ.GetHashCode();
		}
		if (DJHFMJCDLHJ != 0L)
		{
			num ^= DJHFMJCDLHJ.GetHashCode();
		}
		num ^= FGKHHNLKPNI.GetHashCode();
		num ^= CKACONHNDPE.GetHashCode();
		num ^= BCCPECNKIMD.GetHashCode();
		num ^= FAFLIBDLNPM.GetHashCode();
		num ^= EANAOEPOCFD.GetHashCode();
		num ^= NBLMHDGKPAN.GetHashCode();
		num ^= ELEFIPBHDAK.GetHashCode();
		num ^= GOLEDEBAECO.GetHashCode();
		if (IGADLIMGCHG != 0)
		{
			num ^= IGADLIMGCHG.GetHashCode();
		}
		if (OOPCDMFNNIE != 0L)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (IBJCLLFBMNK != 0L)
		{
			num ^= IBJCLLFBMNK.GetHashCode();
		}
		if (KIOOPNAGMFF != 0)
		{
			num ^= KIOOPNAGMFF.GetHashCode();
		}
		if (GJIPNHOPKMB != 0)
		{
			num ^= GJIPNHOPKMB.GetHashCode();
		}
		if (BFKHPFGDIPG != 0)
		{
			num ^= BFKHPFGDIPG.GetHashCode();
		}
		if (PNGKODCFBEF != 0)
		{
			num ^= PNGKODCFBEF.GetHashCode();
		}
		if (ADAKIJAJFDO)
		{
			num ^= ADAKIJAJFDO.GetHashCode();
		}
		num ^= PADLEPDHEAF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LEFIPCILGAI FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JCHABLBMLBD != FAGMGGJEEDO.JCHABLBMLBD)
		{
			return false;
		}
		if (DBLFEIEKAPH != FAGMGGJEEDO.DBLFEIEKAPH)
		{
			return false;
		}
		if (MGONDDALDKG != FAGMGGJEEDO.MGONDDALDKG)
		{
			return false;
		}
		if (JJOCFLFDMEB != FAGMGGJEEDO.JJOCFLFDMEB)
		{
			return false;
		}
		if (PCEABPNNHDP != FAGMGGJEEDO.PCEABPNNHDP)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		if (NIKINOLDLCJ != FAGMGGJEEDO.NIKINOLDLCJ)
		{
			return false;
		}
		if (IKHPFCLOIJJ != FAGMGGJEEDO.IKHPFCLOIJJ)
		{
			return false;
		}
		if (DJHFMJCDLHJ != FAGMGGJEEDO.DJHFMJCDLHJ)
		{
			return false;
		}
		if (!FGKHHNLKPNI.Equals(FAGMGGJEEDO.FGKHHNLKPNI))
		{
			return false;
		}
		if (!CKACONHNDPE.Equals(FAGMGGJEEDO.CKACONHNDPE))
		{
			return false;
		}
		if (!BCCPECNKIMD.Equals(FAGMGGJEEDO.BCCPECNKIMD))
		{
			return false;
		}
		if (!FAFLIBDLNPM.Equals(FAGMGGJEEDO.FAFLIBDLNPM))
		{
			return false;
		}
		if (!EANAOEPOCFD.Equals(FAGMGGJEEDO.EANAOEPOCFD))
		{
			return false;
		}
		if (!NBLMHDGKPAN.Equals(FAGMGGJEEDO.NBLMHDGKPAN))
		{
			return false;
		}
		if (!ELEFIPBHDAK.Equals(FAGMGGJEEDO.ELEFIPBHDAK))
		{
			return false;
		}
		if (!GOLEDEBAECO.Equals(FAGMGGJEEDO.GOLEDEBAECO))
		{
			return false;
		}
		if (IGADLIMGCHG != FAGMGGJEEDO.IGADLIMGCHG)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (IBJCLLFBMNK != FAGMGGJEEDO.IBJCLLFBMNK)
		{
			return false;
		}
		if (KIOOPNAGMFF != FAGMGGJEEDO.KIOOPNAGMFF)
		{
			return false;
		}
		if (GJIPNHOPKMB != FAGMGGJEEDO.GJIPNHOPKMB)
		{
			return false;
		}
		if (BFKHPFGDIPG != FAGMGGJEEDO.BFKHPFGDIPG)
		{
			return false;
		}
		if (PNGKODCFBEF != FAGMGGJEEDO.PNGKODCFBEF)
		{
			return false;
		}
		if (ADAKIJAJFDO != FAGMGGJEEDO.ADAKIJAJFDO)
		{
			return false;
		}
		if (!PADLEPDHEAF.Equals(FAGMGGJEEDO.PADLEPDHEAF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JCHABLBMLBD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(JCHABLBMLBD);
		}
		if (DBLFEIEKAPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(DBLFEIEKAPH);
		}
		if (MGONDDALDKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MGONDDALDKG);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JJOCFLFDMEB);
		}
		if (PCEABPNNHDP)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(PCEABPNNHDP);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (NIKINOLDLCJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(NIKINOLDLCJ);
		}
		if (IKHPFCLOIJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IKHPFCLOIJJ);
		}
		if (DJHFMJCDLHJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt64(DJHFMJCDLHJ);
		}
		OANPPFADFOK.WriteTo(ref PIDKCNDGKEF, OAAKIAAJJLJ);
		CKACONHNDPE.WriteTo(ref PIDKCNDGKEF, GLNLBEFCDDM);
		BCCPECNKIMD.WriteTo(ref PIDKCNDGKEF, FHFDCCEIJNB);
		FAFLIBDLNPM.WriteTo(ref PIDKCNDGKEF, KHNALNCKEBB);
		EANAOEPOCFD.WriteTo(ref PIDKCNDGKEF, HMAEGCFHMDK);
		NBLMHDGKPAN.WriteTo(ref PIDKCNDGKEF, AKODGGLBODI);
		ELEFIPBHDAK.WriteTo(ref PIDKCNDGKEF, PJAGMGCHDGP);
		GOLEDEBAECO.WriteTo(ref PIDKCNDGKEF, DGCLFHCMDBF);
		if (IGADLIMGCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(IGADLIMGCHG);
		}
		if (OOPCDMFNNIE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt64(OOPCDMFNNIE);
		}
		if (IBJCLLFBMNK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteInt64(IBJCLLFBMNK);
		}
		if (KIOOPNAGMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(KIOOPNAGMFF);
		}
		if (GJIPNHOPKMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(GJIPNHOPKMB);
		}
		if (BFKHPFGDIPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteUInt32(BFKHPFGDIPG);
		}
		if (PNGKODCFBEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(PNGKODCFBEF);
		}
		if (ADAKIJAJFDO)
		{
			PIDKCNDGKEF.WriteRawTag(192, 2);
			PIDKCNDGKEF.WriteBool(ADAKIJAJFDO);
		}
		EEJOBANCCCJ.WriteTo(ref PIDKCNDGKEF, MGBAOMFIPJP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JCHABLBMLBD = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				DBLFEIEKAPH = NJLELAOLJLP.ReadUInt64();
				break;
			case 58u:
				MGONDDALDKG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				JJOCFLFDMEB = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				PCEABPNNHDP = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NIKINOLDLCJ = NJLELAOLJLP.ReadInt64();
				break;
			case 104u:
				IKHPFCLOIJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				DJHFMJCDLHJ = NJLELAOLJLP.ReadUInt64();
				break;
			case 122u:
				OANPPFADFOK.AddEntriesFrom(ref NJLELAOLJLP, OAAKIAAJJLJ);
				break;
			case 128u:
			case 130u:
				CKACONHNDPE.AddEntriesFrom(ref NJLELAOLJLP, GLNLBEFCDDM);
				break;
			case 136u:
			case 138u:
				BCCPECNKIMD.AddEntriesFrom(ref NJLELAOLJLP, FHFDCCEIJNB);
				break;
			case 146u:
				FAFLIBDLNPM.AddEntriesFrom(ref NJLELAOLJLP, KHNALNCKEBB);
				break;
			case 154u:
				EANAOEPOCFD.AddEntriesFrom(ref NJLELAOLJLP, HMAEGCFHMDK);
				break;
			case 162u:
				NBLMHDGKPAN.AddEntriesFrom(ref NJLELAOLJLP, AKODGGLBODI);
				break;
			case 170u:
				ELEFIPBHDAK.AddEntriesFrom(ref NJLELAOLJLP, PJAGMGCHDGP);
				break;
			case 178u:
				GOLEDEBAECO.AddEntriesFrom(ref NJLELAOLJLP, DGCLFHCMDBF);
				break;
			case 192u:
				IGADLIMGCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt64();
				break;
			case 208u:
				IBJCLLFBMNK = NJLELAOLJLP.ReadInt64();
				break;
			case 216u:
				KIOOPNAGMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
				GJIPNHOPKMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
				BFKHPFGDIPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 240u:
				PNGKODCFBEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 320u:
				ADAKIJAJFDO = NJLELAOLJLP.ReadBool();
				break;
			case 330u:
				EEJOBANCCCJ.AddEntriesFrom(ref NJLELAOLJLP, MGBAOMFIPJP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LEFIPCILGAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.JCHABLBMLBD != 0L)
			{
				JCHABLBMLBD = FAGMGGJEEDO.JCHABLBMLBD;
			}
			if (FAGMGGJEEDO.DBLFEIEKAPH != 0L)
			{
				DBLFEIEKAPH = FAGMGGJEEDO.DBLFEIEKAPH;
			}
			if (FAGMGGJEEDO.MGONDDALDKG.Length != 0)
			{
				MGONDDALDKG = FAGMGGJEEDO.MGONDDALDKG;
			}
			if (FAGMGGJEEDO.JJOCFLFDMEB.Length != 0)
			{
				JJOCFLFDMEB = FAGMGGJEEDO.JJOCFLFDMEB;
			}
			if (FAGMGGJEEDO.PCEABPNNHDP)
			{
				PCEABPNNHDP = FAGMGGJEEDO.PCEABPNNHDP;
			}
			if (FAGMGGJEEDO.IEPCNPBNCON != 0)
			{
				IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
			}
			if (FAGMGGJEEDO.FBNJHONFMOB != 0)
			{
				FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
			}
			if (FAGMGGJEEDO.NIKINOLDLCJ != 0L)
			{
				NIKINOLDLCJ = FAGMGGJEEDO.NIKINOLDLCJ;
			}
			if (FAGMGGJEEDO.IKHPFCLOIJJ != 0)
			{
				IKHPFCLOIJJ = FAGMGGJEEDO.IKHPFCLOIJJ;
			}
			if (FAGMGGJEEDO.DJHFMJCDLHJ != 0L)
			{
				DJHFMJCDLHJ = FAGMGGJEEDO.DJHFMJCDLHJ;
			}
			OANPPFADFOK.Add(FAGMGGJEEDO.OANPPFADFOK);
			CKACONHNDPE.Add(FAGMGGJEEDO.CKACONHNDPE);
			BCCPECNKIMD.Add(FAGMGGJEEDO.BCCPECNKIMD);
			FAFLIBDLNPM.Add(FAGMGGJEEDO.FAFLIBDLNPM);
			EANAOEPOCFD.Add(FAGMGGJEEDO.EANAOEPOCFD);
			NBLMHDGKPAN.Add(FAGMGGJEEDO.NBLMHDGKPAN);
			ELEFIPBHDAK.Add(FAGMGGJEEDO.ELEFIPBHDAK);
			GOLEDEBAECO.Add(FAGMGGJEEDO.GOLEDEBAECO);
			if (FAGMGGJEEDO.IGADLIMGCHG != 0)
			{
				IGADLIMGCHG = FAGMGGJEEDO.IGADLIMGCHG;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0L)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.IBJCLLFBMNK != 0L)
			{
				IBJCLLFBMNK = FAGMGGJEEDO.IBJCLLFBMNK;
			}
			if (FAGMGGJEEDO.KIOOPNAGMFF != 0)
			{
				KIOOPNAGMFF = FAGMGGJEEDO.KIOOPNAGMFF;
			}
			if (FAGMGGJEEDO.GJIPNHOPKMB != 0)
			{
				GJIPNHOPKMB = FAGMGGJEEDO.GJIPNHOPKMB;
			}
			if (FAGMGGJEEDO.BFKHPFGDIPG != 0)
			{
				BFKHPFGDIPG = FAGMGGJEEDO.BFKHPFGDIPG;
			}
			if (FAGMGGJEEDO.PNGKODCFBEF != 0)
			{
				PNGKODCFBEF = FAGMGGJEEDO.PNGKODCFBEF;
			}
			if (FAGMGGJEEDO.ADAKIJAJFDO)
			{
				ADAKIJAJFDO = FAGMGGJEEDO.ADAKIJAJFDO;
			}
			EEJOBANCCCJ.Add(FAGMGGJEEDO.EEJOBANCCCJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEFIPCILGAI Clone()
	{
		return new LEFIPCILGAI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEFIPCILGAI()
	{
	}
}
