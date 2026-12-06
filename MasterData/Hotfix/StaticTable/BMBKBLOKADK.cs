using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMBKBLOKADK : FNJFJGIKAEC, IMessage<BMBKBLOKADK>, IMessage, IEquatable<BMBKBLOKADK>, IDeepCloneable<BMBKBLOKADK>
{
	private static readonly MessageParser<BMBKBLOKADK> MMNJJHHIGGP = new MessageParser<BMBKBLOKADK>(() => new BMBKBLOKADK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int DACPKBFJEJK = 3;

	private uint BFPKBMJMIMO;

	public const int HKHMBGLMDGE = 4;

	private uint HFFPFCCNKJH;

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	public const int GGOECJMOCLC = 6;

	private string BIEBIKNGKIC = "";

	public const int ENKEAJJFBOI = 7;

	private string LMEHGECIPPP = "";

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int NKHLHEMFFJH = 9;

	private uint DOLMGDLDAAM;

	public const int JMJABNLHMHK = 10;

	private uint KOKJCEFFHLA;

	public const int HADAHDOECFO = 11;

	private string OOGIDONPGFG = "";

	public const int LGGHMEGCALN = 12;

	private uint MJLALMLBKDN;

	public const int JPKOAIICIIG = 13;

	private uint ENHJFKFHFKC;

	public const int BKNDKOLGFID = 14;

	private uint LIICCJDPHEA;

	public const int LOAEKAOMFCG = 15;

	private uint BCAAFEENKLA;

	public const int JAFJKIANPND = 16;

	private uint CHKEOMBPENG;

	public const int PFFENFIKGGF = 17;

	private uint DCAOAMKOKBE;

	public const int AHAJJHCLDGM = 18;

	private static readonly MapField<uint, uint>.Codec APHLFDCCCHA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 146u);

	private readonly MapField<uint, uint> LLNNJODFINM = new MapField<uint, uint>();

	public const int LGPNLEBOMII = 19;

	private static readonly MapField<uint, uint>.Codec KJCKELHCCCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 154u);

	private readonly MapField<uint, uint> HCKKFDFJILB = new MapField<uint, uint>();

	public const int IIEDHNDJLON = 20;

	private static readonly MapField<uint, uint>.Codec KMLIBFHAOFD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 162u);

	private readonly MapField<uint, uint> JKLCCMGNDPB = new MapField<uint, uint>();

	public const int AJMIGFHIKGI = 21;

	private uint EDPCGACAOFL;

	public const int OGIPACIBBLK = 22;

	private string MPKFPNAEHNF = "";

	public const int EKJMACMOPLC = 23;

	private static readonly MapField<uint, uint>.Codec CEOLLIPOLGE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 186u);

	private readonly MapField<uint, uint> NOHFPMLBKNH = new MapField<uint, uint>();

	public const int FEJEFIAEJJN = 24;

	private static readonly MapField<uint, uint>.Codec LCBJKAHJHNJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 194u);

	private readonly MapField<uint, uint> ENNMICDJHMJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BMBKBLOKADK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AKPJPCPAPMN
	{
		get
		{
			return HFFPFCCNKJH;
		}
		set
		{
			HFFPFCCNKJH = value;
		}
	}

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

	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint LOMCEFPKDGF
	{
		get
		{
			return DOLMGDLDAAM;
		}
		set
		{
			DOLMGDLDAAM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECCAGBJEMGF
	{
		get
		{
			return KOKJCEFFHLA;
		}
		set
		{
			KOKJCEFFHLA = value;
		}
	}

	[DebuggerNonUserCode]
	public string LHJBPIMJBMH
	{
		get
		{
			return OOGIDONPGFG;
		}
		set
		{
			OOGIDONPGFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FACOHKFEFGK
	{
		get
		{
			return ENHJFKFHFKC;
		}
		set
		{
			ENHJFKFHFKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FOHGJLHHLLO
	{
		get
		{
			return LIICCJDPHEA;
		}
		set
		{
			LIICCJDPHEA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMDMJLILDJN
	{
		get
		{
			return BCAAFEENKLA;
		}
		set
		{
			BCAAFEENKLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJNBEEBHBAN
	{
		get
		{
			return CHKEOMBPENG;
		}
		set
		{
			CHKEOMBPENG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ANNLMINCDLC
	{
		get
		{
			return DCAOAMKOKBE;
		}
		set
		{
			DCAOAMKOKBE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LLFPCMOPDHO => LLNNJODFINM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JCCKPGCDEHL => HCKKFDFJILB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> KGBEGFGLEIG => JKLCCMGNDPB;

	[DebuggerNonUserCode]
	public uint LFADFCKBJGL
	{
		get
		{
			return EDPCGACAOFL;
		}
		set
		{
			EDPCGACAOFL = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGLNBIIKICM
	{
		get
		{
			return MPKFPNAEHNF;
		}
		set
		{
			MPKFPNAEHNF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CEJBJFFGOID => NOHFPMLBKNH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> MEKJKBDHJDG => ENNMICDJHMJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public uint AOILNOHCNJL => AKPJPCPAPMN;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint DNNHMIIMMIA => LOMCEFPKDGF;

	public uint IPFFICMAOAA => ECCAGBJEMGF;

	public string MJLOJBHPDOH => LHJBPIMJBMH;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint MKFHGPLJOEI => FACOHKFEFGK;

	public uint DJDONBIPKHA => FOHGJLHHLLO;

	public uint ENLFMEFMEFO => MMDMJLILDJN;

	public uint LPNJOMGHNFE => PJNBEEBHBAN;

	public uint CAJDBGPCNEE => ANNLMINCDLC;

	public MapField<uint, uint> NBBMNILGABM => LLFPCMOPDHO;

	public MapField<uint, uint> FPPBFAPIDAB => JCCKPGCDEHL;

	public MapField<uint, uint> CMDHAGOHFGD => KGBEGFGLEIG;

	public uint OJMDPECLBIL => LFADFCKBJGL;

	public string FGHBPAIDDKF => BGLNBIIKICM;

	public MapField<uint, uint> DCOMPHPDELG => CEJBJFFGOID;

	public MapField<uint, uint> DJJEEANGLAA => MEKJKBDHJDG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMBKBLOKADK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (AKPJPCPAPMN != 0)
		{
			num ^= AKPJPCPAPMN.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (LOMCEFPKDGF != 0)
		{
			num ^= LOMCEFPKDGF.GetHashCode();
		}
		if (ECCAGBJEMGF != 0)
		{
			num ^= ECCAGBJEMGF.GetHashCode();
		}
		if (LHJBPIMJBMH.Length != 0)
		{
			num ^= LHJBPIMJBMH.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (FACOHKFEFGK != 0)
		{
			num ^= FACOHKFEFGK.GetHashCode();
		}
		if (FOHGJLHHLLO != 0)
		{
			num ^= FOHGJLHHLLO.GetHashCode();
		}
		if (MMDMJLILDJN != 0)
		{
			num ^= MMDMJLILDJN.GetHashCode();
		}
		if (PJNBEEBHBAN != 0)
		{
			num ^= PJNBEEBHBAN.GetHashCode();
		}
		if (ANNLMINCDLC != 0)
		{
			num ^= ANNLMINCDLC.GetHashCode();
		}
		num ^= LLFPCMOPDHO.GetHashCode();
		num ^= JCCKPGCDEHL.GetHashCode();
		num ^= KGBEGFGLEIG.GetHashCode();
		if (LFADFCKBJGL != 0)
		{
			num ^= LFADFCKBJGL.GetHashCode();
		}
		if (BGLNBIIKICM.Length != 0)
		{
			num ^= BGLNBIIKICM.GetHashCode();
		}
		num ^= CEJBJFFGOID.GetHashCode();
		return num ^ MEKJKBDHJDG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BMBKBLOKADK FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (AKPJPCPAPMN != FAGMGGJEEDO.AKPJPCPAPMN)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (LOMCEFPKDGF != FAGMGGJEEDO.LOMCEFPKDGF)
		{
			return false;
		}
		if (ECCAGBJEMGF != FAGMGGJEEDO.ECCAGBJEMGF)
		{
			return false;
		}
		if (LHJBPIMJBMH != FAGMGGJEEDO.LHJBPIMJBMH)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (FACOHKFEFGK != FAGMGGJEEDO.FACOHKFEFGK)
		{
			return false;
		}
		if (FOHGJLHHLLO != FAGMGGJEEDO.FOHGJLHHLLO)
		{
			return false;
		}
		if (MMDMJLILDJN != FAGMGGJEEDO.MMDMJLILDJN)
		{
			return false;
		}
		if (PJNBEEBHBAN != FAGMGGJEEDO.PJNBEEBHBAN)
		{
			return false;
		}
		if (ANNLMINCDLC != FAGMGGJEEDO.ANNLMINCDLC)
		{
			return false;
		}
		if (!LLFPCMOPDHO.Equals(FAGMGGJEEDO.LLFPCMOPDHO))
		{
			return false;
		}
		if (!JCCKPGCDEHL.Equals(FAGMGGJEEDO.JCCKPGCDEHL))
		{
			return false;
		}
		if (!KGBEGFGLEIG.Equals(FAGMGGJEEDO.KGBEGFGLEIG))
		{
			return false;
		}
		if (LFADFCKBJGL != FAGMGGJEEDO.LFADFCKBJGL)
		{
			return false;
		}
		if (BGLNBIIKICM != FAGMGGJEEDO.BGLNBIIKICM)
		{
			return false;
		}
		if (!CEJBJFFGOID.Equals(FAGMGGJEEDO.CEJBJFFGOID))
		{
			return false;
		}
		if (!MEKJKBDHJDG.Equals(FAGMGGJEEDO.MEKJKBDHJDG))
		{
			return false;
		}
		return true;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AKPJPCPAPMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				LOMCEFPKDGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ECCAGBJEMGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				LHJBPIMJBMH = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				FACOHKFEFGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FOHGJLHHLLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				MMDMJLILDJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				PJNBEEBHBAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				ANNLMINCDLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				LLNNJODFINM.AddEntriesFrom(NJLELAOLJLP, APHLFDCCCHA);
				break;
			case 154u:
				HCKKFDFJILB.AddEntriesFrom(NJLELAOLJLP, KJCKELHCCCL);
				break;
			case 162u:
				JKLCCMGNDPB.AddEntriesFrom(NJLELAOLJLP, KMLIBFHAOFD);
				break;
			case 168u:
				LFADFCKBJGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 178u:
				BGLNBIIKICM = NJLELAOLJLP.ReadString();
				break;
			case 186u:
				NOHFPMLBKNH.AddEntriesFrom(NJLELAOLJLP, CEOLLIPOLGE);
				break;
			case 194u:
				ENNMICDJHMJ.AddEntriesFrom(NJLELAOLJLP, LCBJKAHJHNJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMBKBLOKADK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.AKPJPCPAPMN != 0)
			{
				AKPJPCPAPMN = FAGMGGJEEDO.AKPJPCPAPMN;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.LOMCEFPKDGF != 0)
			{
				LOMCEFPKDGF = FAGMGGJEEDO.LOMCEFPKDGF;
			}
			if (FAGMGGJEEDO.ECCAGBJEMGF != 0)
			{
				ECCAGBJEMGF = FAGMGGJEEDO.ECCAGBJEMGF;
			}
			if (FAGMGGJEEDO.LHJBPIMJBMH.Length != 0)
			{
				LHJBPIMJBMH = FAGMGGJEEDO.LHJBPIMJBMH;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.FACOHKFEFGK != 0)
			{
				FACOHKFEFGK = FAGMGGJEEDO.FACOHKFEFGK;
			}
			if (FAGMGGJEEDO.FOHGJLHHLLO != 0)
			{
				FOHGJLHHLLO = FAGMGGJEEDO.FOHGJLHHLLO;
			}
			if (FAGMGGJEEDO.MMDMJLILDJN != 0)
			{
				MMDMJLILDJN = FAGMGGJEEDO.MMDMJLILDJN;
			}
			if (FAGMGGJEEDO.PJNBEEBHBAN != 0)
			{
				PJNBEEBHBAN = FAGMGGJEEDO.PJNBEEBHBAN;
			}
			if (FAGMGGJEEDO.ANNLMINCDLC != 0)
			{
				ANNLMINCDLC = FAGMGGJEEDO.ANNLMINCDLC;
			}
			LLNNJODFINM.Add(FAGMGGJEEDO.LLNNJODFINM);
			HCKKFDFJILB.Add(FAGMGGJEEDO.HCKKFDFJILB);
			JKLCCMGNDPB.Add(FAGMGGJEEDO.JKLCCMGNDPB);
			if (FAGMGGJEEDO.LFADFCKBJGL != 0)
			{
				LFADFCKBJGL = FAGMGGJEEDO.LFADFCKBJGL;
			}
			if (FAGMGGJEEDO.BGLNBIIKICM.Length != 0)
			{
				BGLNBIIKICM = FAGMGGJEEDO.BGLNBIIKICM;
			}
			NOHFPMLBKNH.Add(FAGMGGJEEDO.NOHFPMLBKNH);
			ENNMICDJHMJ.Add(FAGMGGJEEDO.ENNMICDJHMJ);
		}
	}

	[DebuggerNonUserCode]
	public BMBKBLOKADK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (AKPJPCPAPMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKPJPCPAPMN);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (LOMCEFPKDGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOMCEFPKDGF);
		}
		if (ECCAGBJEMGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECCAGBJEMGF);
		}
		if (LHJBPIMJBMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHJBPIMJBMH);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (FACOHKFEFGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FACOHKFEFGK);
		}
		if (FOHGJLHHLLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOHGJLHHLLO);
		}
		if (MMDMJLILDJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDMJLILDJN);
		}
		if (PJNBEEBHBAN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PJNBEEBHBAN);
		}
		if (ANNLMINCDLC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ANNLMINCDLC);
		}
		num += LLNNJODFINM.CalculateSize(APHLFDCCCHA);
		num += HCKKFDFJILB.CalculateSize(KJCKELHCCCL);
		num += JKLCCMGNDPB.CalculateSize(KMLIBFHAOFD);
		if (LFADFCKBJGL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LFADFCKBJGL);
		}
		if (BGLNBIIKICM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BGLNBIIKICM);
		}
		num += NOHFPMLBKNH.CalculateSize(CEOLLIPOLGE);
		return num + ENNMICDJHMJ.CalculateSize(LCBJKAHJHNJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (AKPJPCPAPMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AKPJPCPAPMN);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (LOMCEFPKDGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LOMCEFPKDGF);
		}
		if (ECCAGBJEMGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ECCAGBJEMGF);
		}
		if (LHJBPIMJBMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(LHJBPIMJBMH);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (FACOHKFEFGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FACOHKFEFGK);
		}
		if (FOHGJLHHLLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FOHGJLHHLLO);
		}
		if (MMDMJLILDJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MMDMJLILDJN);
		}
		if (PJNBEEBHBAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(PJNBEEBHBAN);
		}
		if (ANNLMINCDLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(ANNLMINCDLC);
		}
		LLNNJODFINM.WriteTo(PIDKCNDGKEF, APHLFDCCCHA);
		HCKKFDFJILB.WriteTo(PIDKCNDGKEF, KJCKELHCCCL);
		JKLCCMGNDPB.WriteTo(PIDKCNDGKEF, KMLIBFHAOFD);
		if (LFADFCKBJGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(LFADFCKBJGL);
		}
		if (BGLNBIIKICM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(BGLNBIIKICM);
		}
		NOHFPMLBKNH.WriteTo(PIDKCNDGKEF, CEOLLIPOLGE);
		ENNMICDJHMJ.WriteTo(PIDKCNDGKEF, LCBJKAHJHNJ);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BMBKBLOKADK Clone()
	{
		return new BMBKBLOKADK(this);
	}

	[DebuggerNonUserCode]
	public BMBKBLOKADK(BMBKBLOKADK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		HFFPFCCNKJH = FAGMGGJEEDO.HFFPFCCNKJH;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DOLMGDLDAAM = FAGMGGJEEDO.DOLMGDLDAAM;
		KOKJCEFFHLA = FAGMGGJEEDO.KOKJCEFFHLA;
		OOGIDONPGFG = FAGMGGJEEDO.OOGIDONPGFG;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		ENHJFKFHFKC = FAGMGGJEEDO.ENHJFKFHFKC;
		LIICCJDPHEA = FAGMGGJEEDO.LIICCJDPHEA;
		BCAAFEENKLA = FAGMGGJEEDO.BCAAFEENKLA;
		CHKEOMBPENG = FAGMGGJEEDO.CHKEOMBPENG;
		DCAOAMKOKBE = FAGMGGJEEDO.DCAOAMKOKBE;
		LLNNJODFINM = FAGMGGJEEDO.LLNNJODFINM.Clone();
		HCKKFDFJILB = FAGMGGJEEDO.HCKKFDFJILB.Clone();
		JKLCCMGNDPB = FAGMGGJEEDO.JKLCCMGNDPB.Clone();
		EDPCGACAOFL = FAGMGGJEEDO.EDPCGACAOFL;
		MPKFPNAEHNF = FAGMGGJEEDO.MPKFPNAEHNF;
		NOHFPMLBKNH = FAGMGGJEEDO.NOHFPMLBKNH.Clone();
		ENNMICDJHMJ = FAGMGGJEEDO.ENNMICDJHMJ.Clone();
	}
}
