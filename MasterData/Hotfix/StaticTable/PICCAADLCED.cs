using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PICCAADLCED : FNJFJGIKAEC, IMessage<PICCAADLCED>, IMessage, IEquatable<PICCAADLCED>, IDeepCloneable<PICCAADLCED>
{
	private static readonly MessageParser<PICCAADLCED> MMNJJHHIGGP = new MessageParser<PICCAADLCED>(() => new PICCAADLCED());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GMHJFOEEMKA = 4;

	private uint IHLBIKOKNAG;

	public const int PHNCBOKILEF = 5;

	private string ICEJGMCDNAD = "";

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int MCJLEAIMHOD = 7;

	private string GODEKEDPGDP = "";

	public const int CGBOMFHNKHG = 8;

	private uint KDLMFCMMABO;

	public const int MLJMEANBNFD = 9;

	private uint DBHBCGHDPHB;

	public const int LCOKOIMCCGH = 10;

	private uint KKPPIKKIJOP;

	public const int MPIPACJIKIG = 11;

	private uint JMBJOHJGJOO;

	public const int NEKNBODMGFB = 12;

	private static readonly FieldCodec<uint> BDNKAJDBHNE = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> LOONDJKNCNF = new RepeatedField<uint>();

	public const int KAOPLEOBGHO = 13;

	private static readonly FieldCodec<uint> JKPPKKJCBBG = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> ANFFJLCLHDE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PICCAADLCED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessPlayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CPFLLGIMPDB
	{
		get
		{
			return IHLBIKOKNAG;
		}
		set
		{
			IHLBIKOKNAG = value;
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string ALPDDKAJKOC
	{
		get
		{
			return GODEKEDPGDP;
		}
		set
		{
			GODEKEDPGDP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MBBAAHNLBNM
	{
		get
		{
			return KDLMFCMMABO;
		}
		set
		{
			KDLMFCMMABO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHKBMMGOMH
	{
		get
		{
			return DBHBCGHDPHB;
		}
		set
		{
			DBHBCGHDPHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBEBPCALEDD
	{
		get
		{
			return KKPPIKKIJOP;
		}
		set
		{
			KKPPIKKIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GAINDJMAPCO
	{
		get
		{
			return JMBJOHJGJOO;
		}
		set
		{
			JMBJOHJGJOO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PDFPIEOBAOG => LOONDJKNCNF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MJCOPGDAJGM => ANFFJLCLHDE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CNKDAKIMNIM => CPFLLGIMPDB;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string OEEKFOOGACM => ALPDDKAJKOC;

	public uint CHBEHMCJIID => MBBAAHNLBNM;

	public uint EABIIIPHOIB => IEHKBMMGOMH;

	public uint EDOPELMMMDO => JBEBPCALEDD;

	public uint NLEDEMNNOGJ => GAINDJMAPCO;

	public RepeatedField<uint> KNBHFLHNPHF => PDFPIEOBAOG;

	public RepeatedField<uint> NBGGHLPKICG => MJCOPGDAJGM;

	[DebuggerNonUserCode]
	public void MergeFrom(PICCAADLCED FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CPFLLGIMPDB != 0)
		{
			CPFLLGIMPDB = FAGMGGJEEDO.CPFLLGIMPDB;
		}
		if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
		{
			AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.ALPDDKAJKOC.Length != 0)
		{
			ALPDDKAJKOC = FAGMGGJEEDO.ALPDDKAJKOC;
		}
		if (FAGMGGJEEDO.MBBAAHNLBNM != 0)
		{
			MBBAAHNLBNM = FAGMGGJEEDO.MBBAAHNLBNM;
		}
		if (FAGMGGJEEDO.IEHKBMMGOMH != 0)
		{
			IEHKBMMGOMH = FAGMGGJEEDO.IEHKBMMGOMH;
		}
		if (FAGMGGJEEDO.JBEBPCALEDD != 0)
		{
			JBEBPCALEDD = FAGMGGJEEDO.JBEBPCALEDD;
		}
		if (FAGMGGJEEDO.GAINDJMAPCO != 0)
		{
			GAINDJMAPCO = FAGMGGJEEDO.GAINDJMAPCO;
		}
		LOONDJKNCNF.Add(FAGMGGJEEDO.LOONDJKNCNF);
		ANFFJLCLHDE.Add(FAGMGGJEEDO.ANFFJLCLHDE);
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (CPFLLGIMPDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CPFLLGIMPDB);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (ALPDDKAJKOC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ALPDDKAJKOC);
		}
		if (MBBAAHNLBNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MBBAAHNLBNM);
		}
		if (IEHKBMMGOMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IEHKBMMGOMH);
		}
		if (JBEBPCALEDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JBEBPCALEDD);
		}
		if (GAINDJMAPCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GAINDJMAPCO);
		}
		LOONDJKNCNF.WriteTo(PIDKCNDGKEF, BDNKAJDBHNE);
		ANFFJLCLHDE.WriteTo(PIDKCNDGKEF, JKPPKKJCBBG);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PICCAADLCED);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CPFLLGIMPDB != 0)
		{
			num ^= CPFLLGIMPDB.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (ALPDDKAJKOC.Length != 0)
		{
			num ^= ALPDDKAJKOC.GetHashCode();
		}
		if (MBBAAHNLBNM != 0)
		{
			num ^= MBBAAHNLBNM.GetHashCode();
		}
		if (IEHKBMMGOMH != 0)
		{
			num ^= IEHKBMMGOMH.GetHashCode();
		}
		if (JBEBPCALEDD != 0)
		{
			num ^= JBEBPCALEDD.GetHashCode();
		}
		if (GAINDJMAPCO != 0)
		{
			num ^= GAINDJMAPCO.GetHashCode();
		}
		num ^= LOONDJKNCNF.GetHashCode();
		return num ^ ANFFJLCLHDE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PICCAADLCED FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (CPFLLGIMPDB != FAGMGGJEEDO.CPFLLGIMPDB)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (ALPDDKAJKOC != FAGMGGJEEDO.ALPDDKAJKOC)
		{
			return false;
		}
		if (MBBAAHNLBNM != FAGMGGJEEDO.MBBAAHNLBNM)
		{
			return false;
		}
		if (IEHKBMMGOMH != FAGMGGJEEDO.IEHKBMMGOMH)
		{
			return false;
		}
		if (JBEBPCALEDD != FAGMGGJEEDO.JBEBPCALEDD)
		{
			return false;
		}
		if (GAINDJMAPCO != FAGMGGJEEDO.GAINDJMAPCO)
		{
			return false;
		}
		if (!LOONDJKNCNF.Equals(FAGMGGJEEDO.LOONDJKNCNF))
		{
			return false;
		}
		if (!ANFFJLCLHDE.Equals(FAGMGGJEEDO.ANFFJLCLHDE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PICCAADLCED Clone()
	{
		return new PICCAADLCED(this);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (CPFLLGIMPDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPFLLGIMPDB);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (ALPDDKAJKOC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ALPDDKAJKOC);
		}
		if (MBBAAHNLBNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBBAAHNLBNM);
		}
		if (IEHKBMMGOMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHKBMMGOMH);
		}
		if (JBEBPCALEDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBEBPCALEDD);
		}
		if (GAINDJMAPCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAINDJMAPCO);
		}
		num += LOONDJKNCNF.CalculateSize(BDNKAJDBHNE);
		return num + ANFFJLCLHDE.CalculateSize(JKPPKKJCBBG);
	}

	[DebuggerNonUserCode]
	public PICCAADLCED(PICCAADLCED FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IHLBIKOKNAG = FAGMGGJEEDO.IHLBIKOKNAG;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		GODEKEDPGDP = FAGMGGJEEDO.GODEKEDPGDP;
		KDLMFCMMABO = FAGMGGJEEDO.KDLMFCMMABO;
		DBHBCGHDPHB = FAGMGGJEEDO.DBHBCGHDPHB;
		KKPPIKKIJOP = FAGMGGJEEDO.KKPPIKKIJOP;
		JMBJOHJGJOO = FAGMGGJEEDO.JMBJOHJGJOO;
		LOONDJKNCNF = FAGMGGJEEDO.LOONDJKNCNF.Clone();
		ANFFJLCLHDE = FAGMGGJEEDO.ANFFJLCLHDE.Clone();
	}

	[DebuggerNonUserCode]
	public PICCAADLCED()
	{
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CPFLLGIMPDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				ALPDDKAJKOC = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				MBBAAHNLBNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				IEHKBMMGOMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JBEBPCALEDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				GAINDJMAPCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				LOONDJKNCNF.AddEntriesFrom(NJLELAOLJLP, BDNKAJDBHNE);
				break;
			case 104u:
			case 106u:
				ANFFJLCLHDE.AddEntriesFrom(NJLELAOLJLP, JKPPKKJCBBG);
				break;
			}
		}
	}
}
