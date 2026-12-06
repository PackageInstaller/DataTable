using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GNJFKGCMHJF : FNJFJGIKAEC, IMessage<GNJFKGCMHJF>, IMessage, IEquatable<GNJFKGCMHJF>, IDeepCloneable<GNJFKGCMHJF>
{
	private static readonly MessageParser<GNJFKGCMHJF> MMNJJHHIGGP = new MessageParser<GNJFKGCMHJF>(() => new GNJFKGCMHJF());

	public const int MEKHACHLAGF = 1;

	private uint MNLDCBAGAKL;

	public const int CLJOAFDMCBB = 2;

	private uint DBGAODFHNAA;

	public const int ICONFNFAGMO = 3;

	private uint ODAPGKPAHPL;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PPPLJNOFOCB = 5;

	private string JFFLAOLHPJG = "";

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<GNJFKGCMHJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieFaceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LJEJOEMNIPO
	{
		get
		{
			return MNLDCBAGAKL;
		}
		set
		{
			MNLDCBAGAKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLIEGIBHCGJ
	{
		get
		{
			return DBGAODFHNAA;
		}
		set
		{
			DBGAODFHNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CHBGPAEAKEE
	{
		get
		{
			return ODAPGKPAHPL;
		}
		set
		{
			ODAPGKPAHPL = value;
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
	public string LDICGGIPEOF
	{
		get
		{
			return JFFLAOLHPJG;
		}
		set
		{
			JFFLAOLHPJG = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint GEFBMLGCNOA => LJEJOEMNIPO;

	public uint OLJKGCBCGJN => BLIEGIBHCGJ;

	public uint CHBBOLGJAGF => CHBGPAEAKEE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DKFBIEBJFDN => LDICGGIPEOF;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public bool Equals(GNJFKGCMHJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LJEJOEMNIPO != FAGMGGJEEDO.LJEJOEMNIPO)
		{
			return false;
		}
		if (BLIEGIBHCGJ != FAGMGGJEEDO.BLIEGIBHCGJ)
		{
			return false;
		}
		if (CHBGPAEAKEE != FAGMGGJEEDO.CHBGPAEAKEE)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (LDICGGIPEOF != FAGMGGJEEDO.LDICGGIPEOF)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LJEJOEMNIPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LJEJOEMNIPO);
		}
		if (BLIEGIBHCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLIEGIBHCGJ);
		}
		if (CHBGPAEAKEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CHBGPAEAKEE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LDICGGIPEOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LDICGGIPEOF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LJEJOEMNIPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJEJOEMNIPO);
		}
		if (BLIEGIBHCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLIEGIBHCGJ);
		}
		if (CHBGPAEAKEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHBGPAEAKEE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LDICGGIPEOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LDICGGIPEOF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return LJEJOEMNIPO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNJFKGCMHJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LJEJOEMNIPO != 0)
		{
			LJEJOEMNIPO = FAGMGGJEEDO.LJEJOEMNIPO;
		}
		if (FAGMGGJEEDO.BLIEGIBHCGJ != 0)
		{
			BLIEGIBHCGJ = FAGMGGJEEDO.BLIEGIBHCGJ;
		}
		if (FAGMGGJEEDO.CHBGPAEAKEE != 0)
		{
			CHBGPAEAKEE = FAGMGGJEEDO.CHBGPAEAKEE;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LDICGGIPEOF.Length != 0)
		{
			LDICGGIPEOF = FAGMGGJEEDO.LDICGGIPEOF;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNJFKGCMHJF);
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
				LJEJOEMNIPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BLIEGIBHCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CHBGPAEAKEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				LDICGGIPEOF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GNJFKGCMHJF(GNJFKGCMHJF FAGMGGJEEDO)
		: this()
	{
		MNLDCBAGAKL = FAGMGGJEEDO.MNLDCBAGAKL;
		DBGAODFHNAA = FAGMGGJEEDO.DBGAODFHNAA;
		ODAPGKPAHPL = FAGMGGJEEDO.ODAPGKPAHPL;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JFFLAOLHPJG = FAGMGGJEEDO.JFFLAOLHPJG;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	[DebuggerNonUserCode]
	public GNJFKGCMHJF Clone()
	{
		return new GNJFKGCMHJF(this);
	}

	[DebuggerNonUserCode]
	public GNJFKGCMHJF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LJEJOEMNIPO != 0)
		{
			num ^= LJEJOEMNIPO.GetHashCode();
		}
		if (BLIEGIBHCGJ != 0)
		{
			num ^= BLIEGIBHCGJ.GetHashCode();
		}
		if (CHBGPAEAKEE != 0)
		{
			num ^= CHBGPAEAKEE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LDICGGIPEOF.Length != 0)
		{
			num ^= LDICGGIPEOF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}
}
