using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNFJJOHIGJH : FNJFJGIKAEC, IMessage<CNFJJOHIGJH>, IMessage, IEquatable<CNFJJOHIGJH>, IDeepCloneable<CNFJJOHIGJH>, OCKHJIPBLAO, GBOCJAFKBJN
{
	private static readonly MessageParser<CNFJJOHIGJH> MMNJJHHIGGP = new MessageParser<CNFJJOHIGJH>(() => new CNFJJOHIGJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int POMDEBMIKJI = 2;

	private uint NKLKEKAAOHG;

	public const int OMHKDGCOGGP = 3;

	private JPKBLHJDOAI FIHIFOGLBFC;

	public const int GADGHNMCLMM = 4;

	private uint LPAIGENENPI;

	public const int GMIJBHMMJPH = 5;

	private uint JCBGFDPAJJD;

	public const int KOHCCCAAIAP = 6;

	private uint FFGEFDMLLHK;

	public const int LKLGFFBMGNN = 7;

	private uint BLBHJKJBAKM;

	public const int EGJONBJCNDG = 8;

	private string OMJBBCEGOFA = "";

	public const int OAGMJJIGLHF = 9;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 10;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<CNFJJOHIGJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2MasterSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MDOJNHGFLFL
	{
		get
		{
			return FIHIFOGLBFC;
		}
		set
		{
			FIHIFOGLBFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGEFLLCFAHM
	{
		get
		{
			return LPAIGENENPI;
		}
		set
		{
			LPAIGENENPI = value;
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
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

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

	public JPKBLHJDOAI GDJFEBOIKMA => MDOJNHGFLFL;

	public uint CADBKEOEBCB => DGEFLLCFAHM;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public uint KLNPBCDHMEH => EMJEPGKGGCF;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public string LAPDJNJBCBK => JOGIIONLBAD;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public void Init()
	{
		JOLPLDKCLNG.CPANKKGFGFG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (FIHIFOGLBFC != null)
		{
			num ^= MDOJNHGFLFL.GetHashCode();
		}
		if (DGEFLLCFAHM != 0)
		{
			num ^= DGEFLLCFAHM.GetHashCode();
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
		num ^= EMPOALIKOMG.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNFJJOHIGJH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNFJJOHIGJH FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.FIHIFOGLBFC != null)
		{
			if (FIHIFOGLBFC == null)
			{
				FIHIFOGLBFC = new JPKBLHJDOAI();
			}
			MDOJNHGFLFL.MergeFrom(FAGMGGJEEDO.MDOJNHGFLFL);
		}
		if (FAGMGGJEEDO.DGEFLLCFAHM != 0)
		{
			DGEFLLCFAHM = FAGMGGJEEDO.DGEFLLCFAHM;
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
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CNFJJOHIGJH FAGMGGJEEDO)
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
		if (!object.Equals(MDOJNHGFLFL, FAGMGGJEEDO.MDOJNHGFLFL))
		{
			return false;
		}
		if (DGEFLLCFAHM != FAGMGGJEEDO.DGEFLLCFAHM)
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
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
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
		if (FIHIFOGLBFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MDOJNHGFLFL);
		}
		if (DGEFLLCFAHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGEFLLCFAHM);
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
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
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
		if (FIHIFOGLBFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MDOJNHGFLFL);
		}
		if (DGEFLLCFAHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DGEFLLCFAHM);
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
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNFJJOHIGJH);
	}

	[DebuggerNonUserCode]
	public CNFJJOHIGJH Clone()
	{
		return new CNFJJOHIGJH(this);
	}

	[DebuggerNonUserCode]
	public CNFJJOHIGJH(CNFJJOHIGJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		MDOJNHGFLFL = ((FAGMGGJEEDO.FIHIFOGLBFC != null) ? FAGMGGJEEDO.MDOJNHGFLFL.Clone() : null);
		LPAIGENENPI = FAGMGGJEEDO.LPAIGENENPI;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		FFGEFDMLLHK = FAGMGGJEEDO.FFGEFDMLLHK;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		OMJBBCEGOFA = FAGMGGJEEDO.OMJBBCEGOFA;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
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
			case 16u:
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FIHIFOGLBFC == null)
				{
					FIHIFOGLBFC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIHIFOGLBFC);
				break;
			case 32u:
				DGEFLLCFAHM = NJLELAOLJLP.ReadUInt32();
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
			case 72u:
			case 74u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 82u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
