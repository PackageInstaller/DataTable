using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EABPAPMLFGM : FNJFJGIKAEC, IMessage<EABPAPMLFGM>, IMessage, IEquatable<EABPAPMLFGM>, IDeepCloneable<EABPAPMLFGM>, OCKHJIPBLAO, GBOCJAFKBJN
{
	private static readonly MessageParser<EABPAPMLFGM> MMNJJHHIGGP = new MessageParser<EABPAPMLFGM>(() => new EABPAPMLFGM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int POMDEBMIKJI = 2;

	private uint NKLKEKAAOHG;

	public const int GKFGFGMODEJ = 3;

	private JPKBLHJDOAI DENBGODFEOM;

	public const int PEOKLKNFKJC = 4;

	private uint COELMNPLNCC;

	public const int GMIJBHMMJPH = 5;

	private uint JCBGFDPAJJD;

	public const int KOHCCCAAIAP = 6;

	private uint FFGEFDMLLHK;

	public const int LKLGFFBMGNN = 7;

	private uint BLBHJKJBAKM;

	public const int EGJONBJCNDG = 8;

	private string OMJBBCEGOFA = "";

	public const int OAGMJJIGLHF = 9;

	private string EMPOALIKOMG = "";

	public const int HBGOFNHFGNK = 10;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<EABPAPMLFGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2CrossSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CGKEMBLGKIA
	{
		get
		{
			return NKLKEKAAOHG;
		}
		set
		{
			NKLKEKAAOHG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KHDNACGNDLK
	{
		get
		{
			return DENBGODFEOM;
		}
		set
		{
			DENBGODFEOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGJIKCPLOIH
	{
		get
		{
			return COELMNPLNCC;
		}
		set
		{
			COELMNPLNCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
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
	public string MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MFCEICGKLFP => CGKEMBLGKIA;

	public JPKBLHJDOAI CMJIPALNOJH => KHDNACGNDLK;

	public uint NFOIHCBJLHI => DGJIKCPLOIH;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public uint KLNPBCDHMEH => EMJEPGKGGCF;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public string LAPDJNJBCBK => JOGIIONLBAD;

	public string MOELFJNGPDD => MCECGOJNAPA;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		if (DENBGODFEOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHDNACGNDLK);
		}
		if (DGJIKCPLOIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGJIKCPLOIH);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (EMJEPGKGGCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMJEPGKGGCF);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOGIIONLBAD);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCECGOJNAPA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EABPAPMLFGM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EABPAPMLFGM FAGMGGJEEDO)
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
		if (CGKEMBLGKIA != FAGMGGJEEDO.CGKEMBLGKIA)
		{
			return false;
		}
		if (!object.Equals(KHDNACGNDLK, FAGMGGJEEDO.KHDNACGNDLK))
		{
			return false;
		}
		if (DGJIKCPLOIH != FAGMGGJEEDO.DGJIKCPLOIH)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (EMJEPGKGGCF != FAGMGGJEEDO.EMJEPGKGGCF)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (JOGIIONLBAD != FAGMGGJEEDO.JOGIIONLBAD)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EABPAPMLFGM(EABPAPMLFGM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		KHDNACGNDLK = ((FAGMGGJEEDO.DENBGODFEOM != null) ? FAGMGGJEEDO.KHDNACGNDLK.Clone() : null);
		COELMNPLNCC = FAGMGGJEEDO.COELMNPLNCC;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		FFGEFDMLLHK = FAGMGGJEEDO.FFGEFDMLLHK;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		OMJBBCEGOFA = FAGMGGJEEDO.OMJBBCEGOFA;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	public void Init()
	{
		JOLPLDKCLNG.CPANKKGFGFG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EABPAPMLFGM()
	{
	}

	[DebuggerNonUserCode]
	public EABPAPMLFGM Clone()
	{
		return new EABPAPMLFGM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CGKEMBLGKIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CGKEMBLGKIA);
		}
		if (DENBGODFEOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KHDNACGNDLK);
		}
		if (DGJIKCPLOIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DGJIKCPLOIH);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (EMJEPGKGGCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EMJEPGKGGCF);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (JOGIIONLBAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JOGIIONLBAD);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MCECGOJNAPA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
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
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		if (DENBGODFEOM != null)
		{
			num ^= KHDNACGNDLK.GetHashCode();
		}
		if (DGJIKCPLOIH != 0)
		{
			num ^= DGJIKCPLOIH.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (EMJEPGKGGCF != 0)
		{
			num ^= EMJEPGKGGCF.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (JOGIIONLBAD.Length != 0)
		{
			num ^= JOGIIONLBAD.GetHashCode();
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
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
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DENBGODFEOM == null)
				{
					DENBGODFEOM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DENBGODFEOM);
				break;
			case 32u:
				DGJIKCPLOIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EMJEPGKGGCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				JOGIIONLBAD = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				MCECGOJNAPA = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EABPAPMLFGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
		{
			CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
		}
		if (FAGMGGJEEDO.DENBGODFEOM != null)
		{
			if (DENBGODFEOM == null)
			{
				DENBGODFEOM = new JPKBLHJDOAI();
			}
			KHDNACGNDLK.MergeFrom(FAGMGGJEEDO.KHDNACGNDLK);
		}
		if (FAGMGGJEEDO.DGJIKCPLOIH != 0)
		{
			DGJIKCPLOIH = FAGMGGJEEDO.DGJIKCPLOIH;
		}
		if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
		if (FAGMGGJEEDO.EMJEPGKGGCF != 0)
		{
			EMJEPGKGGCF = FAGMGGJEEDO.EMJEPGKGGCF;
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
		if (FAGMGGJEEDO.JOGIIONLBAD.Length != 0)
		{
			JOGIIONLBAD = FAGMGGJEEDO.JOGIIONLBAD;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA.Length != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}
}
