using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGGEMAPOHCO : FNJFJGIKAEC, IMessage<AGGEMAPOHCO>, IMessage, IEquatable<AGGEMAPOHCO>, IDeepCloneable<AGGEMAPOHCO>
{
	private static readonly MessageParser<AGGEMAPOHCO> MMNJJHHIGGP = new MessageParser<AGGEMAPOHCO>(() => new AGGEMAPOHCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OMPMJHAMKDA = 3;

	private uint MHDBDPPPOCD;

	public const int ODMLCPHIJOB = 4;

	private uint GBKLACOMLBN;

	public const int LLMJCBECOLP = 5;

	private uint EMCFGGHMOND;

	public const int LKMFBFFEDAK = 6;

	private uint JIBLHLBHOCC;

	public const int AFDLJKJACPF = 7;

	private static readonly FieldCodec<uint> PBPPEPAPFCC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> ENKHHFMNEDH = new RepeatedField<uint>();

	public const int FAFHGFABFHI = 8;

	private string CKDDDDLDCHF = "";

	public const int NEFNFDJALIN = 9;

	private string KJPNKEBDNPE = "";

	public const int HFBKJCDIBOI = 10;

	private static readonly FieldCodec<uint> MIFOOCMAEBE = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> OEPMLHDBDCK = new RepeatedField<uint>();

	public const int OJMEJDMMDEJ = 11;

	private uint JHHKEILDKKJ;

	public const int KDHBOPDBGIA = 12;

	private uint GKGKLFIHPIA;

	public const int KMAOKPECILK = 13;

	private uint NAAAIFJBFFP;

	public const int EDOJPPOKGLP = 14;

	private uint AAIFJIPBJHH;

	public const int HBDMJDLJEPH = 15;

	private uint INBKBENNFAD;

	public const int KMHDIEBKGIO = 16;

	private uint OAOOJDDGFLN;

	public const int CBLLODJOLPM = 17;

	private uint NMJHDDLLICL;

	public const int LGJGEALGIBK = 18;

	private static readonly FieldCodec<uint> ECOFOPBJGDK = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> JCGGNJMJEHE = new RepeatedField<uint>();

	public const int GLHONFEJBBL = 19;

	private static readonly MapField<uint, uint>.Codec MCCCEOIOHLP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 154u);

	private readonly MapField<uint, uint> NOPFMDLNNMH = new MapField<uint, uint>();

	public const int NAMLFPOBGJI = 20;

	private static readonly MapField<uint, uint>.Codec FKOCBMMHDHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 162u);

	private readonly MapField<uint, uint> KAKHODMGIMN = new MapField<uint, uint>();

	public const int CBNHHFFBNAF = 21;

	private static readonly MapField<uint, uint>.Codec OOPKPEOIBGB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 170u);

	private readonly MapField<uint, uint> FOIPNALGODJ = new MapField<uint, uint>();

	public const int JECDHLOPBIB = 22;

	private static readonly MapField<uint, uint>.Codec OOIAFABCMDO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 178u);

	private readonly MapField<uint, uint> FFKJKHAFAJC = new MapField<uint, uint>();

	public const int ONFFKLMFMKK = 23;

	private static readonly MapField<uint, uint>.Codec NLIDBAHACOF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 186u);

	private readonly MapField<uint, uint> OLAOBCHPFEF = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AGGEMAPOHCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarBossrushReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CGEDDMCHJBL
	{
		get
		{
			return MHDBDPPPOCD;
		}
		set
		{
			MHDBDPPPOCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JECALPKCGAH => ENKHHFMNEDH;

	[DebuggerNonUserCode]
	public string KDIMCMLFLMH
	{
		get
		{
			return CKDDDDLDCHF;
		}
		set
		{
			CKDDDDLDCHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PGLOLAGJDNH => OEPMLHDBDCK;

	[DebuggerNonUserCode]
	public uint HJKHEFCHECK
	{
		get
		{
			return JHHKEILDKKJ;
		}
		set
		{
			JHHKEILDKKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGKHFBJKFHB
	{
		get
		{
			return GKGKLFIHPIA;
		}
		set
		{
			GKGKLFIHPIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFLGMJNIHDE
	{
		get
		{
			return NAAAIFJBFFP;
		}
		set
		{
			NAAAIFJBFFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PNJMLOGILCE
	{
		get
		{
			return AAIFJIPBJHH;
		}
		set
		{
			AAIFJIPBJHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLAHOBJOHDM
	{
		get
		{
			return INBKBENNFAD;
		}
		set
		{
			INBKBENNFAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCFOOKEPPGM
	{
		get
		{
			return OAOOJDDGFLN;
		}
		set
		{
			OAOOJDDGFLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCOMMHALEFA
	{
		get
		{
			return NMJHDDLLICL;
		}
		set
		{
			NMJHDDLLICL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOPCDMFNNIE => JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGDPHGOIHJB => NOPFMDLNNMH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HLKMMKKOKMF => KAKHODMGIMN;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GDAIMHDNFAB => FOIPNALGODJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JLMMHPPIBOA => FFKJKHAFAJC;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAJNMEEFGED => OLAOBCHPFEF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NOGENGNJOPL => CGEDDMCHJBL;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	public uint FEEFMPNHIOM => BGNGHDPGLFL;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public RepeatedField<uint> OCHPJOOGPJG => JECALPKCGAH;

	public string KLPGHIAFNLC => KDIMCMLFLMH;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public RepeatedField<uint> PGFIIENJOEI => PGLOLAGJDNH;

	public uint PJFLHOCADHE => HJKHEFCHECK;

	public uint LPBLGGIGODE => GGKHFBJKFHB;

	public uint BDBKJDEFOMO => NFLGMJNIHDE;

	public uint KFAJOIJIEJM => PNJMLOGILCE;

	public uint NLBEMJNKCEJ => LLAHOBJOHDM;

	public uint OGHLBKJNLFE => KCFOOKEPPGM;

	public uint CDEDAPAFMPH => NCOMMHALEFA;

	public RepeatedField<uint> CFPDINLKEEA => OOPCDMFNNIE;

	public MapField<uint, uint> FDOIOMELPJK => AGDPHGOIHJB;

	public MapField<uint, uint> KNAPPOIOCJC => HLKMMKKOKMF;

	public MapField<uint, uint> BEHIDLJNABC => GDAIMHDNFAB;

	public MapField<uint, uint> EKOOGNGGEKK => JLMMHPPIBOA;

	public MapField<uint, uint> APOIKLLIAOP => LAJNMEEFGED;

	[DebuggerNonUserCode]
	public AGGEMAPOHCO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (CGEDDMCHJBL != 0)
		{
			num ^= CGEDDMCHJBL.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= ENKHHFMNEDH.GetHashCode();
		if (KDIMCMLFLMH.Length != 0)
		{
			num ^= KDIMCMLFLMH.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		num ^= OEPMLHDBDCK.GetHashCode();
		if (HJKHEFCHECK != 0)
		{
			num ^= HJKHEFCHECK.GetHashCode();
		}
		if (GGKHFBJKFHB != 0)
		{
			num ^= GGKHFBJKFHB.GetHashCode();
		}
		if (NFLGMJNIHDE != 0)
		{
			num ^= NFLGMJNIHDE.GetHashCode();
		}
		if (PNJMLOGILCE != 0)
		{
			num ^= PNJMLOGILCE.GetHashCode();
		}
		if (LLAHOBJOHDM != 0)
		{
			num ^= LLAHOBJOHDM.GetHashCode();
		}
		if (KCFOOKEPPGM != 0)
		{
			num ^= KCFOOKEPPGM.GetHashCode();
		}
		if (NCOMMHALEFA != 0)
		{
			num ^= NCOMMHALEFA.GetHashCode();
		}
		num ^= JCGGNJMJEHE.GetHashCode();
		num ^= AGDPHGOIHJB.GetHashCode();
		num ^= HLKMMKKOKMF.GetHashCode();
		num ^= GDAIMHDNFAB.GetHashCode();
		num ^= JLMMHPPIBOA.GetHashCode();
		return num ^ LAJNMEEFGED.GetHashCode();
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
		if (CGEDDMCHJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGEDDMCHJBL);
		}
		if (GBJCGLDIBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += ENKHHFMNEDH.CalculateSize(PBPPEPAPFCC);
		if (KDIMCMLFLMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDIMCMLFLMH);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		num += OEPMLHDBDCK.CalculateSize(MIFOOCMAEBE);
		if (HJKHEFCHECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGKHFBJKFHB);
		}
		if (NFLGMJNIHDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFLGMJNIHDE);
		}
		if (PNJMLOGILCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNJMLOGILCE);
		}
		if (LLAHOBJOHDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLAHOBJOHDM);
		}
		if (KCFOOKEPPGM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KCFOOKEPPGM);
		}
		if (NCOMMHALEFA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NCOMMHALEFA);
		}
		num += JCGGNJMJEHE.CalculateSize(ECOFOPBJGDK);
		num += NOPFMDLNNMH.CalculateSize(MCCCEOIOHLP);
		num += KAKHODMGIMN.CalculateSize(FKOCBMMHDHN);
		num += FOIPNALGODJ.CalculateSize(OOPKPEOIBGB);
		num += FFKJKHAFAJC.CalculateSize(OOIAFABCMDO);
		return num + OLAOBCHPFEF.CalculateSize(NLIDBAHACOF);
	}

	[DebuggerNonUserCode]
	public AGGEMAPOHCO Clone()
	{
		return new AGGEMAPOHCO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGGEMAPOHCO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CGEDDMCHJBL != 0)
		{
			CGEDDMCHJBL = FAGMGGJEEDO.CGEDDMCHJBL;
		}
		if (FAGMGGJEEDO.GBJCGLDIBON != 0)
		{
			GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
		}
		if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
		{
			BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		ENKHHFMNEDH.Add(FAGMGGJEEDO.ENKHHFMNEDH);
		if (FAGMGGJEEDO.KDIMCMLFLMH.Length != 0)
		{
			KDIMCMLFLMH = FAGMGGJEEDO.KDIMCMLFLMH;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		OEPMLHDBDCK.Add(FAGMGGJEEDO.OEPMLHDBDCK);
		if (FAGMGGJEEDO.HJKHEFCHECK != 0)
		{
			HJKHEFCHECK = FAGMGGJEEDO.HJKHEFCHECK;
		}
		if (FAGMGGJEEDO.GGKHFBJKFHB != 0)
		{
			GGKHFBJKFHB = FAGMGGJEEDO.GGKHFBJKFHB;
		}
		if (FAGMGGJEEDO.NFLGMJNIHDE != 0)
		{
			NFLGMJNIHDE = FAGMGGJEEDO.NFLGMJNIHDE;
		}
		if (FAGMGGJEEDO.PNJMLOGILCE != 0)
		{
			PNJMLOGILCE = FAGMGGJEEDO.PNJMLOGILCE;
		}
		if (FAGMGGJEEDO.LLAHOBJOHDM != 0)
		{
			LLAHOBJOHDM = FAGMGGJEEDO.LLAHOBJOHDM;
		}
		if (FAGMGGJEEDO.KCFOOKEPPGM != 0)
		{
			KCFOOKEPPGM = FAGMGGJEEDO.KCFOOKEPPGM;
		}
		if (FAGMGGJEEDO.NCOMMHALEFA != 0)
		{
			NCOMMHALEFA = FAGMGGJEEDO.NCOMMHALEFA;
		}
		JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
		NOPFMDLNNMH.Add(FAGMGGJEEDO.NOPFMDLNNMH);
		KAKHODMGIMN.Add(FAGMGGJEEDO.KAKHODMGIMN);
		FOIPNALGODJ.Add(FAGMGGJEEDO.FOIPNALGODJ);
		FFKJKHAFAJC.Add(FAGMGGJEEDO.FFKJKHAFAJC);
		OLAOBCHPFEF.Add(FAGMGGJEEDO.OLAOBCHPFEF);
	}

	[DebuggerNonUserCode]
	public AGGEMAPOHCO(AGGEMAPOHCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MHDBDPPPOCD = FAGMGGJEEDO.MHDBDPPPOCD;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH.Clone();
		CKDDDDLDCHF = FAGMGGJEEDO.CKDDDDLDCHF;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		OEPMLHDBDCK = FAGMGGJEEDO.OEPMLHDBDCK.Clone();
		JHHKEILDKKJ = FAGMGGJEEDO.JHHKEILDKKJ;
		GKGKLFIHPIA = FAGMGGJEEDO.GKGKLFIHPIA;
		NAAAIFJBFFP = FAGMGGJEEDO.NAAAIFJBFFP;
		AAIFJIPBJHH = FAGMGGJEEDO.AAIFJIPBJHH;
		INBKBENNFAD = FAGMGGJEEDO.INBKBENNFAD;
		OAOOJDDGFLN = FAGMGGJEEDO.OAOOJDDGFLN;
		NMJHDDLLICL = FAGMGGJEEDO.NMJHDDLLICL;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		NOPFMDLNNMH = FAGMGGJEEDO.NOPFMDLNNMH.Clone();
		KAKHODMGIMN = FAGMGGJEEDO.KAKHODMGIMN.Clone();
		FOIPNALGODJ = FAGMGGJEEDO.FOIPNALGODJ.Clone();
		FFKJKHAFAJC = FAGMGGJEEDO.FFKJKHAFAJC.Clone();
		OLAOBCHPFEF = FAGMGGJEEDO.OLAOBCHPFEF.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AGGEMAPOHCO FAGMGGJEEDO)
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
		if (CGEDDMCHJBL != FAGMGGJEEDO.CGEDDMCHJBL)
		{
			return false;
		}
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!ENKHHFMNEDH.Equals(FAGMGGJEEDO.ENKHHFMNEDH))
		{
			return false;
		}
		if (KDIMCMLFLMH != FAGMGGJEEDO.KDIMCMLFLMH)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (!OEPMLHDBDCK.Equals(FAGMGGJEEDO.OEPMLHDBDCK))
		{
			return false;
		}
		if (HJKHEFCHECK != FAGMGGJEEDO.HJKHEFCHECK)
		{
			return false;
		}
		if (GGKHFBJKFHB != FAGMGGJEEDO.GGKHFBJKFHB)
		{
			return false;
		}
		if (NFLGMJNIHDE != FAGMGGJEEDO.NFLGMJNIHDE)
		{
			return false;
		}
		if (PNJMLOGILCE != FAGMGGJEEDO.PNJMLOGILCE)
		{
			return false;
		}
		if (LLAHOBJOHDM != FAGMGGJEEDO.LLAHOBJOHDM)
		{
			return false;
		}
		if (KCFOOKEPPGM != FAGMGGJEEDO.KCFOOKEPPGM)
		{
			return false;
		}
		if (NCOMMHALEFA != FAGMGGJEEDO.NCOMMHALEFA)
		{
			return false;
		}
		if (!JCGGNJMJEHE.Equals(FAGMGGJEEDO.JCGGNJMJEHE))
		{
			return false;
		}
		if (!AGDPHGOIHJB.Equals(FAGMGGJEEDO.AGDPHGOIHJB))
		{
			return false;
		}
		if (!HLKMMKKOKMF.Equals(FAGMGGJEEDO.HLKMMKKOKMF))
		{
			return false;
		}
		if (!GDAIMHDNFAB.Equals(FAGMGGJEEDO.GDAIMHDNFAB))
		{
			return false;
		}
		if (!JLMMHPPIBOA.Equals(FAGMGGJEEDO.JLMMHPPIBOA))
		{
			return false;
		}
		if (!LAJNMEEFGED.Equals(FAGMGGJEEDO.LAJNMEEFGED))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGGEMAPOHCO);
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
		if (CGEDDMCHJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CGEDDMCHJBL);
		}
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		ENKHHFMNEDH.WriteTo(PIDKCNDGKEF, PBPPEPAPFCC);
		if (KDIMCMLFLMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KDIMCMLFLMH);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		OEPMLHDBDCK.WriteTo(PIDKCNDGKEF, MIFOOCMAEBE);
		if (HJKHEFCHECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GGKHFBJKFHB);
		}
		if (NFLGMJNIHDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NFLGMJNIHDE);
		}
		if (PNJMLOGILCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PNJMLOGILCE);
		}
		if (LLAHOBJOHDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(LLAHOBJOHDM);
		}
		if (KCFOOKEPPGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(KCFOOKEPPGM);
		}
		if (NCOMMHALEFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(NCOMMHALEFA);
		}
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, ECOFOPBJGDK);
		NOPFMDLNNMH.WriteTo(PIDKCNDGKEF, MCCCEOIOHLP);
		KAKHODMGIMN.WriteTo(PIDKCNDGKEF, FKOCBMMHDHN);
		FOIPNALGODJ.WriteTo(PIDKCNDGKEF, OOPKPEOIBGB);
		FFKJKHAFAJC.WriteTo(PIDKCNDGKEF, OOIAFABCMDO);
		OLAOBCHPFEF.WriteTo(PIDKCNDGKEF, NLIDBAHACOF);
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
			case 24u:
				CGEDDMCHJBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				ENKHHFMNEDH.AddEntriesFrom(NJLELAOLJLP, PBPPEPAPFCC);
				break;
			case 66u:
				KDIMCMLFLMH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 80u:
			case 82u:
				OEPMLHDBDCK.AddEntriesFrom(NJLELAOLJLP, MIFOOCMAEBE);
				break;
			case 88u:
				HJKHEFCHECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				GGKHFBJKFHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NFLGMJNIHDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				PNJMLOGILCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				LLAHOBJOHDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				KCFOOKEPPGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				NCOMMHALEFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
			case 146u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, ECOFOPBJGDK);
				break;
			case 154u:
				NOPFMDLNNMH.AddEntriesFrom(NJLELAOLJLP, MCCCEOIOHLP);
				break;
			case 162u:
				KAKHODMGIMN.AddEntriesFrom(NJLELAOLJLP, FKOCBMMHDHN);
				break;
			case 170u:
				FOIPNALGODJ.AddEntriesFrom(NJLELAOLJLP, OOPKPEOIBGB);
				break;
			case 178u:
				FFKJKHAFAJC.AddEntriesFrom(NJLELAOLJLP, OOIAFABCMDO);
				break;
			case 186u:
				OLAOBCHPFEF.AddEntriesFrom(NJLELAOLJLP, NLIDBAHACOF);
				break;
			}
		}
	}
}
