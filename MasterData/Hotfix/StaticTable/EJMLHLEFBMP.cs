using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EJMLHLEFBMP : FNJFJGIKAEC, IMessage<EJMLHLEFBMP>, IMessage, IEquatable<EJMLHLEFBMP>, IDeepCloneable<EJMLHLEFBMP>
{
	private static readonly MessageParser<EJMLHLEFBMP> MMNJJHHIGGP = new MessageParser<EJMLHLEFBMP>(() => new EJMLHLEFBMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private int GCMIOPOCHGH;

	public const int KHJLDEGMBPK = 4;

	private int NONADLJIBJH;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int LPCKKEKKAGK = 6;

	private uint MEKEJGJDFKF;

	[DebuggerNonUserCode]
	public static MessageParser<EJMLHLEFBMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandMenuReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NLCEOGLCJCH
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
	public int IEHIOEDNFAH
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
	public uint KKGLEBGLMLO
	{
		get
		{
			return MEKEJGJDFKF;
		}
		set
		{
			MEKEJGJDFKF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public int HDLBLNMJEIF => IEHIOEDNFAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

	[DebuggerNonUserCode]
	public bool Equals(EJMLHLEFBMP FAGMGGJEEDO)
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
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		return true;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EJMLHLEFBMP(EJMLHLEFBMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
	}

	[DebuggerNonUserCode]
	public EJMLHLEFBMP Clone()
	{
		return new EJMLHLEFBMP(this);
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
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJMLHLEFBMP);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IEHIOEDNFAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJMLHLEFBMP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
		{
			KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
		}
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
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IEHIOEDNFAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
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
	public EJMLHLEFBMP()
	{
	}
}
