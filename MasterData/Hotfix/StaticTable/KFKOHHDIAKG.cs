using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFKOHHDIAKG : FNJFJGIKAEC, IMessage<KFKOHHDIAKG>, IMessage, IEquatable<KFKOHHDIAKG>, IDeepCloneable<KFKOHHDIAKG>
{
	private static readonly MessageParser<KFKOHHDIAKG> MMNJJHHIGGP = new MessageParser<KFKOHHDIAKG>(() => new KFKOHHDIAKG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int CGBOMFHNKHG = 5;

	private static readonly FieldCodec<uint> NNPIHELBOAL = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KDLMFCMMABO = new RepeatedField<uint>();

	public const int EHJKECKCPCP = 6;

	private uint IEEGLALKCEP;

	public const int AFDLJKJACPF = 7;

	private static readonly FieldCodec<uint> PBPPEPAPFCC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> ENKHHFMNEDH = new RepeatedField<uint>();

	public const int CKKJNFPOIEF = 8;

	private string DEMNKNDBLGH = "";

	public const int GMFIJDDMOOJ = 9;

	private uint CIEIIHDPJHJ;

	public const int LPEOKPKEBKN = 10;

	private uint DAILGGOMCDO;

	public const int PJAABKIJHJI = 11;

	private uint CGLBJDLPDNB;

	public const int HNLOGDALDDP = 12;

	private uint ELLMNGDIEEP;

	public const int MAPKMMIKJBB = 13;

	private uint EGIKDHJPDMN;

	public const int NLOHAHIBDJB = 14;

	private static readonly MapField<uint, uint>.Codec JOPIBLLPLOK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> KJLGNMFJJLM = new MapField<uint, uint>();

	public const int BPDPOGEILLH = 15;

	private static readonly MapField<uint, uint>.Codec BOAFKCMMMDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> ALELOHGHBMM = new MapField<uint, uint>();

	public const int AFNCIEAIPGB = 16;

	private static readonly MapField<uint, uint>.Codec JGGKEHBHHCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> LELAIDHNNCK = new MapField<uint, uint>();

	public const int JMOJMEBFCJK = 17;

	private static readonly MapField<uint, uint>.Codec DDDHHOJONDN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 138u);

	private readonly MapField<uint, uint> LFBMOHJLLEI = new MapField<uint, uint>();

	public const int DDABCPDMAKE = 18;

	private static readonly MapField<uint, uint>.Codec JPONLEJHOHG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 146u);

	private readonly MapField<uint, uint> AFGDHFKBJEN = new MapField<uint, uint>();

	public const int OBIJNEEFBCA = 19;

	private long JOOMKMPGJND;

	public const int LGJGEALGIBK = 20;

	private static readonly FieldCodec<uint> ECOFOPBJGDK = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> JCGGNJMJEHE = new RepeatedField<uint>();

	public const int MBKDANLEPDK = 21;

	private uint GCMIOPOCHGH;

	public const int KHJLDEGMBPK = 22;

	private uint NONADLJIBJH;

	public const int FPAIJNKKEJC = 23;

	private static readonly FieldCodec<uint> FADJHJGNIMG = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> BFOJLHDAAAH = new RepeatedField<uint>();

	public const int IHPAJKJELAL = 24;

	private uint JHFGEKGIPPI;

	public const int GLHONFEJBBL = 25;

	private JHCFGJPMEPJ NOPFMDLNNMH;

	public const int NAMLFPOBGJI = 26;

	private JHCFGJPMEPJ KAKHODMGIMN;

	public const int CBNHHFFBNAF = 27;

	private JHCFGJPMEPJ FOIPNALGODJ;

	public const int JECDHLOPBIB = 28;

	private JHCFGJPMEPJ FFKJKHAFAJC;

	public const int ONFFKLMFMKK = 29;

	private JHCFGJPMEPJ OLAOBCHPFEF;

	public const int HAMFGHILPKI = 30;

	private uint OPNBGJIFBIG;

	public const int OANJDNCLLAM = 31;

	private uint PHNGNDPCFFA;

	public const int KDCCKJPKLKG = 32;

	private static readonly FieldCodec<uint> EABMBLMBOBO = FieldCodec.ForUInt32(258u);

	private readonly RepeatedField<uint> PBLELLEBFOD = new RepeatedField<uint>();

	public const int EKFPBKJHJAH = 33;

	private uint LEDECMHHJGA;

	[DebuggerNonUserCode]
	public static MessageParser<KFKOHHDIAKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MBBAAHNLBNM => KDLMFCMMABO;

	[DebuggerNonUserCode]
	public uint EIBILALLMAF
	{
		get
		{
			return IEEGLALKCEP;
		}
		set
		{
			IEEGLALKCEP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JECALPKCGAH => ENKHHFMNEDH;

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JNMGGHEDGED
	{
		get
		{
			return CIEIIHDPJHJ;
		}
		set
		{
			CIEIIHDPJHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKDILPHHMFF
	{
		get
		{
			return DAILGGOMCDO;
		}
		set
		{
			DAILGGOMCDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGJGKMOPPIB
	{
		get
		{
			return CGLBJDLPDNB;
		}
		set
		{
			CGLBJDLPDNB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJHFDNODLPJ
	{
		get
		{
			return ELLMNGDIEEP;
		}
		set
		{
			ELLMNGDIEEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FABFCJJJIHG
	{
		get
		{
			return EGIKDHJPDMN;
		}
		set
		{
			EGIKDHJPDMN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PHFCOLMANMO => KJLGNMFJJLM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OKOFLPKOLCO => ALELOHGHBMM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FCLBAJCNFNF => LELAIDHNNCK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OBEMOLPCBDN => LFBMOHJLLEI;

	[DebuggerNonUserCode]
	public MapField<uint, uint> PEBACHHJKBF => AFGDHFKBJEN;

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOPCDMFNNIE => JCGGNJMJEHE;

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
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PIHGLFHJMDP => BFOJLHDAAAH;

	[DebuggerNonUserCode]
	public uint NPEBCGMOLHB
	{
		get
		{
			return JHFGEKGIPPI;
		}
		set
		{
			JHFGEKGIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ AGDPHGOIHJB
	{
		get
		{
			return NOPFMDLNNMH;
		}
		set
		{
			NOPFMDLNNMH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ HLKMMKKOKMF
	{
		get
		{
			return KAKHODMGIMN;
		}
		set
		{
			KAKHODMGIMN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GDAIMHDNFAB
	{
		get
		{
			return FOIPNALGODJ;
		}
		set
		{
			FOIPNALGODJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JLMMHPPIBOA
	{
		get
		{
			return FFKJKHAFAJC;
		}
		set
		{
			FFKJKHAFAJC = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ LAJNMEEFGED
	{
		get
		{
			return OLAOBCHPFEF;
		}
		set
		{
			OLAOBCHPFEF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECPNHMHCON
	{
		get
		{
			return OPNBGJIFBIG;
		}
		set
		{
			OPNBGJIFBIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJCHOABKFJK => PBLELLEBFOD;

	[DebuggerNonUserCode]
	public uint KHDKBEPMOJO
	{
		get
		{
			return LEDECMHHJGA;
		}
		set
		{
			LEDECMHHJGA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public RepeatedField<uint> CHBEHMCJIID => MBBAAHNLBNM;

	public uint BLJABADIBLL => EIBILALLMAF;

	public RepeatedField<uint> OCHPJOOGPJG => JECALPKCGAH;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public uint OGLBPCBJMIO => JNMGGHEDGED;

	public uint OJDOJADCPCL => EKDILPHHMFF;

	public uint OLNFDACPLAO => MGJGKMOPPIB;

	public uint KLFCJOPMPAL => OJHFDNODLPJ;

	public uint GBBGJIHLGHK => FABFCJJJIHG;

	public MapField<uint, uint> CGFNFJEMIJI => PHFCOLMANMO;

	public MapField<uint, uint> NJAGBOHHFOH => OKOFLPKOLCO;

	public MapField<uint, uint> LPMJKHEDDNF => FCLBAJCNFNF;

	public MapField<uint, uint> GBOBCJFFHAL => OBEMOLPCBDN;

	public MapField<uint, uint> JCINJEDKFFP => PEBACHHJKBF;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public RepeatedField<uint> CFPDINLKEEA => OOPCDMFNNIE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public RepeatedField<uint> HIDCBDEPNCM => PIHGLFHJMDP;

	public uint KBHGPEKAJLM => NPEBCGMOLHB;

	public JHCFGJPMEPJ FDOIOMELPJK => AGDPHGOIHJB;

	public JHCFGJPMEPJ KNAPPOIOCJC => HLKMMKKOKMF;

	public JHCFGJPMEPJ BEHIDLJNABC => GDAIMHDNFAB;

	public JHCFGJPMEPJ EKOOGNGGEKK => JLMMHPPIBOA;

	public JHCFGJPMEPJ APOIKLLIAOP => LAJNMEEFGED;

	public uint JAAKONALOFH => JECPNHMHCON;

	public uint GEGHENLENEF => APDEAGJFCDI;

	public RepeatedField<uint> FOFPNFPPPPF => BJCHOABKFJK;

	public uint FFALELKAMCG => KHDKBEPMOJO;

	[DebuggerNonUserCode]
	public void MergeFrom(KFKOHHDIAKG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		KDLMFCMMABO.Add(FAGMGGJEEDO.KDLMFCMMABO);
		if (FAGMGGJEEDO.EIBILALLMAF != 0)
		{
			EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
		}
		ENKHHFMNEDH.Add(FAGMGGJEEDO.ENKHHFMNEDH);
		if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.JNMGGHEDGED != 0)
		{
			JNMGGHEDGED = FAGMGGJEEDO.JNMGGHEDGED;
		}
		if (FAGMGGJEEDO.EKDILPHHMFF != 0)
		{
			EKDILPHHMFF = FAGMGGJEEDO.EKDILPHHMFF;
		}
		if (FAGMGGJEEDO.MGJGKMOPPIB != 0)
		{
			MGJGKMOPPIB = FAGMGGJEEDO.MGJGKMOPPIB;
		}
		if (FAGMGGJEEDO.OJHFDNODLPJ != 0)
		{
			OJHFDNODLPJ = FAGMGGJEEDO.OJHFDNODLPJ;
		}
		if (FAGMGGJEEDO.FABFCJJJIHG != 0)
		{
			FABFCJJJIHG = FAGMGGJEEDO.FABFCJJJIHG;
		}
		KJLGNMFJJLM.Add(FAGMGGJEEDO.KJLGNMFJJLM);
		ALELOHGHBMM.Add(FAGMGGJEEDO.ALELOHGHBMM);
		LELAIDHNNCK.Add(FAGMGGJEEDO.LELAIDHNNCK);
		LFBMOHJLLEI.Add(FAGMGGJEEDO.LFBMOHJLLEI);
		AFGDHFKBJEN.Add(FAGMGGJEEDO.AFGDHFKBJEN);
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		BFOJLHDAAAH.Add(FAGMGGJEEDO.BFOJLHDAAAH);
		if (FAGMGGJEEDO.NPEBCGMOLHB != 0)
		{
			NPEBCGMOLHB = FAGMGGJEEDO.NPEBCGMOLHB;
		}
		if (FAGMGGJEEDO.NOPFMDLNNMH != null)
		{
			if (NOPFMDLNNMH == null)
			{
				NOPFMDLNNMH = new JHCFGJPMEPJ();
			}
			AGDPHGOIHJB.MergeFrom(FAGMGGJEEDO.AGDPHGOIHJB);
		}
		if (FAGMGGJEEDO.KAKHODMGIMN != null)
		{
			if (KAKHODMGIMN == null)
			{
				KAKHODMGIMN = new JHCFGJPMEPJ();
			}
			HLKMMKKOKMF.MergeFrom(FAGMGGJEEDO.HLKMMKKOKMF);
		}
		if (FAGMGGJEEDO.FOIPNALGODJ != null)
		{
			if (FOIPNALGODJ == null)
			{
				FOIPNALGODJ = new JHCFGJPMEPJ();
			}
			GDAIMHDNFAB.MergeFrom(FAGMGGJEEDO.GDAIMHDNFAB);
		}
		if (FAGMGGJEEDO.FFKJKHAFAJC != null)
		{
			if (FFKJKHAFAJC == null)
			{
				FFKJKHAFAJC = new JHCFGJPMEPJ();
			}
			JLMMHPPIBOA.MergeFrom(FAGMGGJEEDO.JLMMHPPIBOA);
		}
		if (FAGMGGJEEDO.OLAOBCHPFEF != null)
		{
			if (OLAOBCHPFEF == null)
			{
				OLAOBCHPFEF = new JHCFGJPMEPJ();
			}
			LAJNMEEFGED.MergeFrom(FAGMGGJEEDO.LAJNMEEFGED);
		}
		if (FAGMGGJEEDO.JECPNHMHCON != 0)
		{
			JECPNHMHCON = FAGMGGJEEDO.JECPNHMHCON;
		}
		if (FAGMGGJEEDO.APDEAGJFCDI != 0)
		{
			APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
		}
		PBLELLEBFOD.Add(FAGMGGJEEDO.PBLELLEBFOD);
		if (FAGMGGJEEDO.KHDKBEPMOJO != 0)
		{
			KHDKBEPMOJO = FAGMGGJEEDO.KHDKBEPMOJO;
		}
	}

	[DebuggerNonUserCode]
	public KFKOHHDIAKG(KFKOHHDIAKG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		KDLMFCMMABO = FAGMGGJEEDO.KDLMFCMMABO.Clone();
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		CIEIIHDPJHJ = FAGMGGJEEDO.CIEIIHDPJHJ;
		DAILGGOMCDO = FAGMGGJEEDO.DAILGGOMCDO;
		CGLBJDLPDNB = FAGMGGJEEDO.CGLBJDLPDNB;
		ELLMNGDIEEP = FAGMGGJEEDO.ELLMNGDIEEP;
		EGIKDHJPDMN = FAGMGGJEEDO.EGIKDHJPDMN;
		KJLGNMFJJLM = FAGMGGJEEDO.KJLGNMFJJLM.Clone();
		ALELOHGHBMM = FAGMGGJEEDO.ALELOHGHBMM.Clone();
		LELAIDHNNCK = FAGMGGJEEDO.LELAIDHNNCK.Clone();
		LFBMOHJLLEI = FAGMGGJEEDO.LFBMOHJLLEI.Clone();
		AFGDHFKBJEN = FAGMGGJEEDO.AFGDHFKBJEN.Clone();
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BFOJLHDAAAH = FAGMGGJEEDO.BFOJLHDAAAH.Clone();
		JHFGEKGIPPI = FAGMGGJEEDO.JHFGEKGIPPI;
		AGDPHGOIHJB = ((FAGMGGJEEDO.NOPFMDLNNMH != null) ? FAGMGGJEEDO.AGDPHGOIHJB.Clone() : null);
		HLKMMKKOKMF = ((FAGMGGJEEDO.KAKHODMGIMN != null) ? FAGMGGJEEDO.HLKMMKKOKMF.Clone() : null);
		GDAIMHDNFAB = ((FAGMGGJEEDO.FOIPNALGODJ != null) ? FAGMGGJEEDO.GDAIMHDNFAB.Clone() : null);
		JLMMHPPIBOA = ((FAGMGGJEEDO.FFKJKHAFAJC != null) ? FAGMGGJEEDO.JLMMHPPIBOA.Clone() : null);
		LAJNMEEFGED = ((FAGMGGJEEDO.OLAOBCHPFEF != null) ? FAGMGGJEEDO.LAJNMEEFGED.Clone() : null);
		OPNBGJIFBIG = FAGMGGJEEDO.OPNBGJIFBIG;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		PBLELLEBFOD = FAGMGGJEEDO.PBLELLEBFOD.Clone();
		LEDECMHHJGA = FAGMGGJEEDO.LEDECMHHJGA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFKOHHDIAKG);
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
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		KDLMFCMMABO.WriteTo(PIDKCNDGKEF, NNPIHELBOAL);
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
		ENKHHFMNEDH.WriteTo(PIDKCNDGKEF, PBPPEPAPFCC);
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (JNMGGHEDGED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JNMGGHEDGED);
		}
		if (EKDILPHHMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EKDILPHHMFF);
		}
		if (MGJGKMOPPIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MGJGKMOPPIB);
		}
		if (OJHFDNODLPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OJHFDNODLPJ);
		}
		if (FABFCJJJIHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FABFCJJJIHG);
		}
		KJLGNMFJJLM.WriteTo(PIDKCNDGKEF, JOPIBLLPLOK);
		ALELOHGHBMM.WriteTo(PIDKCNDGKEF, BOAFKCMMMDM);
		LELAIDHNNCK.WriteTo(PIDKCNDGKEF, JGGKEHBHHCK);
		LFBMOHJLLEI.WriteTo(PIDKCNDGKEF, DDDHHOJONDN);
		AFGDHFKBJEN.WriteTo(PIDKCNDGKEF, JPONLEJHOHG);
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, ECOFOPBJGDK);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		BFOJLHDAAAH.WriteTo(PIDKCNDGKEF, FADJHJGNIMG);
		if (NPEBCGMOLHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(NPEBCGMOLHB);
		}
		if (NOPFMDLNNMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(GDAIMHDNFAB);
		}
		if (FFKJKHAFAJC != null)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(JLMMHPPIBOA);
		}
		if (OLAOBCHPFEF != null)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(LAJNMEEFGED);
		}
		if (JECPNHMHCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteUInt32(JECPNHMHCON);
		}
		if (APDEAGJFCDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(APDEAGJFCDI);
		}
		PBLELLEBFOD.WriteTo(PIDKCNDGKEF, EABMBLMBOBO);
		if (KHDKBEPMOJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(KHDKBEPMOJO);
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		num += KDLMFCMMABO.CalculateSize(NNPIHELBOAL);
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		num += ENKHHFMNEDH.CalculateSize(PBPPEPAPFCC);
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (JNMGGHEDGED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMGGHEDGED);
		}
		if (EKDILPHHMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKDILPHHMFF);
		}
		if (MGJGKMOPPIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGJGKMOPPIB);
		}
		if (OJHFDNODLPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJHFDNODLPJ);
		}
		if (FABFCJJJIHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FABFCJJJIHG);
		}
		num += KJLGNMFJJLM.CalculateSize(JOPIBLLPLOK);
		num += ALELOHGHBMM.CalculateSize(BOAFKCMMMDM);
		num += LELAIDHNNCK.CalculateSize(JGGKEHBHHCK);
		num += LFBMOHJLLEI.CalculateSize(DDDHHOJONDN);
		num += AFGDHFKBJEN.CalculateSize(JPONLEJHOHG);
		if (EAFGFACGJOP != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		num += JCGGNJMJEHE.CalculateSize(ECOFOPBJGDK);
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		num += BFOJLHDAAAH.CalculateSize(FADJHJGNIMG);
		if (NPEBCGMOLHB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NPEBCGMOLHB);
		}
		if (NOPFMDLNNMH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GDAIMHDNFAB);
		}
		if (FFKJKHAFAJC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JLMMHPPIBOA);
		}
		if (OLAOBCHPFEF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LAJNMEEFGED);
		}
		if (JECPNHMHCON != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JECPNHMHCON);
		}
		if (APDEAGJFCDI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(APDEAGJFCDI);
		}
		num += PBLELLEBFOD.CalculateSize(EABMBLMBOBO);
		if (KHDKBEPMOJO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KHDKBEPMOJO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KFKOHHDIAKG Clone()
	{
		return new KFKOHHDIAKG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFKOHHDIAKG FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!KDLMFCMMABO.Equals(FAGMGGJEEDO.KDLMFCMMABO))
		{
			return false;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
		{
			return false;
		}
		if (!ENKHHFMNEDH.Equals(FAGMGGJEEDO.ENKHHFMNEDH))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (JNMGGHEDGED != FAGMGGJEEDO.JNMGGHEDGED)
		{
			return false;
		}
		if (EKDILPHHMFF != FAGMGGJEEDO.EKDILPHHMFF)
		{
			return false;
		}
		if (MGJGKMOPPIB != FAGMGGJEEDO.MGJGKMOPPIB)
		{
			return false;
		}
		if (OJHFDNODLPJ != FAGMGGJEEDO.OJHFDNODLPJ)
		{
			return false;
		}
		if (FABFCJJJIHG != FAGMGGJEEDO.FABFCJJJIHG)
		{
			return false;
		}
		if (!PHFCOLMANMO.Equals(FAGMGGJEEDO.PHFCOLMANMO))
		{
			return false;
		}
		if (!OKOFLPKOLCO.Equals(FAGMGGJEEDO.OKOFLPKOLCO))
		{
			return false;
		}
		if (!FCLBAJCNFNF.Equals(FAGMGGJEEDO.FCLBAJCNFNF))
		{
			return false;
		}
		if (!OBEMOLPCBDN.Equals(FAGMGGJEEDO.OBEMOLPCBDN))
		{
			return false;
		}
		if (!PEBACHHJKBF.Equals(FAGMGGJEEDO.PEBACHHJKBF))
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!JCGGNJMJEHE.Equals(FAGMGGJEEDO.JCGGNJMJEHE))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!BFOJLHDAAAH.Equals(FAGMGGJEEDO.BFOJLHDAAAH))
		{
			return false;
		}
		if (NPEBCGMOLHB != FAGMGGJEEDO.NPEBCGMOLHB)
		{
			return false;
		}
		if (!object.Equals(AGDPHGOIHJB, FAGMGGJEEDO.AGDPHGOIHJB))
		{
			return false;
		}
		if (!object.Equals(HLKMMKKOKMF, FAGMGGJEEDO.HLKMMKKOKMF))
		{
			return false;
		}
		if (!object.Equals(GDAIMHDNFAB, FAGMGGJEEDO.GDAIMHDNFAB))
		{
			return false;
		}
		if (!object.Equals(JLMMHPPIBOA, FAGMGGJEEDO.JLMMHPPIBOA))
		{
			return false;
		}
		if (!object.Equals(LAJNMEEFGED, FAGMGGJEEDO.LAJNMEEFGED))
		{
			return false;
		}
		if (JECPNHMHCON != FAGMGGJEEDO.JECPNHMHCON)
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		if (!PBLELLEBFOD.Equals(FAGMGGJEEDO.PBLELLEBFOD))
		{
			return false;
		}
		if (KHDKBEPMOJO != FAGMGGJEEDO.KHDKBEPMOJO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KFKOHHDIAKG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				KDLMFCMMABO.AddEntriesFrom(NJLELAOLJLP, NNPIHELBOAL);
				break;
			case 48u:
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				ENKHHFMNEDH.AddEntriesFrom(NJLELAOLJLP, PBPPEPAPFCC);
				break;
			case 66u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JNMGGHEDGED = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EKDILPHHMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MGJGKMOPPIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OJHFDNODLPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				FABFCJJJIHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				KJLGNMFJJLM.AddEntriesFrom(NJLELAOLJLP, JOPIBLLPLOK);
				break;
			case 122u:
				ALELOHGHBMM.AddEntriesFrom(NJLELAOLJLP, BOAFKCMMMDM);
				break;
			case 130u:
				LELAIDHNNCK.AddEntriesFrom(NJLELAOLJLP, JGGKEHBHHCK);
				break;
			case 138u:
				LFBMOHJLLEI.AddEntriesFrom(NJLELAOLJLP, DDDHHOJONDN);
				break;
			case 146u:
				AFGDHFKBJEN.AddEntriesFrom(NJLELAOLJLP, JPONLEJHOHG);
				break;
			case 152u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 160u:
			case 162u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, ECOFOPBJGDK);
				break;
			case 168u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
			case 186u:
				BFOJLHDAAAH.AddEntriesFrom(NJLELAOLJLP, FADJHJGNIMG);
				break;
			case 192u:
				NPEBCGMOLHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 202u:
				if (NOPFMDLNNMH == null)
				{
					NOPFMDLNNMH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NOPFMDLNNMH);
				break;
			case 210u:
				if (KAKHODMGIMN == null)
				{
					KAKHODMGIMN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KAKHODMGIMN);
				break;
			case 218u:
				if (FOIPNALGODJ == null)
				{
					FOIPNALGODJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FOIPNALGODJ);
				break;
			case 226u:
				if (FFKJKHAFAJC == null)
				{
					FFKJKHAFAJC = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FFKJKHAFAJC);
				break;
			case 234u:
				if (OLAOBCHPFEF == null)
				{
					OLAOBCHPFEF = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OLAOBCHPFEF);
				break;
			case 240u:
				JECPNHMHCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 248u:
				APDEAGJFCDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
			case 258u:
				PBLELLEBFOD.AddEntriesFrom(NJLELAOLJLP, EABMBLMBOBO);
				break;
			case 264u:
				KHDKBEPMOJO = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		num ^= KDLMFCMMABO.GetHashCode();
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
		}
		num ^= ENKHHFMNEDH.GetHashCode();
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (JNMGGHEDGED != 0)
		{
			num ^= JNMGGHEDGED.GetHashCode();
		}
		if (EKDILPHHMFF != 0)
		{
			num ^= EKDILPHHMFF.GetHashCode();
		}
		if (MGJGKMOPPIB != 0)
		{
			num ^= MGJGKMOPPIB.GetHashCode();
		}
		if (OJHFDNODLPJ != 0)
		{
			num ^= OJHFDNODLPJ.GetHashCode();
		}
		if (FABFCJJJIHG != 0)
		{
			num ^= FABFCJJJIHG.GetHashCode();
		}
		num ^= PHFCOLMANMO.GetHashCode();
		num ^= OKOFLPKOLCO.GetHashCode();
		num ^= FCLBAJCNFNF.GetHashCode();
		num ^= OBEMOLPCBDN.GetHashCode();
		num ^= PEBACHHJKBF.GetHashCode();
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		num ^= JCGGNJMJEHE.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		num ^= BFOJLHDAAAH.GetHashCode();
		if (NPEBCGMOLHB != 0)
		{
			num ^= NPEBCGMOLHB.GetHashCode();
		}
		if (NOPFMDLNNMH != null)
		{
			num ^= AGDPHGOIHJB.GetHashCode();
		}
		if (KAKHODMGIMN != null)
		{
			num ^= HLKMMKKOKMF.GetHashCode();
		}
		if (FOIPNALGODJ != null)
		{
			num ^= GDAIMHDNFAB.GetHashCode();
		}
		if (FFKJKHAFAJC != null)
		{
			num ^= JLMMHPPIBOA.GetHashCode();
		}
		if (OLAOBCHPFEF != null)
		{
			num ^= LAJNMEEFGED.GetHashCode();
		}
		if (JECPNHMHCON != 0)
		{
			num ^= JECPNHMHCON.GetHashCode();
		}
		if (APDEAGJFCDI != 0)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		num ^= PBLELLEBFOD.GetHashCode();
		if (KHDKBEPMOJO != 0)
		{
			num ^= KHDKBEPMOJO.GetHashCode();
		}
		return num;
	}
}
