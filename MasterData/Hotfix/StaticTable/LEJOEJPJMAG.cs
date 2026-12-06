using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEJOEJPJMAG : FNJFJGIKAEC, IMessage<LEJOEJPJMAG>, IMessage, IEquatable<LEJOEJPJMAG>, IDeepCloneable<LEJOEJPJMAG>
{
	private static readonly MessageParser<LEJOEJPJMAG> MMNJJHHIGGP = new MessageParser<LEJOEJPJMAG>(() => new LEJOEJPJMAG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int PMCFAKPFBLO = 4;

	private JPKBLHJDOAI KAHJPDECKEL;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int CLNMLOJODCA = 6;

	private int POGJOFCELJD;

	public const int JLGBDCAMLPJ = 7;

	private uint MLOCOGCPKAM;

	public const int FGIOGAFNIML = 8;

	private uint KJGPIKINJCM;

	[DebuggerNonUserCode]
	public static MessageParser<LEJOEJPJMAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffectionRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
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
	public int APMEPCOOBNO
	{
		get
		{
			return POGJOFCELJD;
		}
		set
		{
			POGJOFCELJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNENHEMPCIB
	{
		get
		{
			return MLOCOGCPKAM;
		}
		set
		{
			MLOCOGCPKAM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLHFPMHDLFD
	{
		get
		{
			return KJGPIKINJCM;
		}
		set
		{
			KJGPIKINJCM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI HPIFBBHAPHL => BDMPMGPJDOH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public int JKCLFDJCDBM => APMEPCOOBNO;

	public uint FAMFIJKJMEL => KNENHEMPCIB;

	public uint LKEFKMHNHPO => OLHFPMHDLFD;

	[DebuggerNonUserCode]
	public LEJOEJPJMAG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEJOEJPJMAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.KAHJPDECKEL != null)
		{
			if (KAHJPDECKEL == null)
			{
				KAHJPDECKEL = new JPKBLHJDOAI();
			}
			BDMPMGPJDOH.MergeFrom(FAGMGGJEEDO.BDMPMGPJDOH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.APMEPCOOBNO != 0)
		{
			APMEPCOOBNO = FAGMGGJEEDO.APMEPCOOBNO;
		}
		if (FAGMGGJEEDO.KNENHEMPCIB != 0)
		{
			KNENHEMPCIB = FAGMGGJEEDO.KNENHEMPCIB;
		}
		if (FAGMGGJEEDO.OLHFPMHDLFD != 0)
		{
			OLHFPMHDLFD = FAGMGGJEEDO.OLHFPMHDLFD;
		}
	}

	[DebuggerNonUserCode]
	public LEJOEJPJMAG Clone()
	{
		return new LEJOEJPJMAG(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (KAHJPDECKEL == null)
				{
					KAHJPDECKEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KAHJPDECKEL);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				APMEPCOOBNO = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				KNENHEMPCIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OLHFPMHDLFD = NJLELAOLJLP.ReadUInt32();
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (KAHJPDECKEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDMPMGPJDOH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (APMEPCOOBNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(APMEPCOOBNO);
		}
		if (KNENHEMPCIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNENHEMPCIB);
		}
		if (OLHFPMHDLFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLHFPMHDLFD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEJOEJPJMAG FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!object.Equals(BDMPMGPJDOH, FAGMGGJEEDO.BDMPMGPJDOH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (APMEPCOOBNO != FAGMGGJEEDO.APMEPCOOBNO)
		{
			return false;
		}
		if (KNENHEMPCIB != FAGMGGJEEDO.KNENHEMPCIB)
		{
			return false;
		}
		if (OLHFPMHDLFD != FAGMGGJEEDO.OLHFPMHDLFD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEJOEJPJMAG);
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (KAHJPDECKEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BDMPMGPJDOH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (APMEPCOOBNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(APMEPCOOBNO);
		}
		if (KNENHEMPCIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KNENHEMPCIB);
		}
		if (OLHFPMHDLFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OLHFPMHDLFD);
		}
	}

	[DebuggerNonUserCode]
	public LEJOEJPJMAG(LEJOEJPJMAG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BDMPMGPJDOH = ((FAGMGGJEEDO.KAHJPDECKEL != null) ? FAGMGGJEEDO.BDMPMGPJDOH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		POGJOFCELJD = FAGMGGJEEDO.POGJOFCELJD;
		MLOCOGCPKAM = FAGMGGJEEDO.MLOCOGCPKAM;
		KJGPIKINJCM = FAGMGGJEEDO.KJGPIKINJCM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KAHJPDECKEL != null)
		{
			num ^= BDMPMGPJDOH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (APMEPCOOBNO != 0)
		{
			num ^= APMEPCOOBNO.GetHashCode();
		}
		if (KNENHEMPCIB != 0)
		{
			num ^= KNENHEMPCIB.GetHashCode();
		}
		if (OLHFPMHDLFD != 0)
		{
			num ^= OLHFPMHDLFD.GetHashCode();
		}
		return num;
	}
}
