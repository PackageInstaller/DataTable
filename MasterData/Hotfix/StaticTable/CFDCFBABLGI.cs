using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFDCFBABLGI : FNJFJGIKAEC, IMessage<CFDCFBABLGI>, IMessage, IEquatable<CFDCFBABLGI>, IDeepCloneable<CFDCFBABLGI>, OCKHJIPBLAO, GBOCJAFKBJN
{
	private static readonly MessageParser<CFDCFBABLGI> MMNJJHHIGGP = new MessageParser<CFDCFBABLGI>(() => new CFDCFBABLGI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PMCFAKPFBLO = 4;

	private JPKBLHJDOAI KAHJPDECKEL;

	public const int LKLGFFBMGNN = 5;

	private uint BLBHJKJBAKM;

	public const int OAGMJJIGLHF = 6;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int MBKDANLEPDK = 7;

	private static readonly FieldCodec<uint> ACDMCCKALPC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> GCMIOPOCHGH = new RepeatedField<uint>();

	public const int JCPFIHABGJF = 8;

	private static readonly FieldCodec<uint> LDIEOAGKIOO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> EBCFFIJJPBG = new RepeatedField<uint>();

	public const int KKJHBHBHHGC = 9;

	private uint EJANLFAKBLK;

	public const int OGCIINJPODI = 10;

	private uint ONIGNCIGLFK;

	public const int LAJALFJENKH = 11;

	private uint PIHDDFKBLJN;

	public const int HBGOFNHFGNK = 12;

	private string IJLNFFBALJC = "";

	public const int MJKOOOBKBDP = 13;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int OIOIAIJKDPD = 14;

	private uint PBIAOLFIJOP;

	public const int EGJONBJCNDG = 15;

	private string OMJBBCEGOFA = "";

	public const int KOHCCCAAIAP = 16;

	private uint FFGEFDMLLHK;

	public const int IEJNGCODMAF = 17;

	private uint MJLAEOOKDIO;

	[DebuggerNonUserCode]
	public static MessageParser<CFDCFBABLGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2ChipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI BDMPMGPJDOH
	{
		get
		{
			return KAHJPDECKEL;
		}
		set
		{
			KAHJPDECKEL = value;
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
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLCEOGLCJCH => GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMGBEOFMIDM => EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJGJCAEJMCO
	{
		get
		{
			return ONIGNCIGLFK;
		}
		set
		{
			ONIGNCIGLFK = value;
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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string JOGIIONLBAD
	{
		get
		{
			return OMJBBCEGOFA;
		}
		set
		{
			OMJBBCEGOFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EMJEPGKGGCF
	{
		get
		{
			return FFGEFDMLLHK;
		}
		set
		{
			FFGEFDMLLHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOCCBBHIAEB
	{
		get
		{
			return MJLAEOOKDIO;
		}
		set
		{
			MJLAEOOKDIO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI HPIFBBHAPHL => BDMPMGPJDOH;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public RepeatedField<uint> PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> PLBJLNMMDCI => FMGBEOFMIDM;

	public uint LCHEENAAGGA => OBMPCABEPHF;

	public uint ICLJHEGOPKG => EJGJCAEJMCO;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string LAPDJNJBCBK => JOGIIONLBAD;

	public uint KLNPBCDHMEH => EMJEPGKGGCF;

	public uint ODJFMEBCBCH => KOCCBBHIAEB;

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
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (KAHJPDECKEL == null)
				{
					KAHJPDECKEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KAHJPDECKEL);
				break;
			case 40u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 56u:
			case 58u:
				GCMIOPOCHGH.AddEntriesFrom(NJLELAOLJLP, ACDMCCKALPC);
				break;
			case 64u:
			case 66u:
				EBCFFIJJPBG.AddEntriesFrom(NJLELAOLJLP, LDIEOAGKIOO);
				break;
			case 72u:
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EJGJCAEJMCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 112u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				JOGIIONLBAD = NJLELAOLJLP.ReadString();
				break;
			case 128u:
				EMJEPGKGGCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				KOCCBBHIAEB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFDCFBABLGI);
	}

	[DebuggerNonUserCode]
	public CFDCFBABLGI()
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KAHJPDECKEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BDMPMGPJDOH);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		GCMIOPOCHGH.WriteTo(PIDKCNDGKEF, ACDMCCKALPC);
		EBCFFIJJPBG.WriteTo(PIDKCNDGKEF, LDIEOAGKIOO);
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (EJGJCAEJMCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EJGJCAEJMCO);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(JOGIIONLBAD);
		}
		if (EMJEPGKGGCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(EMJEPGKGGCF);
		}
		if (KOCCBBHIAEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(KOCCBBHIAEB);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
	{
		JOLPLDKCLNG.CPANKKGFGFG(this);
	}

	[DebuggerNonUserCode]
	public CFDCFBABLGI(CFDCFBABLGI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BDMPMGPJDOH = ((FAGMGGJEEDO.KAHJPDECKEL != null) ? FAGMGGJEEDO.BDMPMGPJDOH.Clone() : null);
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG.Clone();
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		ONIGNCIGLFK = FAGMGGJEEDO.ONIGNCIGLFK;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		OMJBBCEGOFA = FAGMGGJEEDO.OMJBBCEGOFA;
		FFGEFDMLLHK = FAGMGGJEEDO.FFGEFDMLLHK;
		MJLAEOOKDIO = FAGMGGJEEDO.MJLAEOOKDIO;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KAHJPDECKEL != null)
		{
			num ^= BDMPMGPJDOH.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		num ^= EMPOALIKOMG.GetHashCode();
		num ^= GCMIOPOCHGH.GetHashCode();
		num ^= EBCFFIJJPBG.GetHashCode();
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (EJGJCAEJMCO != 0)
		{
			num ^= EJGJCAEJMCO.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num ^= JOGIIONLBAD.GetHashCode();
		}
		if (EMJEPGKGGCF != 0)
		{
			num ^= EMJEPGKGGCF.GetHashCode();
		}
		if (KOCCBBHIAEB != 0)
		{
			num ^= KOCCBBHIAEB.GetHashCode();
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KAHJPDECKEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDMPMGPJDOH);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		num += GCMIOPOCHGH.CalculateSize(ACDMCCKALPC);
		num += EBCFFIJJPBG.CalculateSize(LDIEOAGKIOO);
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (EJGJCAEJMCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJGJCAEJMCO);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOGIIONLBAD);
		}
		if (EMJEPGKGGCF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EMJEPGKGGCF);
		}
		if (KOCCBBHIAEB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KOCCBBHIAEB);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(CFDCFBABLGI FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(BDMPMGPJDOH, FAGMGGJEEDO.BDMPMGPJDOH))
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		if (!GCMIOPOCHGH.Equals(FAGMGGJEEDO.GCMIOPOCHGH))
		{
			return false;
		}
		if (!EBCFFIJJPBG.Equals(FAGMGGJEEDO.EBCFFIJJPBG))
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (EJGJCAEJMCO != FAGMGGJEEDO.EJGJCAEJMCO)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (JOGIIONLBAD != FAGMGGJEEDO.JOGIIONLBAD)
		{
			return false;
		}
		if (EMJEPGKGGCF != FAGMGGJEEDO.EMJEPGKGGCF)
		{
			return false;
		}
		if (KOCCBBHIAEB != FAGMGGJEEDO.KOCCBBHIAEB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFDCFBABLGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KAHJPDECKEL != null)
		{
			if (KAHJPDECKEL == null)
			{
				KAHJPDECKEL = new JPKBLHJDOAI();
			}
			BDMPMGPJDOH.MergeFrom(FAGMGGJEEDO.BDMPMGPJDOH);
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		GCMIOPOCHGH.Add(FAGMGGJEEDO.GCMIOPOCHGH);
		EBCFFIJJPBG.Add(FAGMGGJEEDO.EBCFFIJJPBG);
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.EJGJCAEJMCO != 0)
		{
			EJGJCAEJMCO = FAGMGGJEEDO.EJGJCAEJMCO;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.JOGIIONLBAD.Length != 0)
		{
			JOGIIONLBAD = FAGMGGJEEDO.JOGIIONLBAD;
		}
		if (FAGMGGJEEDO.EMJEPGKGGCF != 0)
		{
			EMJEPGKGGCF = FAGMGGJEEDO.EMJEPGKGGCF;
		}
		if (FAGMGGJEEDO.KOCCBBHIAEB != 0)
		{
			KOCCBBHIAEB = FAGMGGJEEDO.KOCCBBHIAEB;
		}
	}

	[DebuggerNonUserCode]
	public CFDCFBABLGI Clone()
	{
		return new CFDCFBABLGI(this);
	}
}
