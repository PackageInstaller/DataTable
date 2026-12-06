using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LJJFLDCEHKI : FNJFJGIKAEC, IMessage<LJJFLDCEHKI>, IMessage, IEquatable<LJJFLDCEHKI>, IDeepCloneable<LJJFLDCEHKI>
{
	private static readonly MessageParser<LJJFLDCEHKI> MMNJJHHIGGP = new MessageParser<LJJFLDCEHKI>(() => new LJJFLDCEHKI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int IHILEHLCADF = 4;

	private string AALNFNGBMLP = "";

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int PGPNBICOBEL = 6;

	private string OMAGJJPOFDK = "";

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OIOIAIJKDPD = 8;

	private uint PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public static MessageParser<LJJFLDCEHKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string GCEBEDGCPEF
	{
		get
		{
			return OMAGJJPOFDK;
		}
		set
		{
			OMAGJJPOFDK = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string MGLKBCNLCGB => GCEBEDGCPEF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJJFLDCEHKI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (GCEBEDGCPEF.Length != 0)
		{
			num ^= GCEBEDGCPEF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (GCEBEDGCPEF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GCEBEDGCPEF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GCEBEDGCPEF = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 64u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LJJFLDCEHKI(LJJFLDCEHKI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		OMAGJJPOFDK = FAGMGGJEEDO.OMAGJJPOFDK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJJFLDCEHKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.GCEBEDGCPEF.Length != 0)
		{
			GCEBEDGCPEF = FAGMGGJEEDO.GCEBEDGCPEF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
	}

	[DebuggerNonUserCode]
	public LJJFLDCEHKI()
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (GCEBEDGCPEF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCEBEDGCPEF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LJJFLDCEHKI FAGMGGJEEDO)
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
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (GCEBEDGCPEF != FAGMGGJEEDO.GCEBEDGCPEF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LJJFLDCEHKI Clone()
	{
		return new LJJFLDCEHKI(this);
	}
}
