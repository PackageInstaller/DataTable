using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FMFINNOHMEA : FNJFJGIKAEC, IMessage<FMFINNOHMEA>, IMessage, IEquatable<FMFINNOHMEA>, IDeepCloneable<FMFINNOHMEA>, OCKHJIPBLAO
{
	private static readonly MessageParser<FMFINNOHMEA> MMNJJHHIGGP = new MessageParser<FMFINNOHMEA>(() => new FMFINNOHMEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private GLICENCLDEM GCMIOPOCHGH;

	public const int PJAONDOLJPC = 3;

	private int PNCMJECLEML;

	public const int CILIMEJFIJD = 4;

	private int GLIELKLMPMO;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int GGOECJMOCLC = 6;

	private string BIEBIKNGKIC = "";

	public const int DCNILFMJKJN = 7;

	private string LBMHDAOMMEB = "";

	public const int BKPJEDBGNKH = 8;

	private uint OKJCINNNAMK;

	[DebuggerNonUserCode]
	public static MessageParser<FMFINNOHMEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CostumeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GLICENCLDEM NLCEOGLCJCH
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
	public int PFMBFBLGDEM
	{
		get
		{
			return PNCMJECLEML;
		}
		set
		{
			PNCMJECLEML = value;
		}
	}

	[DebuggerNonUserCode]
	public int EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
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
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BJIHOGHNJNL
	{
		get
		{
			return OKJCINNNAMK;
		}
		set
		{
			OKJCINNNAMK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public GLICENCLDEM PAPJDGEPNMB => NLCEOGLCJCH;

	public int JEMDIHOIAND => PFMBFBLGDEM;

	public int CKGCAOMHEGM => EJINJNLEOFD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public uint BAMMBAKKOPD => BJIHOGHNJNL;

	[DebuggerNonUserCode]
	public FMFINNOHMEA()
	{
	}

	[DebuggerNonUserCode]
	public FMFINNOHMEA(FMFINNOHMEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PNCMJECLEML = FAGMGGJEEDO.PNCMJECLEML;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		OKJCINNNAMK = FAGMGGJEEDO.OKJCINNNAMK;
	}

	[DebuggerNonUserCode]
	public FMFINNOHMEA Clone()
	{
		return new FMFINNOHMEA(this);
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
		if (NLCEOGLCJCH != GLICENCLDEM.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (PFMBFBLGDEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PFMBFBLGDEM);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(EJINJNLEOFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (BJIHOGHNJNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BJIHOGHNJNL);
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
		if (NLCEOGLCJCH != GLICENCLDEM.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PFMBFBLGDEM != 0)
		{
			num ^= PFMBFBLGDEM.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (BJIHOGHNJNL != 0)
		{
			num ^= BJIHOGHNJNL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMFINNOHMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != GLICENCLDEM.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.PFMBFBLGDEM != 0)
			{
				PFMBFBLGDEM = FAGMGGJEEDO.PFMBFBLGDEM;
			}
			if (FAGMGGJEEDO.EJINJNLEOFD != 0)
			{
				EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.BJIHOGHNJNL != 0)
			{
				BJIHOGHNJNL = FAGMGGJEEDO.BJIHOGHNJNL;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FMFINNOHMEA FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PFMBFBLGDEM != FAGMGGJEEDO.PFMBFBLGDEM)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (BJIHOGHNJNL != FAGMGGJEEDO.BJIHOGHNJNL)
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
		if (NLCEOGLCJCH != GLICENCLDEM.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (PFMBFBLGDEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PFMBFBLGDEM);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EJINJNLEOFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (BJIHOGHNJNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJIHOGHNJNL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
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
			case 16u:
				GCMIOPOCHGH = (GLICENCLDEM)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				PFMBFBLGDEM = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				EJINJNLEOFD = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				BJIHOGHNJNL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMFINNOHMEA);
	}
}
