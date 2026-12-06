using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOLCKPBHMGD : FNJFJGIKAEC, IMessage<DOLCKPBHMGD>, IMessage, IEquatable<DOLCKPBHMGD>, IDeepCloneable<DOLCKPBHMGD>
{
	private static readonly MessageParser<DOLCKPBHMGD> MMNJJHHIGGP = new MessageParser<DOLCKPBHMGD>(() => new DOLCKPBHMGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KPKNHBOFNKJ = 3;

	private static readonly MapField<uint, uint>.Codec CLLBBHOKADL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> ICBMAKDANBF = new MapField<uint, uint>();

	public const int OBAHMHIKDID = 4;

	private static readonly MapField<uint, uint>.Codec EKPNJNHLMHJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MJDKGEBGAPL = new MapField<uint, uint>();

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<DOLCKPBHMGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CollectionActivityBoxReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EHKHPBBHPOC => MJDKGEBGAPL;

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

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public MapField<uint, uint> FJOHFBDLKDH => JJJJFNFNCAI;

	public MapField<uint, uint> KOBOAGOEIPP => EHKHPBBHPOC;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public bool Equals(DOLCKPBHMGD FAGMGGJEEDO)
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
		if (!JJJJFNFNCAI.Equals(FAGMGGJEEDO.JJJJFNFNCAI))
		{
			return false;
		}
		if (!EHKHPBBHPOC.Equals(FAGMGGJEEDO.EHKHPBBHPOC))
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOLCKPBHMGD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		num ^= JJJJFNFNCAI.GetHashCode();
		num ^= EHKHPBBHPOC.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOLCKPBHMGD FAGMGGJEEDO)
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
		ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
		MJDKGEBGAPL.Add(FAGMGGJEEDO.MJDKGEBGAPL);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public DOLCKPBHMGD(DOLCKPBHMGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		MJDKGEBGAPL = FAGMGGJEEDO.MJDKGEBGAPL.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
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
			case 26u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, CLLBBHOKADL);
				break;
			case 34u:
				MJDKGEBGAPL.AddEntriesFrom(NJLELAOLJLP, EKPNJNHLMHJ);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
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
		num += ICBMAKDANBF.CalculateSize(CLLBBHOKADL);
		num += MJDKGEBGAPL.CalculateSize(EKPNJNHLMHJ);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, CLLBBHOKADL);
		MJDKGEBGAPL.WriteTo(PIDKCNDGKEF, EKPNJNHLMHJ);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public DOLCKPBHMGD()
	{
	}

	[DebuggerNonUserCode]
	public DOLCKPBHMGD Clone()
	{
		return new DOLCKPBHMGD(this);
	}
}
