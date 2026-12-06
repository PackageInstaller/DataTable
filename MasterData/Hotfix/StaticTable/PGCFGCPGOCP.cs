using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGCFGCPGOCP : FNJFJGIKAEC, IMessage<PGCFGCPGOCP>, IMessage, IEquatable<PGCFGCPGOCP>, IDeepCloneable<PGCFGCPGOCP>
{
	private static readonly MessageParser<PGCFGCPGOCP> MMNJJHHIGGP = new MessageParser<PGCFGCPGOCP>(() => new PGCFGCPGOCP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BLHHOGEOHGH = 2;

	private uint EOHHMDOPKNA;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int AIBODICBKCN = 5;

	private string AJCNLBMLHKM = "";

	public const int OHNNEKDNCBP = 6;

	private string BJIDDAFGFLM = "";

	public const int CHILMOAGKHB = 7;

	private string LLLCGIMNIJL = "";

	[DebuggerNonUserCode]
	public static MessageParser<PGCFGCPGOCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeGiftListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BLNABLMEHIN
	{
		get
		{
			return EOHHMDOPKNA;
		}
		set
		{
			EOHHMDOPKNA = value;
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
	public string IAJECMCCOGJ
	{
		get
		{
			return AJCNLBMLHKM;
		}
		set
		{
			AJCNLBMLHKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DANLLAODBAD
	{
		get
		{
			return BJIDDAFGFLM;
		}
		set
		{
			BJIDDAFGFLM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FDJBBFIDIFC
	{
		get
		{
			return LLLCGIMNIJL;
		}
		set
		{
			LLLCGIMNIJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JPMGOPHONFK => BLNABLMEHIN;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string AOPHCNDJFIO => IAJECMCCOGJ;

	public string OCFKANJMKOG => DANLLAODBAD;

	public string EILNLHFLFDP => FDJBBFIDIFC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BLNABLMEHIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLNABLMEHIN);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IAJECMCCOGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IAJECMCCOGJ);
		}
		if (DANLLAODBAD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DANLLAODBAD);
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDJBBFIDIFC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PGCFGCPGOCP(PGCFGCPGOCP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EOHHMDOPKNA = FAGMGGJEEDO.EOHHMDOPKNA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		AJCNLBMLHKM = FAGMGGJEEDO.AJCNLBMLHKM;
		BJIDDAFGFLM = FAGMGGJEEDO.BJIDDAFGFLM;
		LLLCGIMNIJL = FAGMGGJEEDO.LLLCGIMNIJL;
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
		if (BLNABLMEHIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLNABLMEHIN);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IAJECMCCOGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IAJECMCCOGJ);
		}
		if (DANLLAODBAD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DANLLAODBAD);
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(FDJBBFIDIFC);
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
		if (BLNABLMEHIN != 0)
		{
			num ^= BLNABLMEHIN.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IAJECMCCOGJ.Length != 0)
		{
			num ^= IAJECMCCOGJ.GetHashCode();
		}
		if (DANLLAODBAD.Length != 0)
		{
			num ^= DANLLAODBAD.GetHashCode();
		}
		if (FDJBBFIDIFC.Length != 0)
		{
			num ^= FDJBBFIDIFC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGCFGCPGOCP);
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
				BLNABLMEHIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IAJECMCCOGJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DANLLAODBAD = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				FDJBBFIDIFC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGCFGCPGOCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BLNABLMEHIN != 0)
			{
				BLNABLMEHIN = FAGMGGJEEDO.BLNABLMEHIN;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.IAJECMCCOGJ.Length != 0)
			{
				IAJECMCCOGJ = FAGMGGJEEDO.IAJECMCCOGJ;
			}
			if (FAGMGGJEEDO.DANLLAODBAD.Length != 0)
			{
				DANLLAODBAD = FAGMGGJEEDO.DANLLAODBAD;
			}
			if (FAGMGGJEEDO.FDJBBFIDIFC.Length != 0)
			{
				FDJBBFIDIFC = FAGMGGJEEDO.FDJBBFIDIFC;
			}
		}
	}

	[DebuggerNonUserCode]
	public PGCFGCPGOCP Clone()
	{
		return new PGCFGCPGOCP(this);
	}

	[DebuggerNonUserCode]
	public PGCFGCPGOCP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PGCFGCPGOCP FAGMGGJEEDO)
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
		if (BLNABLMEHIN != FAGMGGJEEDO.BLNABLMEHIN)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IAJECMCCOGJ != FAGMGGJEEDO.IAJECMCCOGJ)
		{
			return false;
		}
		if (DANLLAODBAD != FAGMGGJEEDO.DANLLAODBAD)
		{
			return false;
		}
		if (FDJBBFIDIFC != FAGMGGJEEDO.FDJBBFIDIFC)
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
}
