using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GOHMINAOAOF : FNJFJGIKAEC, IMessage<GOHMINAOAOF>, IMessage, IEquatable<GOHMINAOAOF>, IDeepCloneable<GOHMINAOAOF>
{
	private static readonly MessageParser<GOHMINAOAOF> MMNJJHHIGGP = new MessageParser<GOHMINAOAOF>(() => new GOHMINAOAOF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int MMBEKDPOBDJ = 3;

	private string DMNLGKCFFGL = "";

	public const int OELEHEPJONO = 4;

	private static readonly FieldCodec<uint> NICACAHEFPB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MAHBGEHMDCD = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DEGALDKEEGE = 6;

	private bool IKAOOBOLFDN;

	[DebuggerNonUserCode]
	public static MessageParser<GOHMINAOAOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemCategoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LDDHHGFEBBI
	{
		get
		{
			return DMNLGKCFFGL;
		}
		set
		{
			DMNLGKCFFGL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GAIODEHAMFI => MAHBGEHMDCD;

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
	public bool JJCIMPDFNFE
	{
		get
		{
			return IKAOOBOLFDN;
		}
		set
		{
			IKAOOBOLFDN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string GFJBMGCOCDC => LDDHHGFEBBI;

	public RepeatedField<uint> CEEACGCKKCI => GAIODEHAMFI;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public bool MMFIMBBNDAA => JJCIMPDFNFE;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOHMINAOAOF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GOHMINAOAOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.LDDHHGFEBBI.Length != 0)
		{
			LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
		}
		MAHBGEHMDCD.Add(FAGMGGJEEDO.MAHBGEHMDCD);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.JJCIMPDFNFE)
		{
			JJCIMPDFNFE = FAGMGGJEEDO.JJCIMPDFNFE;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GOHMINAOAOF(GOHMINAOAOF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		MAHBGEHMDCD = FAGMGGJEEDO.MAHBGEHMDCD.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IKAOOBOLFDN = FAGMGGJEEDO.IKAOOBOLFDN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (LDDHHGFEBBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LDDHHGFEBBI);
		}
		MAHBGEHMDCD.WriteTo(PIDKCNDGKEF, NICACAHEFPB);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (JJCIMPDFNFE)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(JJCIMPDFNFE);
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
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LDDHHGFEBBI = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				MAHBGEHMDCD.AddEntriesFrom(NJLELAOLJLP, NICACAHEFPB);
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				JJCIMPDFNFE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GOHMINAOAOF Clone()
	{
		return new GOHMINAOAOF(this);
	}

	[DebuggerNonUserCode]
	public GOHMINAOAOF()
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
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (LDDHHGFEBBI.Length != 0)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
		}
		num ^= MAHBGEHMDCD.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JJCIMPDFNFE)
		{
			num ^= JJCIMPDFNFE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GOHMINAOAOF FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
		{
			return false;
		}
		if (!MAHBGEHMDCD.Equals(FAGMGGJEEDO.MAHBGEHMDCD))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (JJCIMPDFNFE != FAGMGGJEEDO.JJCIMPDFNFE)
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
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (LDDHHGFEBBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LDDHHGFEBBI);
		}
		num += MAHBGEHMDCD.CalculateSize(NICACAHEFPB);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (JJCIMPDFNFE)
		{
			num += 2;
		}
		return num;
	}
}
