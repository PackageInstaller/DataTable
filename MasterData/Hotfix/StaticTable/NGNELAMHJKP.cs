using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGNELAMHJKP : FNJFJGIKAEC, IMessage<NGNELAMHJKP>, IMessage, IEquatable<NGNELAMHJKP>, IDeepCloneable<NGNELAMHJKP>
{
	private static readonly MessageParser<NGNELAMHJKP> MMNJJHHIGGP = new MessageParser<NGNELAMHJKP>(() => new NGNELAMHJKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KDNDIOKOEIB = 2;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int CKPGAIOIFNP = 3;

	private uint BECANJLDBPF;

	public const int ADPNKPMOJBA = 4;

	private uint NCMPPBGHBLJ;

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int FELGGCEEADO = 6;

	private uint ACJBJBGHEEC;

	[DebuggerNonUserCode]
	public static MessageParser<NGNELAMHJKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventCharacterRerunMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint EPJJCFKGLDB
	{
		get
		{
			return BECANJLDBPF;
		}
		set
		{
			BECANJLDBPF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LGNJBPECPDK
	{
		get
		{
			return ACJBJBGHEEC;
		}
		set
		{
			ACJBJBGHEEC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint NPFGMCADGDI => EPJJCFKGLDB;

	public uint LEEOJJADBJO => KEAADGMADJC;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint KBACEINNKIC => LGNJBPECPDK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NGNELAMHJKP(NGNELAMHJKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		BECANJLDBPF = FAGMGGJEEDO.BECANJLDBPF;
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		ACJBJBGHEEC = FAGMGGJEEDO.ACJBJBGHEEC;
	}

	[DebuggerNonUserCode]
	public NGNELAMHJKP()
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
		num ^= NLDIEBOKMDP.GetHashCode();
		if (EPJJCFKGLDB != 0)
		{
			num ^= EPJJCFKGLDB.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (LGNJBPECPDK != 0)
		{
			num ^= LGNJBPECPDK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(NGNELAMHJKP FAGMGGJEEDO)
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
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (EPJJCFKGLDB != FAGMGGJEEDO.EPJJCFKGLDB)
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (LGNJBPECPDK != FAGMGGJEEDO.LGNJBPECPDK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (EPJJCFKGLDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EPJJCFKGLDB);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (LGNJBPECPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LGNJBPECPDK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGNELAMHJKP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGNELAMHJKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.EPJJCFKGLDB != 0)
			{
				EPJJCFKGLDB = FAGMGGJEEDO.EPJJCFKGLDB;
			}
			if (FAGMGGJEEDO.KEAADGMADJC != 0)
			{
				KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.LGNJBPECPDK != 0)
			{
				LGNJBPECPDK = FAGMGGJEEDO.LGNJBPECPDK;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (EPJJCFKGLDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPJJCFKGLDB);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (LGNJBPECPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGNJBPECPDK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGNELAMHJKP Clone()
	{
		return new NGNELAMHJKP(this);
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
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 24u:
				EPJJCFKGLDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				LGNJBPECPDK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
