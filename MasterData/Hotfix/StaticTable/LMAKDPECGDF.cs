using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMAKDPECGDF : FNJFJGIKAEC, IMessage<LMAKDPECGDF>, IMessage, IEquatable<LMAKDPECGDF>, IDeepCloneable<LMAKDPECGDF>, OCKHJIPBLAO
{
	private static readonly MessageParser<LMAKDPECGDF> MMNJJHHIGGP = new MessageParser<LMAKDPECGDF>(() => new LMAKDPECGDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int POMDEBMIKJI = 3;

	private uint NKLKEKAAOHG;

	public const int LKLGFFBMGNN = 4;

	private uint BLBHJKJBAKM;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int LEJJCNAEBIP = 6;

	private JPKBLHJDOAI ALNNOEDCGJP;

	public const int KOHCCCAAIAP = 7;

	private uint FFGEFDMLLHK;

	[DebuggerNonUserCode]
	public static MessageParser<LMAKDPECGDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeBuildSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI BKMBNPFIAAE
	{
		get
		{
			return ALNNOEDCGJP;
		}
		set
		{
			ALNNOEDCGJP = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public uint MFCEICGKLFP => CGKEMBLGKIA;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI FCACDNJAGMD => BKMBNPFIAAE;

	public uint KLNPBCDHMEH => EMJEPGKGGCF;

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
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (ALNNOEDCGJP == null)
				{
					ALNNOEDCGJP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ALNNOEDCGJP);
				break;
			case 56u:
				EMJEPGKGGCF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (ALNNOEDCGJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKMBNPFIAAE);
		}
		if (EMJEPGKGGCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMJEPGKGGCF);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMAKDPECGDF FAGMGGJEEDO)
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
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (CGKEMBLGKIA != FAGMGGJEEDO.CGKEMBLGKIA)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(BKMBNPFIAAE, FAGMGGJEEDO.BKMBNPFIAAE))
		{
			return false;
		}
		if (EMJEPGKGGCF != FAGMGGJEEDO.EMJEPGKGGCF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMAKDPECGDF);
	}

	[DebuggerNonUserCode]
	public LMAKDPECGDF()
	{
	}

	[DebuggerNonUserCode]
	public LMAKDPECGDF(LMAKDPECGDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		BKMBNPFIAAE = ((FAGMGGJEEDO.ALNNOEDCGJP != null) ? FAGMGGJEEDO.BKMBNPFIAAE.Clone() : null);
		FFGEFDMLLHK = FAGMGGJEEDO.FFGEFDMLLHK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (CGKEMBLGKIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CGKEMBLGKIA);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (ALNNOEDCGJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BKMBNPFIAAE);
		}
		if (EMJEPGKGGCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EMJEPGKGGCF);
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
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (ALNNOEDCGJP != null)
		{
			num ^= BKMBNPFIAAE.GetHashCode();
		}
		if (EMJEPGKGGCF != 0)
		{
			num ^= EMJEPGKGGCF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMAKDPECGDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
		if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
		{
			CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.ALNNOEDCGJP != null)
		{
			if (ALNNOEDCGJP == null)
			{
				ALNNOEDCGJP = new JPKBLHJDOAI();
			}
			BKMBNPFIAAE.MergeFrom(FAGMGGJEEDO.BKMBNPFIAAE);
		}
		if (FAGMGGJEEDO.EMJEPGKGGCF != 0)
		{
			EMJEPGKGGCF = FAGMGGJEEDO.EMJEPGKGGCF;
		}
	}

	public void Init()
	{
		KOOPMGKOEND.EDIOKJOCPPK(this);
	}

	[DebuggerNonUserCode]
	public LMAKDPECGDF Clone()
	{
		return new LMAKDPECGDF(this);
	}
}
