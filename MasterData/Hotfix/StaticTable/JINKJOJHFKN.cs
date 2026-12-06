using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JINKJOJHFKN : FNJFJGIKAEC, IMessage<JINKJOJHFKN>, IMessage, IEquatable<JINKJOJHFKN>, IDeepCloneable<JINKJOJHFKN>
{
	private static readonly MessageParser<JINKJOJHFKN> MMNJJHHIGGP = new MessageParser<JINKJOJHFKN>(() => new JINKJOJHFKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHJLDEGMBPK = 2;

	private uint NONADLJIBJH;

	public const int IHILEHLCADF = 3;

	private JPKBLHJDOAI AALNFNGBMLP;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OLGDBHBBFLH = 5;

	private static readonly FieldCodec<uint> PFHNJBDFOAO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> FEMOCMLACIL = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<JINKJOJHFKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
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
	public RepeatedField<uint> FLKEGFLANEG => FEMOCMLACIL;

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

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public JPKBLHJDOAI CLPIBAHMDDP => FKDGELDHGHP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> JGFFBIHNAPK => FLKEGFLANEG;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (AALNFNGBMLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		FEMOCMLACIL.WriteTo(PIDKCNDGKEF, PFHNJBDFOAO);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JINKJOJHFKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.AALNFNGBMLP != null)
		{
			if (AALNFNGBMLP == null)
			{
				AALNFNGBMLP = new JPKBLHJDOAI();
			}
			FKDGELDHGHP.MergeFrom(FAGMGGJEEDO.FKDGELDHGHP);
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		FEMOCMLACIL.Add(FAGMGGJEEDO.FEMOCMLACIL);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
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
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (AALNFNGBMLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKDGELDHGHP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += FEMOCMLACIL.CalculateSize(PFHNJBDFOAO);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (AALNFNGBMLP != null)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= FEMOCMLACIL.GetHashCode();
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
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (AALNFNGBMLP == null)
				{
					AALNFNGBMLP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AALNFNGBMLP);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
			case 42u:
				FEMOCMLACIL.AddEntriesFrom(NJLELAOLJLP, PFHNJBDFOAO);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JINKJOJHFKN);
	}

	[DebuggerNonUserCode]
	public JINKJOJHFKN Clone()
	{
		return new JINKJOJHFKN(this);
	}

	[DebuggerNonUserCode]
	public JINKJOJHFKN(JINKJOJHFKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		FKDGELDHGHP = ((FAGMGGJEEDO.AALNFNGBMLP != null) ? FAGMGGJEEDO.FKDGELDHGHP.Clone() : null);
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FEMOCMLACIL = FAGMGGJEEDO.FEMOCMLACIL.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	[DebuggerNonUserCode]
	public JINKJOJHFKN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JINKJOJHFKN FAGMGGJEEDO)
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
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!object.Equals(FKDGELDHGHP, FAGMGGJEEDO.FKDGELDHGHP))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!FEMOCMLACIL.Equals(FAGMGGJEEDO.FEMOCMLACIL))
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
