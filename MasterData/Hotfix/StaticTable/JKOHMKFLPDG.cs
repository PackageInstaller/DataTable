using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKOHMKFLPDG : FNJFJGIKAEC, IMessage<JKOHMKFLPDG>, IMessage, IEquatable<JKOHMKFLPDG>, IDeepCloneable<JKOHMKFLPDG>
{
	private static readonly MessageParser<JKOHMKFLPDG> MMNJJHHIGGP = new MessageParser<JKOHMKFLPDG>(() => new JKOHMKFLPDG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int KPKNHBOFNKJ = 4;

	private uint ICBMAKDANBF;

	public const int HCADNPFCBOA = 5;

	private uint KJHDPMEKIEL;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int GOBHGOFNJDP = 7;

	private JPKBLHJDOAI HMOCGEFBBFD;

	[DebuggerNonUserCode]
	public static MessageParser<JKOHMKFLPDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomBenefitShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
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
	public JPKBLHJDOAI EDDHDIMPCHJ
	{
		get
		{
			return HMOCGEFBBFD;
		}
		set
		{
			HMOCGEFBBFD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FJOHFBDLKDH => JJJJFNFNCAI;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI HGJEHAGCKCE => EDDHDIMPCHJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKOHMKFLPDG);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKOHMKFLPDG FAGMGGJEEDO)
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
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(EDDHDIMPCHJ, FAGMGGJEEDO.EDDHDIMPCHJ))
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
	public JKOHMKFLPDG Clone()
	{
		return new JKOHMKFLPDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKOHMKFLPDG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.JJJJFNFNCAI != 0)
		{
			JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
		}
		if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
		{
			NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.HMOCGEFBBFD != null)
		{
			if (HMOCGEFBBFD == null)
			{
				HMOCGEFBBFD = new JPKBLHJDOAI();
			}
			EDDHDIMPCHJ.MergeFrom(FAGMGGJEEDO.EDDHDIMPCHJ);
		}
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
				JJJJFNFNCAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (HMOCGEFBBFD == null)
				{
					HMOCGEFBBFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HMOCGEFBBFD);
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JJJJFNFNCAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJJJFNFNCAI);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (HMOCGEFBBFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EDDHDIMPCHJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (JJJJFNFNCAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JJJJFNFNCAI);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (HMOCGEFBBFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EDDHDIMPCHJ);
		}
	}

	[DebuggerNonUserCode]
	public JKOHMKFLPDG()
	{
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
		if (JJJJFNFNCAI != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (HMOCGEFBBFD != null)
		{
			num ^= EDDHDIMPCHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JKOHMKFLPDG(JKOHMKFLPDG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EDDHDIMPCHJ = ((FAGMGGJEEDO.HMOCGEFBBFD != null) ? FAGMGGJEEDO.EDDHDIMPCHJ.Clone() : null);
	}
}
