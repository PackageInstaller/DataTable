using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIMHNPFDLLC : FNJFJGIKAEC, IMessage<BIMHNPFDLLC>, IMessage, IEquatable<BIMHNPFDLLC>, IDeepCloneable<BIMHNPFDLLC>
{
	private static readonly MessageParser<BIMHNPFDLLC> MMNJJHHIGGP = new MessageParser<BIMHNPFDLLC>(() => new BIMHNPFDLLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AIILPMAIHJC = 2;

	private uint LKGNADLMBDA;

	public const int AGJDOOLKGCB = 3;

	private static readonly MapField<uint, uint>.Codec CCJMKPHLJPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> LODICAONIHP = new MapField<uint, uint>();

	public const int KMAOKPECILK = 4;

	private uint NAAAIFJBFFP;

	public const int LGJGEALGIBK = 5;

	private static readonly FieldCodec<uint> ECOFOPBJGDK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JCGGNJMJEHE = new RepeatedField<uint>();

	public const int HBDMJDLJEPH = 6;

	private uint INBKBENNFAD;

	public const int CBLLODJOLPM = 7;

	private uint NMJHDDLLICL;

	public const int GLHONFEJBBL = 8;

	private static readonly MapField<uint, uint>.Codec MCCCEOIOHLP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> NOPFMDLNNMH = new MapField<uint, uint>();

	public const int NAMLFPOBGJI = 9;

	private static readonly MapField<uint, uint>.Codec FKOCBMMHDHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> KAKHODMGIMN = new MapField<uint, uint>();

	public const int CBNHHFFBNAF = 10;

	private static readonly MapField<uint, uint>.Codec OOPKPEOIBGB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> FOIPNALGODJ = new MapField<uint, uint>();

	public const int JECDHLOPBIB = 11;

	private static readonly MapField<uint, uint>.Codec OOIAFABCMDO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> FFKJKHAFAJC = new MapField<uint, uint>();

	public const int ONFFKLMFMKK = 12;

	private static readonly MapField<uint, uint>.Codec NLIDBAHACOF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> OLAOBCHPFEF = new MapField<uint, uint>();

	public const int ENKEAJJFBOI = 13;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int FAFHGFABFHI = 14;

	private string CKDDDDLDCHF = "";

	public const int NJDEIOOJMFH = 15;

	private string PNPIOCLPHAB = "";

	public const int OJMEJDMMDEJ = 16;

	private uint JHHKEILDKKJ;

	public const int KDHBOPDBGIA = 17;

	private uint GKGKLFIHPIA;

	public const int MBKDANLEPDK = 18;

	private uint GCMIOPOCHGH;

	public const int HFBKJCDIBOI = 19;

	private static readonly FieldCodec<uint> MIFOOCMAEBE = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> OEPMLHDBDCK = new RepeatedField<uint>();

	public const int KMHDIEBKGIO = 20;

	private uint OAOOJDDGFLN;

	[DebuggerNonUserCode]
	public static MessageParser<BIMHNPFDLLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDKCAJBPGAD
	{
		get
		{
			return LKGNADLMBDA;
		}
		set
		{
			LKGNADLMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NFHBMIDOHMF => LODICAONIHP;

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
	public RepeatedField<uint> OOPCDMFNNIE => JCGGNJMJEHE;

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
	public MapField<uint, uint> AGDPHGOIHJB => NOPFMDLNNMH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HLKMMKKOKMF => KAKHODMGIMN;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GDAIMHDNFAB => FOIPNALGODJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JLMMHPPIBOA => FFKJKHAFAJC;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAJNMEEFGED => OLAOBCHPFEF;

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
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public RepeatedField<uint> PGLOLAGJDNH => OEPMLHDBDCK;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NDPDLEEFKFJ => IDKCAJBPGAD;

	public MapField<uint, uint> DNEINOAIOND => NFHBMIDOHMF;

	public uint BDBKJDEFOMO => NFLGMJNIHDE;

	public RepeatedField<uint> CFPDINLKEEA => OOPCDMFNNIE;

	public uint NLBEMJNKCEJ => LLAHOBJOHDM;

	public uint CDEDAPAFMPH => NCOMMHALEFA;

	public MapField<uint, uint> FDOIOMELPJK => AGDPHGOIHJB;

	public MapField<uint, uint> KNAPPOIOCJC => HLKMMKKOKMF;

	public MapField<uint, uint> BEHIDLJNABC => GDAIMHDNFAB;

	public MapField<uint, uint> EKOOGNGGEKK => JLMMHPPIBOA;

	public MapField<uint, uint> APOIKLLIAOP => LAJNMEEFGED;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string KLPGHIAFNLC => KDIMCMLFLMH;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	public uint PJFLHOCADHE => HJKHEFCHECK;

	public uint LPBLGGIGODE => GGKHFBJKFHB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> PGFIIENJOEI => PGLOLAGJDNH;

	public uint OGHLBKJNLFE => KCFOOKEPPGM;

	[DebuggerNonUserCode]
	public bool Equals(BIMHNPFDLLC FAGMGGJEEDO)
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
		if (IDKCAJBPGAD != FAGMGGJEEDO.IDKCAJBPGAD)
		{
			return false;
		}
		if (!NFHBMIDOHMF.Equals(FAGMGGJEEDO.NFHBMIDOHMF))
		{
			return false;
		}
		if (NFLGMJNIHDE != FAGMGGJEEDO.NFLGMJNIHDE)
		{
			return false;
		}
		if (!JCGGNJMJEHE.Equals(FAGMGGJEEDO.JCGGNJMJEHE))
		{
			return false;
		}
		if (LLAHOBJOHDM != FAGMGGJEEDO.LLAHOBJOHDM)
		{
			return false;
		}
		if (NCOMMHALEFA != FAGMGGJEEDO.NCOMMHALEFA)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (KDIMCMLFLMH != FAGMGGJEEDO.KDIMCMLFLMH)
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!OEPMLHDBDCK.Equals(FAGMGGJEEDO.OEPMLHDBDCK))
		{
			return false;
		}
		if (KCFOOKEPPGM != FAGMGGJEEDO.KCFOOKEPPGM)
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
		if (IDKCAJBPGAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKCAJBPGAD);
		}
		num += LODICAONIHP.CalculateSize(CCJMKPHLJPD);
		if (NFLGMJNIHDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFLGMJNIHDE);
		}
		num += JCGGNJMJEHE.CalculateSize(ECOFOPBJGDK);
		if (LLAHOBJOHDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLAHOBJOHDM);
		}
		if (NCOMMHALEFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOMMHALEFA);
		}
		num += NOPFMDLNNMH.CalculateSize(MCCCEOIOHLP);
		num += KAKHODMGIMN.CalculateSize(FKOCBMMHDHN);
		num += FOIPNALGODJ.CalculateSize(OOPKPEOIBGB);
		num += FFKJKHAFAJC.CalculateSize(OOIAFABCMDO);
		num += OLAOBCHPFEF.CalculateSize(NLIDBAHACOF);
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDIMCMLFLMH);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		if (HJKHEFCHECK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GGKHFBJKFHB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += OEPMLHDBDCK.CalculateSize(MIFOOCMAEBE);
		if (KCFOOKEPPGM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KCFOOKEPPGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BIMHNPFDLLC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIMHNPFDLLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IDKCAJBPGAD != 0)
		{
			IDKCAJBPGAD = FAGMGGJEEDO.IDKCAJBPGAD;
		}
		LODICAONIHP.Add(FAGMGGJEEDO.LODICAONIHP);
		if (FAGMGGJEEDO.NFLGMJNIHDE != 0)
		{
			NFLGMJNIHDE = FAGMGGJEEDO.NFLGMJNIHDE;
		}
		JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
		if (FAGMGGJEEDO.LLAHOBJOHDM != 0)
		{
			LLAHOBJOHDM = FAGMGGJEEDO.LLAHOBJOHDM;
		}
		if (FAGMGGJEEDO.NCOMMHALEFA != 0)
		{
			NCOMMHALEFA = FAGMGGJEEDO.NCOMMHALEFA;
		}
		NOPFMDLNNMH.Add(FAGMGGJEEDO.NOPFMDLNNMH);
		KAKHODMGIMN.Add(FAGMGGJEEDO.KAKHODMGIMN);
		FOIPNALGODJ.Add(FAGMGGJEEDO.FOIPNALGODJ);
		FFKJKHAFAJC.Add(FAGMGGJEEDO.FFKJKHAFAJC);
		OLAOBCHPFEF.Add(FAGMGGJEEDO.OLAOBCHPFEF);
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.KDIMCMLFLMH.Length != 0)
		{
			KDIMCMLFLMH = FAGMGGJEEDO.KDIMCMLFLMH;
		}
		if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
		{
			BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
		}
		if (FAGMGGJEEDO.HJKHEFCHECK != 0)
		{
			HJKHEFCHECK = FAGMGGJEEDO.HJKHEFCHECK;
		}
		if (FAGMGGJEEDO.GGKHFBJKFHB != 0)
		{
			GGKHFBJKFHB = FAGMGGJEEDO.GGKHFBJKFHB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		OEPMLHDBDCK.Add(FAGMGGJEEDO.OEPMLHDBDCK);
		if (FAGMGGJEEDO.KCFOOKEPPGM != 0)
		{
			KCFOOKEPPGM = FAGMGGJEEDO.KCFOOKEPPGM;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDKCAJBPGAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDKCAJBPGAD);
		}
		LODICAONIHP.WriteTo(PIDKCNDGKEF, CCJMKPHLJPD);
		if (NFLGMJNIHDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NFLGMJNIHDE);
		}
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, ECOFOPBJGDK);
		if (LLAHOBJOHDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LLAHOBJOHDM);
		}
		if (NCOMMHALEFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NCOMMHALEFA);
		}
		NOPFMDLNNMH.WriteTo(PIDKCNDGKEF, MCCCEOIOHLP);
		KAKHODMGIMN.WriteTo(PIDKCNDGKEF, FKOCBMMHDHN);
		FOIPNALGODJ.WriteTo(PIDKCNDGKEF, OOPKPEOIBGB);
		FFKJKHAFAJC.WriteTo(PIDKCNDGKEF, OOIAFABCMDO);
		OLAOBCHPFEF.WriteTo(PIDKCNDGKEF, NLIDBAHACOF);
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(KDIMCMLFLMH);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
		}
		if (HJKHEFCHECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(GGKHFBJKFHB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		OEPMLHDBDCK.WriteTo(PIDKCNDGKEF, MIFOOCMAEBE);
		if (KCFOOKEPPGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(KCFOOKEPPGM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIMHNPFDLLC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IDKCAJBPGAD != 0)
		{
			num ^= IDKCAJBPGAD.GetHashCode();
		}
		num ^= NFHBMIDOHMF.GetHashCode();
		if (NFLGMJNIHDE != 0)
		{
			num ^= NFLGMJNIHDE.GetHashCode();
		}
		num ^= JCGGNJMJEHE.GetHashCode();
		if (LLAHOBJOHDM != 0)
		{
			num ^= LLAHOBJOHDM.GetHashCode();
		}
		if (NCOMMHALEFA != 0)
		{
			num ^= NCOMMHALEFA.GetHashCode();
		}
		num ^= AGDPHGOIHJB.GetHashCode();
		num ^= HLKMMKKOKMF.GetHashCode();
		num ^= GDAIMHDNFAB.GetHashCode();
		num ^= JLMMHPPIBOA.GetHashCode();
		num ^= LAJNMEEFGED.GetHashCode();
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			num ^= KDIMCMLFLMH.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
		}
		if (HJKHEFCHECK != 0)
		{
			num ^= HJKHEFCHECK.GetHashCode();
		}
		if (GGKHFBJKFHB != 0)
		{
			num ^= GGKHFBJKFHB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= OEPMLHDBDCK.GetHashCode();
		if (KCFOOKEPPGM != 0)
		{
			num ^= KCFOOKEPPGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BIMHNPFDLLC Clone()
	{
		return new BIMHNPFDLLC(this);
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
			case 16u:
				IDKCAJBPGAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LODICAONIHP.AddEntriesFrom(NJLELAOLJLP, CCJMKPHLJPD);
				break;
			case 32u:
				NFLGMJNIHDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, ECOFOPBJGDK);
				break;
			case 48u:
				LLAHOBJOHDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NCOMMHALEFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				NOPFMDLNNMH.AddEntriesFrom(NJLELAOLJLP, MCCCEOIOHLP);
				break;
			case 74u:
				KAKHODMGIMN.AddEntriesFrom(NJLELAOLJLP, FKOCBMMHDHN);
				break;
			case 82u:
				FOIPNALGODJ.AddEntriesFrom(NJLELAOLJLP, OOPKPEOIBGB);
				break;
			case 90u:
				FFKJKHAFAJC.AddEntriesFrom(NJLELAOLJLP, OOIAFABCMDO);
				break;
			case 98u:
				OLAOBCHPFEF.AddEntriesFrom(NJLELAOLJLP, NLIDBAHACOF);
				break;
			case 106u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 114u:
				KDIMCMLFLMH = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				HJKHEFCHECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GGKHFBJKFHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
			case 154u:
				OEPMLHDBDCK.AddEntriesFrom(NJLELAOLJLP, MIFOOCMAEBE);
				break;
			case 160u:
				KCFOOKEPPGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BIMHNPFDLLC(BIMHNPFDLLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA;
		LODICAONIHP = FAGMGGJEEDO.LODICAONIHP.Clone();
		NAAAIFJBFFP = FAGMGGJEEDO.NAAAIFJBFFP;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		INBKBENNFAD = FAGMGGJEEDO.INBKBENNFAD;
		NMJHDDLLICL = FAGMGGJEEDO.NMJHDDLLICL;
		NOPFMDLNNMH = FAGMGGJEEDO.NOPFMDLNNMH.Clone();
		KAKHODMGIMN = FAGMGGJEEDO.KAKHODMGIMN.Clone();
		FOIPNALGODJ = FAGMGGJEEDO.FOIPNALGODJ.Clone();
		FFKJKHAFAJC = FAGMGGJEEDO.FFKJKHAFAJC.Clone();
		OLAOBCHPFEF = FAGMGGJEEDO.OLAOBCHPFEF.Clone();
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		CKDDDDLDCHF = FAGMGGJEEDO.CKDDDDLDCHF;
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
		JHHKEILDKKJ = FAGMGGJEEDO.JHHKEILDKKJ;
		GKGKLFIHPIA = FAGMGGJEEDO.GKGKLFIHPIA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OEPMLHDBDCK = FAGMGGJEEDO.OEPMLHDBDCK.Clone();
		OAOOJDDGFLN = FAGMGGJEEDO.OAOOJDDGFLN;
	}
}
