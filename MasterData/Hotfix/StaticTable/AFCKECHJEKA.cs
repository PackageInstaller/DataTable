using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFCKECHJEKA : FNJFJGIKAEC, IMessage<AFCKECHJEKA>, IMessage, IEquatable<AFCKECHJEKA>, IDeepCloneable<AFCKECHJEKA>
{
	private static readonly MessageParser<AFCKECHJEKA> MMNJJHHIGGP = new MessageParser<AFCKECHJEKA>(() => new AFCKECHJEKA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCOGDPOFJIB = 2;

	private uint OOJLOAJKAPJ;

	public const int HENJAFOHCIP = 3;

	private uint ONFJNAEINCD;

	public const int GHNLIAKHGBK = 4;

	private uint JHMOHIAAFDO;

	public const int IHILEHLCADF = 5;

	private string AALNFNGBMLP = "";

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int MBKDANLEPDK = 8;

	private uint GCMIOPOCHGH;

	public const int ILBBHNCHACP = 9;

	private uint DLAIHLONEDH;

	public const int IIKELDLOOFM = 10;

	private bool IHHBEMMENOH;

	public const int MKCBLPAPDKH = 11;

	private static readonly MapField<uint, uint>.Codec GOMMLEBOGAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> IBKPNBOMGFP = new MapField<uint, uint>();

	public const int NBJKAOKDAGA = 12;

	private static readonly MapField<uint, uint>.Codec LOLELPGHBEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> HFEIIFPBLCA = new MapField<uint, uint>();

	public const int HNDJPGOGALC = 13;

	private uint KGMFLJENLMA;

	public const int HJMMHGHFJOI = 14;

	private static readonly FieldCodec<uint> BCHLIJBCIFL = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> JEFMLMPKEIB = new RepeatedField<uint>();

	public const int NCINFPFKICI = 15;

	private string JIOBJNKOKNA = "";

	public const int GJEJFAEOCFC = 16;

	private uint ANNHOJBMHIE;

	public const int LPGKGEFGMPK = 17;

	private int PBCJDKJAKAI;

	public const int GCAMKFELENB = 18;

	private string PPCOPGONCJP = "";

	public const int DJMFONNHDNM = 19;

	private uint HIHCEMPMIFM;

	public const int MFPBABNPGAC = 20;

	private uint CFKCNAMKAEP;

	public const int JOHHCNKBCLB = 21;

	private uint IKILIAOBDMD;

	public const int NIBFHPMIEIK = 22;

	private bool PMLFJFKDKNH;

	public const int DAJAGFNLNJI = 23;

	private uint BOCPEKFAODP;

	public const int DBDDMPDDNMM = 24;

	private static readonly MapField<uint, uint>.Codec GIHJMNBJAFG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 194u);

	private readonly MapField<uint, uint> OEHJBIAOCNK = new MapField<uint, uint>();

	public const int BFHBGIAAHHI = 25;

	private uint FCGCFMPCLKO;

	public const int LBAOFBOFKIH = 26;

	private JHCFGJPMEPJ AFNEFFHBFDK;

	[DebuggerNonUserCode]
	public static MessageParser<AFCKECHJEKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyStoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FAKLGFMHKMI
	{
		get
		{
			return ONFJNAEINCD;
		}
		set
		{
			ONFJNAEINCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICANGPPIFMF
	{
		get
		{
			return JHMOHIAAFDO;
		}
		set
		{
			JHMOHIAAFDO = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint GJJAJOADEGG
	{
		get
		{
			return DLAIHLONEDH;
		}
		set
		{
			DLAIHLONEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IDHNKHMOEHN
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
	public MapField<uint, uint> DENJMOOEJNL => IBKPNBOMGFP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JNHAFJCGGLF => HFEIIFPBLCA;

	[DebuggerNonUserCode]
	public uint MCJIKJFDIIN
	{
		get
		{
			return KGMFLJENLMA;
		}
		set
		{
			KGMFLJENLMA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IJJFKJJDLNF => JEFMLMPKEIB;

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OGCNGGFPIIO
	{
		get
		{
			return ANNHOJBMHIE;
		}
		set
		{
			ANNHOJBMHIE = value;
		}
	}

	[DebuggerNonUserCode]
	public int DKBMLKJBFGP
	{
		get
		{
			return PBCJDKJAKAI;
		}
		set
		{
			PBCJDKJAKAI = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOBOMJOGPIK
	{
		get
		{
			return PPCOPGONCJP;
		}
		set
		{
			PPCOPGONCJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MCOPGGAFGHL
	{
		get
		{
			return HIHCEMPMIFM;
		}
		set
		{
			HIHCEMPMIFM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOGNNNBCDAH
	{
		get
		{
			return CFKCNAMKAEP;
		}
		set
		{
			CFKCNAMKAEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECPMOEHFLGF
	{
		get
		{
			return IKILIAOBDMD;
		}
		set
		{
			IKILIAOBDMD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HKPPKDMGKNF
	{
		get
		{
			return PMLFJFKDKNH;
		}
		set
		{
			PMLFJFKDKNH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMAHNFPHHLE
	{
		get
		{
			return BOCPEKFAODP;
		}
		set
		{
			BOCPEKFAODP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OGHPILFIAFK => OEHJBIAOCNK;

	[DebuggerNonUserCode]
	public uint CONOJJJGDBJ
	{
		get
		{
			return FCGCFMPCLKO;
		}
		set
		{
			FCGCFMPCLKO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GPDLLOHAGIE
	{
		get
		{
			return AFNEFFHBFDK;
		}
		set
		{
			AFNEFFHBFDK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public uint FHGHOBHELNK => FAKLGFMHKMI;

	public uint FJMIGGHJDHN => ICANGPPIFMF;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KDJGOMNJJDG => GJJAJOADEGG;

	public bool AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> GOHLAPNFOGC => DENJMOOEJNL;

	public MapField<uint, uint> IHMDKCLPDML => JNHAFJCGGLF;

	public uint JAMNJJPMBHO => MCJIKJFDIIN;

	public RepeatedField<uint> OELKBOJDKKB => IJJFKJJDLNF;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint IEMMBILBLIH => OGCNGGFPIIO;

	public int AHBDNJBNMKM => DKBMLKJBFGP;

	public string FGKOBABLIJG => MOBOMJOGPIK;

	public uint ABJHPHDOJHB => MCOPGGAFGHL;

	public uint HJHNKAMINNI => LOGNNNBCDAH;

	public uint JAOFDLKHIMD => ECPMOEHFLGF;

	public bool ONEAFBEPLOK => HKPPKDMGKNF;

	public uint MLCFACBPJGO => KMAHNFPHHLE;

	public MapField<uint, uint> JBHGLJOEEDI => OGHPILFIAFK;

	public uint GANBILGAECK => CONOJJJGDBJ;

	public JHCFGJPMEPJ MHJMDENCIDI => GPDLLOHAGIE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AFCKECHJEKA FAGMGGJEEDO)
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
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (FAKLGFMHKMI != FAGMGGJEEDO.FAKLGFMHKMI)
		{
			return false;
		}
		if (ICANGPPIFMF != FAGMGGJEEDO.ICANGPPIFMF)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GJJAJOADEGG != FAGMGGJEEDO.GJJAJOADEGG)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!DENJMOOEJNL.Equals(FAGMGGJEEDO.DENJMOOEJNL))
		{
			return false;
		}
		if (!JNHAFJCGGLF.Equals(FAGMGGJEEDO.JNHAFJCGGLF))
		{
			return false;
		}
		if (MCJIKJFDIIN != FAGMGGJEEDO.MCJIKJFDIIN)
		{
			return false;
		}
		if (!JEFMLMPKEIB.Equals(FAGMGGJEEDO.JEFMLMPKEIB))
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (OGCNGGFPIIO != FAGMGGJEEDO.OGCNGGFPIIO)
		{
			return false;
		}
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (MOBOMJOGPIK != FAGMGGJEEDO.MOBOMJOGPIK)
		{
			return false;
		}
		if (MCOPGGAFGHL != FAGMGGJEEDO.MCOPGGAFGHL)
		{
			return false;
		}
		if (LOGNNNBCDAH != FAGMGGJEEDO.LOGNNNBCDAH)
		{
			return false;
		}
		if (ECPMOEHFLGF != FAGMGGJEEDO.ECPMOEHFLGF)
		{
			return false;
		}
		if (HKPPKDMGKNF != FAGMGGJEEDO.HKPPKDMGKNF)
		{
			return false;
		}
		if (KMAHNFPHHLE != FAGMGGJEEDO.KMAHNFPHHLE)
		{
			return false;
		}
		if (!OGHPILFIAFK.Equals(FAGMGGJEEDO.OGHPILFIAFK))
		{
			return false;
		}
		if (CONOJJJGDBJ != FAGMGGJEEDO.CONOJJJGDBJ)
		{
			return false;
		}
		if (!object.Equals(GPDLLOHAGIE, FAGMGGJEEDO.GPDLLOHAGIE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (FAKLGFMHKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAKLGFMHKMI);
		}
		if (ICANGPPIFMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICANGPPIFMF);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GJJAJOADEGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJJAJOADEGG);
		}
		if (IDHNKHMOEHN)
		{
			num += 2;
		}
		num += IBKPNBOMGFP.CalculateSize(GOMMLEBOGAB);
		num += HFEIIFPBLCA.CalculateSize(LOLELPGHBEP);
		if (MCJIKJFDIIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCJIKJFDIIN);
		}
		num += JEFMLMPKEIB.CalculateSize(BCHLIJBCIFL);
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (OGCNGGFPIIO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OGCNGGFPIIO);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DKBMLKJBFGP);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MOBOMJOGPIK);
		}
		if (MCOPGGAFGHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MCOPGGAFGHL);
		}
		if (LOGNNNBCDAH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LOGNNNBCDAH);
		}
		if (ECPMOEHFLGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ECPMOEHFLGF);
		}
		if (HKPPKDMGKNF)
		{
			num += 3;
		}
		if (KMAHNFPHHLE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KMAHNFPHHLE);
		}
		num += OEHJBIAOCNK.CalculateSize(GIHJMNBJAFG);
		if (CONOJJJGDBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CONOJJJGDBJ);
		}
		if (AFNEFFHBFDK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GPDLLOHAGIE);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AFCKECHJEKA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (FAKLGFMHKMI != 0)
		{
			num ^= FAKLGFMHKMI.GetHashCode();
		}
		if (ICANGPPIFMF != 0)
		{
			num ^= ICANGPPIFMF.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GJJAJOADEGG != 0)
		{
			num ^= GJJAJOADEGG.GetHashCode();
		}
		if (IDHNKHMOEHN)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= DENJMOOEJNL.GetHashCode();
		num ^= JNHAFJCGGLF.GetHashCode();
		if (MCJIKJFDIIN != 0)
		{
			num ^= MCJIKJFDIIN.GetHashCode();
		}
		num ^= JEFMLMPKEIB.GetHashCode();
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (OGCNGGFPIIO != 0)
		{
			num ^= OGCNGGFPIIO.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num ^= MOBOMJOGPIK.GetHashCode();
		}
		if (MCOPGGAFGHL != 0)
		{
			num ^= MCOPGGAFGHL.GetHashCode();
		}
		if (LOGNNNBCDAH != 0)
		{
			num ^= LOGNNNBCDAH.GetHashCode();
		}
		if (ECPMOEHFLGF != 0)
		{
			num ^= ECPMOEHFLGF.GetHashCode();
		}
		if (HKPPKDMGKNF)
		{
			num ^= HKPPKDMGKNF.GetHashCode();
		}
		if (KMAHNFPHHLE != 0)
		{
			num ^= KMAHNFPHHLE.GetHashCode();
		}
		num ^= OGHPILFIAFK.GetHashCode();
		if (CONOJJJGDBJ != 0)
		{
			num ^= CONOJJJGDBJ.GetHashCode();
		}
		if (AFNEFFHBFDK != null)
		{
			num ^= GPDLLOHAGIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AFCKECHJEKA Clone()
	{
		return new AFCKECHJEKA(this);
	}

	[DebuggerNonUserCode]
	public AFCKECHJEKA(AFCKECHJEKA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD;
		JHMOHIAAFDO = FAGMGGJEEDO.JHMOHIAAFDO;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DLAIHLONEDH = FAGMGGJEEDO.DLAIHLONEDH;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP.Clone();
		HFEIIFPBLCA = FAGMGGJEEDO.HFEIIFPBLCA.Clone();
		KGMFLJENLMA = FAGMGGJEEDO.KGMFLJENLMA;
		JEFMLMPKEIB = FAGMGGJEEDO.JEFMLMPKEIB.Clone();
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		ANNHOJBMHIE = FAGMGGJEEDO.ANNHOJBMHIE;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		PPCOPGONCJP = FAGMGGJEEDO.PPCOPGONCJP;
		HIHCEMPMIFM = FAGMGGJEEDO.HIHCEMPMIFM;
		CFKCNAMKAEP = FAGMGGJEEDO.CFKCNAMKAEP;
		IKILIAOBDMD = FAGMGGJEEDO.IKILIAOBDMD;
		PMLFJFKDKNH = FAGMGGJEEDO.PMLFJFKDKNH;
		BOCPEKFAODP = FAGMGGJEEDO.BOCPEKFAODP;
		OEHJBIAOCNK = FAGMGGJEEDO.OEHJBIAOCNK.Clone();
		FCGCFMPCLKO = FAGMGGJEEDO.FCGCFMPCLKO;
		GPDLLOHAGIE = ((FAGMGGJEEDO.AFNEFFHBFDK != null) ? FAGMGGJEEDO.GPDLLOHAGIE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (FAKLGFMHKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FAKLGFMHKMI);
		}
		if (ICANGPPIFMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ICANGPPIFMF);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GJJAJOADEGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GJJAJOADEGG);
		}
		if (IDHNKHMOEHN)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
		}
		IBKPNBOMGFP.WriteTo(PIDKCNDGKEF, GOMMLEBOGAB);
		HFEIIFPBLCA.WriteTo(PIDKCNDGKEF, LOLELPGHBEP);
		if (MCJIKJFDIIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MCJIKJFDIIN);
		}
		JEFMLMPKEIB.WriteTo(PIDKCNDGKEF, BCHLIJBCIFL);
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (OGCNGGFPIIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(OGCNGGFPIIO);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(DKBMLKJBFGP);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(MOBOMJOGPIK);
		}
		if (MCOPGGAFGHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(MCOPGGAFGHL);
		}
		if (LOGNNNBCDAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(LOGNNNBCDAH);
		}
		if (ECPMOEHFLGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(ECPMOEHFLGF);
		}
		if (HKPPKDMGKNF)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(HKPPKDMGKNF);
		}
		if (KMAHNFPHHLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(KMAHNFPHHLE);
		}
		OEHJBIAOCNK.WriteTo(PIDKCNDGKEF, GIHJMNBJAFG);
		if (CONOJJJGDBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(CONOJJJGDBJ);
		}
		if (AFNEFFHBFDK != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(GPDLLOHAGIE);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFCKECHJEKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
		{
			KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
		}
		if (FAGMGGJEEDO.FAKLGFMHKMI != 0)
		{
			FAKLGFMHKMI = FAGMGGJEEDO.FAKLGFMHKMI;
		}
		if (FAGMGGJEEDO.ICANGPPIFMF != 0)
		{
			ICANGPPIFMF = FAGMGGJEEDO.ICANGPPIFMF;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.GJJAJOADEGG != 0)
		{
			GJJAJOADEGG = FAGMGGJEEDO.GJJAJOADEGG;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		IBKPNBOMGFP.Add(FAGMGGJEEDO.IBKPNBOMGFP);
		HFEIIFPBLCA.Add(FAGMGGJEEDO.HFEIIFPBLCA);
		if (FAGMGGJEEDO.MCJIKJFDIIN != 0)
		{
			MCJIKJFDIIN = FAGMGGJEEDO.MCJIKJFDIIN;
		}
		JEFMLMPKEIB.Add(FAGMGGJEEDO.JEFMLMPKEIB);
		if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
		{
			BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
		}
		if (FAGMGGJEEDO.OGCNGGFPIIO != 0)
		{
			OGCNGGFPIIO = FAGMGGJEEDO.OGCNGGFPIIO;
		}
		if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
		{
			DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
		}
		if (FAGMGGJEEDO.MOBOMJOGPIK.Length != 0)
		{
			MOBOMJOGPIK = FAGMGGJEEDO.MOBOMJOGPIK;
		}
		if (FAGMGGJEEDO.MCOPGGAFGHL != 0)
		{
			MCOPGGAFGHL = FAGMGGJEEDO.MCOPGGAFGHL;
		}
		if (FAGMGGJEEDO.LOGNNNBCDAH != 0)
		{
			LOGNNNBCDAH = FAGMGGJEEDO.LOGNNNBCDAH;
		}
		if (FAGMGGJEEDO.ECPMOEHFLGF != 0)
		{
			ECPMOEHFLGF = FAGMGGJEEDO.ECPMOEHFLGF;
		}
		if (FAGMGGJEEDO.HKPPKDMGKNF)
		{
			HKPPKDMGKNF = FAGMGGJEEDO.HKPPKDMGKNF;
		}
		if (FAGMGGJEEDO.KMAHNFPHHLE != 0)
		{
			KMAHNFPHHLE = FAGMGGJEEDO.KMAHNFPHHLE;
		}
		OEHJBIAOCNK.Add(FAGMGGJEEDO.OEHJBIAOCNK);
		if (FAGMGGJEEDO.CONOJJJGDBJ != 0)
		{
			CONOJJJGDBJ = FAGMGGJEEDO.CONOJJJGDBJ;
		}
		if (FAGMGGJEEDO.AFNEFFHBFDK != null)
		{
			if (AFNEFFHBFDK == null)
			{
				AFNEFFHBFDK = new JHCFGJPMEPJ();
			}
			GPDLLOHAGIE.MergeFrom(FAGMGGJEEDO.GPDLLOHAGIE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFCKECHJEKA);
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
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FAKLGFMHKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ICANGPPIFMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GJJAJOADEGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				IBKPNBOMGFP.AddEntriesFrom(NJLELAOLJLP, GOMMLEBOGAB);
				break;
			case 98u:
				HFEIIFPBLCA.AddEntriesFrom(NJLELAOLJLP, LOLELPGHBEP);
				break;
			case 104u:
				MCJIKJFDIIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
			case 114u:
				JEFMLMPKEIB.AddEntriesFrom(NJLELAOLJLP, BCHLIJBCIFL);
				break;
			case 122u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				OGCNGGFPIIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				DKBMLKJBFGP = NJLELAOLJLP.ReadInt32();
				break;
			case 146u:
				MOBOMJOGPIK = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				MCOPGGAFGHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				LOGNNNBCDAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				ECPMOEHFLGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				HKPPKDMGKNF = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				KMAHNFPHHLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 194u:
				OEHJBIAOCNK.AddEntriesFrom(NJLELAOLJLP, GIHJMNBJAFG);
				break;
			case 200u:
				CONOJJJGDBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 210u:
				if (AFNEFFHBFDK == null)
				{
					AFNEFFHBFDK = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(AFNEFFHBFDK);
				break;
			}
		}
	}
}
